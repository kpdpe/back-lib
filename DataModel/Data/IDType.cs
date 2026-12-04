using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class IDType
    {
        public enum Type
        {
            NA = -1,
            TicketOrder = 0,
            RaffleOrder = 1,
            StoreOrder = 2,
            Transaction = 3,
            RaffleTicket = 4,
            EventTicket = 5,
            AuctionItem = 6,
            ClasseOrder = 7,
            Team = 8,
            Account = 9
        }

        public static Type StringToType(string typeString)
        {

            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
switch (lowerCase)
            {
                case "na": type = Type.NA; break;
                case "ticket-order": type = Type.TicketOrder; break;
                case "raffle-order": type = Type.RaffleOrder; break;
                case "store-order": type = Type.StoreOrder; break;
                case "raffle-ticket": type = Type.RaffleTicket; break;
                case "event-ticket": type = Type.EventTicket; break;
                case "auction-item": type = Type.AuctionItem; break;
                case "transaction": type = Type.Transaction; break;
                case "class-order": type = Type.ClasseOrder; break;
                case "team": type = Type.Team; break;
                case "account": type = Type.Account; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.TicketOrder: typeString = "ticket-order"; break;
                case Type.RaffleOrder: typeString = "raffle-order"; break;
                case Type.StoreOrder: typeString = "store-order"; break;
                case Type.RaffleTicket: typeString = "raffle-ticket"; break;
                case Type.EventTicket: typeString = "event-ticket"; break;
                case Type.AuctionItem: typeString = "auction-item"; break;
                case Type.Transaction: typeString = "transaction"; break;
                case Type.ClasseOrder: typeString = "class-order"; break;
                case Type.Team: typeString = "team"; break;
                case Type.Account: typeString = "account"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
