using System;
using ScanPay.Utility.Model;

namespace ScanPay.File.Model
{
    // One source policy for all channel and inventory image uploads.
    public static class ChannelImageSource
    {
        public static bool HasSource(string image, string imageUri) =>
            !string.IsNullOrWhiteSpace(image) || !string.IsNullOrWhiteSpace(imageUri);

        // Older clients send FileReader preview data URLs. Never fetch preview URLs.
        public static string NormalizeLocalImage(string image)
        {
            if (string.IsNullOrWhiteSpace(image)) return image;
            var value = image.Trim();
            if (!value.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) return image;
            var comma = value.IndexOf(',');
            if (comma < 0 || !value.StartsWith("data:image/", StringComparison.OrdinalIgnoreCase) ||
                !value.Substring(0, comma).EndsWith(";base64", StringComparison.OrdinalIgnoreCase))
                throw ResponseStatusException.ResponseStatusFactory.BadRequest("The selected image must contain base64 image data.");
            var data = value.Substring(comma + 1);
            if (string.IsNullOrWhiteSpace(data))
                throw ResponseStatusException.ResponseStatusFactory.BadRequest("The selected image is empty.");
            return data;
        }

        public static UploadImageRequest CreateRequest(string accountID, string type, string typeID, string image, string imageUri)
        {
            if (!HasSource(image, imageUri)) return null;
            // A newly selected local file replaces the previously generated image.
            if (!string.IsNullOrWhiteSpace(image))
                return new UploadImageRequest { AccountID = accountID, Type = type, TypeID = typeID, Image = NormalizeLocalImage(image), ImageUri = "" };
            if (!Uri.TryCreate(imageUri, UriKind.Absolute, out var uri) ||
                uri.Scheme != "s3" || string.IsNullOrWhiteSpace(uri.Host) || uri.AbsolutePath.Length <= 1)
                throw ResponseStatusException.ResponseStatusFactory.BadRequest("image_uri must identify an S3 image.");
            return new UploadImageRequest { AccountID = accountID, Type = type, TypeID = typeID, Image = "", ImageUri = imageUri };
        }
    }
}
