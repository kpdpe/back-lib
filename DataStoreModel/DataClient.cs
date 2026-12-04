using Amazon;
using Amazon.Athena;
using Amazon.Lambda.Core;
using Amazon.Runtime;
using Amazon.S3;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataStoreModel.Model
{
    public abstract class DataClient
    {
        protected ILambdaContext _context = null;

        protected DataClient(ILambdaContext context)
        {
            _context = context;
        }

        public abstract string GetClientType();

        public bool IsAthena
        {
            get
            {
                string clientType = GetClientType();
                return DataSourceType.StringToType(clientType) == DataSourceType.Type.Athena;
            }
        }

        public bool IsMySql
        {
            get
            {
                string clientType = GetClientType();
                return DataSourceType.StringToType(clientType) == DataSourceType.Type.MySql;
            }
        }

        public bool IsPostgres
        {
            get
            {
                string clientType = GetClientType();
                return DataSourceType.StringToType(clientType) == DataSourceType.Type.Postgres;
            }
        }
    }

    public abstract class QueryClient: DataClient
    {
        protected string _region = "";
        protected string _accessKey = "";
        protected string _accessSecret = "";
        protected string _database = "";
        protected string _outputLocation = "";

        protected QueryClient(ILambdaContext context)
            : base(context)
        {
        }

        public QueryClient(string region, string accessKey, string accessSecret, string database, string outputLocation, ILambdaContext context)
            : base(context) 
        {
            _region = region;
            _accessKey = accessKey;
            _accessSecret = accessSecret;
            _database = database;
            _outputLocation = outputLocation;
        }

        public AWSCredentials GetAWSCredentials()
        {
            return new BasicAWSCredentials(_accessKey, _accessSecret);
        }

        public RegionEndpoint GetRegionEndpoint()
        {
            if (FormatValue.EmptyValue(_region))
            {
                _region = "us-east-1";
            }

            return RegionEndpoint.GetBySystemName(_region);
        }

        public string OutputLocation { get; set; } = "";

        public string Database { get; set; } = "";
    }

    public abstract class RDSClient: DataClient
    {
        protected string _host = "";
        protected string _username = "";
        protected string _password = "";
        protected string _database = "";
        protected long _port = 0;

        protected RDSClient(ILambdaContext context)
            : base (context) 
        {
        }

        public RDSClient(string host, string username, string password, string database, long port, ILambdaContext context)
            : base(context)
        {
            _host = host;
            _username = username;
            _password = password;
            _database = database;
            _port = port;
        }

        public async Task<string> GetConnectionStringAsync() 
        {
            return $"Host={_host};Username={_username};Password={await DataOperation.DecryptDataAsync(_password, "", _context)};Database={_database};Port={_port}";
        }
    }
}
