using System;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.DataModel.Model
{
    public class PlatformContentTemplate
    {
        public enum Template
        {
            NA = -1,
            Welcome = 0,
            FundSettled = 1,
            ExpiringCard = 2,
            GiftCardSent = 3,
            GiftCardReceived = 4,
            ReloadableCardPurchased = 5,
            ReloadableCardLoaded = 6
        }

        public static Template NameToTemplate(string name)
        {
            Template template = Template.NA;

            switch (name)
            {
                case "na": template = Template.NA; break;
                case "welcome_to_scanpay.html": template = Template.Welcome; break;
                case "fund_settled.html": template = Template.FundSettled; break;
                case "expiring_card.html": template = Template.ExpiringCard; break;
                case "giftcard_sent.html": template = Template.GiftCardSent; break;
                case "giftcard_received.html": template = Template.GiftCardReceived; break;
                case "reloadablecard_purchased.html": template = Template.ReloadableCardPurchased; break;
                case "reloadablecard_loaded.html": template = Template.ReloadableCardLoaded; break;
                default: template = Template.NA; break;
            }

            return template;
        }

        public static string TemplateToName(PlatformContentTemplate.Template template)
        {
            string name = "na";

            switch (template)
            {
                case Template.NA: name = "na"; break;
                case Template.Welcome: name = "welcome_to_scanpay.html"; break;
                case Template.FundSettled: name = "fund_settled.html"; break;
                case Template.ExpiringCard: name = "expiring_card.html"; break;
                case Template.GiftCardReceived: name = "giftcard_received.html"; break;
                case Template.GiftCardSent: name = "giftcard_sent.html"; break;
                case Template.ReloadableCardPurchased: name = "reloadablecard_purchased.html"; break;
                case Template.ReloadableCardLoaded: name = "reloadablecard_loaded.html"; break;
                default: name = "na"; break;
            }

            return name;
        }
    }
}
