using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("DonorContactGroup")]
    public class DonorContactGroupDb
    {
        [PrimaryKey]
        public string DonorContactGroupID { get; set; } = DefaultValue.EMPTY_STRING;

        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        public string Description { get; set; } = DefaultValue.EMPTY_STRING;

        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        public DateTime LastUpdateDate { get; set; } = DefaultValue.UtcNow();

        public string GroupType { get; set; } = DonorGroupType.TypeToString(DonorGroupType.Type.Managed);

        public string SelectionCriteria { get; set; } = DefaultValue.EMPTY_STRING;

        public string PrivacyState { get; set; } = PrivacyAttribute.AttributeToString(PrivacyAttribute.Attribute.Private);

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
