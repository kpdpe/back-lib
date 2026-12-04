using ScanPay.Utility.Model;
using ServiceStack.DataAnnotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ScanPay.DataModel.Model;

namespace ScanPay.DataModel.Model
{
    [Alias("AddOnMenuItem")]
    public class AddOnMenuItemDb
    {
        [PrimaryKey]
        public string AddOnMenuItemID { get; set; } = DefaultValue.EMPTY_STRING;

        // organization is the owner of the subscription
        public string OrganizationID { get; set; } = AppConfigSettings.MASTER_ACCOUNT_ID;

        // price of the add-on item
        public decimal UnitPrice { get; set; } = 0;

        // quantity 
        public long UnitQuantity { get; set; } = 0;

        // recurring frequency: day, week, month, year
        public string Frequency { get; set; } = RecurringFrequency.FrequencyToString(RecurringFrequency.Frequency.Onetime);

        // name of the add-on item
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        // category of the add-on item
        public string Category { get; set; } = DefaultValue.EMPTY_STRING;

        // json for tiers if type is tiered
        public string Tiers { get; set; } = DefaultValue.EMPTY_STRING;

        // type of the add-on: flat, tiered, metered, seatbased
        public string Type { get; set; } = AddOnType.TypeToString(AddOnType.Type.Flat);

        // what is the item type: store, class, event,...etc. 
        public string ItemType { get; set; } = DefaultValue.EMPTY_STRING;

        // item will not be deleted, only marked as inactive as we need it for accounting purposes
        public string StatusState { get; set; } = StatusStateType.StatusToString(StatusStateType.Type.Active);

        // create date
        public DateTime CreateDate { get; set; } = DefaultValue.UtcNow();

        // last update
        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string Runway { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
