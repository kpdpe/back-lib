using ScanPay.Utility.Model.AWS;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ScanPay.DataModel.Model
{
    public class Settlement
    {
        // settlement_id = transaction_id
        [JsonProperty("settlement_id")]
        public string SettlementID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("intent_id")]
        public string PaymentIntentID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("charge_id")]
        public string ChargeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_name")]
        public string PayeeName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payee_account_id")]
        public string PayeeAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_account_id")]
        public string PayerAccountID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("payer_email")]
        public string PayerEmail { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("amount")]
        public decimal Amount { get; set; } = 0;

        [JsonProperty("charge_amount")]
        public decimal ChargeAmount { get; set; } = 0;

        [JsonProperty("payer_cover_amount")]
        public decimal PayerCoverAmount { get; set; } = 0;

        [JsonProperty("tip_amount")]
        public decimal TipAmount { get; set; } = 0;

        [JsonProperty("status_state")]
        public string StatusState { get; set; } = TransactionStatus.StatusToString(TransactionStatus.Status.Charged);

        [JsonProperty("dispute_created_date")]
        public DateTime? DisputeCreatedDate { get; set; } = null;

        [JsonProperty("dispute_closed_date")]
        public DateTime? DisputeClosedDate { get; set; } = null;

        [JsonProperty("dispute_status_state")]
        public string DisputeStatusState { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dispute_reason")]
        public string DisputeReason { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("dispute_id")]
        public string DisputeID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("runway")]
        public string Runway { get; set; } = RunwayType.TypeToString(RunwayType.Type.Dev);

        [JsonProperty("app_name")]
        public string AppName { get; set; } = AppNames.NameToString(AppNames.Name.GiveAnywhere);

        [JsonProperty("create_date")]
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("transaction_type")]
        public string TransactionType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("last_update")]
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("dispute_fee_charged")]
        public bool DisputeFeeCharged { get; set; }

        [JsonProperty("dispute_reserve_released")]
        public bool DisputeReserveReleased { get; set; }

        [JsonProperty("dispute_reserve_amount")]
        public decimal DisputeReserveAmount { get; set; }

        [JsonProperty("dispute_fee_amount")]
        public decimal DisputeFeeAmount { get; set; }

        [JsonProperty("dispute_amount_recouped")]
        public bool DisputeAmountRecouped { get; set; }

        [JsonProperty("dispute_resolved_date")]
        public DateTime? DisputeResolvedDate { get; set; }
        
        [JsonProperty("dispute_contest_fee_charged")]
        public bool DisputeContestFeeCharged { get; set; }
                
        [JsonProperty("dispute_contest_fee_amount")]
        public decimal DisputeContestFeeAmount { get; set; }

        [JsonProperty("dispute_contested")]
        public bool DisputeContested { get; set; }

        [JsonProperty("dispute_accepted")]
        public bool DisputeAccepted { get; set; }

    }
}
