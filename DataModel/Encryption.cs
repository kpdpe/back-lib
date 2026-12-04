using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Data.Model
{
    public class Encryption
    {
        public static Task<string> EncryptAsync(
            EncryptDataRequest request,
            ILambdaContext? context)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (FormatValue.EmptyValue(request.Data))
                return Task.FromResult(string.Empty);

            try
            {
                IEncrypt encrypt =
                    EncryptionMethod.StringToMethod(request.Method) switch
                    {
                        EncryptionMethod.Method.AES =>
                            new AesEncrypt(request, context),

                        EncryptionMethod.Method.RIJNDAEL =>
                            new RijndaelEncrypt(request, context),

                        _ => throw ResponseStatusFactory.Failed(
                            "Encryption method is not supported.")
                    };

                return Task.FromResult(encrypt.GetData());
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "Encryption::EncryptAsync",
                    ex,
                    context);

                throw;
            }
        }

        public static async Task<string> DecryptDataAsync(string data, string salt, ILambdaContext? context, string method="")
        {
            string decryptedData = "";
            try
            {
                EncryptDataRequest? request = null;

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
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Encryption::DecryptData", ex, context);
                throw;
            }
            return decryptedData;
        }

        public static async Task<string> EncryptDataAsync(string data, string salt, ILambdaContext? context, string method="")
        {
            string encryptedData = "";

            try
            {
                EncryptDataRequest? request = null;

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
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Encryption::EncryptData", ex, context);
                throw;
            }
            return encryptedData;
        }
    }
}
