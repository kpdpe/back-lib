using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class TableName
    {
        public const string ACCOUNT = "Account";
        public const string ACH_PROCESSOR = "AchProcessor";
        public const string APP_CONFIG = "AchConfig";
        public const string BANK = "Bank";
        public const string CACHE_DATA = "CacheData"; // !TODO: remove and map to memcached
        public const string CAMPAIGN = "Campaign";
        public const string CARD = "Card";
        public const string CARD_PROCESSOR = "CardProcessor";
        public const string CASH_POCKET = "CashPocket";
        public const string COIN_POCKET = "CoinPocket";
        public const string CONTENT_TEMPLATE = "ContentTemplate";
        public const string CUSTOMER = "Customer";  // !TODO: remove later
        public const string DOCUMENT = "Document";
        public const string FEE_CHANGE_LOG = "FeeChangeLog";
        public const string FEE_JOURNAL = "FeeJournal";
        public const string FEE_TABLE = "FeeTable";
        public const string FUNDING_JOURNAL = "FundingJournal"; //!TODO: remove later
        public const string FUNDING_PROJECT = "FundingProject"; //!TODO: remove later
        public const string FUND_TRANSFER = "FundTransfer";
        public const string IMAGE = "Image";
        public const string JOURNAL = "Journal";
        public const string LOCATION = "Location";
        public const string MY_CONTACT = "MyContact";
        public const string MY_FAVORITE = "MyFavorite";
        public const string MY_MESSAGE = "MyMessage";
        public const string MY_SETTINGS = "MySettings";
        public const string MY_WALLET = "MyWallet";
        public const string OFFERING = "Offering";
        public const string ORGANIZATION = "Organization";
        public const string ORGANIZATION_OVERVIEW = "OrganizationOverview"; //!TODO: remove later
        public const string PROCESSOR_FEE_TABLE = "ProcessorFeeTable";
        public const string PRODUCT = "Product";
        public const string QRCODE = "QRCode";
        public const string QRCODE_TYPE = "QRCodeType";
        public const string RUNNING_TOTAL = "RunningTotal";
        public const string RUNNING_TOTAL_FEE_REVENUE = "RunningTotalFeeRevenue"; //!TODO: remove later
        public const string RUNNING_TOTAL_FEES = "RunningTotalFees";
        public const string SCHEDULE_PAYMENT = "SchedulePayment";
        public const string SCHEDULE_PAYMENT_TRANSACTION = "SchedulePaymentTransaction";
        public const string SETTLEMENT = "Settlement";
        public const string SIGNIN = "SignIn";
        public const string TEXT_FILE = "TextFile";
        public const string USER_OVERVIEW = "UserOverview";
        public const string WEBHOOK_EVENT = "WebhookEvent";
    }
}

