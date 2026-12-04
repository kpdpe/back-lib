using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Account.Model
{
    public class CognitoSettings
    {
        public string PoolID { get; set; } = "";

        public string AppID { get; set; } = "";

        public string AppSecret { get; set; } = "";

        public string PoolARN { get; set; } = "";

        public string Region { get; set; } = "";

        public string FederatedPoolID { get; set; } = "";

        public string Domain { get; set; } = "";
    }
}
