using Amazon.Lambda.Core;
using RockLib.Encryption;
using RockLib.Encryption.Symmetric;
using ScanPay.Utility.Model;
using System;

namespace ScanPay.DataModel.Model
{
    public class RijndaelEncrypt : BaseEncrypt, IEncrypt
    {
        protected RijndaelEncrypt()
            : base()
        {
        }

        public RijndaelEncrypt(EncryptDataRequest request, ILambdaContext? context = null)
            : base(request, context)
        {
        }

        public string GetData()
        {
            string encryptData = "";

            if (_request != null)
            {
                if (!_request.IsEncrypted)
                {
                    string data = _request.Data;
                    if (FormatValue.NotEmptyValue(_request.Salt))
                    {
                        data = $"{_request.Data}{SALT}{FormatValue.Reverse(_request.Salt)}";
                    }

                    if (Crypto != null)
                    {
                        encryptData = Crypto.Encrypt(data);
                    }
                }
                else
                {
                    if (Crypto != null)
                    {
                        encryptData = Crypto.Decrypt(_request.Data);
                        if (FormatValue.NotEmptyValue(_request.Salt))
                        {
                            // check if salt exist
                            int index = encryptData.IndexOf(SALT);
                            if (index != -1)
                            {
                                // get the salt string 
                                string? salt =
                                    FormatValue.Reverse(
                                        encryptData.Substring(index + SALT.Length));

                                if (FormatValue.IsEqual(salt, _request.Salt!))
                                {
                                    encryptData = encryptData.Substring(0, index);
                                }
                                else
                                {
                                    encryptData = "";
                                }
                            }
                        }
                    }
                }
            }

            return encryptData;
        }

        public override ICrypto Instantiate()
        {
            return new SymmetricCrypto(new[] { new Credential(() => Convert.FromBase64String("CQSImVlbvJMZcnrkzT3/ouW1klt6STljrDjRiBzIsSk=")) });
        }
    }
}
