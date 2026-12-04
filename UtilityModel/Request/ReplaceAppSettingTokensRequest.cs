using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace ScanPay.Utility.Model
{
    public class AppSettingToken
    {
        public static string ATHENA_REGION_URL = "[ATHENA_REGION_URL]";
        public static string ATHENA_ACCESS_KEY = "[ATHENA_ACCESS_KEY]";
        public static string ATHENA_ACCESS_SECRET = "[ATHENA_ACCESS_SECRET]";
        public static string ATHENA_DB_PATH = "[ATHENA_DB_PATH]";
        public static string ATHENA_DATABASE = "[ATHENA_DATABASE]";

        public static string COGNITO_POOLID = "[COGNITO_POOLID]";
        public static string COGNITO_POOLARN = "[COGNITO_POOLARN]";
        public static string COGNITO_APPID = "[COGNITO_APPID]";
        public static string COGNITO_APPSECRET = "[COGNITO_APPSECRET]";
        public static string COGNITO_WEB_APPID = "[COGNITO_WEB_APPID]";
        public static string COGNITO_WEB_APPSECRET = "[COGNITO_WEB_APPSECRET]";
        public static string COGNITO_FACEBOOK_POOLID = "[COGNITO_FACEBOOK_POOLID]";
        public static string COGNITO_FACEBOOK_APPID = "[COGNITO_FACEBOOK_APPID]";
        public static string COGNITO_FACEBOOK_APPSECRET = "[COGNITO_FACEBOOK_APPSECRET]";
        public static string COGNITO_GOOGLE_POOLID = "[COGNITO_GOOGLE_POOLID]";
        public static string COGNITO_GOOGLE_APPID = "[COGNITO_GOOGLE_APPID]";
        public static string COGNITO_GOOGLE_APPSECRET = "[COGNITO_GOOGLE_APPSECRET]";
        public static string COGNITO_CUSTOM_DOMAIN = "[COGNITO_CUSTOM_DOMAIN]";

        public static string API_WALLET = "[API_WALLET]";
        public static string API_WEBHOOK = "[API_WEBHOOK]";
        public static string API_UTILITY = "[API_UTILITY]";
        public static string API_FUNDING = "[API_FUNDING]";
        public static string API_PAYMENT = "[API_PAYMENT]";
        public static string API_DASHBOARD = "[API_DASHBOARD]";
        public static string API_ACCOUNT = "[API_ACCOUNT]";
        public static string API_GIVE = "[API_GIVE]";
        public static string API_QRCODE = "[API_QRCODE]";
        public static string API_MERCHANT = "[API_MERCHANT]";
        public static string API_RECEIPT = "[API_RECEIPT]";

        public static string REGION = "[REGION]";
        public static string ACCOUNT_NUMBER = "[ACCOUNT_NUMBER]";
    }

    public class ReplaceAppSettingTokensRequest : LambdaRequest
    {
        [JsonProperty("app_name")]
        public string AppName { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("environment")]
        public string Environment { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("token_value_pairs")]
        public Hashtable TokenValues { get; set; } = new Hashtable();
    }
}
