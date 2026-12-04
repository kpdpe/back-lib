using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.File.Model
{
    public class FileTypes
    {
        public enum Type
        {
            NA = -1,
            Text = 1,
            Json = 2,
            Pdf = 3,
            PngImage = 4,
            JpgImage = 5,
            BmpImage = 6,
            GifImage = 7,
            Html = 8,
            Csv = 9,
            JpegImage = 10,
        }

        public static Type StringToType(string typeString)
        {
            Type type = Type.NA;

            string lowerCase = FormatValue.Replace(typeString.ToLower().Trim(), ' ', '_');
            switch (lowerCase)
            {
                case "txt": type = Type.Text; break;
                case "json": type = Type.Json; break;
                case "pdf": type = Type.Pdf; break;
                case "png": type = Type.PngImage; break;
                case "jpg": type = Type.JpgImage; break;
                case "bmp": type = Type.BmpImage; break;
                case "gif": type = Type.GifImage; break;
                case "html": type = Type.Html; break;
                case "csv": type = Type.Csv; break;
                case "jpeg": type = Type.JpegImage; break;
                default: type = Type.NA; break;
            }

            return type;
        }

        public static string TypeToString(Type type)
        {
            string typeString = "na";

            switch (type)
            {
                case Type.Text: typeString = "txt"; break;
                case Type.Json: typeString = "json"; break;
                case Type.Pdf: typeString = "pdf"; break;
                case Type.PngImage: typeString = "png"; break;
                case Type.JpgImage: typeString = "jpg"; break;
                case Type.BmpImage: typeString = "bmp"; break;
                case Type.GifImage: typeString = "gif"; break;
                case Type.Html: typeString = "html"; break;
                case Type.Csv: typeString = "csv"; break;
                case Type.JpegImage: typeString = "jpeg"; break;
                default: typeString = "na"; break;
            }

            return typeString;
        }

        public static bool IsHtmlFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.Html));
        }

        public static bool IsJsonFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.Json));
        }

        public static bool IsTextFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.Text));
        }

        public static bool IsPdfFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.Pdf));
        }

        public static bool IsJpgFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.JpgImage));
        }

        public static bool IsBmpFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.BmpImage));
        }

        public static bool IsGifFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.GifImage));
        }

        public static bool IsCsvFile(string filePath)
        {
            string ext = FormatValue.GetFileExtension(filePath);

            return FormatValue.IsEqual(ext.ToLower().Trim(), TypeToString(Type.Csv));
        }
    }
}
