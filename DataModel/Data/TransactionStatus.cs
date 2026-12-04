using Microsoft.AspNetCore.Http.HttpResults;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class TransactionStatus
    {
        public enum Status
        {
            NA=-1,
            Success = 0,
            Fail = 1,
            Completed=2,
            Incomplete=3,
            Activated=4,
            Confirmed=5,
            Unconfirm=6,
            TransferInStarted=7,
            PendingTransferIn=8,
            TransferredIn=9,
            ExchangeStarted=10,
            PendingExchange=11,
            Exchanged=12,
            CoinReceiveStarted=13, 
            PendingCoinReceive=14,
            CoinReceived=15,
            CoinSendingStarted=16,
            PendingCoinSent=17, 
            CoinSent=18,
            CointSentReceived=19,
            CurrencyExchangeStarted=20,
            PendingCurrencyExchange=21,
            CurrencyExchanged=22,
            TransferOutStarted=23,
            PendingTransferOut=24,
            TransferredOut=25,
            Pending=26,
            Processing=27,
            RequiresAction = 28,
            OutBid = 29,
            WonBid = 30,
            PlacedBid = 31,
            Charged = 32,
            DisputeCreated = 33, 
            DisputeClosed = 34,
            DisputeFundsReinstated = 35, // funds put back to gany account - when dispute failed
            DisputeFundsWithdrawn = 36, // funds taken from gany account - when dispute created,
            Scheduled = 37,
            RequireConnectedToken = 38,
            Credit = 39,
            Paid = 40,
            Redeemed = 41,
            Discounted = 42,
            Credited = 43,
            Canceled = 44,
            Dued = 45,
            Succeeded = 46,
            Created = 47,
            Active = 48,
            Paused = 49,
            RequireAction = 50,
            Failed = 51,
            Unknown = 52,
            Settling = 53,
            RetryPending = 54,
            Authorized = 55,
            PendingSettlement = 56,
            Declined = 57,
            Returned = 58,
            Retry = 59,
            RefundFailed = 60,
            Refunded = 61,
            RefundPending = 62,
            CancelRequested = 63,
            
        }

        public static Status StringToStatus(string statusString)
        {
            Status transactionStatus = Status.NA;

            string lowerCase = FormatValue.Replace(statusString.ToLower().Trim(), ' ', '_');

            switch (lowerCase)
            {
                case "success": transactionStatus = Status.Success; break;
                case "succeeded": transactionStatus = Status.Success; break;
                case "fail": transactionStatus = Status.Fail; break;
                case "failed": transactionStatus = Status.Failed; break;
                case "completed": transactionStatus = Status.Completed; break;
                case "incomplete": transactionStatus = Status.Incomplete; break;
                case "activated": transactionStatus = Status.Activated; break;
                case "confirmed": transactionStatus = Status.Confirmed; break;
                case "unconfirm": transactionStatus = Status.Unconfirm; break;
                case "transfer-in-started": transactionStatus = Status.TransferInStarted; break;
                case "pending-transfer-in": transactionStatus = Status.PendingTransferIn; break;
                case "transferred-in": transactionStatus = Status.TransferredIn; break;
                case "exchange-started": transactionStatus = Status.ExchangeStarted; break;
                case "pending-exchange": transactionStatus = Status.PendingExchange; break;
                case "exchanged": transactionStatus = Status.Exchanged; break;
                case "coin-receive-started": transactionStatus = Status.CoinReceiveStarted; break;
                case "pending-coin-receive": transactionStatus = Status.PendingCoinReceive; break;
                case "coin-received": transactionStatus = Status.CoinReceived; break;
                case "coin-sending-started": transactionStatus = Status.CoinSendingStarted; break;
                case "pending-coin-sent": transactionStatus = Status.PendingCoinSent; break;
                case "coin-sent": transactionStatus = Status.CoinSent; break;
                case "coin-sent-received": transactionStatus = Status.CointSentReceived; break;
                case "currency-exchange-started": transactionStatus = Status.CurrencyExchangeStarted; break;
                case "pending-currency-exchange": transactionStatus = Status.PendingCurrencyExchange; break;
                case "currency-exchanged": transactionStatus = Status.CurrencyExchanged; break;
                case "transfer-out-started": transactionStatus = Status.TransferOutStarted; break;
                case "pending-transfer-out": transactionStatus = Status.PendingTransferOut; break;
                case "transferred-out": transactionStatus = Status.TransferredOut; break;
                case "processing": transactionStatus = Status.Processing; break;
                case "requires_action": transactionStatus = Status.RequiresAction; break;
                case "out_bid" : transactionStatus = Status.OutBid; break;
                case "won_bid": transactionStatus = Status.WonBid; break;
                case "placed_bid": transactionStatus = Status.PlacedBid; break;
                case "charged": transactionStatus = Status.Charged; break;
                case "dispute_created": transactionStatus = Status.DisputeCreated; break;
                case "dispute_closed": transactionStatus = Status.DisputeClosed; break;
                case "dispute_funds_reinstated": transactionStatus = Status.DisputeFundsReinstated; break;
                case "dispute_funds_withdrawn": transactionStatus = Status.DisputeFundsWithdrawn; break;
                case "scheduled": transactionStatus = Status.Scheduled; break;
                case "require-connected-token": transactionStatus = Status.RequireConnectedToken; break;
                case "credit": transactionStatus = Status.Credit; break;
                case "credited": transactionStatus = Status.Credited; break;
                case "paid": transactionStatus = Status.Paid; break;
                case "redeemed": transactionStatus = Status.Redeemed; break;
                case "discounted": transactionStatus = Status.Discounted; break;
                case "canceled": transactionStatus = Status.Canceled; break;
                case "dued": transactionStatus = Status.Dued; break;
                case "pending": transactionStatus = Status.Pending; break;
                case "created": transactionStatus = Status.Created; break;
                case "active": transactionStatus = Status.Active; break;
                case "paused": transactionStatus = Status.Paused; break;
                case "require_action": transactionStatus = Status.RequireAction; break;
                case "unknown": transactionStatus = Status.Unknown; break;
                case "settling": transactionStatus = Status.Settling; break;
                case "retry_pending": transactionStatus = Status.RetryPending; break;
                case "authorized": transactionStatus = Status.Authorized; break;
                case "pending_settlement": transactionStatus = Status.PendingSettlement; break;
                case "declined": transactionStatus = Status.Declined; break;
                case "returned": transactionStatus = Status.Returned; break;
                case "retry": transactionStatus = Status.Retry; break;
                case "refund_pending": transactionStatus = Status.RefundPending; break;
                case "refunded": transactionStatus = Status.Refunded; break;
                case "refund_failed": transactionStatus = Status.RefundFailed; break;
                case "cancel_requested": transactionStatus = Status.CancelRequested; break;
                default: transactionStatus = Status.NA;
                    break; 
            }

            return transactionStatus;
        }

        public static string StatusToString(TransactionStatus.Status transactionStatus)
        {
            string statusString = "na";

            switch (transactionStatus)
            {
                case Status.Success: statusString = "success"; break;
                case Status.Fail: statusString = "fail"; break;
                case Status.Completed: statusString = "completed"; break;
                case Status.Incomplete: statusString = "incomplete"; break;
                case Status.Activated: statusString = "activated"; break;
                case Status.Confirmed: statusString = "confirmed"; break;
                case Status.Unconfirm: statusString = "Unconfirm"; break;
                case Status.TransferInStarted: statusString = "transfer-in-started"; break;
                case Status.PendingTransferIn: statusString = "pending-transfer-in"; break;
                case Status.TransferredIn: statusString = "transferred-in"; break;
                case Status.ExchangeStarted: statusString = "exchange-started"; break;
                case Status.PendingExchange: statusString = "pending-exchange"; break;
                case Status.Exchanged: statusString = "exchanged"; break;
                case Status.CoinReceiveStarted: statusString = "coin-receive-started"; break;
                case Status.PendingCoinReceive: statusString = "pending-coin-receive"; break;
                case Status.CoinReceived: statusString = "coin-received"; break;
                case Status.CoinSendingStarted: statusString = "coin-sending-started"; break;
                case Status.PendingCoinSent: statusString = "pending-coin-sent"; break;
                case Status.CoinSent: statusString = "coin-sent"; break;
                case Status.CointSentReceived: statusString = "coin-sent-received"; break;
                case Status.CurrencyExchangeStarted: statusString = "currency-exchange-started"; break;
                case Status.PendingCurrencyExchange: statusString = "pending-currency-exchange"; break;
                case Status.CurrencyExchanged: statusString = "currency-exchanged"; break;
                case Status.TransferOutStarted: statusString = "transfer-out-started"; break;
                case Status.PendingTransferOut: statusString = "pending-transfer-out"; break;
                case Status.TransferredOut: statusString = "transferred-out"; break;
                case Status.Processing: statusString = "processing"; break;
                case Status.RequiresAction: statusString = "requires_action"; break;
                case Status.WonBid: statusString = "won_bid"; break;
                case Status.PlacedBid: statusString = "placed_bid"; break;
                case Status.OutBid: statusString = "out_bid"; break;
                case Status.Charged: statusString = "charged";  break;
                case Status.DisputeCreated: statusString = "dispute_created";  break;
                case Status.DisputeClosed: statusString = "dispute_closed"; break;
                case Status.DisputeFundsReinstated: statusString = "dispute_funds_reinstated"; break;
                case Status.DisputeFundsWithdrawn: statusString = "dispute_funds_withdrawn"; break;
                case Status.Scheduled: statusString = "scheduled"; break;
                case Status.RequireConnectedToken: statusString = "require-connected-token"; break;
                case Status.Credit: statusString = "credit"; break;
                case Status.Paid: statusString = "paid"; break;
                case Status.Redeemed: statusString = "redeemed"; break;
                case Status.Discounted: statusString = "discounted"; break;
                case Status.Credited: statusString = "credited"; break;
                case Status.Canceled: statusString = "canceled"; break;
                case Status.Dued: statusString = "dued"; break;
                case Status.Succeeded: statusString = "succeeded"; break;
                case Status.Pending: statusString = "pending"; break;
                case Status.Created: statusString = "created"; break;
                case Status.Active: statusString = "active"; break;
                case Status.Paused: statusString = "paused"; break;
                case Status.RequireAction: statusString = "require_action"; break;
                case Status.Failed: statusString = "failed"; break;
                case Status.Settling: statusString = "settling"; break;
                case Status.RetryPending: statusString = "retry_pending";break;
                case Status.Authorized: statusString = "authorized"; break;
                case Status.PendingSettlement: statusString = "pending_settlement"; break;
                case Status.Declined: statusString = "declined"; break;
                case Status.Returned: statusString = "returned"; break;
                case Status.Retry: statusString = "retry"; break;
                case Status.RefundPending: statusString = "refund_pending"; break;
                case Status.Refunded: statusString = "refunded"; break;
                case Status.RefundFailed: statusString = "refund_failed"; break;
                case Status.CancelRequested: statusString = "cancel_requested"; break;
                default: statusString = "na" ; break;
            }

            return statusString;
        }

        public static string StatusToFriendlyString(TransactionStatus.Status transactionStatus)
        {
            string statusString = "NA";

            switch (transactionStatus)
            {
                case Status.Success: statusString = "Success"; break;
                case Status.Fail: statusString = "Fail"; break;
                case Status.Completed: statusString = "Completed"; break;
                case Status.Incomplete: statusString = "Incomplete"; break;
                case Status.Activated: statusString = "Activated"; break;
                case Status.Confirmed: statusString = "Confirmed"; break;
                case Status.Unconfirm: statusString = "Unconfirm"; break;
                case Status.TransferInStarted: statusString = "TransferIn Started"; break;
                case Status.PendingTransferIn: statusString = "Pending TransferIn"; break;
                case Status.TransferredIn: statusString = "Transferred In"; break;
                case Status.ExchangeStarted: statusString = "Exchange Started"; break;
                case Status.PendingExchange: statusString = "Pending Exchange"; break;
                case Status.Exchanged: statusString = "Exchanged"; break;
                case Status.CoinReceiveStarted: statusString = "Coin Receive Started"; break;
                case Status.PendingCoinReceive: statusString = "Pending Coin Receive"; break;
                case Status.CoinReceived: statusString = "Coin Received"; break;
                case Status.CoinSendingStarted: statusString = "Coin Sending Started"; break;
                case Status.PendingCoinSent: statusString = "Pending Coin Sent"; break;
                case Status.CoinSent: statusString = "Coin Sent"; break;
                case Status.CointSentReceived: statusString = "Coin Sent Received"; break;
                case Status.CurrencyExchangeStarted: statusString = "Currency Exchange Started"; break;
                case Status.PendingCurrencyExchange: statusString = "Pending Currency Exchange"; break;
                case Status.CurrencyExchanged: statusString = "Currency Exchanged"; break;
                case Status.TransferOutStarted: statusString = "TransferOut Started"; break;
                case Status.PendingTransferOut: statusString = "Pending TransferOut"; break;
                case Status.TransferredOut: statusString = "Transferred Out"; break;
                case Status.Processing: statusString = "Processing"; break;
                case Status.WonBid: statusString = "Won Bid"; break;
                case Status.PlacedBid: statusString = "Placed Bid"; break;
                case Status.OutBid: statusString = "Out Bid"; break;
                case Status.Charged: statusString = "Charged"; break;
                case Status.DisputeClosed: statusString = "Dispute Closed"; break;
                case Status.DisputeCreated: statusString = "Dispute Created"; break;
                case Status.DisputeFundsReinstated: statusString = "Dispute Funds Reinstated"; break;
                case Status.DisputeFundsWithdrawn: statusString = "Dispute Funds Withdrawn"; break;
                case Status.Pending: statusString = "Pending"; break;
                case Status.Settling: statusString = "Settling"; break;
                case Status.CancelRequested: statusString = "Cancel Requested"; break;
                case Status.RefundPending: statusString = "Refund Pending"; break;
                case Status.Refunded: statusString = "Refunded"; break;
                case Status.RefundFailed: statusString = "Refund Failed"; break;
                default: statusString = "NA"; break;
            }

            return statusString;
        }

        public static bool Success(string status)
        {
            return StringToStatus(status) == Status.Success;
        }
    }
}
