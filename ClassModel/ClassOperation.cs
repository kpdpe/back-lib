using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.SimpleEmailV2.Model;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Newtonsoft.Json;
using ScanPay.Account.Model;
using ScanPay.DataModel.Message;
using ScanPay.DataModel.Model;
using ScanPay.Event.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Calendar = Ical.Net.Calendar;
using WeekDay = Ical.Net.DataTypes.WeekDay;

namespace ScanPay.Class.Model
{
    class SignupOrderItemComparer : IEqualityComparer<SignupOrderItem>
    {
        public bool Equals(SignupOrderItem x, SignupOrderItem y) =>
            x.Email == y.Email;

        public int GetHashCode(SignupOrderItem obj) =>
            HashCode.Combine(obj.Email);
    }
    public class ClassOperation : BaseLambdaClass
    {
        public static async Task<DataModel.Model.Class> ClassFromDbAsync(ClassDb dbClass, ILambdaContext context)
        {
            DataModel.Model.Class classObj = null;

            if (FormatValue.NotNull(dbClass))
            {
                string code = dbClass.Code;
                string slug = dbClass.Slug;

                if (FormatValue.EmptyValue(dbClass.Code))
                {
                    code = FormatValue.GetCode(PrefixType.TypeToString(PrefixType.Type.Class));
                }

                if (FormatValue.EmptyValue(dbClass.Slug))
                {
                    slug = FormatValue.Slugify(dbClass.Name);
                }

                // backward compatible
                if (FormatValue.EmptyValue(dbClass.Code) || FormatValue.EmptyValue(dbClass.Slug))
                {
                    await DbCRUD<ClassDb>.UpdateAsync(dbClass.ClassID, context, put: () =>
                    new ClassDb
                    {
                        Slug = slug,
                        Code = code,
                        LastUpdate = DefaultValue.UtcNow()
                    });
                }
            
                string campaign = "General Fund";
                if (FormatValue.NotEmptyValue(dbClass.CampaignID))
                {
                    CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(dbClass.CampaignID, context);
                    if (FormatValue.NotNull(dbCampaign))
                    {
                        campaign = dbCampaign.CampaignName;
                    }
                }

                classObj = new DataModel.Model.Class()
                {
                    AccountID = dbClass.AccountID,
                    CampaignID = dbClass.CampaignID,
                    CampaignName = dbClass.CampaignName,
                    ClassStartTime = dbClass.ClassStartTime,
                    ClassEndTime = dbClass.ClassEndTime,
                    ClassID = dbClass.ClassID,
                    Name = dbClass.Name,
                    Description = dbClass.Description,
                    ImageUrl = dbClass.ImageUrl,
                    Location = dbClass.Location,
                    LocationName = dbClass.LocationName,
                    StatusState = dbClass.StatusState,
                    VideoUrl = dbClass.VideoUrl,
                    StartDate = dbClass.StartDate,
                    EndDate = dbClass.EndDate,
                    MaxCapacity = dbClass.MaxCapacity,
                    Display = dbClass.Display,
                    Open = dbClass.Display,
                    Price = dbClass.Price,
                    QRCodeUrl = dbClass.QRCodeUrl,
                    Schedule = dbClass.Schedule,
                    TinyUrlShortCode = dbClass.TinyUrlShortCode,
                    Runway = dbClass.Runway,
                    Instructor = dbClass.Instructor,
                    RequireAdditionalInfo = dbClass.RequireAdditionalInfo,
                    RequireTransportationService = dbClass.RequireTransportationService,
                    TransportationServiceIDs = dbClass.TransportationServiceIDs,
                    TransportationNotificationOffset = dbClass.TransportationNotificationOffset,
                    StaffID = dbClass.StaffID,
                    Disclaimer = dbClass.Disclaimer,
                    Slug = FormatValue.NotEmptyValue(slug) ? slug : dbClass.Slug,
                    Code = FormatValue.NotEmptyValue(code) ? code : dbClass.Code,
                };
            }

            return classObj;
        }

        public static async Task<List<DataModel.Model.Class>> GetClassesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<DataModel.Model.Class> classes = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        classes = MemcachedStore.Get<List<DataModel.Model.Class>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_CLASSES_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(classes) || classes.Count == 0)
                    {
                        classes = new List<DataModel.Model.Class>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "Class",
                            IndexName = "AccountID-index",
                            KeyConditionExpression = "AccountID = :v_AccountID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<ClassDb> classesDbs = DbCRUD<ClassDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(classesDbs))
                        {
                            await foreach (ClassDb classDb in classesDbs)
                            {
                                DataModel.Model.Class classObj = await ClassFromDbAsync(classDb, context);
                                if (FormatValue.NotNull(classObj))
                                {
                                    classes.Add(classObj);
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(classes) && classes.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<DataModel.Model.Class>>(MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_CLASSES_FORMAT_KEY, accountID), classes, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GetClassesAsync", ex, context);
                throw;
            }


            return classes;
        }

        // Do not cache an index snapshot immediately after a write: the GSI may lag.
        public static async Task RefreshClassCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            if (FormatValue.NotEmptyValue(accountID))
                await MemcachedStore.DeleteAsync(MemcachedStore.GetCacheKey(
                    MemcachedStore.ORGANIZATION_CLASSES_FORMAT_KEY, accountID), context);
        }

        public static async Task<DataModel.Model.Class> ClassExistsAsync(string accountID, string name, ILambdaContext context)
        {
            List<DataModel.Model.Class> classes = await GetClassesAsync(accountID, context);
            return classes.Find(item => FormatValue.IsEqual(item.Name, name));
        }

        public static async Task<string> CreateClassTinyUrlShortCodeAsync(string organizationID, string classID, ILambdaContext context)
        {
            string url = FormatValue.ClassUrl(organizationID, classID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Class), classID, context);
        }

