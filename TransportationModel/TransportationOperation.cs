using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Class.Model;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Organization.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Transportation.Model
{
    public class TransportationOperation : BaseLambdaClass
    {

        public static TransportationService TransportationServiceFromDb(TransportationServiceDb dbTransportationService, ILambdaContext context)
        {
            TransportationService dataItem = null;

            if (FormatValue.NotNull(dbTransportationService))
            {
                dataItem = new TransportationService()
                {
                    TransportationServiceID = dbTransportationService.TransportationServiceID,
                    Company = dbTransportationService.Company,
                    Description = dbTransportationService.Description,
                    ContactInfo = dbTransportationService.ContactInfo,
                    Drivers = dbTransportationService.Drivers,
                    Notes = dbTransportationService.Notes,
                    StatusState = dbTransportationService.StatusState
                };
            }
            return dataItem;
        }

        public static Pickup PickupFromDb(PickupDb dbPickup, ILambdaContext context)
        {
            Pickup dataItem = null;

            if (FormatValue.NotNull(dbPickup))
            {
                dataItem = new Pickup()
                {
                    PickupID = dbPickup.PickupID,
                    TransportationServiceID = dbPickup.TransportationServiceID,
                    ActiveClassID = dbPickup.ActiveClassID,
                    ClassName = dbPickup.ClassName,
                    ClassTime = dbPickup.ClassTime,
                    ContactInfo = dbPickup.ContactInfo,
                    PickupInfo = dbPickup.PickupInfo,
                    Notes = dbPickup.Notes,
                    StatusState = dbPickup.StatusState,
                    PickupQuantity = dbPickup.PickupQuantity,
                    AccountID = dbPickup.AccountID,
                };
            }
            return dataItem;
        }


        public static async Task<List<TransportationService>> GetTransportationServicesAsync(string accountID,  ILambdaContext context, bool useCache=true)
        {
            List<TransportationService> services = null;
            try
            {

                if (useCache)
                {
                    services = MemcachedStore.Get<List<TransportationService>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TRANSPORTATION_SERVICES_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.IsNull(services))
                {
                    services = new List<TransportationService>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "TransportationService",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<TransportationServiceDb> itemDbs = DbCRUD<TransportationServiceDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(itemDbs))
                    {
                        await foreach (TransportationServiceDb itemDb in itemDbs)
                        {
                            var item = TransportationServiceFromDb(itemDb, context);
                            if (FormatValue.NotNull(item))
                            {
                                services.Add(item);
                            }
                        }

                        if (useCache)
                        {
                            if (FormatValue.NotNull(services))
                            {
                                if (services.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<TransportationService>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.ORGANIZATION_TRANSPORTATION_SERVICES_FORMAT_KEY, accountID), services, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::GetTransportationServicesAsync", ex, context);
                throw;
            }
            return services;
        }

        public static async Task<TransportationService> GetTransportationServiceAsync(string accountID, string transportationServiceID, ILambdaContext context, bool useCache = true)
        {
            TransportationService transportationServiceItem = null;
            try
            {
                if (FormatValue.NotEmptyValue(transportationServiceID))
                {
                    List<TransportationService> items = await GetTransportationServicesAsync(accountID, context, useCache);
                    if (FormatValue.NotNull(items))
                    {
                        transportationServiceItem = items.Find(item => FormatValue.IsEqual(item.TransportationServiceID, transportationServiceID));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::GetTransportationServiceAsync", ex, context);
                throw;
            }
            return transportationServiceItem;
        }

        public static async Task UpdateTransportationServiceAsync(string accountID, string transportationServiceID, TransportationService service, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(transportationServiceID))
                {
                    // does the default store exists?
                    TransportationServiceDb dbItem = await DbCRUD<TransportationServiceDb>.ReadAsync(transportationServiceID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<TransportationServiceDb>.UpdateAsync(transportationServiceID, context, put: () =>
                            new TransportationServiceDb
                            {
                                Company = FormatValue.NotEmptyValue(service.Company) ? service.Company : dbItem.Company,
                                Description = FormatValue.NotEmptyValue(service.Description) ? service.Description : dbItem.Description,
                                ContactInfo = FormatValue.NotNull(service.ContactInfo) ? service.ContactInfo : dbItem.ContactInfo,
                                Drivers = FormatValue.NotNull(service.Drivers) ? service.Drivers : dbItem.Drivers,
                                Notes = FormatValue.NotEmptyValue(service.Notes) ? service.Notes : dbItem.Notes,     
                                StatusState = FormatValue.NotEmptyValue(service.StatusState) ? service.StatusState : dbItem.StatusState,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshTransportationServiceCacheAsync(accountID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::UpdateTransportationServicesAsync", ex, context);
                throw;
            }
        }

        public static async Task RefreshTransportationServiceCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<TransportationService> services = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    services = MemcachedStore.Get<List<TransportationService>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TRANSPORTATION_SERVICES_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(services) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    services = await GetTransportationServicesAsync(accountID, context, false);

                    if (services.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<TransportationService>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_TRANSPORTATION_SERVICES_FORMAT_KEY, accountID), services, context);
                    }
                }
            }
        }

        public static async Task<bool> TransportationServiceExistsAsync(string accountID, string company, ILambdaContext context)
        {
            List<TransportationService> services = await GetTransportationServicesAsync(accountID, context);
            TransportationService service = services.Find(item => FormatValue.IsEqual(item.Company, company));
            return FormatValue.NotNull(service);
        }

        public static async Task<string> CreateTransportationServiceAsync(string organizationID, TransportationService service, ILambdaContext context)
        {
            string serviceID = "";
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (await TransportationServiceExistsAsync(organizationID, service.Company, context))
                    {
                        throw ResponseStatusFactory.Conflict($"Transportation service already exists for this company - {service.Company}");
                    }
                    else
                    {
                        serviceID = FormatValue.NewID();
                        TransportationServiceDb dbTransportationServiceDb = new TransportationServiceDb()
                        {
                            Company = service.Company,
                            AccountID = organizationID,
                            Description = service.Description,
                            ContactInfo = service.ContactInfo,
                            Drivers = service.Drivers,
                            Notes = service.Notes,
                            StatusState = service.StatusState,
                            TransportationServiceID = serviceID,
                            CreateDate = DefaultValue.UtcNow(),
                            LastUpdate = DefaultValue.UtcNow(),
                            Runway = GetAlias(context)
                        };

                        await DbCRUD<TransportationServiceDb>.CreateAsync(dbTransportationServiceDb, context);
                        await RefreshTransportationServiceCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::CreateTransportationServiceAsync", ex, context);
                throw;
            }
            return serviceID;
        }

        public static async Task<List<DataField>> GetTransportationDataFieldsAsync(ILambdaContext context, bool useCache = true)
        {
            List<DataField> dataFields = null;
            try
            {

                if (useCache)
                {
                    dataFields = MemcachedStore.Get<List<DataField>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TRANSPORTATION_DATAFIELDS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), context);
                }

                if (FormatValue.IsNull(dataFields))
                {
                    dataFields = new List<DataField>();

                    // read json file from s3
                    TransportationDataFieldsFileLocation transportationDataFieldLocation = new TransportationDataFieldsFileLocation(context);
                    string json = await S3CloudStorage.ReadFileAsync(transportationDataFieldLocation.GetBucket(), transportationDataFieldLocation.GetKey(), context);
                    if (FormatValue.NotEmptyValue(json))
                    {
                        dataFields = JsonConvert.DeserializeObject<List<DataField>>(json);

                        if (useCache)
                        {
                            if (FormatValue.NotNull(dataFields) && dataFields.Count > 0)
                            {
                                MemcachedStore.AddOrUpdate<List<DataField>>(MemcachedStore.GetCacheKey(
                                    MemcachedStore.ORGANIZATION_TRANSPORTATION_DATAFIELDS_FORMAT_KEY, AppConfigSettings.MASTER_ACCOUNT_ID), dataFields, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::GetTransportationDataFieldsAsync", ex, context);
                throw;
            }
            return dataFields;
        }

        public static async Task<List<Pickup>> GetPickupsAsync(string accountID, string activeClassID, ILambdaContext context, bool useCache = true)
        {
            List<Pickup> pickups = null;
            try
            {

                if (useCache)
                {
                    pickups = MemcachedStore.Get<List<Pickup>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.CLASS_PICKUPS_FORMAT_KEY, activeClassID), context);
                }

                if (FormatValue.IsNull(pickups))
                {
                    pickups = new List<Pickup>();

                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_ActiveClassID", new AttributeValue(activeClassID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "Pickup",
                        IndexName = "ActiveClassID-index",
                        KeyConditionExpression = "ActiveClassID = :v_ActiveClassID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<PickupDb> itemDbs = DbCRUD<PickupDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(itemDbs))
                    {
                        await foreach (PickupDb itemDb in itemDbs)
                        {
                            var item = PickupFromDb(itemDb, context);
                            if (FormatValue.NotNull(item))
                            {
                                if(FormatValue.IsNull(item.TransportationContactInfo))
                                {
                                    // backfill transportation contact info
                                    TransportationService transportationService = await GetTransportationServiceAsync(accountID, item.TransportationServiceID, context);
                                    if(FormatValue.NotNull(transportationService))
                                    {
                                        item.TransportationContactInfo = transportationService.ContactInfo;
                                        item.TransportationContactInfo.Name = transportationService.Company;
                                    }
                                }
                                pickups.Add(item);
                            }
                        }

                        if (useCache)
                        {
                            if (FormatValue.NotNull(pickups))
                            {
                                if (pickups.Count > 0)
                                {
                                    MemcachedStore.AddOrUpdate<List<Pickup>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.CLASS_PICKUPS_FORMAT_KEY, activeClassID), pickups, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::GetPickupsAsync", ex, context);
                throw;
            }
            return pickups;
        }

        public static async Task<Pickup> GetPickupAsync(string accountID, string activeClassID, string PickupID, ILambdaContext context, bool useCache = true)
        {
            Pickup pickup = null;
            try
            {
                if (FormatValue.NotEmptyValue(PickupID))
                {
                    List<Pickup> schedules = await GetPickupsAsync(accountID, activeClassID, context, useCache);
                    if (FormatValue.NotNull(schedules))
                    {
                        pickup = schedules.Find(item => FormatValue.IsEqual(item.PickupID, PickupID));
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::GetPickupAsync", ex, context);
                throw;
            }

            return pickup;
        }

        public static async Task<bool> PickupExistsAsync(string accountID, string activeClassID, string email, ILambdaContext context)
        {
            bool exists = false;
            List<Pickup> pickups = await GetPickupsAsync(accountID, activeClassID, context);
            if (FormatValue.NotNull(pickups))
            {
                Pickup existingPickup = pickups.Find(item => FormatValue.IsEqual(item.ContactInfo.Email, email));
                if (FormatValue.NotNull(existingPickup))
                {
                    exists = true;
                }
            }

            return exists;
        }

        public static async Task<string> CreatePickupAsync(string organizationID, string activeClassID, Pickup pickup, ILambdaContext context)
        {
            string pickupID = "";
            try
            {
                if(FormatValue.IsNull(pickup))
                {
                    throw ResponseStatusFactory.BadRequest("Pickup information is required");
                }

                if (FormatValue.IsNull(pickup.ContactInfo))
                {
                    throw ResponseStatusFactory.BadRequest("Pickup contact information is required.");
                }

                if (FormatValue.EmptyValue(pickup.ContactInfo.Email))
                {
                    throw ResponseStatusFactory.BadRequest("Pickup contact email is required.");
                }

                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (await PickupExistsAsync(organizationID, activeClassID, pickup.ContactInfo.Email, context))
                    {
                        throw ResponseStatusFactory.BadRequest($"Pickup already exists for this class - {pickup.ClassName}");
                    }
                    else
                    {
                        DateTime? classTime = null;
                        if (FormatValue.IsNull(pickup.ClassTime)) 
                        {
                            ActiveClassDb dbActiveClass = await DbCRUD<ActiveClassDb>.ReadAsync(activeClassID, context);
                            if (FormatValue.NotNull(dbActiveClass)) 
                            {
                                if (FormatValue.NotEmptyValue(dbActiveClass.ClassID)) 
                                {
                                    ClassDb dbClass = await DbCRUD<ClassDb>.ReadAsync(dbActiveClass.ClassID, context);
                                    if(FormatValue.NotNull(dbClass))
                                    {
                                        classTime = dbClass.ClassStartTime;
                                    }
                                }
                            }
                        }

                        pickupID = FormatValue.NewID();
                        PickupDb dbPickup = new PickupDb()
                        {
                            AccountID = organizationID,
                            TransportationServiceID = pickup.TransportationServiceID,
                            ActiveClassID = activeClassID,
                            ClassName = pickup.ClassName,
                            ClassTime = classTime,
                            ContactInfo = pickup.ContactInfo,
                            PickupInfo = pickup.PickupInfo,
                            Notes = pickup.Notes,
                            StatusState = pickup.StatusState,
                            PickupID = pickupID,
                            CreateDate = DefaultValue.UtcNow(),
                            LastUpdate = DefaultValue.UtcNow(),
                            Runway = GetAlias(context),
                            PickupQuantity = pickup.PickupQuantity
                        };

                        await DbCRUD<PickupDb>.CreateAsync(dbPickup, context);
                        await RefreshPickupCacheAsync(organizationID, activeClassID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::CreatePickupAsync", ex, context);
                throw;
            }

            return pickupID;
        }

        public static async Task RefreshPickupCacheAsync(string accountID, string activeClassID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<Pickup> pickups = null;

            if (FormatValue.NotEmptyValue(activeClassID))
            {
                if (checkCacheExists)
                {
                    pickups = MemcachedStore.Get<List<Pickup>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.CLASS_PICKUPS_FORMAT_KEY, activeClassID), context);
                }

                if (FormatValue.NotNull(pickups) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    pickups = await GetPickupsAsync(accountID, activeClassID, context, false);

                    if (pickups.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<Pickup>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.CLASS_PICKUPS_FORMAT_KEY, activeClassID), pickups, context);
                    }
                }
            }
        }

        public static async Task UpdatePickupAsync(string accountID, string activeClassID, string pickupID, Pickup pickup, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(pickupID))
                {
                    // does the default store exists?
                    PickupDb dbItem = await DbCRUD<PickupDb>.ReadAsync(pickupID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        await DbCRUD<PickupDb>.UpdateAsync(pickupID, context, put: () =>
                            new PickupDb
                            {
                                ContactInfo = FormatValue.NotNull(pickup.ContactInfo) ? pickup.ContactInfo : dbItem.ContactInfo,
                                PickupInfo = FormatValue.NotNull(pickup.PickupInfo) ? pickup.PickupInfo : dbItem.PickupInfo,
                                Notes = FormatValue.NotEmptyValue(pickup.Notes) ? pickup.Notes : dbItem.Notes,
                                StatusState = FormatValue.NotEmptyValue(pickup.StatusState) ? pickup.StatusState : dbItem.StatusState,
                                LastUpdate = DefaultValue.UtcNow(),
                                PickupQuantity = pickup.PickupQuantity != dbItem.PickupQuantity ? pickup.PickupQuantity : dbItem.PickupQuantity
                            });

                        await RefreshPickupCacheAsync(accountID, activeClassID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::UpdatePickupAsync", ex, context);
                throw;
            }
        }

        public static async Task RemoveTransportationServiceAsync(string accountID, string transportationServiceID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(transportationServiceID))
                {
                    TransportationServiceDb dbItem = await DbCRUD<TransportationServiceDb>.ReadAsync(transportationServiceID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        // don't remove - just tag it as expired
                        await DbCRUD<TransportationServiceDb>.DeleteAsync(transportationServiceID, context);
                        await RefreshTransportationServiceCacheAsync(accountID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::RemoveTransportationServiceAsync", ex, context);
                throw;
            }
        }

        public static async Task RemovePickupAsync(string accountID, string activeClassID, string pickupID, ILambdaContext context)
        {
            if (FormatValue.NotEmptyValue(pickupID))
            {
                PickupDb dbItem = await DbCRUD<PickupDb>.ReadAsync(pickupID, context);
                if (FormatValue.NotNull(dbItem))
                {
                    await DbCRUD<PickupDb>.DeleteAsync(pickupID, context);
                    await RefreshPickupCacheAsync(accountID, activeClassID, context, false);
                }
            }
        }

        public static async Task<PickupSchedule> GetPickupScheduleAsync(string accountID, string activeClassID, ILambdaContext context, bool useCache = true)
        {
            PickupSchedule schedule = null;
            try
            {
                ActiveClassDb activeClassDb = await DbCRUD<ActiveClassDb>.ReadAsync(activeClassID, context);
                if (FormatValue.NotNull(activeClassDb))
                {
                    // !TODO: how is a class linked to a transportation service?
                    // !TODO: how is a driver assigned to a class?

                    // get class info
                    DataModel.Model.Class thisClass = await ClassOperation.GetClassAsync(accountID, activeClassDb.ClassID, context);
                    if (FormatValue.NotNull(thisClass)) 
                    {
                        schedule = new PickupSchedule()
                        {
                            ActiveClassID = activeClassID,
                            ClassDate = activeClassDb.DateTime,
                            ClassName = thisClass.Name,
                            ClassTime = thisClass.ClassStartTime,
                            OrganizationID = accountID,
                            OrganizationName = await OrganizationOperation.GetOrganizationDisplayNameAsync(accountID, context),
                            Pickups = await GetPickupsAsync(accountID, activeClassID, context, useCache)
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TransportationOperation::GetPickupScheduleAsync", ex, context);
                throw;
            }
            return schedule;
        }

    }
}
