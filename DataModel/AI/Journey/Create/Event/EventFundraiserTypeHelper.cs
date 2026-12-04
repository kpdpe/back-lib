using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class EventFundraiserTypeHelper
    {
        public static bool
            SupportsTicketing(
                EventFundraiserType type)
        {
            return type switch
            {
                EventFundraiserType.Gala => true,
                EventFundraiserType.GolfTournament => true,
                EventFundraiserType.BenefitDinner => true,
                EventFundraiserType.Concert => true,
                EventFundraiserType.CasinoNight => true,
                EventFundraiserType.WineTasting => true,
                EventFundraiserType.FashionShow => true,
                _ => false
            };
        }

        public static bool
            SupportsSponsors(
                EventFundraiserType type)
        {
            return type switch
            {
                EventFundraiserType.GolfTournament => true,
                EventFundraiserType.Gala => true,
                EventFundraiserType.BenefitDinner => true,
                EventFundraiserType.RunWalk5K => true,
                EventFundraiserType.Walkathon => true,
                EventFundraiserType.Concert => true,
                _ => false
            };
        }

        public static bool
            SupportsAuction(
                EventFundraiserType type)
        {
            return type switch
            {
                EventFundraiserType.Gala => true,
                EventFundraiserType.AuctionEvent => true,
                EventFundraiserType.BenefitDinner => true,
                _ => false
            };
        }

        public static bool
            SupportsRaffle(
                EventFundraiserType type)
        {
            return type switch
            {
                EventFundraiserType.Gala => true,
                EventFundraiserType.GolfTournament => true,
                EventFundraiserType.Festival => true,
                EventFundraiserType.Carnival => true,
                _ => false
            };
        }
    }
}
