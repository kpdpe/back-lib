using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public class Encryption
    {
        private static Dictionary<string, string> _localEncryptionCache = new Dictionary<string, string>();

        public static async Task<string> EncryptAsync(EncryptDataRequest request, ILambdaContext context)
        {
            string encryptData = "";

#if DEBUG
            TimeSpent timeSpent = new TimeSpent("Encryption::EncryptAsync", context);
#endif
            try
            {
                string key = FormatValue.EmptyValue(request.Salt) ? request.Data : $"{request.Data}-{request.Salt}";

                if (_localEncryptionCache.ContainsKey(request.Data))
                {
                    encryptData = _localEncryptionCache[request.Data];
                }
                else
                {
                    InvokeResponse response = await BaseLambdaClient.InvokeAsync("scanpay_encrypt_data", JsonConvert.SerializeObject(request), context);
                    if (FormatValue.NotNull(response))
                    {
                        encryptData = BaseLambdaClient.MemoryStreamToString(response.Payload);
                        _localEncryptionCache.Add(key, encryptData);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("Encryption::EncryptAsync", ex, context);
            }
#if DEBUG
            finally
            {
                timeSpent.Stop();
            }
#endif

            return encryptData;
        }

        public static async Task<string> DecryptDataAsync(EncryptDataRequest request, ILambdaContext context)
        {
            string decryptedData = "";
#if DEBUG
            TimeSpent timeSpent = new TimeSpent("Encryption::DecryptData", context);
#endif
            try
            {
                string key = FormatValue.EmptyValue(request.Salt) ? request.Data : $"{request.Data}-{request.Salt}";
                if (_localEncryptionCache.ContainsKey(request.Data))
                {
                    decryptedData = _localEncryptionCache[request.Data];
                }
                else
                {
                    InvokeResponse response = await BaseLambdaClient.InvokeAsync("scanpay_encrypt_data", JsonConvert.SerializeObject(request), context);
                    if (FormatValue.NotNull(response))
                    {
                        decryptedData = BaseLambdaClient.MemoryStreamToString(response.Payload);
                        _localEncryptionCache.Add(key, decryptedData);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("Encryption::DecryptData", ex, context);
            }
#if DEBUG
            finally
            {
                timeSpent.Stop();
            }
#endif

            return decryptedData;
        }

        public static async Task<string> DecryptDataAsync(string data, string salt, ILambdaContext context, string method="")
        {
            string decryptedData = "";
#if DEBUG
            TimeSpent timeSpent = new TimeSpent("Encryption::DecryptData", context);
#endif
            try
            {
                EncryptDataRequest request = null;

                if (FormatValue.EmptyValue(method))
                {
                    // use default method
                    request = new EncryptDataRequest()
                    {
                        Data = data,
                        IsEncrypted = true,
                        Salt = salt,
                    };
                }
                else 
                {
                    request = new EncryptDataRequest()
                    {
                        Data = data,
                        IsEncrypted = true,
                        Salt = salt,
                        Method = method
                    };
                }

                decryptedData = await EncryptAsync(request, context);
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("Encryption::DecryptData", ex, context);
            }
#if DEBUG
            finally
            {
                timeSpent.Stop();
            }
#endif

            return decryptedData;
        }

        public static async Task<string> EncryptDataAsync(string data, string salt, ILambdaContext context, string method="")
        {
            string encryptedData = "";

#if DEBUG
            TimeSpent timeSpent = new TimeSpent("Encryption::EncryptData", context);
#endif
            try
            {
                EncryptDataRequest request = null;

                if (FormatValue.EmptyValue(method))
                {
                    // use default method
                    request = new EncryptDataRequest()
                    {
                        Data = data,
                        IsEncrypted = true,
                        Salt = salt,
                    };
                }
                else
                {
                    request = new EncryptDataRequest()
                    {
                        Data = data,
                        IsEncrypted = true,
                        Salt = salt,
                        Method = method
                    };
                }

                encryptedData = await EncryptAsync(request, context);
            }
            catch (Exception ex)
            {
                Logger.LogErrorAndThrow("Encryption::EncryptData", ex, context);
            }
#if DEBUG
            finally
            {
                timeSpent.Stop();
            }
#endif
            return encryptedData;
        }
    }
}
