using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Payment.Model
{
    public class GetFeesCollectedResponse : LambdaResponse
    {
        public List<FeeJournalDb> FeesCollected = new List<FeeJournalDb>();
    }
}
