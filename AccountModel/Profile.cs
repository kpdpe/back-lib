using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;

namespace ScanPay.Account.Model
{
    public class Profile
    {
        // user account id
        [JsonProperty("account_id")]
        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        // base64 image to upload
        [JsonProperty("image")]
        public string Image { get; set; } = DefaultValue.EMPTY_STRING;

        // profile image url
        [JsonProperty("image_url")]
        public string ImageUrl { get; set; } = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/profile/default-profile.png";

        // username 
        [JsonProperty("user_name")]
        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        // first name 
        [JsonProperty("first_name")]
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        // middle name 
        [JsonProperty("middle_name")]
        public string MiddleName { get; set; } = DefaultValue.EMPTY_STRING;

        // last name 
        [JsonProperty("last_name")]
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        // email
        [JsonProperty("email")]
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // is email verified
        [JsonProperty("email_verified")]
        public string EmailVerified { get; set; } = DefaultValue.EMPTY_STRING;

        // user phone number
        [JsonProperty("phone_number")]
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        // phone number verified 
        [JsonProperty("phone_verified")]
        public string PhoneVerified { get; set; } = DefaultValue.EMPTY_STRING;

        // date of birth
        [JsonProperty("dob")]
        public DateTime? DateOfBirth { get; set; } = null;

        // address 
        [JsonProperty("address")]
        public Address Address { get; set; } = null;

        // last update
        [JsonProperty("last_modified")]
        public DateTime LastModified { get; set; } = DefaultValue.UtcNow();

        // created
        [JsonProperty("created")]
        public DateTime Created { get; set; } = DefaultValue.UtcNow();

        // gender
        [JsonProperty("sex")]
        public string Sex { get; set; } = DefaultValue.EMPTY_STRING;

        // a pin to associate to the account
        [JsonProperty("pin")]
        public string Pin { get; set; } = DefaultValue.EMPTY_STRING;

        // pin code length
        [JsonProperty("pin_digits")]
        public int PinDigits { get; set; } = 4;

        // country
        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = DataModel.Model.CountryCode.TypeToCode(DataModel.Model.CountryCode.Type.US);

        // status
        [JsonProperty("account_status")]
        public string AccountStatus { get; set; } = DataModel.Model.AccountStatus.StatusToString(DataModel.Model.AccountStatus.Status.Activated);

        // type of account 
        [JsonProperty("account_type")]
        public string AccountType { get; set; } = DefaultValue.EMPTY_STRING;

        // last 4 ssn
        [JsonProperty("last_4_ssn")]
        public string Last4SSN { get; set; } = DefaultValue.EMPTY_STRING;

        // location 
        [JsonProperty("location")]
        public string Location { get; set; } = DefaultValue.EMPTY_STRING;

        // description of the user -- bio
        [JsonProperty("bio")]
        public string Bio { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bio_image")]
        public string BioImage { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("bio_image_url")]
        public string BioImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("delete_bio_image")]
        public bool DeleteBioImage { get; set; } = false;

        [JsonProperty("sponsor_url")]
        public string SponsorUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("Notes")]
        public string Notes { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("shipping_addresses")]
        public List<NamedAddress> ShippingAddresses { get; set; } = new List<NamedAddress>();

        [JsonProperty("referral_short_code")]
        public string ReferralShortCode { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
