using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Organization.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Class.Model
{
    public class SignupGenerator : BaseLambdaClass
    {
        protected List<SignedupClassItem> _classItems = new List<SignedupClassItem>();
        protected SignupOrder _order = null;

        // force explicit construction
        protected SignupGenerator()
            : base()
        {
        }

        public SignupGenerator(SignupOrder order, List<SignedupClassItem> classItems, ILambdaContext context)
            : base(context)
        {
            _classItems = classItems;
            _order = order;
        }

        protected async Task<Dictionary<string, object>> GetClassTokensAsync(SignupOrder order, SignedupClassItem signedupItem, long numberOf, string qrcodeUrl)
        {
            Dictionary<string, object> htblTokens = new Dictionary<string, object>();
            try
            {
                if (FormatValue.NotNull(signedupItem))
                {
                    DataModel.Model.Class thisClass = await ClassOperation.GetClassAsync(order.PayeeAccountID, signedupItem.ClassID, _context);
                    if (FormatValue.NotNull(thisClass))
                    {
                        string imageUrl = thisClass.ImageUrl;

                        // if no image - use campaign image
                        if (FormatValue.EmptyValue(imageUrl))
                        {
                            if (FormatValue.NotEmptyValue(thisClass.CampaignID))
                            {
                                CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(thisClass.CampaignID, _context);
                                if (FormatValue.NotNull(dbCampaign))
                                {
                                    imageUrl = dbCampaign.ImageUrl;
                                }
                            }
                        }

                        DateTime? classDate = thisClass.StartDate;
                        if (FormatValue.NotEmptyValue(signedupItem.ActiveClassID)) 
                        { 
                            ActiveClassDb activeClassDb = await DbCRUD<ActiveClassDb>.ReadAsync(signedupItem.ActiveClassID, _context);
                            if(FormatValue.NotNull(activeClassDb))
                            {
                                classDate = activeClassDb.DateTime;
                            }
                        }

                        string locationAddress = $"{thisClass.Location.Street1}, {thisClass.Location.City}, {thisClass.Location.State} {thisClass.Location.PostalCode}";
                        htblTokens = new Dictionary<string, object>()
                        {
                            {ContentToken.TypeToToken(ContentToken.Type.NumberOf), $"{numberOf} of {signedupItem.Quantity}" },
                            {ContentToken.TypeToToken(ContentToken.Type.Organization), await OrganizationOperation.GetNameAsync(order.PayeeAccountID, _context)},
                            {ContentToken.TypeToToken(ContentToken.Type.Date), classDate?.ToString("MM/dd/yyyy") ?? ""},
                            {ContentToken.TypeToToken(ContentToken.Type.Time), thisClass.ClassStartTime?.ToString("hh:mm:ss tt") ?? ""},
                            {ContentToken.TypeToToken(ContentToken.Type.QRCodeUrl), $"{qrcodeUrl}"},
                            {ContentToken.TypeToToken(ContentToken.Type.ClassName), $"{thisClass.Name}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Locationname), $"{thisClass.LocationName}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Address), $"{locationAddress}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Price),  $"${FormatValue.TwoDecimalPoints(signedupItem.Price)}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Email), $"{order.Email}"},
                            {ContentToken.TypeToToken(ContentToken.Type.ClassImageUrl), imageUrl },
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SignupGenerator::GetClassToken", ex, _context);
                throw;
            }

            return htblTokens;
        }

        public async Task<string> GetClassHtmlAsync(SignupOrder order, SignedupClassItem classItem, long numberOf, string qrcodeUrl)
        {
            string ticketHtml = "";
            try
            {
                Dictionary<string, object> htblTokens = await GetClassTokensAsync(order, classItem, numberOf, qrcodeUrl);
                if (FormatValue.NotNull(htblTokens))
                {
                    ticketHtml = await ContentOperation.GetHtmlContentAsync(MessageTemplate.NameToString(MessageTemplate.Name.Class), htblTokens, _context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"SignupGenerator::GetClassHtmlAsync", ex, _context);
                throw;
            }

            return ticketHtml;
        }

        protected async Task SaveToDbAsync(string accountID, string qrCodeID, string qrCodeType, string docType, string bucket, string key, FileAttributes fileAttributes)
        {
            if (FormatValue.NotNull(fileAttributes))
            {
                if (FormatValue.NotEmptyValue(key))
                {
                    // Create dbitem
                    DocumentDb dbItem = new DocumentDb()
                    {
                        DocumentID = qrCodeID,
                        AccountID = accountID,
                        CreateDate = DateTime.UtcNow,
                        Type = docType,
                        TypeID = qrCodeID,
                        Bucket = bucket,
                        Key = key,
                        Url = fileAttributes.Url,
                        Uri = fileAttributes.Uri,
                        Size = fileAttributes.Size,
                        Runway = GetAlias(_context)
                    };

                    await DbCRUD<DocumentDb>.CreateAsync(dbItem, _context);

                }
            }
        }

        public async Task<string> UploadHtmlToS3Async(string accountID, string orderSignupID, string html, string qrCodeType, string folder = "document")
        {
            string classUrl = "";
            try
            {
                if (FormatValue.NotNull(orderSignupID))
                {
                    ClassHtmlFileLocation s3Location = new ClassHtmlFileLocation(accountID, orderSignupID, _context);
                    string bucketHtmlFile = s3Location.GetBucket();
                    string keyHtmlFile = s3Location.GetKey();

                    // format the key to match document uploading so it can reuse to move html to the targeted bucket.
                    UploadFileRequest request = new UploadFileRequest()
                    {
                        Bucket = bucketHtmlFile,
                        Key = keyHtmlFile,
                        FileContent = html
                    };

                    InvokeResponse response = await InvokeAsync("scanpay_upload_file", JsonConvert.SerializeObject(request), _context);
                    if (FormatValue.NotNull(response))
                    {
                        string payload = MemoryStreamToString(response.Payload);
                        if (FormatValue.NotEmptyValue(payload))
                        {
                            UploadFileResponse uploadResponse = JsonConvert.DeserializeObject<UploadFileResponse>(payload);
                            if (FormatValue.NotNull(uploadResponse))
                            {
                                ClassFileLocation fileLocation = new ClassFileLocation(accountID, orderSignupID, _context);
                                classUrl = fileLocation.GetUrl();
                                string bucketPDF = fileLocation.GetBucket();
                                string keyPDF = fileLocation.GetKey();
                                string fileType = fileLocation.FileType;

                                FileAttributes attributes = new FileAttributes()
                                {
                                    Bucket = bucketPDF,
                                    Key = keyPDF,
                                    Type = fileType,
                                    Url = classUrl,
                                    Uri = S3CloudStorage.FormatObjectUri(bucketPDF, keyPDF)
                                };

                                DocumentDb dbDocument = await DbCRUD<DocumentDb>.ReadAsync(orderSignupID, _context);
                                if (FormatValue.IsNull(dbDocument))
                                {
                                    // only write to db if it's new... otherwise just replace the poster.  
                                    await SaveToDbAsync(accountID, orderSignupID, qrCodeType, fileType,
                                        S3CloudStorage.GetContentBucket(_context), keyPDF, attributes);
                                }
                            }
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Invalid ID encountered. You must specified an ID.");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AdmissionGenerator::UploadHtmlToS3Async", ex, _context);
                throw;
            }

            return classUrl;
        }

        protected async Task RefreshOrderItemsCacheAsync(string orderID)
        {
            List<SignupOrderItem> orderItems = await ClassOperation.GetOrderItemsAsync(orderID, _context, false);
            if (FormatValue.NotNull(orderItems))
            {
                // is it in memcached?
                List<SignupOrderItem> orderItemsCache = MemcachedStore.Get<List<SignupOrderItem>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_ITEMS_FORMAT_KEY, orderID), _context);

                if (FormatValue.IsNull(orderItemsCache))
                {
                    // not in cache, add it
                    MemcachedStore.AddOrUpdate<List<SignupOrderItem>>(
                         MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_ITEMS_FORMAT_KEY, orderID), orderItems, _context);
                }

                // force order_info to reload by deleting it.  
                MemcachedStore.Delete(
                    MemcachedStore.GetCacheKey(MemcachedStore.CLASS_ORDER_INFO_RESPONSE_FORMAT_KEY, orderID), _context);
            }
        }

        public async Task<List<SignedupClass>> DoItAsync()
        {
            List<SignedupClass> signedupClasses = new List<SignedupClass>();

            if (FormatValue.NotNull(_classItems))
            {
                string admissionOwnerID = ClassAdmissionOwner.Resolve(_order.PayerAccountID, _order.PayeeAccountID);
                string classUrl = "https://gogiveanywhere.com/admission?admissionid=";
                string runway = GetAlias(_context);
                if (RunwayType.StringToType(runway) != RunwayType.Type.Prod)
                {
                    classUrl = "https://stage.gogiveanywhere.com/admission?admissionid=";
                }

                foreach (SignedupClassItem item in _classItems)
                {
                    // make unique ticket for each number of ticket item 
                    for (long numberOf = 1; numberOf <= item.Quantity; numberOf++)
                    {
                        string classAdmissionID = $"{item.SignupOrderItemID}_{numberOf}";
                        GenerateQRCodeRequest generateRequest = new GenerateQRCodeRequest()
                        {
                            Data = $"{classUrl}{classAdmissionID}"
                        };

                        // make ticket qrcode -- https://gogiveanywhere.com/class/{activeClassID}, where activeClassID = orderitemid:<numberof>
                        string base64QRCode = await QRCodeOperation.GenerateQRCodeAsync(generateRequest, _context);

                        // upload and get url 
                        if (FormatValue.NotEmptyValue(base64QRCode))
                        {
                            // upload the qrcode image -- CHECK THIS 
                            UploadImageRequest requestUploadImage = new UploadImageRequest()
                            {
                                AccountID = admissionOwnerID,
                                Type = ImageType.TypeToString(ImageType.Type.Class),
                                TypeID = classAdmissionID,
                                Image = base64QRCode,
                            };

                            ImageFileAttributes imgAttributes = await FileOperation.UploadImageAsync(requestUploadImage, _context);
                            if (FormatValue.NotNull(imgAttributes))
                            {
                                string qrcodeUrl = imgAttributes.Url;

                                // admission html
                                string html = await GetClassHtmlAsync(_order, item, numberOf, qrcodeUrl);

                                // upload html
                                if (FormatValue.NotEmptyValue(html))
                                {
                                    // upload the html to bucket with trigger to convert html to pdf
                                    string signedupPDFUrl = await UploadHtmlToS3Async(admissionOwnerID, classAdmissionID, html, QRCodeTypes.TypeToString(QRCodeTypes.Type.Class, _context));

                                    SignupOrderItemDb dbOrderItem = await DbCRUD<SignupOrderItemDb>.ReadAsync(item.SignupOrderItemID, _context);
                                    if (FormatValue.NotNull(dbOrderItem))
                                    {
                                        Dictionary<long, Admission> dictAdmissions = dbOrderItem.Admissions;
                                        Admission admission = null;
                                        if (!dictAdmissions.ContainsKey(numberOf - 1))
                                        {
                                            admission = new Admission()
                                            {
                                                NumberOf = numberOf,
                                                Quantity = dbOrderItem.Quantity,
                                                Price = dbOrderItem.Price,
                                                LastUpdated = DateTime.UtcNow,
                                                Campaign = item.Class.CampaignName,
                                                CampaignID = item.Class.CampaignID,
                                                LocationName = item.Class.LocationName,
                                                Location = item.Class.Location,
                                                ActiveClassID =item.ActiveClassID,
                                                Class = item.Class.Name,
                                                SignupDate = DateTime.UtcNow,
                                                ClassStartDateTime = item.Class.ClassStartTime,
                                                ClassEndDateTime = item.Class.ClassEndTime,
                                                SignedupUrl = signedupPDFUrl,
                                                ClassNumber = await ClassOperation.GenerateOrderNumberAsync(classAdmissionID, _context),
                                            };

                                            dictAdmissions.Add(numberOf - 1, admission);
                                        }
                                        else
                                        {
                                            admission = dictAdmissions[numberOf - 1];
                                            admission.SignedupUrl = signedupPDFUrl;
                                            admission.SignupStatus = StatusStateType.StatusToString(StatusStateType.Type.Created);
                                            dictAdmissions[numberOf - 1] = admission;
                                        }

                                        // update ticket order item
                                        await DbCRUD<SignupOrderItemDb>.UpdateAsync(item.SignupOrderItemID, _context, put: () =>
                                            new SignupOrderItemDb
                                            {
                                                Admissions = dictAdmissions,
                                                LastUpdate = DefaultValue.UtcNow()
                                            });
                                    }

                                    SignedupClass signedupClass = new SignedupClass()
                                    {
                                        NumberOf = numberOf,
                                        PDFUrl = signedupPDFUrl,
                                        Quantity = item.Quantity,
                                        SignupID = $"{item.SignupOrderItemID}_{numberOf}",
                                        ClassName = item.Class.Name,
                                        ClassStartDateTime = item.Class.ClassStartTime,
                                        ClassEndDateTime = item.Class.ClassEndTime,
                                        ActiveClassID = item.ActiveClassID,
                                        ClassID = item.Class.ClassID
                                    };

                                    signedupClasses.Add(signedupClass);
                                }
                            }
                        }
                    }
                }

                // refresh order items
                await RefreshOrderItemsCacheAsync(_order.SignupOrderID);
            }

            return signedupClasses;
        }
    }
}
