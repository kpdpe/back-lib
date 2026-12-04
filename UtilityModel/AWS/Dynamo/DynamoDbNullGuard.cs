using Amazon.Lambda.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.Utility.Model
{
    public static class DynamoDbNullGuard
    {

        private static readonly HashSet<string> OptionalStringIndexProperties = new()
        {
            "ProcessorToken",
            "PromoCode",
            "ChargeID",
            "PaymentIntentID",
            "OrderID",
            "XRefID",
            "SettlementID"
        };

        public static void NormalizeOptionalStringIndexes(object item, ILambdaContext? context = null)
        {
            if (item == null)
                return;

            foreach (var prop in item.GetType().GetProperties())
            {
                if (!OptionalStringIndexProperties.Contains(prop.Name))
                    continue;

                if (prop.PropertyType != typeof(string))
                    continue;

                if (!prop.CanRead || !prop.CanWrite)
                    continue;

                var value = prop.GetValue(item) as string;

                if (string.IsNullOrWhiteSpace(value))
                {
                    prop.SetValue(item, null);

                    context?.Logger.LogLine(
                        $"[DynamoDbNullGuard] Cleared optional GSI property {item.GetType().Name}.{prop.Name}");
                }
                else
                {
                    prop.SetValue(item, value.Trim());
                }
            }
        }
    }
}
