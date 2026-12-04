using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class TaskRegistry
    {
        public static readonly Dictionary<
            string,
            Func<ITaskHandler>>
            Handlers =
                new()
                {
                    [TaskType.SendCampaignEmail] =
                        () => new CampaignEmailTaskHandler(),

                    [TaskType.CreateFacebookPost] =
                        () => new FacebookPostTaskHandler(),

                    [TaskType.UpdateCampaignProgress] =
                        () => new CampaignProgressTaskHandler()
                };
    }
}
