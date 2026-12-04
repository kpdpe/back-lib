using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.File.Model
{
    public class FileAttributes
    {
        public string Url { get; set; } = DefaultValue.EMPTY_STRING;

        // uri - s3://
        public string Uri { get; set; } = DefaultValue.EMPTY_STRING;

        public string Bucket { get; set; } = DefaultValue.EMPTY_STRING;

        public string Key { get; set; } = DefaultValue.EMPTY_STRING;

        public string Type { get; set; } = FileTypes.TypeToString(FileTypes.Type.NA);

        // size in kb
        public long Size { get; set; } = 0;
    }
    public class DocumentAttributes : FileAttributes
    {
        public string DocumentID { get; set; } = DefaultValue.EMPTY_STRING;
       
        public string Content { get; set; } = DefaultValue.EMPTY_STRING;

        public byte[] ContentBytes { get; set; } = null;

        public string ContentType { get; set; } = DefaultValue.EMPTY_STRING;

    }

    public class ImageFileAttributes : FileAttributes
    {
        public string ImageID { get; set; } = DefaultValue.EMPTY_STRING;
        public string ImageTypeID { get; set; } = DefaultValue.EMPTY_STRING;
    }
}
