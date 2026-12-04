using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{

    public class FeeTypeItem: BaseLambdaClass
    {
        protected string _feeType = "";

        // force explicit constructure 
        protected FeeTypeItem() 
        { 
        }

        public FeeTypeItem(string feeType, ILambdaContext context) 
            : base(context)
        { 
            _feeType = feeType;
       
            // need to get it from application settings
            //LoadFeeTable(feeType);
        }

#if false
        protected void LoadFeeTable(string feeType)
        {
            FeeTableDb dbFeeTypeItem = GetFromDb(feeType);
            if (FormatValue.NotNull(dbFeeTypeItem))
            {
                if (FormatValue.NotEmptyValue(dbFeeTypeItem.CostStructure))
                {
                    CostStructure = JsonConvert.DeserializeObject<CostStructure>(dbFeeTypeItem.CostStructure);
                }

                if (FormatValue.NotEmptyValue(dbFeeTypeItem.FeeStructure))
                {
                    FeeStructure = JsonConvert.DeserializeObject<FeeStructure>(dbFeeTypeItem.FeeStructure);
                }

                ID = dbFeeTypeItem.FeeTableID;

                LastUpdate = dbFeeTypeItem.UpdateDate;
            }
        }

        protected FeeTableDb GetFromDb(string feeType)
        {
            FeeTableDb dbFeeTypeItem = null;
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_FeeType", new AttributeValue(feeType));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "FeeTable",
                    IndexName = "FeeType-index",
                    KeyConditionExpression = "FeeType = :v_FeeType",
                    ExpressionAttributeValues = attrValues
                };

                IEnumerable<FeeTableDb> dbFeeTables = DbCRUD<FeeTableDb>.Query(request, _context);
                if (FormatValue.NotNull(dbFeeTables))
                {
                    foreach (FeeTableDb dbFeeTable in dbFeeTables)
                    {
                        dbFeeTypeItem = dbFeeTable;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                LogErrorAndThrow("DataModel::GetFromDb", ex.Message);
            }

            return dbFeeTypeItem;
        }
#endif

        public CostStructure CostStructure { get; set; } = new CostStructure();

        public FeeStructure FeeStructure { get; set; } = new FeeStructure();

        public DateTime LastUpdate { get; set; } = DefaultValue.UtcNow();

        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

    }
}
