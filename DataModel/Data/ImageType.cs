using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class ImageType
    {
        public enum Type
        {
            NA = -1,
            Card = 0,
            Profile = 1,
            QRCode = 2,
            Receipt = 3,
            Menu = 4,
            Project = 5,
            Display = 6,
            Logo = 7,
            QRCodeLogo = 8,
            Bank = 9,
            Btc = 10,
            Campaign = 11,
            Organization = 12,
            Poster = 13,
            Bulletin = 14,
            StoreFront = 15,
            StoreFrontItem = 16,
            TicketEvent = 17,
            Ticket = 18,
            RaffleEvent = 19,
            AuctionEvent = 20,
            RafflePrize = 21,
            AuctionItem = 22,
            eSignature = 23,
            RaffleQRCode = 24,
            AuctionQRCode = 25,
            EventQRCode = 26,
            StoreQRCode = 27,
            AuctionItemQRCode = 28,
            Flyer = 29,
            TOTP = 30,
            Class = 31,
            ClassQRCode = 32,
            Community = 33,
            TeamQRCode = 34,
            TeamMemberQRCode = 35,
            ContactQRCode = 37,
            Team = 36,
            DeterminationLetter = 38,
            MemberProfile = 39,
            BioImage = 40,
            SponsoredCampaign = 42,
            EventType = 41,
            SponsorshipPackage = 43,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "profile": type = Type.Profile; break;
                case "qrcode": type = Type.QRCode; break;
                case "receipt": type = Type.Receipt; break;
                case "menu": type = Type.Menu; break;
                case "project": type = Type.Project; break;
                case "display": type = Type.Display; break;
                case "logo": type = Type.Logo; break;
                case "card": type = Type.Card; break;
                case "qrcode_logo": type = Type.QRCodeLogo; break;
                case "bank": type = Type.Bank; break;
                case "btc": type = Type.Btc; break;
                case "campaign": type = Type.Campaign; break;
                case "organization": type = Type.Organization; break;
                case "poster": type = Type.Poster; break;
                case "bulletin": type = Type.Bulletin; break;
                case "storefront": type = Type.StoreFront; break;
                case "storefront_item": type = Type.StoreFrontItem; break;
                case "ticketevent": type = Type.TicketEvent; break;
                case "raffleevent": type = Type.RaffleEvent; break;
                case "auctionevent": type = Type.AuctionEvent; break;
                case "ticket": type = Type.Ticket; break;
                case "raffle_prize": type = Type.RafflePrize; break;
                case "auction_item": type = Type.AuctionItem; break;
                case "email_signature": type = Type.eSignature; break;
                case "raffle-qrcode": type = Type.RaffleQRCode; break;
                case "store-qrcode": type = Type.StoreQRCode; break;
                case "class-qrcode": type = Type.ClassQRCode; break;
                case "team-qrcode": type = Type.TeamQRCode; break;
                case "team": type = Type.Team; break;
                case "auction-qrcode": type = Type.AuctionQRCode; break;
                case "auction-item-qrcode": type = Type.AuctionItemQRCode; break;
                case "event-qrcode": type = Type.EventQRCode; break;
                case "flyer": type = Type.Flyer; break;
                case "totp": type = Type.TOTP; break;
                case "class": type = Type.Class; break;
                case "community": type = Type.Community; break;
                case "contact-qrcode": type = Type.ContactQRCode; break;
                case "determination-letter": type = Type.DeterminationLetter; break;
                case "member-profile": type = Type.MemberProfile; break;
                case "bioimage": type = Type.BioImage; break;
                case "sponsored-campaign": type = Type.SponsoredCampaign; break;
                case "event-type": type = Type.EventType; break;
                case "sponsorship-package": type = Type.SponsorshipPackage; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Profile: typeString = "profile"; break;
                case Type.QRCode: typeString = "qrcode"; break;
                case Type.Receipt: typeString = "receipt"; break;
                case Type.Menu: typeString = "menu"; break;
                case Type.Project: typeString = "project"; break;
                case Type.Display: typeString = "display"; break;
                case Type.Card: typeString = "card"; break;
                case Type.Logo: typeString = "logo"; break;
                case Type.QRCodeLogo: typeString = "qrcode_logo"; break;
                case Type.Bank: typeString = "bank"; break;
                case Type.Btc: typeString = "btc"; break;
                case Type.Campaign: typeString = "campaign"; break;
                case Type.Organization: typeString = "organization"; break;
                case Type.Poster: typeString = "poster"; break;
                case Type.Bulletin: typeString = "bulletin"; break;
                case Type.StoreFront: typeString = "storefront"; break;
                case Type.StoreFrontItem: typeString = "storefront_item"; break;
                case Type.TicketEvent: typeString = "ticketevent"; break;
                case Type.RaffleEvent: typeString = "raffleevent"; break;
                case Type.AuctionEvent: typeString = "auctionevent"; break;
                case Type.Ticket: typeString = "ticket"; break;
                case Type.RafflePrize: typeString = "raffle_prize"; break;
                case Type.AuctionItem: typeString = "auction_item"; break;
                case Type.eSignature: typeString = "email_signature"; break;
                case Type.RaffleQRCode: typeString = "raffle-qrcode"; break;
                case Type.StoreQRCode: typeString = "store-qrcode"; break;
                case Type.ClassQRCode: typeString = "class-qrcode"; break;
                case Type.TeamQRCode: typeString = "team-qrcode"; break;
                case Type.Team: typeString = "team"; break;
                case Type.AuctionQRCode: typeString = "auction-qrcode"; break;
                case Type.AuctionItemQRCode: typeString = "auction-item-qrcode"; break;
                case Type.EventQRCode: typeString = "event-qrcode"; break;
                case Type.Flyer: typeString = "flyer"; break;
                case Type.TOTP: typeString = "totp"; break;
                case Type.Class: typeString = "class"; break;
                case Type.Community: typeString = "community"; break;
                case Type.ContactQRCode: typeString = "contact-qrcode"; break;
                case Type.DeterminationLetter: typeString = "determination-letter"; break;
                case Type.MemberProfile: typeString = "member-profile"; break;
                case Type.BioImage: typeString = "bioimage"; break;
                case Type.SponsoredCampaign: typeString = "sponsored-campaign"; break;
                case Type.EventType: typeString = "event-type"; break;
                case Type.SponsorshipPackage: typeString = "sponsorship-package"; break;

                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static string TypeToFriendlyString(Type type)
        {
            string typeString = "NA";

            switch (type)
            {
                case Type.Profile: typeString = "Profile"; break;
                case Type.QRCode: typeString = "QR Code"; break;
                case Type.Receipt: typeString = "Receipt"; break;
                case Type.Menu: typeString = "Menu"; break;
                case Type.Project: typeString = "Project"; break;
                case Type.Display: typeString = "Display"; break;
                case Type.Card: typeString = "Card"; break;
                case Type.Logo: typeString = "Logo"; break;
                case Type.QRCodeLogo: typeString = "QRCode Logo"; break;
                case Type.Bank: typeString = "Bank"; break;
                case Type.Btc: typeString = "BTC"; break;
                case Type.Campaign: typeString = "Campaign"; break;
                case Type.Organization: typeString = "Organization"; break;
                case Type.Poster: typeString = "Poster"; break;
                case Type.StoreFront: typeString = "Storefront"; break;
                case Type.StoreFrontItem: typeString = "Storefront Item"; break;
                case Type.TicketEvent: typeString = "Ticket Event"; break;
                case Type.RaffleEvent: typeString = "Raffle Event"; break;
                case Type.AuctionEvent: typeString = "Auction Event"; break;
                case Type.Ticket: typeString = "Ticket"; break;
                case Type.RafflePrize: typeString = "Raffle Prize"; break;
                case Type.AuctionItem: typeString = "Auction Item"; break;
                case Type.eSignature: typeString = "Email Signature"; break;
                case Type.Flyer: typeString = "Email Flyer"; break;
                case Type.TOTP: typeString = "TOTP"; break;
                case Type.Class: typeString = "Class"; break;
                case Type.Community: typeString = "Community"; break;
                default: typeString = "NA"; break;
            }

            return typeString;
        }
    }
}
