using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using FileAttributes = ScanPay.File.Model.FileAttributes;

namespace ScanPay.Payment.Model
{
    public class TaxReceiptMaker : BaseLambdaClass
    {
        public TaxReceiptMaker(ILambdaContext context)
          : base(context)
        {
        }

        protected async Task<string> GetReceiptContentAsync(string template, Dictionary<string, object> htblTokens)
        {
            string messageContent = "";

            // load the template
            AccountCredentials devopsCredentials = AppConfigSettings.GetDevOpsSettings(_context);
            if (FormatValue.NotNull(devopsCredentials))
            {
                // download the accounts.json file
                S3CloudStorage storage = new S3CloudStorage(devopsCredentials.Key, await DecryptDataAsync(devopsCredentials.Secret), _context);
                if (FormatValue.NotNull(storage))
                {
                    string templateMessageContent = await storage.GetTemplateContentAsync(template);
                    if (FormatValue.NotEmptyValue(templateMessageContent))
                    {
                        // replace with tokens
                        messageContent = FormatValue.ReplaceContentToken(templateMessageContent, htblTokens);
                    }
                }
            }

            return messageContent;
        }

        public async Task<string> GetReceiptHtmlAsync(string template, Dictionary<string, object> tokens)
        {
            string receiptHtml = "";
            try
            {
                if (FormatValue.NotNull(tokens))
                {
                    // get template html
                    receiptHtml = await NotificationOperation.GetMessageContentFromDbAsync(
                        template, tokens, _context, true);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TaxReceiptMaker::GetReceiptHtmlAsync", ex, _context);
                throw;
            }

            return receiptHtml;
        }

        public async Task<string> ConvertReceiptHtmlToPdfAsync(string email, string accountID, string transactionID, string transactionType, string html)
        {
            string receiptUrl = "";
            try
            {
                if (FormatValue.EmptyValue(transactionID))
                {
                    throw ResponseStatusFactory.BadRequest($"Invalid ID encountered. You must specified an ID.");
                }

                TaxReceiptLocation taxReceiptLocation = FileOperation.GetTaxReceiptLocation(email, accountID, transactionID, transactionType, _context);
                string bucketPDF = taxReceiptLocation.GetBucket();
                string keyPDF = taxReceiptLocation.GetKey();

                // We don't need to write html to S3 for conversion any more. We have the html so just convert it to pdf. 
                // so much cleaner and efficient. 
                DocumentAttributes attributes = await FileOperation.HtmlToPdfAsync(html, bucketPDF, keyPDF, _context);
                if (attributes != null)
                {
                    receiptUrl = attributes.Url;
                }
#if false
                if (FormatValue.NotEmptyValue(transactionID))
                {
                    TaxReceiptHtmlFileLocation taxReceiptHtmlLocation = new TaxReceiptHtmlFileLocation(FormatValue.NotEmptyValue(accountID) ? accountID : email, transactionID, transactionType, _context);

                    string bucketHtmlFile = taxReceiptHtmlLocation.GetBucket();
                    string keyHtmlFile = taxReceiptHtmlLocation.GetKey(); ;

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
                                // NOTE: ASSUME PDF file is converted.  Attributes from response contain information for the uploaded html -- modify it for the pdf file
                                TaxReceiptLocation taxReceiptLocation = FileOperation.GetTaxReceiptLocation(email, accountID, transactionID, transactionType, _context);

                                string bucketPDF = taxReceiptLocation.GetBucket();
                                string keyPDF = taxReceiptLocation.GetKey();
                                string fileType = taxReceiptLocation.FileType;

                                FileAttributes attributes = new FileAttributes()
                                {
                                    Bucket = bucketPDF,
                                    Key = keyPDF,
                                    Type = fileType,
                                    Url = receiptUrl,
                                    Uri = S3CloudStorage.FormatObjectUri(bucketPDF, keyPDF)
                                };
                            }
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Invalid ID encountered. You must specified an ID.");
                }
#endif
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TaxReceiptMaker::UploadReceiptHtmlToS3Async", ex, _context);
                throw;
            }

            return receiptUrl;
        }
    }
}
