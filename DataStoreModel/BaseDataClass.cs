using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Threading.Tasks;

namespace ScanPay.DataStoreModel.Model
{
    public class BaseDataClass: BaseLambdaClass
    {
        //private DataClient _dataClient = null;

        protected BaseDataClass(ILambdaContext context)
            : base(context)
        {
        }

    }
}
