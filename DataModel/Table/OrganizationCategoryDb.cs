using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    [Alias("OrganizationCategory")]
    public class OrganizationCategoryDb
    {
        [PrimaryKey]
        public string OrganizationCategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization id - 1 org to many categories 
        public string OrganizationID { get; set; } = DefaultValue.EMPTY_STRING;

        // category id
        public string CategoryID { get; set; } = DefaultValue.EMPTY_STRING;

        // category name
        public string CategoryName { get; set; } = DefaultValue.EMPTY_STRING;

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
