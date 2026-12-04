using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Amazon.KeyManagementService;
using Amazon.KeyManagementService.Model;

namespace ScanPay.Utility.Model
{
    public class KeyManagement
    {
        public static async Task EncryptAsync(Stream input, Stream output, string arn)
        {
            using (var kms = new AmazonKeyManagementServiceClient())
            using (var algorithm = Aes.Create())
            {
                var dataKey = await kms.GenerateDataKeyAsync(new GenerateDataKeyRequest
                {
                    KeyId = arn,
                    KeySpec = DataKeySpec.AES_256
                });
                output.WriteByte((byte)dataKey.CiphertextBlob.Length);
                dataKey.CiphertextBlob.CopyTo(output);
                algorithm.Key = dataKey.Plaintext.ToArray();
                output.Write(algorithm.IV, 0, algorithm.IV.Length);
                using (var cryptoStream = new CryptoStream(
                    output,
                    algorithm.CreateEncryptor(),
                    CryptoStreamMode.Write))
                {
                    input.CopyTo(cryptoStream);
                    cryptoStream.FlushFinalBlock();
                }
            }
        }

        public static async Task DecryptAsync(Stream input, Stream output, string arn)
        {
            using (var kms = new AmazonKeyManagementServiceClient())
            using (var algorithm = Aes.Create())
            {
                var length = input.ReadByte();
                var buffer = new byte[length];
                input.Read(buffer, 0, length);
                var decryptedData = await kms.DecryptAsync(new DecryptRequest
                {
                    CiphertextBlob = new MemoryStream(buffer)
                });
                algorithm.Key = decryptedData.Plaintext.ToArray();
                var iv = algorithm.IV;
                input.Read(iv, 0, iv.Length);
                algorithm.IV = iv;
                using (var cryptoStream = new CryptoStream(input,
                    algorithm.CreateDecryptor(), CryptoStreamMode.Read))
                {
                    cryptoStream.CopyTo(output);
                }
            }
        }
    }
}
