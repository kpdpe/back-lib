using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("SponsorshipPackage")]
    public class SponsorshipPackageDb
    {
        [PrimaryKey]
        public string SponsorshipPackageID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string AccountID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string EventID
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string EventType
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string SponsorshipPackageType
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string Name
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string Label
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public string? Icon { get; set; }

        public string Description
        {
            get;
            set;
        } = DefaultValue.EMPTY_STRING;

        public decimal Price
        {
            get;
            set;
        } = 0;

        public long QuantityAvailable
        {
            get;
            set;
        } = 0;

        public long QuantityRemaining
        {
            get;
            set;
        } = 0;

        public string IncludedRaffleBundlesJson { get; set; } = "[]";
        public long IncludedAdmissions
        {
            get;
            set;
        } = 0;

        public List<string> Benefits
        {
            get;
            set;
        } = new List<string>();

        public bool CollectOrganizationName
        {
            get;
            set;
        } = true;

        public bool CollectContactInfo
        {
            get;
            set;
        } = true;

        public bool CollectLogo
        {
            get;
            set;
        } = false;

        public bool RequireAdditionalInfo
        {
            get;
            set;
        } = false;

        public bool Available
        {
            get;
            set;
        } = true;

        public int DisplayOrder
        {
            get;
            set;
        } = 0;
    }
}
