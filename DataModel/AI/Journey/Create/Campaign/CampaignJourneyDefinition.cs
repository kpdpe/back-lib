using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class CampaignJourneyDefinition
    {
        public static readonly List<string> RequiredParameters = new()
    {
        JourneyParameter.FundraisingPurpose,
        JourneyParameter.GoalAmount,
        JourneyParameter.Deadline,
        JourneyParameter.Audience,
        JourneyParameter.GivingModel
    };
    }
}
