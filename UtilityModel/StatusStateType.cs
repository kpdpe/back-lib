using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class StatusStateType
    {
        public enum Type
        {
            NA = -1,
            Active = 1,
            Inactive = 2,
            Pending = 3,
            Completed = 4,
            Incomplete = 5,
            Suspended = 6,
            Scheduled = 7,
            Expired = 8,
            Canceled = 9,
            New = 10,
            Requested = 11,
            Ready = 12,
            Paid = 13,
            Created = 14,
            Open = 15,
            Closed = 16,
            ExpiringSoon = 17,
            All = 18,
            Ordered = 19,
            Returned = 20,
            Used = 21,
            Refunded = 22,
            Published = 23,
            Delivered = 24,
            Shipped = 25,
            Winner = 26,
            PendingPayment = 27,
            ReservePriceNotMet = 28,
            NoBids = 29,
            Claimed = 30,
            Imported = 31,
            Failed = 32,
            Opened = 33,
            Bounced = 34,
            Verified = 35,
            Success = 36,
            Unclaim = 37,
            Sent = 38,
            Won = 39,
            Lost = 40,
            Upgraded = 41,
            Unused = 42,
            AttentionNeeded = 43,
            Running = 44,
            NoPaymentSource = 45,
            PaymentFailed = 46,
            Downgraded = 47,
            ScheduleFailed = 48,
            ReprocessPayment = 49,
            Blocked = 50,
            Failed_EIN = 51,
            Carted = 52,
            Unconfirm = 53,
            Confirmed = 54,
            NotNeeded = 55,
            BadRequest = 56,
            Processing = 57, 
            Settled = 58,
            Queued = 59,
            NotFound = 60,
            AlreadyDeleted = 61,
            PendingSettlement = 62,
        }

        public static Type StringToStatus(string type)
        {
            Type statusType = Type.NA;

            string lowerCase = FormatValue.Replace(type.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "na": statusType = Type.NA; break;
                case "active": statusType = Type.Active; break;
                case "inactive": statusType = Type.Inactive; break;
                case "pending": statusType = Type.Pending; break;
                case "completed": statusType = Type.Completed; break;
                case "incomplete": statusType = Type.Incomplete; break;
                case "suspended": statusType = Type.Suspended; break;
                case "scheduled": statusType = Type.Scheduled; break;
                case "expired": statusType = Type.Expired; break;
                case "canceled": statusType = Type.Canceled; break;
                case "new": statusType = Type.New; break;
                case "requested": statusType = Type.Requested; break;
                case "ready": statusType = Type.Ready; break;
                case "paid": statusType = Type.Paid; break;
                case "created": statusType = Type.Created; break;
                case "open": statusType = Type.Open; break;
                case "closed": statusType = Type.Closed; break;
                case "expiring_soon": statusType = Type.ExpiringSoon; break;
                case "pending_payment": statusType = Type.PendingPayment; break;
                case "reserve_price_not_met": statusType = Type.ReservePriceNotMet; break;
                case "all": statusType = Type.All; break;
                case "ordered": statusType = Type.Ordered; break;
                case "returned": statusType = Type.Returned; break;
                case "used": statusType = Type.Used; break;
                case "refunded": statusType = Type.Refunded; break;
                case "published": statusType = Type.Published; break;
                case "delivered": statusType = Type.Delivered; break;
                case "shipped": statusType = Type.Shipped; break;
                case "winner": statusType = Type.Winner; break;
                case "no_bids": statusType = Type.NoBids; break;
                case "claimed": statusType = Type.Claimed; break;
                case "imported": statusType = Type.Imported; break;
                case "failed": statusType = Type.Failed; break;
                case "success": statusType = Type.Success; break;
                case "succeeded": statusType = Type.Success; break;
                case "opened": statusType = Type.Opened; break;
                case "bounced": statusType = Type.Bounced; break;
                case "verified": statusType = Type.Verified; break;
                case "unclaim": statusType = Type.Unclaim; break;
                case "sent": statusType = Type.Sent; break;
                case "won": statusType = Type.Won; break;
                case "lost": statusType = Type.Lost; break;
                case "upgraded": statusType = Type.Upgraded; break;
                case "downgraded": statusType = Type.Downgraded; break;
                case "unused": statusType = Type.Unused; break;
                case "attention_needed": statusType = Type.AttentionNeeded; break;
                case "running": statusType = Type.Running; break;
                case "no_payment_source": statusType = Type.NoPaymentSource; break;
                case "payment_failed": statusType = Type.PaymentFailed; break;
                case "schedule_failed": statusType = Type.ScheduleFailed; break;
                case "reprocess_payment": statusType = Type.ReprocessPayment; break;
                case "blocked": statusType = Type.Blocked; break;
                case "failed_ein": statusType = Type.Failed_EIN; break;
                case "carted": statusType = Type.Carted; break;
                case "confirmed": statusType = Type.Confirmed; break;
                case "unconfirm": statusType = Type.Unconfirm; break;
                case "not_needed": statusType = Type.NotNeeded; break;
                case "bad_request": statusType = Type.BadRequest; break;
                case "processing": statusType = Type.Processing; break;
                case "settled": statusType = Type.Settled; break;
                case "queued": statusType = Type.Queued; break;
                case "not_found": statusType = Type.NotFound; break;
                case "already_deleted": statusType = Type.AlreadyDeleted; break;
                case "pending_settlement": statusType = Type.PendingSettlement; break;

                default: statusType = Type.NA; break;
            }

            return statusType;
        }

        public static string StatusToString(StatusStateType.Type statusType)
        {
            string typeString = "na";

            switch (statusType)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Active: typeString = "active"; break;
                case Type.Inactive: typeString = "inactive"; break;
                case Type.Completed: typeString = "completed"; break;
                case Type.Incomplete: typeString = "inccomplete"; break;
                case Type.Pending: typeString = "pending"; break;
                case Type.Suspended: typeString = "suspended"; break;
                case Type.Scheduled: typeString = "scheduled"; break;
                case Type.Expired: typeString = "expired"; break;
                case Type.Canceled: typeString = "canceled"; break;
                case Type.New: typeString = "new"; break;
                case Type.Requested: typeString = "requested"; break;
                case Type.Ready: typeString = "ready"; break;
                case Type.Paid: typeString = "paid"; break;
                case Type.Created: typeString = "created"; break;
                case Type.Open: typeString = "open"; break;
                case Type.Closed: typeString = "closed"; break;
                case Type.ExpiringSoon: typeString = "expiring_soon"; break;
                case Type.PendingPayment: typeString = "pending_payment"; break;
                case Type.PendingSettlement: typeString = "pending_settlement"; break;
                case Type.ReservePriceNotMet: typeString = "reserve_price_not_met"; break;
                case Type.All: typeString = "all"; break;
                case Type.Ordered: typeString = "ordered"; break;
                case Type.Returned: typeString = "returned"; break;
                case Type.Used: typeString = "used"; break;
                case Type.Refunded: typeString = "refunded"; break;
                case Type.Published: typeString = "published"; break;
                case Type.Delivered: typeString = "delivered"; break;
                case Type.Shipped: typeString = "shipped"; break;
                case Type.Winner: typeString = "winner"; break;
                case Type.NoBids: typeString = "no_bids"; break;
                case Type.Claimed: typeString = "claimed"; break;
                case Type.Imported: typeString = "imported"; break;
                case Type.Failed: typeString = "failed"; break;
                case Type.Success: typeString = "success"; break;
                case Type.Opened: typeString = "opened"; break;
                case Type.Verified: typeString = "verified"; break;
                case Type.Bounced: typeString = "bounced"; break;
                case Type.Unclaim: typeString = "unclaim"; break;
                case Type.Sent: typeString = "sent"; break;
                case Type.Won: typeString = "won"; break;
                case Type.Lost: typeString = "lost"; break;
                case Type.Upgraded: typeString = "upgraded"; break;
                case Type.Downgraded: typeString = "downgraded"; break;
                case Type.Unused: typeString = "unused"; break;
                case Type.AttentionNeeded: typeString = "attention_needed"; break;
                case Type.Running: typeString = "running"; break;
                case Type.NoPaymentSource: typeString = "no_payment_source"; break;
                case Type.PaymentFailed: typeString = "payment_failed"; break;
                case Type.ScheduleFailed: typeString = "schedule_failed"; break;
                case Type.ReprocessPayment: typeString = "reprocess_payment"; break;
                case Type.Blocked: typeString = "blocked"; break;
                case Type.Failed_EIN: typeString = "failed_ein"; break;
                case Type.Carted: typeString = "carted"; break;
                case Type.Confirmed: typeString = "confirmed"; break;
                case Type.Unconfirm: typeString = "unconfirm"; break;
                case Type.NotNeeded: typeString = "not_needed"; break;
                case Type.BadRequest: typeString = "bad_request"; break;
                case Type.Processing: typeString = "processing"; break;
                case Type.Settled: typeString = "settled"; break;
                case Type.Queued: typeString = "queued"; break;
                case Type.AlreadyDeleted: typeString = "already_deleted"; break;
                case Type.NotFound: typeString = "not_found"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string StatusToFriendlyString(StatusStateType.Type statusType)
        {
            string typeString = "NA";

            switch (statusType)
            {
                case Type.NA: typeString = "NA"; break;
                case Type.Active: typeString = "Active"; break;
                case Type.Inactive: typeString = "Inactive"; break;
                case Type.Completed: typeString = "Completed"; break;
                case Type.Incomplete: typeString = "Incomplete"; break;
                case Type.Pending: typeString = "Pending"; break;
                case Type.Suspended: typeString = "Suspended"; break;
                case Type.Scheduled: typeString = "Scheduled"; break;
                case Type.Expired: typeString = "Expired"; break;
                case Type.Canceled: typeString = "Canceled"; break;
                case Type.New: typeString = "New"; break;
                case Type.Requested: typeString = "Requested"; break;
                case Type.Ready: typeString = "Ready"; break;
                case Type.Paid: typeString = "Paid"; break;
                case Type.Open: typeString = "Open"; break;
                case Type.Closed: typeString = "Closed"; break;
                case Type.ExpiringSoon: typeString = "Expiring Soon"; break;
                case Type.PendingPayment: typeString = "Pending Payment"; break;
                case Type.ReservePriceNotMet: typeString = "Reserve Price Not Met"; break;
                case Type.All: typeString = "All Soon"; break;
                case Type.Ordered: typeString = "Ordered"; break;
                case Type.Returned: typeString = "Returned"; break;
                case Type.Used: typeString = "Used"; break;
                case Type.Refunded: typeString = "Refunded"; break;
                case Type.Published: typeString = "Published"; break;
                case Type.Delivered: typeString = "Delivered"; break;
                case Type.Shipped: typeString = "Shipped"; break;
                case Type.Winner: typeString = "Winner"; break;
                case Type.NoBids: typeString = "No Bids"; break;
                case Type.Claimed: typeString = "Claimed"; break;
                case Type.Unclaim: typeString = "Unclaim"; break;
                case Type.Sent: typeString = "Sent"; break;
                case Type.Won: typeString = "Won"; break;
                case Type.Lost: typeString = "Lost"; break;
                case Type.Upgraded: typeString = "Upgraded"; break;
                case Type.Unused: typeString = "Unused"; break;
                case Type.AttentionNeeded: typeString = "Attention Needed"; break;
                case Type.Running: typeString = "Running"; break;
                case Type.ReprocessPayment: typeString = "Reprocess Payment"; break;
                case Type.Blocked: typeString = "Blocked"; break;
                case Type.Failed_EIN: typeString = "Failed EIN"; break;
                case Type.Carted: typeString = "Carted"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
