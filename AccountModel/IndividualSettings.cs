using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Account.Model
{
    public class IndividualSettings
    {
        [JsonProperty("fee_settings")]
        public FeeSettings FeeSettings { get; set; } = new FeeSettings(AccountType.TypeToString(AccountType.Type.Individual));
    }
}
