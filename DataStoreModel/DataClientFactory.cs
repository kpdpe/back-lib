using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataStoreModel.Model
{
    public class DataClientFactory
    {
        public static async Task<DataClient> GetClientAsync(string dataSourceType, ILambdaContext context)
        {
            DataClient client = null;

            // is a datasource
            List<DataSourceSetting> dataSourceSettings = await AppConfigSettings.GetDataSourceSettingsAsync(context);
            foreach (DataSourceSetting dataSourceSetting in dataSourceSettings)
            {
                if (FormatValue.IsEqual(dataSourceType, dataSourceSetting.Name))
                {
                    switch (DataSourceType.StringToType(dataSourceType))
                    {
                        case DataSourceType.Type.Athena:
                            client = new AthenaClient(dataSourceSetting.Region, dataSourceSetting.AccessKey, dataSourceSetting.AccessSecret, dataSourceSetting.Database, dataSourceSetting.OutputLocation, context);
                            break;

                        default:
                            client = null;
                            break;
                    }
                }
            }

            // not a datasource - is it a relational datasource
            if (FormatValue.IsNull(client))
            {
                List<RelationalDataSourceSetting> relationalDataSourceSettings = AppConfigSettings.GetRelationalDataSourceSettings(context);
                foreach (RelationalDataSourceSetting dataSourceSetting in relationalDataSourceSettings)
                {
                    if (FormatValue.IsEqual(dataSourceType, dataSourceSetting.Name))
                    {
                        switch (DataSourceType.StringToType(dataSourceType))
                        {

                            case DataSourceType.Type.MySql:
                                client = new MySQLClient(dataSourceSetting.Host, dataSourceSetting.Username, dataSourceSetting.Password, dataSourceSetting.Database, dataSourceSetting.Port, context);
                                break;

                            case DataSourceType.Type.Postgres:
                                client = new PostgresClient(dataSourceSetting.Host, dataSourceSetting.Username, dataSourceSetting.Password, dataSourceSetting.Database, dataSourceSetting.Port, context);
                                break;

                            default:
                                client = null;
                                break;
                        }
                    }
                }
            }

            return client;
        }        
    }
}
