using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace ScanPay.QRCode.Model
{
    public class MakeQRCodeRequest: QRCodeRequest
    {
        public MakeQRCodeRequest(QRCodeTypes.Type typeID, ILambdaContext context, int width = 100, int height = 100, string hexRGB="#000000", string countryCode="US")
        {
            Width = width;
            Height = height;
            Data = " ";
            Type = QRCodeTypes.TypeToString(typeID, context);
            HexColor = hexRGB;
            CountryCode = countryCode;
        }

        public string ToDataString(ILambdaContext context)
        {
            string dataString = QRCodeID;
            QRCodeTypes.Type typeID = QRCodeTypes.Type.Account;
            if (QRCodeTypes.StringToType(Type, context) == typeID)
            {
                dataString = string.Format("{0}:{1}", typeID, QRCodeID);
            }

            return dataString;
        }

        [JsonProperty("country_code")]
        public string CountryCode { get; set; } = "US";

        [JsonProperty("low_resolution")]
        public bool LowResolution { get; set; } = false;

        [JsonProperty("qrcode_id")]
        public string QRCodeID { get; set; } = FormatValue.NewID();

        [JsonProperty("source_reference_id")]
        public string SourceReferenceID { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("source_reference_type")]
        public string SourceReferenceType { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("data")]
        public string Data { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("type")]
        public string Type { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("show_logo")]
        public bool ShowLogo { get; set; } = true;
    }
}
