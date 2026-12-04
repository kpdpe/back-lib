using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("CRMEmailAddress")]
    public class CRMEmailAddressDb
    {
        [PrimaryKey]
        public string EmailAddressID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string EmailAddress { get; set; } = DefaultValue.EMPTY_STRING;

        public string FirstName { get; set; } = DefaultValue.EMPTY_STRING;

        public string LastName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Title { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Pending);

        public string SignatureImageUrl { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
