using Amazon.Lambda.Core;
using RockLib.Encryption;
using RockLib.Encryption.Symmetric;
using ScanPay.Utility.Model;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class AesEncrypt : BaseEncrypt, IEncrypt
    {
        private string key = "b14ca5898a4e4133bbce2ea2315a1916";

        protected AesEncrypt()
            : base()
        {
        }

        public AesEncrypt(EncryptDataRequest request, ILambdaContext? context = null)
            : base(request, context)
        {
        }

        public string GetData()
        {
            string encryptData = "";
            if (_request != null)
            {
                if (FormatValue.NotEmptyValue(_request.Salt))
                {
                    if (_request.Salt.Length >= 32)
                    {
                        // use salt as key
                        key = _request.Salt.Substring(0, 32);
                    }
                    else
                    {
                        // < 32 -> replace portion of the defined key with it
                        int saltLen = _request.Salt.Length;
                        key = _request.Salt + key.Substring(_request.Salt.Length);
                    }
                }

                if (!_request.IsEncrypted)
                {
                    encryptData = Encrypt(key, _request.Data);
                }
                else
                {
                    encryptData = Decrypt(key, _request.Data);
                }
            }

            return encryptData;
        }

        protected string Encrypt(string key, string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }
                        array = memoryStream.ToArray();
                    }
                }
            }
            return Convert.ToBase64String(array);
        }

        protected string Decrypt(string key, string cipherText)
        {
            byte[] iv = new byte[16];
            byte[] buffer = Convert.FromBase64String(cipherText);
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }

        public override ICrypto Instantiate()
        {
            return new SymmetricCrypto(new[] { new Credential(() => Convert.FromBase64String("1J9Og/OaZKWdfdwM6jWMpvlr3q3o7r20xxFDN7TEj6s=")) });
        }
    }
}
