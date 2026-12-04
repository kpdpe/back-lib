using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class DownloadType
    {
        public enum Type
        {
            NA = -1,
            Event = 0,
            Raffle = 1,
            Auction = 2,
            Store = 4,
            CampaignPoster = 5,
            CampaignQRCode = 6,
            SponsorPoster = 7,
            SponsorQRCode = 8,
            DonateButton = 9,
            DonatePage = 10,
            Class = 11,
            Community = 12,
            Team = 13,
            ContactQRCode = 14,
            DonateBlock = 15,
            StoreBlock = 16,
            EventBlock = 17,
            ClassBlock = 18,
            RaffleBlock = 19,
            AuctionBlock = 20,
            ContactBlock = 21,
            SponsoredCampaignQRCode = 22, // deprecate SponsorQRCode later
            SponsoredCampaignPoster = 23,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "event": type = Type.Event; break;
                case "raffle": type = Type.Raffle; break;
                case "auction": type = Type.Auction; break;
                case "campaign_poster": type = Type.CampaignPoster; break;
                case "campaign_qrcode": type = Type.CampaignQRCode; break;
                case "sponsor_poster": type = Type.SponsorPoster; break;
                case "sponsor_qrcode": type = Type.SponsorQRCode; break;
                case "contact_qrcode": type = Type.ContactQRCode; break;
                case "store": type = Type.Store; break;
                case "donate_button": type = Type.DonateButton; break;
                case "donate_page": type = Type.DonatePage; break;
                case "class": type = Type.Class; break;
                case "community": type = Type.Community; break;
                case "team": type = Type.Team; break;
                case "donate_block": type = Type.DonateBlock; break;
                case "store_block": type = Type.StoreBlock; break;
                case "event_block": type = Type.EventBlock; break;
                case "class_block": type = Type.ClassBlock; break;
                case "raffle_block": type = Type.RaffleBlock; break;
                case "auction_block": type = Type.AuctionBlock; break;
                case "contact_block": type = Type.ContactBlock; break;
                case "sponsored_campaign_qrcode": type = Type.SponsoredCampaignQRCode; break;
                case "sponsored_campaign_poster": type = Type.SponsoredCampaignPoster; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.NA: typeString = "na"; break;
                case Type.Event: typeString = "event"; break;
                case Type.Raffle: typeString = "raffle"; break;
                case Type.Auction: typeString = "auction"; break;
                case Type.CampaignPoster: typeString = "campaign_poster"; break;
                case Type.CampaignQRCode: typeString = "campaign_qrcode"; break;
                case Type.SponsorPoster: typeString = "sponsor_poster"; break;
                case Type.SponsorQRCode: typeString = "sponsor_qrcode"; break;
                case Type.ContactQRCode: typeString = "contact_qrcode"; break;
                case Type.Store: typeString = "store"; break;
                case Type.DonateButton: typeString = "donate_button"; break;
                case Type.DonatePage: typeString = "donate_page"; break;
                case Type.Class: typeString = "class"; break;
                case Type.Community: typeString = "community"; break;
                case Type.Team: typeString = "team"; break;
                case Type.DonateBlock: typeString = "donate_block"; break;
                case Type.StoreBlock: typeString = "store_block"; break;
                case Type.EventBlock: typeString = "event_block"; break;
                case Type.ClassBlock: typeString = "class_block"; break;
                case Type.RaffleBlock: typeString = "raffle_block"; break;
                case Type.AuctionBlock: typeString = "auction_block"; break;
                case Type.ContactBlock: typeString = "contact_block"; break;
                case Type.SponsoredCampaignQRCode: typeString = "sponsored_campaign_qrcode"; break;
                case Type.SponsoredCampaignPoster: typeString = "sponsored_campaign_poster"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }
    }
}
