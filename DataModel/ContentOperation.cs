using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class ContentOperation : BaseLambdaClass
    {
        public static async Task<string> GetHtmlContentAsync(string template, Dictionary<string, object> htblTokens, ILambdaContext context)
        {
            string htmlContent = "";
            string? content = "";

            try
            {
                // get from database first, if not found then get from S3
                string runway = AWSBaseClass.GetAlias(context);
                if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
                {
                    runway = "prod";
                }
                else
                {
                    runway = "dev";
                }


                string templateWithoutExtension = Path.GetFileNameWithoutExtension(template);
                string dbKey = $"{templateWithoutExtension}-{runway}";

                content = MemcachedStore.Get<string>(
                    MemcachedStore.GetCacheKey(MemcachedStore.EMAIL_CONTENT_FORMAT_KEY, dbKey), context);

                if (content == null)
                {
                    content = "";

                    // get from dbase first - if nothing is there, then look for it in S3
                    NotificationEmailDb dbNotificationEmail = await DbCRUD<NotificationEmailDb>.ReadAsync(dbKey, context);
                    if (FormatValue.NotNull(dbNotificationEmail))
                    {
                        content = dbNotificationEmail.EmailContent;

                        if (FormatValue.NotEmptyValue(content))
                        {
                            MemcachedStore.AddOrUpdate<string>(
                                MemcachedStore.GetCacheKey(MemcachedStore.EMAIL_CONTENT_FORMAT_KEY, dbKey), content, context);
                        }
                    }
                    else
                    {
                        // try s3
                        // load the template
                        AccountCredentials? devopsCredentials = AppConfigSettings.GetDevOpsSettings(context);
                        if (devopsCredentials != null)
                        {
                            // download the accounts.json file
                            S3CloudStorage storage = new S3CloudStorage(devopsCredentials.Key, await DataOperation.DecryptDataAsync(devopsCredentials.Secret, "", context), context);
                            if (FormatValue.NotNull(storage))
                            {
                                content = await storage.GetTemplateContentAsync(template);
                            }
                        }
                    }
                }

                if (FormatValue.NotEmptyValue(content))
                {
                    htmlContent = FormatValue.ReplaceContentToken(content, htblTokens);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("ContentOperation::GetHtmlContentAsync", ex.Message, context);
                throw;
            }

            return htmlContent;
        }
    }
}