        public static async Task<string> CreateClassAsync(string accountID, DataModel.Model.Class classItem, ILambdaContext context, string? createdByUserID = null)
        {
            string classID = "";

            try
            {
                if (FormatValue.NotNull(classItem))
                {
                    var provenance = await CreationProvenance.ResolveAsync(accountID, "class", classItem.CreationSource,
                        classItem.SourceRecommendationID, classItem.SourceJourneyID, createdByUserID, context);
                    if (FormatValue.NotNull(await ClassExistsAsync(accountID, classItem.Name, context)))
                    {
                        throw ResponseStatusFactory.Conflict($"A class named {classItem.Name} already exist!");                        
                    }
                    else
                    {
                        classID = FormatValue.NewID();
                        string imageUrl = "";
                        if (ChannelImageSource.HasSource(classItem.base64Image, classItem.ImageUri))
                        {
                            imageUrl = await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.Class), classID, classItem.base64Image, classItem.ImageUri, context);
                        }
                        else
                        {
                            // no image -- use campaign image as a default
                            imageUrl = S3FileLocation.DEFAULT_CLASS_IMAGE;
                        }

                        string qrCodeUrl = await CreateClassQRCodeAsync(accountID, classID, context);
                        string tinyUrlShortCode = await CreateClassTinyUrlShortCodeAsync(accountID, classID, context);

                        ClassDb dbClass = new ClassDb()
                        {
                            CreationSource = provenance.Source,
                            SourceRecommendationID = provenance.RecommendationID,
                            SourceJourneyID = provenance.JourneyID,
                            CreatedByUserID = provenance.CreatedByUserID,
                            AccountID = accountID,
                            CampaignID = classItem.CampaignID,
                            CampaignName = FormatValue.EmptyValue(classItem.CampaignName) ? await CampaignOperation.GetCampaignNameAsync(classItem.CampaignID, context) : "",
                            ClassID = classID,
                            Name = classItem.Name,
                            Description = classItem.Description,
                            ImageUrl = ChannelImageSource.HasSource(classItem.base64Image, classItem.ImageUri) ? imageUrl : (FormatValue.NotEmptyValue(classItem.ImageUrl) ? classItem.ImageUrl : imageUrl),
                            VideoUrl = FormatValue.NotEmptyValue(classItem.VideoUrl) ? classItem.VideoUrl : "",
                            ClassStartTime = classItem.ClassStartTime,
                            ClassEndTime = classItem.ClassEndTime,
                            StartDate = classItem.StartDate,
                            EndDate = classItem.EndDate,
                            LocationName = FormatValue.NotEmptyValue(classItem.LocationName) ? classItem.LocationName : "Online",
                            Location = FormatValue.NotNull(classItem.Location) ? classItem.Location : null,
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Created),
                            CreateDate = DateTime.UtcNow,
                            LastUpdate = DateTime.UtcNow,
                            MaxCapacity = classItem.MaxCapacity,
                            Display = classItem.Display,
                            Price = classItem.Price,
                            QRCodeUrl = qrCodeUrl,
                            Schedule = FormatValue.NotNull(classItem.Schedule) ? classItem.Schedule : null,
                            TinyUrlShortCode = tinyUrlShortCode,
                            Runway = GetAlias(context),
                            Instructor = FormatValue.NotEmptyValue(classItem.Instructor) ? classItem.Instructor : DefaultValue.EMPTY_STRING,
                            RequireAdditionalInfo = classItem.RequireAdditionalInfo,
                            RequireTransportationService = classItem.RequireTransportationService,
                            TransportationServiceIDs = FormatValue.NotNull(classItem.TransportationServiceIDs) ? classItem.TransportationServiceIDs : new List<string>(),
                            TransportationNotificationOffset = classItem.TransportationNotificationOffset != 0 ? classItem.TransportationNotificationOffset : 0,
                            StaffID = classItem.StaffID,
                            Disclaimer = FormatValue.NotEmptyValue(classItem.Disclaimer) ? classItem.Disclaimer : "",
                            Slug = FormatValue.Slugify(classItem.Name),
                            Code = FormatValue.GetCode(PrefixType.TypeToString(PrefixType.Type.Class))
                        };

                        await DbCRUD<ClassDb>.CreateAsync(dbClass, context);

                        // refresh the cache to reflect the newly added store
                        await RefreshClassCacheAsync(accountID, context, false);

                        // add campaign reference
                        await CampaignOperation.AddCampaignReferenceAsync(classItem.CampaignID, context);

                        // check for crm event trigger
                        ClassPayload payload = new ClassPayload()
                        {
                            OrganizationID = accountID,
                            ClassID = classID
                        };

                        ProcessTriggerEventRequest request = new ProcessTriggerEventRequest()
                        {
                            OrganizationID = accountID,
                            TriggerEventType = CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenClass),
                            TriggerEventPayload = JsonConvert.SerializeObject(payload)
                        };
                        await EventOperation.ProcessTriggerEventAsync(request, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::CreateClassAsync", ex, context);
                throw;
            }

