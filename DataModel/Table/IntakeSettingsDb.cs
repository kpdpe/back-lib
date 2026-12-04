using Newtonsoft.Json;
using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("IntakeSettings")]

    public class IntakeSettingsDb
    {
        // Campaign measurement only; absent attributes remain disabled.
        public bool Optimization { get; set; } = false;

        public bool UseOrganizationBranding { get; set; } = false;

        public CampaignIntakeConfiguration? AdditionalInformation { get; set; } = null;

        // same as campaign or offering ID
        [PrimaryKey]
        public string IntakeSettingsID { get; set; } = DefaultValue.EMPTY_STRING;

        public bool DisplayImage { get; set; } = false;

        // rbg value for the primary - default to current color scheme
        public string PrimaryColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_GREEN;

        // rbg value for the button - default to current color scheme (default=green color in the logo).  green = #3AB04C  | purple =#502488
        public string ButtonColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_GREEN;

        // rgb value for button text color (default=white)
        public string ButtonTextColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_WHITE;

        // title/message for the donation
        public string CallToAction { get; set; } = "";

        // requencies allowed for giving
        public List<string>? RecurringFrequencies { get; set; } = null;

        // recommended frequency
        public string RecommededFrequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        // display currency code
        public bool DisplayCurrencyCode { get; set; } = false;

        // all custom donation
        public bool AllowCustomDonation { get; set; } = true;

        // minimum donation amount
        public decimal MinimumDonationAmount { get; set; } = 5;

        // donation currencies allow -- default to USD for now - extend the list as we venture into other countries
        public List<string> AllowCurrencies { get; set; } = new List<string>() { "USD" };

        // predefined amounts
        public List<PredefinedAmount>? PredefinedAmounts { get; set; } = null;

        // donate button label: Donate, Give, or Pay
        public string ButtonLabel { get; set; } = ButtonLabelType.TypeToString(ButtonLabelType.Type.Give);

        // create time
        public DateTime CreateTime { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        // allow tracking code
        public bool AllowTrackingCode { get; set; } = false;

        // allow tipping and payer cover fee are mutually exclusive
        public bool AllowTipping { get; set; } = false;

        // payer cover fee and allow tipping are mutually exclusive
        public bool PayerCoverFee { get; set; } = true;

        // default frequency
        public string DefaultFrequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        // organization id 
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // tracking code
        public TrackingCode? TrackingCode { get; set; } = null;

        // rbg value for the primary - default to current color scheme
        public string BackgroundColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_PURPLE;

        // bank account for receiving campaign donations - null = default
        public ExternalBankAccount? DesignatedBankAccount { get; set; } = null;

        // swift payments
        public bool AllowSwiftPayments { get; set; } = false;

        // ach payment
        public bool AllowAchPayment { get; set; } = false;

        // crypto payment
        public bool AllowCryptoPayment { get; set; } = false;

        // venmo payment
        public bool AllowVenmoPayment { get; set; } = false;

        // paypal payment
        public bool AllowPayPalPayment { get; set; } = false;

        // paypal commerce payment
        public bool AllowPayPalCommercePayPalPayment { get; set; } = false;

        // paypal commerce payment
        public bool AllowPayPalCommerceVenmoPayment { get; set; } = false;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
