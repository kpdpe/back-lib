using Amazon.Lambda.Core;
using Amazon.Runtime.Internal.Util;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Queue.Model
{
    public class UpdateCacheDataQueue
    {
        public static async Task AddUpdateDataAsync(string id, CacheDataType.Type dataType, ILambdaContext context)
        {
            UpdateCacheDataPayloadData data = new UpdateCacheDataPayloadData()
            {
                ID = id,
                DataType = CacheDataType.TypeToString(dataType),
            };

            QueuePayload payload = new QueuePayload()
            {
                AppName = AWSBaseClass.GetAliasApp(context),
                Runway = AWSBaseClass.GetAlias(context),
                QueueName = QueueName.NameToString(QueueName.Name.UpdateCacheData),
                Data = JsonConvert.SerializeObject(data),
                Type = PayloadType.TypeToString(PayloadType.Type.UpdateCache)
        };

            await QueueHandling.PutOnQueueAsync(QueueName.Name.UpdateCacheData, payload, context);
        }
    }
}
