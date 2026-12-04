using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public class QRCodeTypes
    {
        // 0-999: Scanpay internal use - 900=transaction
        // 1000-1999: Food and Services
        // 2000-2999: Offline Retails -- stores and groceries 
        // 3000-3999: Online Retails -- eCommerce 
        // 4000-4999: Bill -- billing bills and invoices
        // 5000-5999: Ticketing -- movie, show, amusement parks,..., etc 
        // 6000-6999: Giving and Donation -- Non-profit
        // 7000-7999: IoT -- Internet of Things (wifi enable devices/things: lockers, vending machines) 

        public enum Type
        {
            None = -1,
            Account = 0,
            SignIn = 1,
            DepositCash = 2,
            WithdrawCash = 3,
            RequestFund = 4,
            Transaction = 900,
            Receipt = 1000,
            AtTheTable = 1001,
            OfflineRetail = 2000,
            OnlineRetail = 3000,
            Store = 3001,
            Payment = 4000,
            Subscription = 4400,
            SubscriptionAddOn = 4401,
            Entertainment = 5000,
            Ticket = 5001,
            Raffle = 5002,
            Auction = 5003,
            SponsorshipPackage = 5004,
            Offering = 6000,
            Campaign = 6001,
            Donate = 6002,
            IoT = 7000,
            GiftCard = 8000,
            ReloadableCard = 9000,
            Pledge = 10000, 
            Class = 11000,
            Political = 20000,
        }

        public static Type StringToType(string typeString, ILambdaContext context)
        {
            Type codeType = 0;

            try
            {
                var attrValues = new Dictionary<string, AttributeValue>()
                {
                    { ":v_TypeName", new AttributeValue(typeString) }
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "QRCodeType",
                    IndexName = "TypeName-index",
                    KeyConditionExpression = "TypeName = :v_TypeName",
                    ExpressionAttributeValues = attrValues
                };

                IEnumerable<QRCodeTypeDb> qrcodeTypeItems = DbCRUD<QRCodeTypeDb>.Query(request, context);
                if (FormatValue.NotNull(qrcodeTypeItems))
                {
                    foreach (QRCodeTypeDb item in qrcodeTypeItems)
                    {
                        codeType = (Type)item.TypeID;
                        break;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"QRCodeTypes::StringToType", ex, context);
                throw;
            }
            return codeType;
        }

        public static string TypeToString(Type typeID, ILambdaContext context)
        {
            string typeString = DefaultValue.EMPTY_STRING;

            QRCodeTypeDb dbItem = DbCRUD<QRCodeTypeDb>.Read((long)typeID, context);

            if (FormatValue.NotNull(dbItem))
            {
                typeString = dbItem.TypeName;
            }

            return typeString;
        }
    }
}
