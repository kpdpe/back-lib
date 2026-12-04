using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TransactionGroup
    {
        public enum Group
        {
            NA = -1,
            Payment = 0,
            Membership = 1,
            Processing = 2,
            Funding = 3,
            Settlement = 4
        }

        public static Group StringToGroup(string group)
        {
            Group transactionGroup = Group.NA;

            // convert to lowercase and replace empty space to underscore to handle friendly name 
            string lowerCase = FormatValue.Replace(group.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "payment": transactionGroup = Group.Payment; break;
                case "membership": transactionGroup = Group.Membership; break;
                case "processing": transactionGroup = Group.Processing; break;
                case "funding": transactionGroup = Group.Funding; break;
                case "settlement": transactionGroup = Group.Settlement; break;
                default: transactionGroup = Group.NA; break;
            }

            return transactionGroup;
        }

        public static string GroupToString(TransactionGroup.Group transactionGroup)
        {
            string groupString = "na";

            switch (transactionGroup)
            {
                case Group.Payment: groupString = "payment"; break;
                case Group.Membership: groupString = "membership"; break;
                case Group.Processing: groupString = "processing"; break;
                case Group.Funding: groupString = "funding"; break;
                case Group.Settlement: groupString = "settlement"; break;
                default: groupString = "na"; break;
            }

            return groupString;
        }

        public static string GroupToFriendlyString(TransactionGroup.Group transactionGroup)
        {
            string groupString = "NA";

            switch (transactionGroup)
            {
                case Group.Payment: groupString = "Payment"; break;
                case Group.Membership: groupString = "Membership"; break;
                case Group.Processing: groupString = "Processing"; break;
                case Group.Funding: groupString = "Funding"; break;
                case Group.Settlement: groupString = "Settlement"; break;
                default: groupString = "NA"; break;
            }

            return groupString;
        }
    }
}
