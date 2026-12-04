using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("OrganizationStaff")]
    public class OrganizationStaffDb
    {
        [PrimaryKey]
        public string OrganizationStaffID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public string StatusState { get; set; } = AccountStatus.StatusToString(AccountStatus.Status.ForceChangePassword);

        public StaffPrivilege Privilege { get; set; } = new StaffPrivilege();

        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

        public CareOf? CareOf = null;

        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;
    }
}
