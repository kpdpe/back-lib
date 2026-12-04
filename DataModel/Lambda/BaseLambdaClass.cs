using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class BaseLambdaClass: BaseLambdaClient
    {
        protected AccountCredentials? _devopsCredentials = null;

        protected BaseLambdaClass()
            : base()
        {
        }

        public BaseLambdaClass(ILambdaContext context)
            : base(context)
        {
            //DataOperation.RegisterServiceStack(context);
        }

        protected override async Task<AccountCredentials?> GetCredentialsAsync(
            string countryCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode))
                return null;

            _devopsCredentials ??=
                AppConfigSettings.GetDevOpsSettings(
                    _context);

            if (_devopsCredentials == null)
                return null;

            string decryptedSecret =
                await DecryptDataAsync(
                    _devopsCredentials.Secret);

            var storage =
                new S3CloudStorage(
                    _devopsCredentials.Key,
                    decryptedSecret,
                    _context);

            string? crossAccountsJson =
                await storage.GetCrossAccountCredentialFileAsync();

            if (string.IsNullOrWhiteSpace(crossAccountsJson))
                return null;

            Dictionary<string, AccountCredentials>?
                crossAccountCredentials =
                    JsonConvert.DeserializeObject<
                        Dictionary<string, AccountCredentials>>(
                            crossAccountsJson);

            if (crossAccountCredentials == null)
                return null;

            string hashKey =
                countryCode
                    .Trim()
                    .ToLowerInvariant();

            if (!crossAccountCredentials.TryGetValue(
                    hashKey,
                    out AccountCredentials? countryCredentials) ||
                countryCredentials == null)
            {
                return null;
            }

            countryCredentials.Key =
                await DecryptDataAsync(
                    countryCredentials.Key);

            countryCredentials.Secret =
                await DecryptDataAsync(
                    countryCredentials.Secret);

            return countryCredentials;
        }

        // hashed of the input data
        protected string HashData(string data)
        {
            HashData hashGenerator = new HashData();
            return hashGenerator.Generate(data);
        }

        // compare raw unhashed data to hashed data 
        protected bool IsMatchingHashData(string newUnhashedData, string originalHashed)
        {
            HashData hash = new HashData();
            return hash.IsValid(newUnhashedData, originalHashed);
        }

        // decrypt data encrypted with the encrypt function 
        protected async Task<string> DecryptDataAsync(string data, string salt="")
        {
            return await DataOperation.DecryptDataAsync(data, salt, _context);
        }

        // encrypt provided data
        protected async Task<string> EncryptDataAsync(string data, string salt="")
        {
            return await DataOperation.EncryptDataAsync(data, "", _context);
        }
    }
}
