using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.StepFunctions.Model;
using ScanPay.DataModel.Model.Settings;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BaseLambdaClient: AWSBaseClass
    {
        protected LambdaClient _client = null;

        protected BaseLambdaClient()
            : base()
        {
        }

        public BaseLambdaClient(ILambdaContext context)
            : base(context)
        {
        }

        public async Task<LambdaClient> GetLambdaClientAsync()
        {
            if (FormatValue.NotNull(_client))
            {
                return _client;
            }

            // read devops from appsettings from appconfigdb
            AccountCredentials devopsCredentials = await AppConfigSettings.GetDevOpsSettingsAsync(_context);
            _client = new LambdaClient(devopsCredentials, _context);

            return _client;
        }

        public async Task<InvokeResponse> InvokeAsync(string lambdaFunc, string payloadJSON, bool useLatestVersion=false)
        {
            InvokeResponse response = null;
            string lambdaFuncAlias = $"{lambdaFunc}";

            TimeSpent timeSpent = null;

            try
            {
                if (useLatestVersion)
                {
                    lambdaFuncAlias = $"{lambdaFunc}";
                }
                else
                {
                    string runwayType = EnvironmentVariables.Instance.RunwayType;
                    if (FormatValue.NotEmptyValue(runwayType))
                    {
                        // use the environment variables
                        lambdaFuncAlias = $"{lambdaFunc}:{runwayType}";
                    }
                    else
                    {
                        // if no environment variable, use the latest version
                        lambdaFuncAlias = $"{lambdaFunc}";
                    }
                }

                timeSpent = new TimeSpent(lambdaFuncAlias, _context);

                if (FormatValue.NotNull(_client))
                {
                    response = await _client.InvokeAsync(lambdaFuncAlias, payloadJSON);
                }
            }
            catch (Exception ex)
            {
                LogError($"BaseLambdaClient::InvokeAsync - lambdaFunc={lambdaFuncAlias}", ex);
            }
            finally
            {
                if (FormatValue.NotNull(timeSpent))
                {
                    timeSpent.Stop();
                }
            }

            return response;
        }

        public async Task<InvokeResponse> InvokeAliasAsync(string lambdaFunc, string payloadJSON, string alias)
        {
            InvokeResponse response = null;
            string lambdaFuncAlias = $"{lambdaFunc}";

            try
            {
                if (FormatValue.NotEmptyValue(alias))
                {
                    lambdaFuncAlias = $"{lambdaFunc}:{alias}";
                }

                if (FormatValue.NotNull(_client))
                {
                    response = await _client.InvokeAsync(lambdaFuncAlias, payloadJSON);
                }
            }
            catch (Exception ex)
            {
                LogError($"BaseLambdaClient::InvokeAsync - lambdaFunc={lambdaFuncAlias}", ex);
            }

            return response;
        }

        public string MemoryStreamToString(MemoryStream stream)
        {
            string response = "";
            using (StreamReader sr = new StreamReader(stream))
            {
                response = sr.ReadToEnd();
            }

            response = response.TrimStart('\"');
            response = response.TrimEnd('\"');
            response = response.Replace("\\", "");

            return response;
        }

        protected async Task SendTemplateMessageAsync(string accountID, string templateName, string subject, Hashtable tokenKeyValues)
        {
            try
            {
                if (FormatValue.NotEmptyValue(templateName))
                {
                    MessageContent content = new MessageContent()
                    {
                        Subject = subject,
                        TemplateName = templateName,
                        TokenKeyValues = tokenKeyValues
                    };

                    await Publisher.PublishMessageAsync(accountID, content, _context);
                }
            }
            catch (Exception ex)
            {
                LogErrorAndThrow("BaseLambdaClient::SendTemplateMessageAsync", ex.Message);
            }
        }

        public async Task<StartExecutionResponse> InvokeStepFunctionAsync(string stepFuncName, string payloadJSON)
        {
            StartExecutionResponse response = null;
                
            try
            {
                if (FormatValue.NotNull(_client))
                {
                    response = await _client.InvokeStepFunctionAsync(stepFuncName, payloadJSON);
                }
            }
            catch (Exception ex)
            {
                LogErrorAndThrow("BaseLambdaClient::InvokeStepFunctionAsync", ex.Message);
            }

            return response;
        }
    }
}
