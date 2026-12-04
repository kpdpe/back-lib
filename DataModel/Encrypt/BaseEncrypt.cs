using Amazon.Lambda.Core;
using RockLib.Encryption;
using ScanPay.Utility.Model;

namespace ScanPay.DataModel.Model
{
    public abstract class BaseEncrypt
    {
        protected const string SALT = "+salt";
        protected EncryptDataRequest? _request = null;
        protected ILambdaContext? _context = null;
        private ICrypto? _crypto = null;

        protected BaseEncrypt()
        {
        }

        public BaseEncrypt(EncryptDataRequest request, ILambdaContext? context = null)
        {
            _request = request;
            _context = context;
        }

        public abstract ICrypto Instantiate();

        public ICrypto? Crypto 
        {
            get
            {
                if (_crypto == null)
                {
                    _crypto = Instantiate();
                }

                return _crypto;
            }
        }

    }
}
