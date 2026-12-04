using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("ContactUs")]
    public class ContactUsDb
    {
        [PrimaryKey]
        public string ContactID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string CaseNumber { get; set; } = DefaultValue.EMPTY_STRING;

        public string Username { get; set; } = DefaultValue.EMPTY_STRING;

        public string Email { get; set; } = DefaultValue.EMPTY_STRING;

        public string Phone { get; set; } = DefaultValue.EMPTY_STRING;

        public string Subject { get; set; } = DefaultValue.EMPTY_STRING;
        
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Open);

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;
        
        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        public string JobTitle { get; set; } = DefaultValue.EMPTY_STRING;

        public string CompanyName { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationType { get; set; } = DefaultValue.EMPTY_STRING;

        public string AboutOrganization { get; set; } = DefaultValue.EMPTY_STRING;

        public string Website { get; set; } = DefaultValue.EMPTY_STRING;

        public string LinkedInProfile { get; set; } = DefaultValue.EMPTY_STRING;

        public string Country { get; set; } = DefaultValue.EMPTY_STRING;

        public string State { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
