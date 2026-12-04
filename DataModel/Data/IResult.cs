using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public interface IResult
    {
        string GetStatus();

        string GetStatusMessage();

#if false
        string GetQRCode();
#endif
    }

    public interface ITransactionResult : IResult
    {
        TransactionDetails GetDetails();
    }

#if false
    public interface IFundingResult : IResult
    {
        FundingDetails GetDetails();
    }
#endif
}
