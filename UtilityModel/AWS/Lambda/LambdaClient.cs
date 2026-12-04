using Amazon;
using Amazon.Lambda;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.StepFunctions;
using Amazon.StepFunctions.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.Utility.Model.AWS;
using System;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class LambdaClient
    {
        protected ILambdaContext? _context = null;
        protected AccountCredentials? _countryCredentials = null;

        protected LambdaClient()
        {
        }

        public LambdaClient(AccountCredentials? countryCredentials, ILambdaContext? context)
        {
            _countryCredentials = countryCredentials;
            _context = context;
        }

        public static LambdaClient GetInstance(AccountCredentials? countryCredentials, ILambdaContext? context)
        {
            return new LambdaClient(countryCredentials, context);
        }

        public AmazonLambdaClient? GetClient(ILambdaContext? context)
        {
            AmazonLambdaClient? client = null;

            if (_countryCredentials == null)
            {
                // use current platform -- use environment variable to create client
                // Default value is 100 seconds
                AmazonLambdaConfig clientConfig = new AmazonLambdaConfig
                {
                    Timeout = TimeSpan.FromSeconds(1000),
                    RegionEndpoint = RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context))
                };

                client =  new AmazonLambdaClient(clientConfig);
            }
            else
            {
                // get access key and secret for country platform
                client = new AmazonLambdaClient(_countryCredentials.Key, _countryCredentials.Secret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context)));
            }

            return client;
        }

        public AmazonStepFunctionsClient? GetStepFunctionsClient(ILambdaContext? context)
        {
            AmazonStepFunctionsClient? client = null;

            if (_countryCredentials == null)
            {
                // use current platform -- use environment variable to create client
                // Default value is 100 seconds
                AmazonStepFunctionsConfig clientConfig = new AmazonStepFunctionsConfig
                {
                    Timeout = TimeSpan.FromSeconds(1000),
                    RegionEndpoint = RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context))
                };
                client = new AmazonStepFunctionsClient(clientConfig);
            }
            else
            {
                // get access key and secret for country platform
                client = new AmazonStepFunctionsClient(_countryCredentials.Key, _countryCredentials.Secret);
            }

            return client;
        }

#if false
        public AmazonStepFunctionsClient StepFunctionsClient
        {
            get
            {
                // Default value is 100 seconds
                AmazonStepFunctionsConfig clientConfig = new AmazonStepFunctionsConfig
                {
                    Timeout = TimeSpan.FromSeconds(1000),
                    RegionEndpoint = EnvironmentVariables.Instance.RegionEndpoint
                };
                return new AmazonStepFunctionsClient(clientConfig);
            }
        }
#endif

        protected async Task<InvokeResponse?> InvokeAsync(AmazonLambdaClient client, string lambdaFunc, string payload)
        {
            InvokeResponse? response = null;

            try
            {
                InvokeRequest request = new InvokeRequest()
                {
                    FunctionName = lambdaFunc,
                    InvocationType = InvocationType.RequestResponse,
                    Payload = payload
                };

                response = await client.InvokeAsync(request);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"LambdaClient::InvokeAsync - function={lambdaFunc}", ex, _context);
                throw;
            }

            return response;
        }

        public async Task<InvokeResponse?> InvokeAsync(string lambdaFunc, string payload)
        {
            InvokeResponse? response = null;

            try
            {
                AmazonLambdaClient? client = GetClient(_context);
                if (client != null)
                {
                    response = await InvokeAsync(client, lambdaFunc, payload);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"LambdaClient::InvokeAsync - function={lambdaFunc}", ex, _context);
                throw;
            }
            return response;
        }

        protected async Task<StartExecutionResponse?> InvokeStepFunctionAsync(AmazonStepFunctionsClient client, string functionName, string payloadJSON)
        {
            StartExecutionResponse? response = null;

            try
            {
                StartExecutionRequest request = new StartExecutionRequest()
                {
                    Input = payloadJSON,
#if false
                    Name = functionName,
#endif
                    StateMachineArn = $"arn:aws:states:{AWSBaseClass.GetRegion(_context)}:{AWSBaseClass.GetAccountNumber(_context)}:stateMachine:{functionName}"
                };

                response = await client.StartExecutionAsync(request);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"LambdaClient::InvokeStepFunctionAsync - function={functionName}", ex, _context);
                throw;
            }
            return response;
        }

        public async Task<StartExecutionResponse?> InvokeStepFunctionAsync(string functionName, string payloadJSON)
        {
            StartExecutionResponse? response = null;

            try
            {
                AmazonStepFunctionsClient? client = GetStepFunctionsClient(_context);
                if (client != null)
                {
                    response = await InvokeStepFunctionAsync(client, functionName, payloadJSON);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"LambdaClient::InvokeStepFunctionAsync - function={functionName}", ex, _context);
                throw;
            }
            return response;
        }

        public string CleanUpResponse(string response)
        {
            string cleanResponse = response;

            cleanResponse = cleanResponse.TrimStart('\"');
            cleanResponse = cleanResponse.TrimEnd('\"');
            cleanResponse = cleanResponse.Replace("\\", "");

            return cleanResponse;
        }

    }
}
