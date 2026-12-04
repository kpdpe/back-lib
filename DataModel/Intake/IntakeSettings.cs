using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class IntakeSettings
    {
        // Server-generated status only; ignored by persistence and never input authority.
        [JsonProperty("optimization_runtime", NullValueHandling = NullValueHandling.Ignore)]
        public DonationOptimizationState? OptimizationRuntime { get; set; }

        // Measurement consent only. Null on input preserves existing consent for legacy callers.
        // This must never authorize experiments, adaptive amounts, or retention messaging.
        [JsonProperty("optimization", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Optimization { get; set; }

        [JsonProperty("use_organization_branding")]
        public bool UseOrganizationBranding { get; set; } = false;

        [JsonProperty("additional_information")]
        public CampaignIntakeConfiguration? AdditionalInformation { get; set; } = null;

        // display campaign image
        [JsonProperty("intake_settings_id")]
        public string IntakeSettingsID { get; set; } = DefaultValue.EMPTY_STRING;

        // display campaign image
        [JsonProperty("display_image")]
        public bool? DisplayImage { get; set; } = true;

        // rbg value for the header - default to current color scheme
        [JsonProperty("primary_color")]
        public string PrimaryColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_GREEN;

        // rbg value for the button - default to current color scheme (default=green color in the logo).
        [JsonProperty("button_color")]
        public string ButtonColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_GREEN;

        // rgb value for button text color (default=white)
        [JsonProperty("button_text_color")]
        public string ButtonTextColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_WHITE;

        // title/message for the donation
        [JsonProperty("call_to_action")]
        public string CallToAction { get; set; } = DefaultValue.EMPTY_STRING;

        // requencies allowed for giving
        [JsonProperty("recurring_frequencies")]
        public List<string>? RecurringFrequencies { get; set; } = null;

        // recommended frequency
        [JsonProperty("recommended_frequency")]
        public string RecommededFrequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        // display currency code
        [JsonProperty("display_currency_code")]
        public bool? DisplayCurrencyCode { get; set; } = false;

        // all custom donation
        [JsonProperty("allow_custom_donation")]
        public bool? AllowCustomDonation { get; set; } = true;

        // minimum donation amount
        [JsonProperty("minimum_donation_amount")]
        public decimal MinimumDonationAmount { get; set; } = 1;

        // donation currencies allow -- default to USD for now - extend the list as we venture into other countries
        [JsonProperty("allow_currencies")]
        public List<string> AllowCurrencies { get; set; } = new List<string>() { "USD" };

        // predefined amounts
        [JsonProperty("predefined_amounts")]
        public List<PredefinedAmount>? PredefinedAmounts { get; set; } = null;

        // donate button label: Donate, Give, or Pay
        [JsonProperty("button_label")]
        public string ButtonLabel { get; set; } = ButtonLabelType.TypeToString(ButtonLabelType.Type.Give);

        // payer cover fee
        [JsonProperty("payer_cover_fee")]
        public bool? PayerCoverFee { get; set; } = true;

        [JsonProperty("allow_tracking_code")]
        public bool? AllowTrackingCode { get; set; } = false;

        [JsonProperty("tracking_code")]
        public TrackingCode? TrackingCode { get; set; } = null;

        // payer cover fee
        [JsonProperty("allow_tipping")]
        public bool? AllowTipping { get; set; } = false;

        // recommended frequency
        [JsonProperty("default_frequency")]
        public string DefaultFrequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        // organization id
        [JsonProperty("organization_id")]
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id
        [JsonProperty("organization_logo_url")]
        public string OrganizationLogoUrl { get; set; } = DefaultValue.EMPTY_STRING;

        // rbg value for the header - default to current color scheme
        [JsonProperty("background_color")]
        public string BackgroundColor { get; set; } = AppConfigSettings.PRIMARY_COLOR_PURPLE;

        [JsonProperty("campaign_bank_account")]
        public ExternalBankAccount? DesignatedBankAccount { get; set; } = null;

        // swift payments
        [JsonProperty("allow_swift_payments")]
        public bool? AllowSwiftPayments { get; set; } = false;

        // ach payment
        [JsonProperty("allow_ach_payment")]
        public bool? AllowAchPayment { get; set; } = false;

        // crypto payment
        [JsonProperty("allow_crypto_payment")]
        public bool? AllowCryptoPayment { get; set; } = false;

        // venmo payment
        [JsonProperty("allow_venmo_payment")]
        public bool? AllowVenmoPayment { get; set; } = false;

        // paypal payment
        [JsonProperty("allow_paypal_payment")]
        public bool? AllowPayPalPayment { get; set; } = false;

        [JsonProperty("allow_paypal_commerce_paypal_payment")]
        public bool? AllowPayPalCommercePayPalPayment { get; set; } = false;

        [JsonProperty("allow_paypal_commerce_venmo_payment")]
        public bool? AllowPayPalCommerceVenmoPayment { get; set; } = false;

    }
}
