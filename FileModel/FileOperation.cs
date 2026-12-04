using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Runtime.Internal.Util;
using Amazon.S3;
using Amazon.S3.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using Logger = ScanPay.Utility.Model.Logger;

namespace ScanPay.File.Model
{
    public class FileOperation : BaseLambdaClass
    {
        public static async Task<string> UploadChannelImageAsync(string accountID, string type, string typeID, string image, string imageUri, ILambdaContext context)
        {
            var request = ChannelImageSource.CreateRequest(accountID, type, typeID, image, imageUri);
            if (request == null) return "";
            var attributes = await UploadImageAsync(request, context);
            return attributes?.Url ?? "";
        }

        public static async Task<ImageFileAttributes> UploadImageAsync(UploadImageRequest uploadRequest, ILambdaContext context)
        {
            ImageFileAttributes attributes = null;

            try
            {
                if (FormatValue.IsNull(uploadRequest))
                {
                    throw ResponseStatusFactory.BadRequest("UploadImageRequest is required.");
                }

                if (FormatValue.EmptyValue(uploadRequest.AccountID))
                {
                    throw ResponseStatusFactory.BadRequest("AccountID is required for image upload.");
                }

                var response = await InvokeAsync(
                    "scanpay_upload_image",
                    JsonConvert.SerializeObject(uploadRequest),
                    context);

                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        attributes = JsonConvert.DeserializeObject<ImageFileAttributes>(payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("FileOperation::UploadImageAsync", ex, context);
                throw;
            }

            return attributes;
        }

        public static async Task<FileAttributes> UploadFileAsync(UploadFileRequest uploadRequest, ILambdaContext context)
        {
            FileAttributes attributes = null;

            try
            {
                var response = await InvokeAsync("scanpay_upload_file", JsonConvert.SerializeObject(uploadRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        attributes = JsonConvert.DeserializeObject<FileAttributes>(payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("FileOperation::UploadFileAsync", ex, context);
                throw;
            }

            return attributes;
        }

        public static async Task<bool> RemoveImageAsync(RemoveImageRequest removeRequest, ILambdaContext context)
        {
            bool remove = false;

            try
            {
                var response = await InvokeAsync("scanpay_remove_image", JsonConvert.SerializeObject(removeRequest), context);
                remove = true;
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("FileOperation::RemoveImageAsync", ex, context);
                throw;
            }

            return remove;
        }

        public static async Task<DocumentAttributes> UploadDocumentAsync(UploadDocumentRequest uploadRequest, ILambdaContext context)
        {
            DocumentAttributes attributes = null;

            try
            {
                var response = await InvokeAsync("scanpay_upload_document", JsonConvert.SerializeObject(uploadRequest), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        attributes = JsonConvert.DeserializeObject<DocumentAttributes>(payload);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("FileOperation::UploadDocumentAsync", ex, context);
                throw;
            }

            return attributes;
        }

        public static async Task<DocumentAttributes> HtmlToPdfAsync(string html, ILambdaContext context)
        {
            DocumentAttributes attributes = null;

            try
            {
                attributes = await HtmlToPdfAsync(html, "", "", context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("FileOperation::HtmlToPdfAsync", ex, context);
                throw;
            }

            return attributes;
        }

        public static async Task<DocumentAttributes> HtmlToPdfAsync(string html, string bucket, string bucketKey, ILambdaContext context)
        {
            DocumentAttributes attributes = null;

            try
            {
                HtmlToPDFRequest request = new HtmlToPDFRequest
                {
                    Html = html,
                    DestinationBucket = bucket,
                    DestinationKey = bucketKey
                };

                var response = await InvokeAsync("scanpay_html_to_pdf_image", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        var convertResponse = JsonConvert.DeserializeObject<HtmlToPDFResponse>(payload);
                        if (FormatValue.NotNull(convertResponse))
                        {
                            attributes = new DocumentAttributes()
                            {
                                ContentType = "application/pdf",
                                Size = convertResponse.ContentLength,
                                Bucket = bucket,
                                Key = bucketKey
                            };
                        }
                    }
                }

#if false
                HtmlToPDFRequest request = new HtmlToPDFRequest
                {
                    Html = html,
                };

                var response = await InvokeAsync("html_to_pdf", JsonConvert.SerializeObject(request), context);
                if (FormatValue.NotNull(response))
                {
                    string payload = MemoryStreamToString(response.Payload);
                    if (FormatValue.NotEmptyValue(payload))
                    {
                        var convertResponse = JsonConvert.DeserializeObject<HtmlToPDFResponse>(payload);
                        if (FormatValue.NotNull(convertResponse))
                        {
                            if (FormatValue.EmptyValue(bucket) && FormatValue.EmptyValue(bucketKey))
                            {
                                attributes = new DocumentAttributes()
                                {
                                    ContentType = convertResponse.Headers.ContentType
                                };

                                // No bucket and key provided, return the content directly
                                if (FormatValue.NotEmptyValue(convertResponse.Body))
                                {
                                    var pdfPayload = JsonConvert.DeserializeObject<PdfPayload>(convertResponse.Body);
                                    byte[] pdfBytes = pdfPayload.Bytes;

                                    if (FormatValue.NotNull(pdfBytes))
                                    {
                                        attributes.ContentBytes = pdfBytes;
                                    }
                                }
                            }
                            else
                            {
                                // Bucket and key provided, upload to S3
                                if (FormatValue.NotEmptyValue(convertResponse.Body))
                                {
                                    var pdfPayload = JsonConvert.DeserializeObject<PdfPayload>(convertResponse.Body);
                                    byte[] pdfBytes = pdfPayload.Bytes;
                                    if (FormatValue.NotNull(pdfBytes))
                                    {
                                        attributes = new DocumentAttributes()
                                        {
                                            ContentType = convertResponse.Headers.ContentType,
                                            ContentBytes = pdfBytes,
                                            Bucket = bucket,
                                            Key = bucketKey
                                        };

                                        Stream stream = new MemoryStream(pdfBytes);

                                        IAmazonS3 s3Client = new AmazonS3Client();
                                        await s3Client.UploadObjectFromStreamAsync(bucket, bucketKey, stream, null);
                                    }
                                }
                            }
                        }
                    }
                }
#endif
                    }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("FileOperation::HtmlToPdfAsync", ex, context);
                throw;
            }

            return attributes;
        }

        public static async Task<FileStream> LoadPdfAsFileStreamAsync(string pdfUrl)
        {
            var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.pdf");

            using var http = new HttpClient();
            using var response = await http.GetAsync(pdfUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            await using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await response.Content.CopyToAsync(fs);
            }

            // Reopen as FileStream for downstream APIs
            return new FileStream(tempPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }

        public static string GetTaxReceiptUrl(string email, string accountID, string transactionID, string transactionType, ILambdaContext context)
        {
            TaxReceiptLocation receiptLocation = new TaxReceiptLocation(FormatValue.NotEmptyValue(accountID) ? accountID : email, transactionID, transactionType, context);
            return receiptLocation.GetUrl();
        }

        public static TaxReceiptLocation GetTaxReceiptLocation(string email, string accountID, string transactionID, string transactionType, ILambdaContext context)
        {
            return new TaxReceiptLocation(FormatValue.NotEmptyValue(accountID) ? accountID : email, transactionID, transactionType, context);
        }

        public static async Task<GetImagesResponse> GetImagesByTypeIDAsync(GetImagesRequest request, ILambdaContext context)
        {
            GetImagesResponse response = null;
            try
            {
                if (FormatValue.NotEmptyValue(request.TypeID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>()
                    {
                        { ":v_ImageTypeID", new AttributeValue(request.TypeID) }
                    };

                    QueryRequest requestQuery = new QueryRequest()
                    {
                        TableName = "Image",
                        IndexName = "ImageTypeID-index",
                        KeyConditionExpression = "ImageTypeID = :v_ImageTypeID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<ImageDb> dbItems = DbCRUD<ImageDb>.QueryAsync(requestQuery, context);

                    if (FormatValue.NotNull(dbItems))
                    {
                        List<ImageFileAttributes> images = new List<ImageFileAttributes>();

                        // loop through and grab all project images
                        await foreach (ImageDb dbItem in dbItems)
                        {
                            if (FormatValue.NotEmptyValue(request.TypeID))
                            {
                                if (FormatValue.IsEqual(dbItem.ImageTypeID, request.TypeID))
                                {
                                    ImageFileAttributes image = new ImageFileAttributes()
                                    {
                                        ImageID = dbItem.ImageID,
                                        ImageTypeID = dbItem.ImageTypeID,
                                        Url = dbItem.ImageUrl,
                                        Uri = dbItem.ImageUri
                                    };

                                    images.Add(image);
                                }
                            }
                        }

                        // batch it
                        List<ImageFileAttributes> batchOfImages = new List<ImageFileAttributes>();
                        int batchCount = 0;
                        if (request.BatchSize > 0)
                        {
                            // # of batches
                            batchCount = (images.Count / request.BatchSize) + 1;

                            if (request.BatchIndex > 0)
                            {
                                int startingIndex = (request.BatchIndex - 1) * request.BatchSize;

                                for (int batchIndex = 0; batchIndex < request.BatchSize; batchIndex++)
                                {
                                    if ((startingIndex + batchIndex) < images.Count)
                                    {
                                        batchOfImages.Add(images[startingIndex + batchIndex]);
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            batchOfImages = images;
                        }

                        response = new GetImagesResponse()
                        {
                            TotalCount = images.Count,
                            BatchCount = batchCount,
                            BatchSize = request.BatchSize,
                            NextBatchIndex = (batchCount > 0) && (request.BatchIndex < batchCount) ? ++request.BatchIndex : 0,
                            Images = batchOfImages
                        };
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Invalid ID encountered.  You must specified an ID");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FileOperation::GetImagesByTypeID", ex, context);
                throw;
            }

            return response;
        }

        public static async Task<GetImagesResponse> GetImagesByAccountIDAsync(GetImagesRequest request, ILambdaContext context)
        {
            GetImagesResponse response = null;
            try
            {
                // returns all images in the account
                if (FormatValue.NotEmptyValue(request.AccountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>()
                    {
                        { ":v_AccountID", new AttributeValue(request.AccountID) }
                    };

                    QueryRequest requestQuery = new QueryRequest()
                    {
                        TableName = "Image",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<ImageDb> dbItems = DbCRUD<ImageDb>.QueryAsync(requestQuery, context);

                    if (FormatValue.NotNull(dbItems))
                    {
                        List<ImageFileAttributes> images = new List<ImageFileAttributes>();

                        // loop through and grab all project images
                        await foreach (ImageDb dbItem in dbItems)
                        {
                            if (FormatValue.NotEmptyValue(request.Type))
                            {
                                if (FormatValue.IsEqual(dbItem.ImageType, request.Type))
                                {
                                    ImageFileAttributes image = new ImageFileAttributes()
                                    {
                                        ImageID = dbItem.ImageID,
                                        ImageTypeID = dbItem.ImageTypeID,
                                        Url = dbItem.ImageUrl,
                                        Uri = dbItem.ImageUri
                                    };

                                    images.Add(image);
                                }
                            }
                        }

                        // batch it
                        List<ImageFileAttributes> batchOfImages = new List<ImageFileAttributes>();

                        int batchCount = 0;
                        if (request.BatchSize > 0)
                        {
                            // # of batches
                            batchCount = (images.Count / request.BatchSize) + 1;

                            if (request.BatchIndex > 0)
                            {
                                int startingIndex = (request.BatchIndex - 1) * request.BatchSize;

                                for (int batchIndex = 0; batchIndex < request.BatchSize; batchIndex++)
                                {
                                    if ((startingIndex + batchIndex) < images.Count)
                                    {
                                        batchOfImages.Add(images[startingIndex + batchIndex]);
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                        else
                        {
                            batchOfImages = images;
                        }

                        response = new GetImagesResponse()
                        {
                            TotalCount = images.Count,
                            BatchCount = batchCount,
                            BatchSize = request.BatchSize,
                            NextBatchIndex = (batchCount > 0) && (request.BatchIndex < batchCount) ? ++request.BatchIndex : 0,
                            Images = batchOfImages
                        };
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"Invalid ID encountered.  You must specified an ID");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FileOperation::GetImagesByAccountID", ex, context);
                throw;
            }
            return response;
        }

        public static async Task<GetImagesResponse> GetImagesAsync(GetImagesRequest request, ILambdaContext context)
        {
            GetImagesResponse response = null;
            try
            {
                if (FormatValue.NotEmptyValue(request.TypeID))
                {
                    response = await GetImagesByTypeIDAsync(request, context);
                }
                else
                {
                    response = await GetImagesByAccountIDAsync(request, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FileOperation::GetImages", ex, context   );
                throw;
            }

            return response;
        }

        public static async Task<ImageFileAttributes> GetImageAsync(GetImageRequest request, ILambdaContext context)
        {
            ImageFileAttributes attributes = null;

            try
            {
                if (FormatValue.NotEmptyValue(request.ImageID))
                {
                    ImageDb dbItem = await DbCRUD<ImageDb>.ReadAsync(request.ImageID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        attributes = new ImageFileAttributes()
                        {
                            ImageID = dbItem.ImageID,
                            ImageTypeID = dbItem.ImageTypeID,
                            Url = dbItem.ImageUrl,
                            Uri = dbItem.ImageUri
                        };
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Invalid ID encountered.  You must specified an ID");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FileOperation::GetImage", ex, context);
                throw;
            }

            return attributes;
        }

        public static async Task<GetImagesResponse> GetEventTypeIconsAsync(ILambdaContext context, bool useCache=true)
        {
            GetImagesResponse response = null;
            try
            {
                if (useCache)
                {
                    response = MemcachedStore.Get<GetImagesResponse>(MemcachedStore.EVENT_TYPE_ICONS_KEY, context);
                }

                if (FormatValue.IsNull(response))
                {
                    GetImagesRequest request = new GetImagesRequest()
                    {
                        AccountID = AppConfigSettings.MASTER_ACCOUNT_ID,
                        Type = ImageType.TypeToString(ImageType.Type.EventType),
                        BatchSize = 100,
                        BatchIndex = 1,
                    };

                    response = await GetImagesByAccountIDAsync(request, context);
                    if (useCache)
                    {
                        if (FormatValue.NotNull(response))
                        {
                                MemcachedStore.AddOrUpdate<GetImagesResponse>(MemcachedStore.EVENT_TYPE_ICONS_KEY, response, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FileOperation::GetEventTypeIconsAsync", ex, context);
                throw;
            }

            return response;
        }

        public static async Task<GetImagesResponse> GetSponsorshipPackageIconsAsync(ILambdaContext context, bool useCache=true)
        {
            GetImagesResponse response = null;
            try
            {
                if (useCache)
                {
                    response = MemcachedStore.Get<GetImagesResponse>(MemcachedStore.SPONSORSHIP_PACKAGE_ICONS_KEY, context);
                }

                if (FormatValue.IsNull(response))
                {
                    GetImagesRequest request = new GetImagesRequest()
                    {
                        AccountID = AppConfigSettings.MASTER_ACCOUNT_ID,
                        Type = ImageType.TypeToString(ImageType.Type.SponsorshipPackage),
                        BatchSize = 100,
                        BatchIndex = 1,
                    };

                    response = await GetImagesByAccountIDAsync(request, context);
                    if (useCache)
                    {
                        if (FormatValue.NotNull(response))
                        {
                            MemcachedStore.AddOrUpdate<GetImagesResponse>(MemcachedStore.SPONSORSHIP_PACKAGE_ICONS_KEY, response, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FileOperation::GetSponsorshipPackageIconsAsync", ex, context);
                throw;
            }

            return response;
        }
    }
}
