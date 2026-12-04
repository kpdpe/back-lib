using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DonorContact")]
    public class DonorContactDb
    {
        [PrimaryKey]
        public string DonorContactID { get; set; } = DefaultValue.EMPTY_STRING;

        // Set by trusted privacy policy, never by a template author.
        public bool OpenTrackingRestricted { get; set; }

        // id for the organization
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // account id for user of gogiveanywhere.com platform. 
        public string UserID { get; set; } = DefaultValue.EMPTY_STRING;

        // creation date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last contact date
        public DateTime LastContactDate { get; set; } = DefaultValue.UtcNow();

        // first name 
        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        // last name 
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        // email
        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        // phone
        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        // 1st address line
        public string AddressLine1 { get; set; } = DefaultValue.EMPTY_STRING;

        // 2nd address line - if any
        public string AddressLine2 { get; set; } = DefaultValue.EMPTY_STRING;
    
        // city
        public string City { get; set; } = DefaultValue.EMPTY_STRING;

        // state or province
        public string State { get; set; } = DefaultValue.EMPTY_STRING;

        // zip code
        public string PostalCode { get; set; } = DefaultValue.EMPTY_STRING;

        // country  
        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        // birth date
        public DateTime? DOB { get; set; } = null;

        // gender  
        public string Gender { get; set; } = DefaultValue.EMPTY_STRING;

        // marital status  
        public string MaritalStatus { get; set; } = DefaultValue.EMPTY_STRING;

        // preferred contact -- one of the defined contact method
        public string PreferredContactMethod { get; set; } = DefaultValue.EMPTY_STRING;  // email, phone, mail

        // email opt-in
        public bool EmailOptIn { get; set; } = true;

        public DateTime LastUpdateEmailOptin { get; set; } = DefaultValue.UtcNow();

        // phone opt-in
        public bool PhoneOptIn { get; set; } = true;
        public DateTime LastUpdatePhoneOptin { get; set; } = DefaultValue.UtcNow();

        // mail opt-in
        public bool MailOptIn { get; set; } = true;
        public DateTime LastUpdateMailOptin { get; set; } = DefaultValue.UtcNow();

        public bool SMSOptIn { get; set; } = true;
        public DateTime LastUpdateSMSOptin { get; set; } = DefaultValue.UtcNow();

        // type of donoe
        public string ContactType { get; set; } = DefaultValue.EMPTY_STRING;

        // who owns the contact in nonprofit
        public string ContactOwner { get; set; } = DefaultValue.EMPTY_STRING;

        // contact activity -- only update and get is allowed. 
        public DonorContactActivity  Activity{ get; set; } = new DonorContactActivity();

        // the status of the contact - imported, created, blocked,...etc. 
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Imported);

        // last updated
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // reason for the status
        public string StatusReason { get; set; } = DefaultValue.EMPTY_STRING;

        // empty - ok. otherwise, set to error email delivery status - boucned, complaint,...,etc.  
        public string EmailDeliveryStatus { get; set; } = DefaultValue.EMPTY_STRING;

        // requires action
        public string RequireAction { get; set; } = RequireActionType.TypeToString(RequireActionType.Type.None);

        // professional profile  
        public ProfessionalProfile? ProfessionalProfile { get; set; } = null;

        // which environment is this user
        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        // social handle    
        public string SocialHandle { get; set; } = DefaultValue.EMPTY_STRING;

        // active = contact can be used/subscribed
        public bool IsActive { get; set; } = true;

        // contact is being archived - cannot be subscribed 
        public bool IsArchived { get; set; } = false;

        // active contact - suppressed due: bounced, complaint, opt out 
        public bool IsSuppressed { get; set; } = false;

        // subsribed - true -> able to send email 
        public bool IsSubscribed { get; set; } = false;

        // an organization - true -> an organization contact, false -> a personal contact 
        public bool IsOrganization { get; set; } = false;
    }
}