            return classID;
        }

        private static async Task IncreaseActiveClassCapacityAsync(string activeClassID, long maxCapacity, ILambdaContext context)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                var session = await DbCRUD<ActiveClassDb>.ReadAsync(activeClassID, context);
                if (session == null || session.MaxCapacity >= maxCapacity)
                {
                    return;
                }

                // Add extra seats to the current database value without overwriting signups.
                var request = new UpdateItemRequest
                {
                    TableName = "ActiveClass",
                    Key = new Dictionary<string, AttributeValue>
                    {
                        ["ActiveClassID"] = new AttributeValue(activeClassID)
                    },
                    UpdateExpression = "SET MaxCapacity = :max, AvailableCapacity = AvailableCapacity + :increase",
                    ConditionExpression = "attribute_exists(ActiveClassID) AND MaxCapacity = :previous",
                    ExpressionAttributeValues = new Dictionary<string, AttributeValue>
                    {
                        [":max"] = new AttributeValue { N = maxCapacity.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                        [":previous"] = new AttributeValue { N = session.MaxCapacity.ToString(System.Globalization.CultureInfo.InvariantCulture) },
                        [":increase"] = new AttributeValue { N = (maxCapacity - session.MaxCapacity).ToString(System.Globalization.CultureInfo.InvariantCulture) }
                    }
                };
                try
                {
                    await DbCRUD<ActiveClassDb>.UpdateAsync(request, context);
                    return;
                }
                catch (ConditionalCheckFailedException) when (attempt < 2)
                {
                    // Another capacity update won; read its limit before retrying.
                }
            }
        }

        public static async Task UpdateClassAsync(string accountID, string classID, DataModel.Model.Class classItem, ILambdaContext context)
        {
            try
            {
                ClassDb dbClass = await DbCRUD<ClassDb>.ReadAsync(classID, context);
                if (FormatValue.NotNull(dbClass))
                {
                    if (FormatValue.NotNull(classItem))
                    {
                        var activeClasses = await GetActiveClassesAsync(classID, context, false);
                        bool isActive = dbClass.Display ||
                            FormatValue.IsEqual(dbClass.StatusState, StatusStateType.StatusToString(StatusStateType.Type.Active)) ||
                            (activeClasses != null && activeClasses.Count > 0);
                        if (isActive && (classItem.MaxCapacity < dbClass.MaxCapacity ||
                            (activeClasses != null && activeClasses.Any(c => classItem.MaxCapacity < c.MaxCapacity))))
                        {
                            throw ResponseStatusFactory.BadRequest("Maximum capacity cannot be decreased for an active class.");
                        }

                        string imageUrl = "";
                        if (ChannelImageSource.HasSource(classItem.base64Image, classItem.ImageUri))
                        {
                            imageUrl = await FileOperation.UploadChannelImageAsync(accountID, ImageType.TypeToString(ImageType.Type.Class), classID, classItem.base64Image, classItem.ImageUri, context);
                        }
                        else
                        {
                            imageUrl = dbClass.ImageUrl;
                            if (classItem.DeleteImage)
                            {
                                imageUrl = S3FileLocation.DEFAULT_CLASS_IMAGE;
                            }
                        }

                        bool display = dbClass.Display;
                        if(classItem.Open != dbClass.Display)
                        {
                            if (classItem.Open)
                            {
                                display = true;
                            }
                            else
                            {
                                display = false;
                            }
                        }

                        string runway = GetAlias(context);
                        if (FormatValue.NotEmptyValue(classItem.CampaignID))
                        {
                            bool requirePickup = classItem.RequireTransportationService != dbClass.RequireTransportationService ? classItem.RequireTransportationService : dbClass.RequireTransportationService;
                            string campaignName = await CampaignOperation.GetCampaignNameAsync(classItem.CampaignID, context);
                            await DbCRUD<ClassDb>.UpdateAsync(classID, context, put: () => new ClassDb
                            {
                                Name = FormatValue.NotEmptyValue(classItem.Name) ? classItem.Name : dbClass.Name,
                                Slug = FormatValue.NotEmptyValue(classItem.Name) ? FormatValue.Slugify(classItem.Name) : dbClass.Name,
                                CampaignID = FormatValue.NotEmptyValue(classItem.CampaignID) ? classItem.CampaignID : dbClass.CampaignID,
                                CampaignName = campaignName,
                                Description = FormatValue.NotEmptyValue(classItem.Description) ? classItem.Description : dbClass.Description,
                                Display = display,
                                ImageUrl = imageUrl,
                                LastUpdate = DefaultValue.UtcNow(),
                                Runway = FormatValue.EmptyValue(dbClass.Runway) ? runway : dbClass.Runway,
                                StartDate = classItem.StartDate,
                                ClassStartTime = classItem.ClassStartTime,
                                EndDate = classItem.EndDate,
                                ClassEndTime = classItem.ClassEndTime,
                                LocationName = FormatValue.NotEmptyValue(classItem.LocationName) ? classItem.LocationName : dbClass.LocationName,
                                Location = FormatValue.NotNull(classItem.Location) ? classItem.Location : dbClass.Location,
                                MaxCapacity = classItem.MaxCapacity,
                                Price = classItem.Price,
                                Schedule = FormatValue.NotNull(classItem.Schedule) ? classItem.Schedule : dbClass.Schedule,
                                StatusState = FormatValue.NotEmptyValue(classItem.StatusState) ? classItem.StatusState : dbClass.StatusState,
                                VideoUrl = FormatValue.NotEmptyValue(classItem.VideoUrl) ? classItem.VideoUrl : dbClass.VideoUrl,
                                Instructor = FormatValue.NotEmptyValue(classItem.Instructor) ? classItem.Instructor : dbClass.Instructor,
                                RequireAdditionalInfo = classItem.RequireAdditionalInfo != dbClass.RequireAdditionalInfo ? classItem.RequireAdditionalInfo : dbClass.RequireAdditionalInfo,
                                RequireTransportationService = requirePickup,
                                TransportationServiceIDs = FormatValue.NotNull(classItem.TransportationServiceIDs) ? classItem.TransportationServiceIDs : dbClass.TransportationServiceIDs,
                                TransportationNotificationOffset = classItem.TransportationNotificationOffset !=0 ? classItem.TransportationNotificationOffset : dbClass.TransportationNotificationOffset,
                                StaffID = FormatValue.NotEmptyValue(classItem.StaffID) ? classItem.StaffID : dbClass.StaffID,
                                Disclaimer = FormatValue.NotEmptyValue(classItem.Disclaimer) ? classItem.Disclaimer : dbClass.Disclaimer,
                            });

                            // decrement old
                            await CampaignOperation.DecrementCampaignReferenceAsync(dbClass.CampaignID, context);

                            // add reference to new
                            await CampaignOperation.AddCampaignReferenceAsync(classItem.CampaignID, context);
                        }
                        else
                        {
                            await DbCRUD<ClassDb>.UpdateAsync(classID, context, put: () => new ClassDb
                            {
                                Name = FormatValue.NotEmptyValue(classItem.Name) ? classItem.Name : dbClass.Name,
                                Description = FormatValue.NotEmptyValue(classItem.Description) ? classItem.Description : dbClass.Description,
                                Display = display,
                                ImageUrl = imageUrl,
                                LastUpdate = DefaultValue.UtcNow(),
                                StartDate = classItem.StartDate,
                                ClassStartTime = classItem.ClassStartTime,
                                EndDate = classItem.EndDate,
                                ClassEndTime = classItem.ClassEndTime,
                                LocationName = FormatValue.NotEmptyValue(classItem.LocationName) ? classItem.LocationName : dbClass.LocationName,
                                Location = FormatValue.NotNull(classItem.Location) ? classItem.Location : dbClass.Location,
                                MaxCapacity = classItem.MaxCapacity,
                                Price = classItem.Price,
                                Schedule = FormatValue.NotNull(classItem.Schedule) ? classItem.Schedule : dbClass.Schedule,
                                StatusState = FormatValue.NotEmptyValue(classItem.StatusState) ? classItem.StatusState : dbClass.StatusState,
                                VideoUrl = FormatValue.NotEmptyValue(classItem.VideoUrl) ? classItem.VideoUrl : dbClass.VideoUrl,
                                Instructor = FormatValue.NotEmptyValue(classItem.Instructor) ? classItem.Instructor : dbClass.Instructor,
                                RequireAdditionalInfo = classItem.RequireAdditionalInfo != dbClass.RequireAdditionalInfo ? classItem.RequireAdditionalInfo : dbClass.RequireAdditionalInfo,
                                RequireTransportationService = classItem.RequireTransportationService != dbClass.RequireTransportationService ? classItem.RequireTransportationService : dbClass.RequireTransportationService,
                                TransportationServiceIDs = FormatValue.NotNull(classItem.TransportationServiceIDs) ? classItem.TransportationServiceIDs : dbClass.TransportationServiceIDs,
                                TransportationNotificationOffset = classItem.TransportationNotificationOffset != 0 ? classItem.TransportationNotificationOffset : dbClass.TransportationNotificationOffset,
                                StaffID = FormatValue.NotEmptyValue(classItem.StaffID) ? classItem.StaffID : dbClass.StaffID
                            });
                        }

                        // Reconcile on retries too, in case an earlier update only changed some sessions.
                        try
                        {
                            if (activeClasses != null)
                            {
                                foreach (var activeClass in activeClasses)
                                {
                                    await IncreaseActiveClassCapacityAsync(activeClass.ActiveClassID, classItem.MaxCapacity, context);
                                }
                            }
                        }
                        finally
                        {
                            await RefreshActiveClassCacheAsync(classID, context, false);
                            await RefreshClassCacheAsync(accountID, context, false);
                        }

                        if (display)
                        {
                            await NotificationOperation.TriggerCRMEventAsync(accountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenClass),
                                EventType.TypeToString(EventType.Type.Class), classID, context);
                        }
                        else
                        {
                            // close store
                            await NotificationOperation.TriggerCRMEventAsync(accountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.CloseClass),
                                EventType.TypeToString(EventType.Type.Class), classID, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::ClassOperation", ex, context);
                throw;
            }

        }

        public static async Task<bool> IsActiveClassAsync(string classID, ILambdaContext context)
        {
            bool isActive = false;

            if (FormatValue.NotEmptyValue(classID))
            {
                ClassDb classDb = await DbCRUD<ClassDb>.ReadAsync(classID, context);
                if (FormatValue.NotNull(classDb))
                {
                    isActive = classDb.Display;
                }
            }

            return isActive;
        }

        public static async Task RemoveClassAsync(string accountID, string classID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(classID))
                {
                    bool isActive = await IsActiveClassAsync(classID, context);
                    if (isActive)
                    {
                        throw ResponseStatusFactory.Conflict($"Class is active, cannot be removed!");
                    }

                    ClassDb dbClass = await DbCRUD<ClassDb>.ReadAsync(classID, context);
                    if (FormatValue.NotNull(dbClass))
                    {
                        // remove it from dbase
                        if (StatusStateType.StringToStatus(dbClass.StatusState) != StatusStateType.Type.Closed)
                        {
                            List<TransactionAmount> classDonations = await DataOperation.GetTransactionDataAsync(classID, context);

                            if (classDonations.Count > 0)
                            {
                                // close the event instead of removing it
                                await DbCRUD<ClassDb>.UpdateAsync(classID, context, put: () => new ClassDb
                                {
                                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Closed),
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                            }
                            else
                            {

                                await DbCRUD<ClassDb>.DeleteAsync(classID, context);

                                // decrement the reference count
                                await CampaignOperation.DecrementCampaignReferenceAsync(dbClass.CampaignID, context);
                            }

                            // refresh cache
                            await RefreshClassCacheAsync(accountID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::RemoveClassAsync", ex, context);
                throw;
            }

        }

        public static async Task<DataModel.Model.Class> GetClassAsync(string accountID, string classID, ILambdaContext context)
        {
            DataModel.Model.Class thisClass = null;
            try
            {
                var saved = await DbCRUD<ClassDb>.ReadConsistentAsync(classID, context);
                if (saved != null && FormatValue.IsEqual(saved.AccountID, accountID))
                    thisClass = await ClassFromDbAsync(saved, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GetClassAsync", ex, context);
                throw;
            }


            return thisClass;
        }


        public static async Task<string> CreateClassQRCodeAsync(string accountID, string classID, ILambdaContext context)
        {
            string classQRCodeUrl = "";
            try
            {
                string shortCode = await CreateClassTinyUrlShortCodeAsync(accountID, classID, context);
                string data = FormatValue.TinyUrl(shortCode);

                GenerateQRCodeRequest request = new GenerateQRCodeRequest()
                {
                    Data = data,
                };

                string base64 = await QRCodeOperation.GenerateQRCodeAsync(request, context);
                if (FormatValue.NotEmptyValue(base64))
                {
                    // upload it
                    UploadImageRequest requestUpload = new UploadImageRequest()
                    {
                        AccountID = accountID,
                        Type = ImageType.TypeToString(ImageType.Type.ClassQRCode),
                        TypeID = classID,
                        Image = base64,
                    };

                    ImageFileAttributes attributes = await FileOperation.UploadImageAsync(requestUpload, context);
                    if (FormatValue.NotNull(attributes))
                    {
                        classQRCodeUrl = attributes.Url;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::CreateClassQRCodeAsync", ex, context);
                throw;
            }


            return classQRCodeUrl;
        }

        public static async Task<string> CreateTinyUrlShortCodeAsync(string organizationID, string classID, ILambdaContext context)
        {
            string url = FormatValue.ClassUrl(organizationID, classID, context);
            return await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Class), classID, context);
        }

        public static async Task<string> GenerateOrderNumberAsync(string id, ILambdaContext context, int numberLength = 12)
        {
            string number = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(id, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                number = await DataOperation.GenerateUniqueNumberAsync("CLA", id, IDType.TypeToString(IDType.Type.ClasseOrder), context, numberLength);
            }
            else
            {
                number = numberToID.Number;
            }

            return number;
        }

        public static ActiveClass ActiveClassFromDb(ActiveClassDb dbActiveClass, ILambdaContext context)
        {
            ActiveClass activeClass = null;
            if (FormatValue.NotNull(dbActiveClass))
            {
                activeClass = new ActiveClass()
                {
                    ActiveClassID = dbActiveClass.ActiveClassID,
                    AvailableCapacity = dbActiveClass.AvailableCapacity,
                    ClassID = dbActiveClass.ClassID,
                    DateTime = dbActiveClass.DateTime,
                    MaxCapacity = dbActiveClass.MaxCapacity,
                    TransportationNotificationOffset = dbActiveClass.TransportationNotificationOffset,
                    StatusState = dbActiveClass.StatusState,
                    AccountID = dbActiveClass.AccountID
                };
            }

            return activeClass;
        }

        public static SignupOrder SignupOrderFromDb(SignupOrderDb dbSignupOrder, ILambdaContext context)
        {
            SignupOrder signupOrder = null;
            if (FormatValue.NotNull(dbSignupOrder))
            {
                signupOrder = new SignupOrder()
                {
                    AppliedPromoCodes = dbSignupOrder.AppliedPromoCodes,
                    AppName = dbSignupOrder.AppName,
                    DiscountAmount = dbSignupOrder.DiscountAmount,
                    Email = dbSignupOrder.Email,
                    Notes = dbSignupOrder.Notes,
                    OrderNumber = dbSignupOrder.OrderNumber,
                    PayeeAccountID = dbSignupOrder.PayeeAccountID,
                    PayerAccountID = dbSignupOrder.PayerAccountID,
                    Runway = dbSignupOrder.Runway,
                    SignupOrderID = dbSignupOrder.SignupOrderID,
                    StatusState = dbSignupOrder.StatusState,
                    TaxAmount = dbSignupOrder.TaxAmount,
                    TotalAmount = dbSignupOrder.TotalAmount,
                    TransactionID = dbSignupOrder.TransactionID,
                    xReferenceID = dbSignupOrder.xReferenceID,
                    CompleteOrderEmailSent = dbSignupOrder.CompleteOrderEmailSent,
                    CompleteOrderEmailSentDate = dbSignupOrder.CompleteOrderEmailSentDate,
                    CreateDate = dbSignupOrder.CreateDate
                };
            }

            return signupOrder;
        }

        public static async Task<List<ActiveClass>> GetActiveClassesAsync(string classID, ILambdaContext context, bool useCache = true)
        {
            // NOTE: this method return a list of "active" classes for a given classID.... active meaning that it has a date and time with an attendee that is registered already.

            List<ActiveClass> activeClasses = null;

            try
            {
                if (useCache)
                {
                    activeClasses = MemcachedStore.Get<List<ActiveClass>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ACTIVE_CLASSES_FORMAT_KEY, classID), context);
                }

                if (FormatValue.IsNull(activeClasses))
                {
                    activeClasses = new List<ActiveClass>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_ClassID", new AttributeValue(classID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "ActiveClass",
                        IndexName = "ClassID-index",
                        KeyConditionExpression = "ClassID = :v_ClassID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<ActiveClassDb> classesDbs = DbCRUD<ActiveClassDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(classesDbs))
                    {
                        await foreach (ActiveClassDb classDb in classesDbs)
                        {
                            ActiveClass activeClass = ActiveClassFromDb(classDb, context);
                            if (FormatValue.NotNull(activeClass))
                            {
                                activeClasses.Add(activeClass);
                            }
                        }

                        if (activeClasses.Count > 0)
                        {
                            if (useCache)
                            {
                                MemcachedStore.AddOrUpdate<List<ActiveClass>>(MemcachedStore.GetCacheKey(
                                    MemcachedStore.ACTIVE_CLASSES_FORMAT_KEY, classID), activeClasses, context);
                            }
                        }
                    }
                }

            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GetActiveClassesAsync", ex, context);
                throw;
            }


            return activeClasses;
        }

        public static async Task RefreshActiveClassCacheAsync(string classID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<ActiveClass> classes = null;

            if (FormatValue.NotEmptyValue(classID))
            {
                if (checkCacheExists)
                {
                    classes = MemcachedStore.Get<List<ActiveClass>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ACTIVE_CLASSES_FORMAT_KEY, classID), context);
                }

                if (FormatValue.NotNull(classes) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    classes = await GetActiveClassesAsync(classID, context, false);

                    if (classes.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<ActiveClass>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ACTIVE_CLASSES_FORMAT_KEY, classID), classes, context);
                    }
                }
            }
        }

        private static WeekDay ParseToWeekDay(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw ResponseStatusFactory.BadRequest("Schedule day is required.");

            string original = token;
            string value = token.Trim();

            // 0=Sunday ... 6=Saturday
            if (int.TryParse(value, out int num))
            {
                if (num < 0 || num > 6)
                    throw ResponseStatusFactory.BadRequest($"Invalid weekday number: '{original}'.");

                return new WeekDay((DayOfWeek)num);
            }

            string upper = value.ToUpperInvariant();

            // Normalize friendly phrases BEFORE enum fallback
            upper = upper
                .Replace("ON THE ", "")
                .Replace("ON ", "")
                .Replace("THE ", "")
                .Trim();

            // RRULE style: MO, 3MO, -1FR
            var rruleMatch = System.Text.RegularExpressions.Regex.Match(
                upper,
                @"^([+-]?\d+)?(SU|MO|TU|WE|TH|FR|SA)$");

            if (rruleMatch.Success)
            {
                int offset = rruleMatch.Groups[1].Success
                    ? int.Parse(rruleMatch.Groups[1].Value)
                    : 0;

                DayOfWeek day = ParseDayAbbreviation(rruleMatch.Groups[2].Value, original);

                return offset == 0 ? new WeekDay(day) : new WeekDay(day, offset);
            }

            int ordinalOffset = 0;

            if (upper.StartsWith("FIRST "))
            {
                ordinalOffset = 1;
                upper = upper.Replace("FIRST ", "").Trim();
            }
            else if (upper.StartsWith("SECOND "))
            {
                ordinalOffset = 2;
                upper = upper.Replace("SECOND ", "").Trim();
            }
            else if (upper.StartsWith("THIRD "))
            {
                ordinalOffset = 3;
                upper = upper.Replace("THIRD ", "").Trim();
            }
            else if (upper.StartsWith("FOURTH "))
            {
                ordinalOffset = 4;
                upper = upper.Replace("FOURTH ", "").Trim();
            }
            else if (upper.StartsWith("FIFTH "))
            {
                ordinalOffset = 5;
                upper = upper.Replace("FIFTH ", "").Trim();
            }
            else if (upper.StartsWith("LAST "))
            {
                ordinalOffset = -1;
                upper = upper.Replace("LAST ", "").Trim();
            }

            DayOfWeek dayName = ParseFullDayName(upper, original);

            return ordinalOffset == 0
                ? new WeekDay(dayName)
                : new WeekDay(dayName, ordinalOffset);
        }

        private static DayOfWeek ParseDayAbbreviation(string value, string original)
        {
            return value switch
            {
                "SU" => DayOfWeek.Sunday,
                "MO" => DayOfWeek.Monday,
                "TU" => DayOfWeek.Tuesday,
                "WE" => DayOfWeek.Wednesday,
                "TH" => DayOfWeek.Thursday,
                "FR" => DayOfWeek.Friday,
                "SA" => DayOfWeek.Saturday,
                _ => throw ResponseStatusFactory.BadRequest($"Invalid schedule day: '{original}'.")
            };
        }

        private static DayOfWeek ParseFullDayName(string value, string original)
        {
            return value switch
            {
                "SUNDAY" => DayOfWeek.Sunday,
                "MONDAY" => DayOfWeek.Monday,
                "TUESDAY" => DayOfWeek.Tuesday,
                "WEDNESDAY" => DayOfWeek.Wednesday,
                "THURSDAY" => DayOfWeek.Thursday,
                "FRIDAY" => DayOfWeek.Friday,
                "SATURDAY" => DayOfWeek.Saturday,
                "SUN" => DayOfWeek.Sunday,
                "MON" => DayOfWeek.Monday,
                "TUE" => DayOfWeek.Tuesday,
                "TUES" => DayOfWeek.Tuesday,
                "WED" => DayOfWeek.Wednesday,
                "THU" => DayOfWeek.Thursday,
                "THUR" => DayOfWeek.Thursday,
                "THURS" => DayOfWeek.Thursday,
                "FRI" => DayOfWeek.Friday,
                "SAT" => DayOfWeek.Saturday,
                _ => throw ResponseStatusFactory.BadRequest($"Invalid schedule day: '{original}'.")
            };
        }


        public static async Task<List<DateTime>> GetClassScheduleAsync(string classID, DateTime dtStartDate, ILambdaContext context)
        {
            // only use the date of the start date and extract time of day from start date of the class
            List<DateTime> scheduleClasses = new List<DateTime>();
            try
            {
                if (FormatValue.NotEmptyValue(classID))
                {
                    ClassDb classDb = await DbCRUD<ClassDb>.ReadAsync(classID, context);
                    if (FormatValue.NotNull(classDb) && FormatValue.NotNull(classDb.Schedule))
                    {
                        if (!string.IsNullOrWhiteSpace(classDb.Schedule.RecurrenceRule))
                        {
                            if (!classDb.StartDate.HasValue) throw ResponseStatusFactory.BadRequest("Class start date is required.");
                            DateTime firstStart = classDb.StartDate.Value.Date + (classDb.ClassStartTime?.TimeOfDay ?? classDb.StartDate.Value.TimeOfDay);
                            return ClassRecurrence.GetDates(classDb.Schedule, firstStart, dtStartDate);
                        }
                        if (RecurringFrequency.StringToFrequency(classDb.Schedule.Frequency) == RecurringFrequency.Frequency.Onetime)
                        {
                            // no recurrence -- just return the start date
                            if (FormatValue.NotNull(classDb.StartDate))
                            {
                                scheduleClasses.Add(classDb.StartDate.Value);
                            }
                            return scheduleClasses;
                        }
                        else
                        {
                            if (!classDb.StartDate.HasValue)
                                throw ResponseStatusFactory.BadRequest("Class start date is required.");
                            DateTime startingDateTime = classDb.StartDate.Value.Date +
                                (classDb.ClassStartTime?.TimeOfDay ?? TimeSpan.Zero);

                            var pattern = new RecurrencePattern
                            {
                                Frequency = Enum.Parse<FrequencyType>(classDb.Schedule.Frequency, true),
                                Interval = classDb.Schedule.Interval
                            };
                            // End-dated legacy schedules must not stop at the model's default ten sessions.
                            // Keep finite-count semantics for schedules without an end date.
                            if (!classDb.EndDate.HasValue) pattern.Count = classDb.Schedule.Count;

                            // make sure by day has first letter capaitalize
                            List<string> byDay = classDb.Schedule.ByDay ?? new List<string>();

                            if (byDay.Any())
                            {
                                pattern.ByDay = byDay.Select(ParseToWeekDay).ToList();
                            }


                            if (classDb.Schedule.ByMonthDay.Count > 0)
                            {
                                pattern.ByMonthDay = classDb.Schedule.ByMonthDay;
                            }

                            if (classDb.Schedule.ByWeekNo.Count > 0)
                            {
                                pattern.ByWeekNo = classDb.Schedule.ByWeekNo;
                            }

                            if (classDb.Schedule.BySetPosition.HasValue)
                            {
                                pattern.BySetPosition = new List<int> { classDb.Schedule.BySetPosition.Value };
                            }

                            scheduleClasses = ClassScheduleDates.GetUpcomingDates(
                                pattern, startingDateTime, dtStartDate, classDb.EndDate, DateTime.UtcNow);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassManager::GetClassScheduleAsync", ex, context);
                throw;
            }

            return scheduleClasses;
        }

        public static async Task<bool> IsValidClassAsync(string classID, DateTime classDate, ILambdaContext context)
        {
            bool validClass = false;
            try
            {
                // get class schedule for the class represented by classID
                List<DateTime> scheduleClasses = await GetClassScheduleAsync(classID, classDate, context);

                Logger.Info(
                    $"IsValidClassAsync: classID={classID}, requestedDate={classDate:yyyy-MM-dd dddd HH:mm}, " +
                    $"scheduleDates={string.Join(",", scheduleClasses.Select(x => x.ToString("yyyy-MM-dd dddd HH:mm")))}",
                    context);

                if (FormatValue.NotNull(scheduleClasses) && scheduleClasses.Count > 0)
                {
                    validClass = scheduleClasses.Any(d => d.Date == classDate.Date);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::IsClassAsync", ex, context);
                throw;
            }


            return validClass;
        }

        public static async Task<ActiveClass> AddActiveClassAsync(string classID, DateTime dtClass, ILambdaContext context)
        {
            ActiveClass activeClass = null;

            if (!await IsValidClassAsync(classID, dtClass, context))
            {
                throw ResponseStatusFactory.BadRequest($"Class with ID {classID} is not valid for the date and time {dtClass}.");
            }

            ClassDb classDb = await DbCRUD<ClassDb>.ReadAsync(classID, context);
            if (FormatValue.NotNull(classDb))
            {
                // add it as an active class and return the availability
                ActiveClassDb activeClassDb = new ActiveClassDb()
                {
                    ActiveClassID = FormatValue.NewID(),
                    AvailableCapacity = classDb.MaxCapacity,
                    MaxCapacity = classDb.MaxCapacity,
                    ClassID = classID,
                    DateTime = dtClass.Date,
                    TransportationNotificationOffset = classDb.TransportationNotificationOffset,
                    AccountID = classDb.AccountID,
                    Runway = GetAlias(context),
                };

                await DbCRUD<ActiveClassDb>.CreateAsync(activeClassDb, context);
                await RefreshActiveClassCacheAsync(classID, context, false);

                activeClass = ActiveClassFromDb(activeClassDb, context);
            }

            return activeClass;
        }

        public static async Task<ActiveClass> GetActiveClassAsync(string classID, DateTime? dtClass, ILambdaContext context, bool useCache = true)
        {
            ActiveClass activeClass = null;

            if (FormatValue.NotEmptyValue(classID))
            {
                List<ActiveClass> activeClasses = await GetActiveClassesAsync(classID, context);

                if (FormatValue.NotNull(activeClasses))
                {
                    activeClass = activeClasses.Find(thisClass =>
                        thisClass.DateTime.HasValue &&
                        dtClass.HasValue &&
                        thisClass.DateTime.Value.Date == dtClass.Value.Date
                    );
                }
            }

            return activeClass;
        }

        public static async Task<ActiveClass> GetActiveClassByIDAsync(string classID, string activeClassID, ILambdaContext context, bool useCache = true)
        {
            ActiveClass activeClass = null;

            if (FormatValue.NotEmptyValue(classID))
            {
                List<ActiveClass> activeClasses = await GetActiveClassesAsync(classID, context);

                if (FormatValue.NotNull(activeClasses))
                {
                    activeClass = activeClasses.Find(thisClass => thisClass.ActiveClassID == activeClassID);
                }
            }

            return activeClass;
        }

        public static async Task<long> GetAvailbeCapacityAsync(string classID, DateTime dtClass, ILambdaContext context)
        {
            long available = 0;

            if (FormatValue.NotEmptyValue(classID))
            {
                ActiveClass activeClass = await GetActiveClassAsync(classID, dtClass, context);
                if (FormatValue.NotNull(activeClass))
                {
                    available = activeClass.AvailableCapacity;
                }
                else
                {
                    // try adding it - will only add if it's scheduled class
                    activeClass = await AddActiveClassAsync(classID, dtClass, context);
                    if (FormatValue.NotNull(activeClass))
                    {
                        available = activeClass.AvailableCapacity;
                    }
                }
            }

            return available;
        }

        public static async Task DecrementAvailbeCapacityAsync(string classID, DateTime? dtClass, long usedCapacityCount, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(classID))
            {
                List<ActiveClass> activeClasses = await GetActiveClassesAsync(classID, context);

                if (FormatValue.NotNull(activeClasses))
                {
                    ActiveClass activeClass = await GetActiveClassAsync(classID, dtClass, context);
                    if (FormatValue.NotNull(activeClass))
                    {
                        if (usedCapacityCount <= activeClass.AvailableCapacity)
                        {
                            // decrement and update dbase
                            await DbCRUD<ActiveClassDb>.UpdateAsync(activeClass.ActiveClassID, context, put: () => new ActiveClassDb
                            {
                                AvailableCapacity = activeClass.AvailableCapacity - usedCapacityCount,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                            // refresh cache
                            await RefreshActiveClassCacheAsync(classID, context, false);
                        }
                        else
                        {
                            throw ResponseStatusFactory.BadRequest($"Can't decrement available capacity!");                            
                        }
                    }
                }
            }
        }

        public async Task DecrementCapacityAsync(List<SignupClass> signupClasses, ILambdaContext context)
        {
            if (FormatValue.NotNull(signupClasses))
            {
                foreach (var signupClass in signupClasses)
                {
                    DateTime? date = null;
                    if (FormatValue.NotNull(signupClass.Date))
                    {
                        date = signupClass.Date.Value;
                    }
                    await ClassOperation.DecrementAvailbeCapacityAsync(signupClass.ClassID, date, signupClass.Quantity, context);
                }
            }
        }

        public static async Task<List<SignupOrder>> GetOrdersAsync(string accountID, string statusState, ILambdaContext context)
        {
            List<SignupOrder> orders = new List<SignupOrder>();
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SignupOrder",
                        IndexName = "PayeeAccountID-index",
                        KeyConditionExpression = "PayeeAccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SignupOrderDb> signupOrderDbs = DbCRUD<SignupOrderDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(signupOrderDbs))
                    {
                        await foreach (SignupOrderDb signupOrderDb in signupOrderDbs)
                        {
                            if (FormatValue.IsEqual(statusState, signupOrderDb.StatusState) ||
                                StatusStateType.StringToStatus(statusState) == StatusStateType.Type.All)
                            {
                                SignupOrder signupOrder = ClassOperation.SignupOrderFromDb(signupOrderDb, context);
                                if (FormatValue.NotNull(signupOrder))
                                {
                                    orders.Add(signupOrder);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassManager::GetOrders", ex, context);
                throw;
            }

            return orders;
        }

        /// <summary>
        /// GIVE-2980: send the Complete Order Email to every class order that
        /// has an amount due. One reminder per person: an order is skipped
        /// once its reminder has been sent, and the reminder is recorded only
        /// after the email send is confirmed, so a failed send stays retryable
        /// while a sent one is never repeated.
        /// </summary>
        public static async Task<CompleteOrderEmailResult> SendCompleteOrderEmailsAsync(string accountID, string organizationID, ILambdaContext context)
        {
            CompleteOrderEmailResult result = new CompleteOrderEmailResult();

            List<SignupOrder> orders = await GetOrdersAsync(accountID, "all", context);
            if (FormatValue.IsNull(orders))
            {
                return result;
            }

            foreach (SignupOrder order in orders)
            {
                CompleteOrderEmailOrderResult orderResult = new CompleteOrderEmailOrderResult()
                {
                    SignupOrderID = order.SignupOrderID,
                    Email = order.Email
                };
                result.Orders.Add(orderResult);

                try
                {
                    if (FormatValue.EmptyValue(order.Email))
                    {
                        orderResult.Reason = "no email address";
                        result.SkippedCount++;
                        continue;
                    }

                    if (order.CompleteOrderEmailSent)
                    {
                        orderResult.Reason = "reminder already sent";
                        result.SkippedCount++;
                        continue;
                    }

                    if (!HasAmountDue(order))
                    {
                        orderResult.Reason = "no amount due";
                        result.SkippedCount++;
                        continue;
                    }

                    List<SignupOrderItem> items = await GetOrderItemsAsync(order.SignupOrderID, context, useCache: false);
                    SignupOrderItem item = items?.FirstOrDefault(i => FormatValue.NotEmptyValue(i.ClassID));
                    if (FormatValue.IsNull(item) || (!item.ClassDate.HasValue && !item.ActiveClassDate.HasValue))
                    {
                        orderResult.Reason = "no class on order";
                        result.SkippedCount++;
                        continue;
                    }

                    DateTime classDate = item.ClassDate ?? item.ActiveClassDate.Value;
                    if (await GetAvailbeCapacityAsync(item.ClassID, classDate, context) <= 0)
                    {
                        orderResult.Reason = "class full";
                        result.SkippedCount++;
                        continue;
                    }

                    string className = item.Name;
                    if (FormatValue.EmptyValue(className))
                    {
                        DataModel.Model.Class dbClass = await GetClassAsync(accountID, item.ClassID, context);
                        if (FormatValue.NotNull(dbClass))
                        {
                            className = dbClass.Name;
                        }
                    }

                    string completeUrl = FormatValue.ClassSignupUrl(organizationID, order.SignupOrderID, context);
                    string subject = $"Complete your class registration — {className}";
                    string body = BuildCompleteOrderEmailBody(order, className, classDate, completeUrl);

                    await NotificationOperation.ProcessEmailAsync(
                        FromEmail.NameToString(FromEmail.Name.NoReply),
                        order.Email, subject, body, new List<MessageTag>(), asHtml: true, context);

                    // record the reminder only after the send is confirmed
                    await DbCRUD<SignupOrderDb>.UpdateAsync(order.SignupOrderID, context, put: () => new SignupOrderDb
                    {
                        CompleteOrderEmailSent = true,
                        CompleteOrderEmailSentDate = DefaultValue.UtcNow(),
                        LastUpdate = DefaultValue.UtcNow()
                    });

                    orderResult.Sent = true;
                    result.SentCount++;
                }
                catch (Exception ex)
                {
                    Logger.Error($"ClassManager::SendCompleteOrderEmails order {order.SignupOrderID}", ex, context);
                    orderResult.Reason = ex.Message;
                    result.SkippedCount++;
                }
            }

            return result;
        }

        /// <summary>
        /// GIVE-2980: an order has an amount due when it still owes money.
        /// SignupOrder carries no paid-amount/balance field, so an unpaid
        /// status with a total above zero is the rule (same as the frontend).
        /// </summary>
        private static bool HasAmountDue(SignupOrder order)
        {
            if (FormatValue.IsNull(order) || order.TotalAmount <= 0M || FormatValue.EmptyValue(order.StatusState))
            {
                return false;
            }

            StatusStateType.Type status = StatusStateType.StringToStatus(order.StatusState);
            return status == StatusStateType.Type.Ordered
                || status == StatusStateType.Type.Pending
                || status == StatusStateType.Type.PendingPayment
                || status == StatusStateType.Type.PendingSettlement;
        }

        /// <summary>
        /// GIVE-2980: the Complete Order Email body. Carries the class name,
        /// the registration date, the class date, the exact bold reminder from
        /// the ticket, and the link that completes the registration.
        /// </summary>
        private static string BuildCompleteOrderEmailBody(SignupOrder order, string className, DateTime classDate, string completeUrl)
        {
            string safeClassName = System.Net.WebUtility.HtmlEncode(className);
            string safeUrl = System.Net.WebUtility.HtmlEncode(completeUrl);
            string registrationDate = order.CreateDate.ToString("yyyy-MM-dd");
            string classDateText = classDate.ToString("yyyy-MM-dd HH:mm");

            return "<p>Hello,</p>"
                + $"<p>Your registration for <b>{safeClassName}</b> is not complete &mdash; an amount is still due.</p>"
                + "<p>"
                + $"Class Name: {safeClassName}<br/>"
                + $"Date of Registration: {registrationDate}<br/>"
                + $"Class Date: {classDateText}"
                + "</p>"
                + "<p><b>To ensure reservation for class you must complete the checkout process by clicking the link below. Your spot will not be held until payment is complete.</b></p>"
                + $"<p><a href=\"{safeUrl}\">Complete your registration</a></p>";
        }

        public static async Task<List<SignupOrderItem>> GetOrderItemsAsync(string orderID, ILambdaContext context, bool useCache=true)
        {
            List<SignupOrderItem> orderItems = null;
            try
            {
                if (FormatValue.NotEmptyValue(orderID))
                {
                    if (useCache)
                    {
                        orderItems = MemcachedStore.Get<List<SignupOrderItem>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_ITEMS_FORMAT_KEY, orderID), context);
                    }

                    if (FormatValue.IsNull(orderItems))
                    {
                        orderItems = new List<SignupOrderItem>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrderID", new AttributeValue(orderID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "SignupOrderItem",
                            IndexName = "OrderID-index",
                            KeyConditionExpression = "OrderID = :v_OrderID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<SignupOrderItemDb> signupOrderItemDbs = DbCRUD<SignupOrderItemDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(signupOrderItemDbs))
                        {
                            await foreach (SignupOrderItemDb signupOrderItemDb in signupOrderItemDbs)
                            {
                                SignupOrderItem signupOrderItem = await SignupOrderItemFromDbAsync(signupOrderItemDb, context);
                                if (FormatValue.NotNull(signupOrderItem))
                                {
                                    orderItems.Add(signupOrderItem);
                                }
                            }

                            if (useCache)
                            {
                                if (orderItems.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<SignupOrderItem>>(MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_ITEMS_FORMAT_KEY, orderID), orderItems, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassManager::GetOrderItems", ex, context);
                throw;
            }

            return orderItems;
        }

        public static async Task RefreshOrderItemsCacheAsync(string orderID, ILambdaContext context, bool checkCacheExists = true)
        {
            List<SignupOrderItem> orderItems = null;

            if (FormatValue.NotEmptyValue(orderID))
            {
                if (checkCacheExists)
                {
                    orderItems = MemcachedStore.Get<List<SignupOrderItem>> (
                            MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_ITEMS_FORMAT_KEY, orderID), context);
                }

                if (FormatValue.NotNull(orderItems) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    orderItems = await GetOrderItemsAsync(orderID, context, false);

                    if (orderItems.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<SignupOrderItem>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.CLASS_ORDER_ITEMS_FORMAT_KEY, orderID), orderItems, context);
                    }
                }
            }
        }

        public static async Task<List<SignupOrderItem>> GetOrderItemsByClassAsync(string classID, ILambdaContext context)
        {
            List<SignupOrderItem> orderItems = new List<SignupOrderItem>();
            try
            {
                if (FormatValue.NotEmptyValue(classID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_ClassID", new AttributeValue(classID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SignupOrderItem",
                        IndexName = "ClassID-index",
                        KeyConditionExpression = "ClassID = :v_ClassID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SignupOrderItemDb> signupOrderItemDbs = DbCRUD<SignupOrderItemDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(signupOrderItemDbs))
                    {
                        await foreach (SignupOrderItemDb signupOrderItemDb in signupOrderItemDbs)
                        {
                            SignupOrderItem signupOrderItem = await ClassOperation.SignupOrderItemFromDbAsync(signupOrderItemDb, context);
                            if (FormatValue.NotNull(signupOrderItem))
                            {
                                orderItems.Add(signupOrderItem);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassManager::GetOrderItems", ex, context);
                throw;
            }

            return orderItems;
        }

        public static async Task<List<SignupOrderItem>> GetOrderItemsByPromoCodeAsync(string promoCode, ILambdaContext context)
        {
            List<SignupOrderItem> orderItems = new List<SignupOrderItem>();
            try
            {
                if (FormatValue.NotEmptyValue(promoCode))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_PromoCode", new AttributeValue(promoCode));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "SignupOrderItem",
                        IndexName = "PromoCode-index",
                        KeyConditionExpression = "PromoCode = :v_PromoCode",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<SignupOrderItemDb> signupOrderItemDbs = DbCRUD<SignupOrderItemDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(signupOrderItemDbs))
                    {
                        await foreach (SignupOrderItemDb signupOrderItemDb in signupOrderItemDbs)
                        {
                            SignupOrderItem signupOrderItem = await ClassOperation.SignupOrderItemFromDbAsync(signupOrderItemDb, context);
                            if (FormatValue.NotNull(signupOrderItem))
                            {
                                orderItems.Add(signupOrderItem);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassManager::GetOrderItemsByPromoCodeAsync", ex, context);
                throw;
            }

            return orderItems;
        }

        public static async Task<List<SignupOrderItem>> GetSignupAttendeesAsync(string classID, DateTime? classDate, ILambdaContext context)
        {
            List<SignupOrderItem> signupAttendees = new List<SignupOrderItem>();
            try
            {
                List<SignupOrderItem> orderItems = await GetOrderItemsByClassAsync(classID, context);
                if (FormatValue.NotNull(orderItems))
                {
                    if (FormatValue.NotNull(classDate))
                    {
                        foreach (SignupOrderItem item in orderItems)
                        {
                            if (item.ClassDate?.Date == classDate?.Date)
                            {
                                // same -> add
                                signupAttendees.Add(item);
                            }
                        }
                    }
                    else
                    {
                        signupAttendees = orderItems;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GetAttendeesAsync", ex, context);
                throw;
            }

            return signupAttendees.Distinct(new SignupOrderItemComparer()).ToList();
        }

        public static async Task<SignupOrderItem> SignupOrderItemFromDbAsync(SignupOrderItemDb signupOrderItemDb, ILambdaContext context)
        {
            SignupOrderItem signupOrderItem = null;

            if (FormatValue.NotNull(signupOrderItemDb))
            {
                DateTime? activeClassDate = null;
                if (FormatValue.IsNull(signupOrderItemDb.ActiveClassDate))
                {
                    ActiveClassDb dbActiveClass = await DbCRUD<ActiveClassDb>.ReadAsync(signupOrderItemDb.ActiveClassID, context);
                    if (FormatValue.NotNull(dbActiveClass))
                    {
                        activeClassDate = dbActiveClass.DateTime;
                    }

                    // Backfill is best-effort and must never break reading
                    // the item: writing a null ActiveClassDate over a null
                    // one is pointless, and DynamoDB rejects the update
                    // for some rows ("Schema violation"), which used to
                    // fail the whole order read (seen in GIVE-2980 sends).
                    if (activeClassDate.HasValue)
                    {
                        try
                        {
                            await DbCRUD<SignupOrderItemDb>.UpdateAsync(signupOrderItemDb.SignupOrderItemID, context, put: () => new SignupOrderItemDb
                            {
                                ActiveClassDate = activeClassDate,
                                LastUpdate = DefaultValue.UtcNow()
                            });
                        }
                        catch (Exception ex)
                        {
                            Logger.Error($"ClassManager::SignupOrderItemFromDb backfill {signupOrderItemDb.SignupOrderItemID}", ex, context);
                        }
                    }
                }

                signupOrderItem = new SignupOrderItem()
                {
                    Amount = signupOrderItemDb.Amount,
                    AppName = signupOrderItemDb.AppName,
                    ClassDate = signupOrderItemDb.ClassDate,
                    ClassID = signupOrderItemDb.ClassID,
                    CreateDate = signupOrderItemDb.CreateDate,
                    Description = signupOrderItemDb.Description,
                    LastUpdate = signupOrderItemDb.LastUpdate,
                    Name = signupOrderItemDb.Name,
                    Notes = signupOrderItemDb.Notes,
                    OrderID = signupOrderItemDb.OrderID,
                    Price = signupOrderItemDb.Price,
                    PromoCode = signupOrderItemDb.PromoCode,
                    PromoDiscount = signupOrderItemDb.PromoDiscount,
                    Quantity = signupOrderItemDb.Quantity,
                    Runway = signupOrderItemDb.Runway,
                    SignupOrderItemID = signupOrderItemDb.SignupOrderItemID,
                    Email = signupOrderItemDb.Email,
                    PayerAccountID = signupOrderItemDb.PayerAccountID,
                    ActiveClassID = signupOrderItemDb.ActiveClassID,
                    Admissions = signupOrderItemDb.Admissions,
                    AdditionalInfo = signupOrderItemDb.AdditionalInfo,
                    ActiveClassDate = FormatValue.NotNull(activeClassDate) ? activeClassDate : signupOrderItemDb.ActiveClassDate, 
                };
            }

            return signupOrderItem;
        }

        public static async Task<TrackClassAvailabilityDetails> TrackAvailabilityAsync(string accountID, string orderID, ILambdaContext context)
        {
            //!TODO update inventory tracking after successful payment of an order
            TrackClassAvailabilityDetails trackingDetails = null;
            if (FormatValue.NotEmptyValue(orderID))
            {
                List<SignupOrderItem> orderItems = await GetOrderItemsAsync(orderID, context);
                if (FormatValue.NotNull(orderItems))
                {
                    ProcessSignupOrder processOrder = new ProcessSignupOrder(orderID, orderItems, context);
                    await processOrder.DoItAsync();

                    trackingDetails = new TrackClassAvailabilityDetails()
                    {
                        CampaignOrderInfos = processOrder.GetCampaignOrderInfos(),
                        Email = processOrder.GetEmail(),
                        OrganizationID = accountID,
                        OrganizationName = await BaseAccount.GetOrganizationNameAsync(accountID, context),
                        TotalAmount = processOrder.GetTotalAmount()
                    };

                }
            }

            return trackingDetails;
        }

        public static async Task<List<SignedupClass>> GenerateSignupsAsync(string orderID, ILambdaContext context)
        {
            List<SignedupClass> signedupClasses = new List<SignedupClass>();
            try
            {
                GetSignupOrderInfoRequest getRequest = new GetSignupOrderInfoRequest()
                {
                    OrderID = orderID
                };

                var response = await InvokeAsync("scanpay_class_orderinfo", JsonConvert.SerializeObject(getRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload, false);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        GetSignupOrderInfoResponse getResponse = JsonConvert.DeserializeObject<GetSignupOrderInfoResponse>(payload);
                        if (FormatValue.NotNull(getResponse))
                        {
                            if (FormatValue.NotNull(getResponse.Items))
                            {
                                SignupGenerator generator = new SignupGenerator(getResponse.Order, getResponse.Items, context);
                                signedupClasses = await generator.DoItAsync();
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GenerateSignupsAsync", ex, context);
                throw;
            }


            return signedupClasses;
        }

        public static async Task CloseClassAsync(DataModel.Model.Class thisClass, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(thisClass))
                {
                    // Check if the campaign is expired
                    DateTime currentTime = DefaultValue.UtcNow();

                    if (thisClass.EndDate.HasValue)
                    {
                        DateTime endDate = thisClass.EndDate.Value;
                        if (FormatValue.DateDefined(endDate))
                        {
                            if (currentTime.Date > endDate.Date)
                            {
                                // set class expired
                                await DbCRUD<ClassDb>.UpdateAsync(thisClass.ClassID, context, put: () => new ClassDb
                                {
                                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Closed),
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                                await NotificationOperation.TriggerCRMEventAsync(thisClass.AccountID,
                                    CRMTriggerType.TypeToString(CRMTriggerType.Type.CloseClass), EventType.TypeToString(EventType.Type.Class), thisClass.ClassID, context);

                                // refresh organization campaign cache
                                await RefreshClassCacheAsync(thisClass.AccountID, context, false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::CloseClassAsync", ex, context);
                throw;
            }

        }

        public static async Task<List<DataModel.Model.Class>> GetClassesByStatusAsync(string statusState, ILambdaContext context)
        {
            List<DataModel.Model.Class> classes = new List<DataModel.Model.Class>();

            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_StatusState", new AttributeValue(statusState));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Class",
                    IndexName = "StatusState-index",
                    KeyConditionExpression = "StatusState = :v_StatusState",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<DataModel.Model.ClassDb> classDbs = DbCRUD<DataModel.Model.ClassDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(classDbs))
                {
                    await foreach (ClassDb classDb in classDbs)
                    {
                        classes.Add(await ClassFromDbAsync(classDb, context));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GetClassesByStatusAsync", ex, context);
                throw;
            }

            return classes;
        }

        public static async Task<EnrollmentDashboardInfo> GetEnrollmentDashboardAsync(string accountID, ILambdaContext context)
        {
            EnrollmentDashboardInfo info = null; 
            try
            {
                List<DataModel.Model.Class> classes = await GetClassesAsync(accountID, context);
                if(FormatValue.NotNull(classes) && classes.Count > 0)
                {
                    info = new EnrollmentDashboardInfo()
                    {
                        Classes = classes,
                        ClassEnrollments = new Dictionary<string, List<ActiveClass>>()
                    };
                    foreach (DataModel.Model.Class thisClass in classes)
                    {
                        // get enrollments for each class
                        List<ActiveClass> enrollments = await GetActiveClassesAsync(thisClass.ClassID, context);

                        if (FormatValue.NotNull(enrollments) && enrollments.Count > 0)
                        {
                            // only return classes with enrollments > 0 signed up count. 
                            List<ActiveClass> enrollmentsWithSignups = new List<ActiveClass>();
                            foreach (ActiveClass activeClass in enrollments)
                            {
                                if (FormatValue.NotNull(activeClass) && (activeClass.MaxCapacity - activeClass.AvailableCapacity > 0))
                                {
                                    enrollmentsWithSignups.Add(activeClass);
                                }
                            }

                            info.ClassEnrollments.Add(thisClass.ClassID, enrollmentsWithSignups);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GetEnrollmentDashboardAsync", ex, context);
                throw;
            }

            return info;
        }


        public static async Task CloseActiveClassAsync(ActiveClass thisClass, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(thisClass))
                {
                    // Check if the campaign is expired
                    DateTime currentTime = DefaultValue.UtcNow();

                    if (FormatValue.NotNull(thisClass))
                    {
                        DateTime? endDate = thisClass.DateTime;
                        if (FormatValue.DateDefined(endDate))
                        {
                            if (currentTime > endDate)
                            {
                                // set class expired
                                await DbCRUD<ActiveClassDb>.UpdateAsync(thisClass.ActiveClassID, context, put: () => new ActiveClassDb
                                {
                                    StatusState = StatusStateType.StatusToString(StatusStateType.Type.Closed),
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                                // refresh organization campaign cache
                                await RefreshActiveClassCacheAsync(thisClass.ClassID, context, false);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::CloseActiveClassAsync", ex, context);
                throw;
            }

        }

        public static async Task<List<ActiveClass>> GetActiveClassesByStatusAsync(string statusState, ILambdaContext context)
        {
            List<ActiveClass> classes = new List<ActiveClass>();
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_StatusState", new AttributeValue(statusState));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "ActiveClass",
                    IndexName = "StatusState-index",
                    KeyConditionExpression = "StatusState = :v_StatusState",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<ActiveClassDb> classDbs = DbCRUD<ActiveClassDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(classDbs))
                {
                    await foreach (ActiveClassDb classDb in classDbs)
                    {
                        classes.Add(ActiveClassFromDb(classDb, context));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"ClassOperation::GetActiveClassByStatus", ex, context);
                throw;
            }

            return classes;
        }

        public static bool IsClassCode(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return value.StartsWith(PrefixType.TypeToString(PrefixType.Type.Class), StringComparison.OrdinalIgnoreCase);
        }

        public static async Task<string> ConvertToClassGuidAsync(string accountID, string classID, ILambdaContext context)
        {
            string classGuid = "";

            if (FormatValue.NotEmptyValue(classID))
            {
                bool isGuid = FormatValue.IsGuid(classID);
                if (isGuid)
                {
                    return classID;
                }

                List<DataModel.Model.Class> classes = await GetClassesAsync(accountID, context);
                if (FormatValue.NotNull(classes) && classes.Count > 0)
                {
                    if (IsClassCode(classID))
                    {
                        DataModel.Model.Class thisClass = classes.Find(item => FormatValue.IsEqual(item.Code, classID));
                        if (FormatValue.NotNull(thisClass))
                        {
                            classID = thisClass.ClassID;
                        }
                    }
                    else if (FormatValue.IsSlug(classID))
                    {
                        DataModel.Model.Class thisClass = classes.Find(item => FormatValue.IsEqual(item.Slug, classID));
                        if (FormatValue.NotNull(thisClass))
                        {
                            classGuid = thisClass.ClassID;
                        }
                    }
                }
            }

            return classGuid;
        }
    }
}
