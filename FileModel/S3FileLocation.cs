using Amazon.Lambda.Core;
using Amazon.S3;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.File.Model
{
    public abstract class S3FileLocation : S3CloudStorage
    {
        protected string _accountID = "";
        protected string _fileName = "";
        protected string _fileType = "";
        protected string _folder = "";

        public static readonly string DEFAULT_AI_ASSETS_BUCKET = "gany-content-145505076425";
        public static readonly string DEFAULT_AI_ASSETS_IMAGES_KEY = "00000000-0000-0000-0000-000000000000/ai-assets/images/{0}";

        public static readonly string DEFAULT_CAMPAIGN_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/campaign/default_campaign_image.png";
        public static readonly string DEFAULT_AUCTION_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/auction/default_auction_image.png";
        public static readonly string DEFAULT_EVENT_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/event/default_event_image.png";
        public static readonly string DEFAULT_RAFFLE_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/raffle/default_raffle_image.png";
        public static readonly string DEFAULT_STORE_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/shop/default_shop_image.png";
        public static readonly string DEFAULT_CLASS_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/class/default_class_image.png";
        public static readonly string DEFAULT_COMMUNITY_IMAGE = "https://gany-content-145505076425.s3.us-east-1.amazonaws.com/00000000-0000-0000-0000-000000000000/image/community/default_community.png";
        public static readonly string DEFAULT_TEAM_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/team/default_team_image.png";
        public static readonly string DEFAULT_TEAM_MEMBER_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/profile/default-profile.png";
        public static readonly string DEFAULT_SPONSOR_IMAGE = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/sponsor/default_sponsor_image.png";

        public S3FileLocation(string accountID, ILambdaContext context)
            : base(context)
        {
            _accountID = accountID;
        }

        public S3FileLocation(ILambdaContext context)
            : base(context)
        {
        }

        public string FileName { get { return _fileName; } set { _fileName = value; } }

        public string FileType { get { return _fileType; } set { _fileType = value; } }

        public string Folder { get { return _folder; } set { _folder = value; } }

        public async Task<bool> FileExistsAsync()
        {
            return await S3CloudStorage.FileExistsAsync(GetBucket(), GetKey(), _context);
        }

        public virtual string GetBucket()
        {
            return S3CloudStorage.GetContentBucket(_context);
        }

        public virtual string GetUrl()
        {
            return S3CloudStorage.FormatObjectUrl(GetBucket(), GetKey());
        }

        public abstract string GetKey();

        public abstract string GetFilename();
    }

    public class ProfileImageLocation : S3FileLocation
    {
        public ProfileImageLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _accountID, ImageType.TypeToString(ImageType.Type.Profile), Folder, GetFilename());
        }
    }

    public class BioImageLocation : S3FileLocation
    {
        public BioImageLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _accountID, ImageType.TypeToString(ImageType.Type.BioImage), Folder, GetFilename());
        }
    }


    public class ProfileImagesLocation : S3FileLocation
    {
        protected string _email = "";

        public ProfileImagesLocation(string accountID, string email, ILambdaContext context)
            : base(accountID, context)
        {
            // since email is a required -- use it to differentiate different CareOf 
            _email = email;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            if(FormatValue.EmptyValue(_email))
            {
                throw ResponseStatusFactory.BadRequest($"ProfileImagesLocation encountered error.  Email cannot be empty!");
            }

            string[] emailSubstrings = _email.Split('@');
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{emailSubstrings[0]}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _accountID, ImageType.TypeToString(ImageType.Type.Profile), Folder, GetFilename());
        }
    }

    public class CampaignImageLocation : S3FileLocation
    {
        protected string _qrcodeID = "";

        public CampaignImageLocation(string accountID, string qrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _qrcodeID = qrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_qrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _qrcodeID, ImageType.TypeToString(ImageType.Type.Campaign), Folder, GetFilename());
        }
    }

    public class QRCodeImageLocation : S3FileLocation
    {
        protected string _qrcodeID = "";

        public QRCodeImageLocation(string accountID, string qrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _qrcodeID = qrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_qrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _qrcodeID, ImageType.TypeToString(ImageType.Type.QRCode), Folder, GetFilename());
        }
    }

    public class ContactQRCodeImageLocation : S3FileLocation
    {
        protected string _conatactQrcodeID = "";

        public ContactQRCodeImageLocation(string accountID, string contactQrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _conatactQrcodeID = contactQrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_conatactQrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _conatactQrcodeID, ImageType.TypeToString(ImageType.Type.QRCode), Folder, GetFilename());
        }
    }


    public class PosterFileLocation : S3FileLocation
    {
        protected string _qrcodeID = "";

        public PosterFileLocation(string accountID, string qrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _qrcodeID = qrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.Pdf);
            Folder = "document";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_qrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _qrcodeID, ImageType.TypeToString(ImageType.Type.Poster), Folder, GetFilename());
        }
    }

    public class PosterHtmlFileLocation : S3FileLocation
    {
        protected string _qrcodeID = "";

        public PosterHtmlFileLocation(string accountID, string qrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _qrcodeID = qrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.Html);
            Folder = "document";
        }
        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_qrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _qrcodeID, ImageType.TypeToString(ImageType.Type.Poster), Folder, GetFilename());
        }

        public override string GetBucket()
        {
            return $"{S3CloudStorage.GetContentBucket(_context)}-{FileTypes.TypeToString(FileTypes.Type.Html)}";
        }
    }

    public class BulletinImageLocation : S3FileLocation
    {
        protected string _bulletinID = "";

        public BulletinImageLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            _bulletinID = FormatValue.NewID();

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_bulletinID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _bulletinID, ImageType.TypeToString(ImageType.Type.Bulletin), Folder, GetFilename());
        }
    }

    public class StoreImageLocation : S3FileLocation
    {
        protected string _storeID = "";

        public StoreImageLocation(string accountID, string storeID, ILambdaContext context)
            : base(accountID, context)
        {
            _storeID = storeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_storeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _storeID, ImageType.TypeToString(ImageType.Type.StoreFront), Folder, GetFilename());
        }
    }

    public class StoreItemImageLocation : S3FileLocation
    {
        protected string _storeID = "";
        protected string _storeItemID = "";

        public StoreItemImageLocation(string accountID, string storeItemID, ILambdaContext context)
            : base(accountID, context)
        {
            _storeItemID = storeItemID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_storeItemID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _storeItemID, ImageType.TypeToString(ImageType.Type.StoreFrontItem), Folder, GetFilename());
        }
    }

    public class SponsorQRCodeImageLocation : S3FileLocation
    {
        protected string _qrcodeID = "";

        public SponsorQRCodeImageLocation(string accountID, string qrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _qrcodeID = qrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}-{_qrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_accountID}-{_qrcodeID}", ImageType.TypeToString(ImageType.Type.QRCode), Folder, GetFilename());
        }
    }

    public class SponsorPosterFileLocation : S3FileLocation
    {
        protected string _qrcodeID = "";

        public SponsorPosterFileLocation(string accountID, string qrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _qrcodeID = qrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.Pdf);
            Folder = "document";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}-{_qrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_accountID}-{_qrcodeID}", ImageType.TypeToString(ImageType.Type.Poster), Folder, GetFilename());
        }
    }

    public class SponsorPosterHtmlFileLocation : S3FileLocation
    {
        protected string _qrcodeID = "";

        public SponsorPosterHtmlFileLocation(string accountID, string qrcodeID, ILambdaContext context)
            : base(accountID, context)
        {
            _qrcodeID = qrcodeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.Html);
            Folder = "document";
        }
        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}-{_qrcodeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_accountID}-{_qrcodeID}", ImageType.TypeToString(ImageType.Type.Poster), Folder, GetFilename());
        }

        public override string GetBucket()
        {
            return $"{S3CloudStorage.GetContentBucket(_context)}-{FileTypes.TypeToString(FileTypes.Type.Html)}";
        }
    }

    public class EventImageLocation : S3FileLocation
    {
        protected string _eventID = "";
        protected string _eventType = "";

        public EventImageLocation(string accountID, string eventID, string eventType, ILambdaContext context)
            : base(accountID, context)
        {
            _eventID = eventID;
            _eventType = eventType;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_eventID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _eventID, _eventType, Folder, GetFilename());
        }
    }

    public class RafflePrizeImageLocation : S3FileLocation
    {
        protected string _prizeID = "";

        public RafflePrizeImageLocation(string accountID, string prizeID, ILambdaContext context)
            : base(accountID, context)
        {
            _prizeID = prizeID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_prizeID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _prizeID, ImageType.TypeToString(ImageType.Type.RafflePrize), Folder, GetFilename());
        }
    }

    public class AuctionItemImageLocation : S3FileLocation
    {
        protected string _itemID = "";

        public AuctionItemImageLocation(string accountID, string itemID, ILambdaContext context)
            : base(accountID, context)
        {
            _itemID = itemID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_itemID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _itemID, ImageType.TypeToString(ImageType.Type.AuctionItem), Folder, GetFilename());
        }
    }

    public class TaxReceiptLocation : S3FileLocation
    {
        protected const string TAX_RECEIPTS = "tax-receipts";
        protected string _transactionID = "";

        public TaxReceiptLocation(string accountID, string transactionID, string transactionType, ILambdaContext context)
            : base(accountID, context)
        {
            _transactionID = transactionID;

            FileType = FileTypes.TypeToString(FileTypes.Type.Pdf);
            Folder = transactionType;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_transactionID}.{FileType}";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not - account_id is either payer email or an account_id
            string key = $"{TAX_RECEIPTS}/{Folder}/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{TAX_RECEIPTS}/{Folder}/{GetFilename()}";
            }

            return key;
        }
    }

    public class TaxReceiptHtmlFileLocation : S3FileLocation
    {
        protected const string TAX_RECEIPTS = "tax-receipts";
        protected string _transactionID = "";

        public TaxReceiptHtmlFileLocation(string accountID, string transactionID, string transactionType, ILambdaContext context)
            : base(accountID, context)
        {
            _transactionID = transactionID;

            FileType = FileTypes.TypeToString(FileTypes.Type.Html);
            Folder = transactionType;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_transactionID}.{FileType}";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{TAX_RECEIPTS}/{Folder}/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{TAX_RECEIPTS}/{Folder}/{GetFilename()}";
            }

            return key;
        }

        public override string GetBucket()
        {
            return $"{S3CloudStorage.GetContentBucket(_context)}-{FileTypes.TypeToString(FileTypes.Type.Html)}";
        }
    }

    public class TicketHtmlFileLocation : S3FileLocation
    {
        protected const string TICKET = "ticket";
        protected string _orderID = "";
        protected string _orderTicketID = "";

        public TicketHtmlFileLocation(string accountID, string orderTicketID, ILambdaContext context)
            : base(accountID, context)
        {
            _orderTicketID = orderTicketID;
            FileType = FileTypes.TypeToString(FileTypes.Type.Html);

            if (FormatValue.NotEmptyValue(orderTicketID))
            {
                string[] parts = orderTicketID.Split('_');
                string ticketID = parts[0];
                if (FormatValue.NotEmptyValue(ticketID))
                {
                    TicketOrderItemDb dbTicketOrderItem = DbCRUD<TicketOrderItemDb>.Read(ticketID, context);
                    if (FormatValue.NotNull(dbTicketOrderItem))
                    {
                        _orderID = dbTicketOrderItem.TicketOrderID;
                    }
                }
            }

            Folder = _orderID;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_orderTicketID}.{FileType}";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{TICKET}/{GetAlias(_context)}/{Folder}/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{TICKET}/{Folder}/{GetFilename()}";
            }

            return key;
        }

        public override string GetBucket()
        {
            return $"{S3CloudStorage.GetContentBucket(_context)}-{FileTypes.TypeToString(FileTypes.Type.Html)}";
        }
    }

    public class TicketFileLocation : S3FileLocation
    {
        protected const string TICKET = "ticket";

        protected string _orderID = "";
        protected string _orderTicketID = "";

        public TicketFileLocation(string accountID, string orderTicketID, ILambdaContext context)
            : base(accountID, context)
        {
            _orderTicketID = orderTicketID;
            FileType = FileTypes.TypeToString(FileTypes.Type.Pdf);

            if(FormatValue.NotEmptyValue(orderTicketID))
            {
                string[] parts = orderTicketID.Split('_');
                string ticketID = parts[0];
                if(FormatValue.NotEmptyValue(ticketID)) 
                {
                    TicketOrderItemDb dbTicketOrderItem = DbCRUD<TicketOrderItemDb>.Read(ticketID, context);
                    if (FormatValue.NotNull(dbTicketOrderItem)) 
                    {
                        _orderID = dbTicketOrderItem.TicketOrderID;
                    }
                }
            }

            Folder = _orderID;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_orderTicketID}.{FileType}";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{TICKET}/{GetAlias(_context)}/{Folder}/{GetFilename()}";
            
            if (FormatValue.NotEmptyValue(_accountID)) 
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{TICKET}/{Folder}/{GetFilename()}";
            }

            return key;
        }
    }

    public class ClassHtmlFileLocation : S3FileLocation
    {
        protected const string CLASS = "class";
        protected string _orderID = "";
        protected string _orderSignedupID = "";

        public ClassHtmlFileLocation(string accountID, string orderSignedupID, ILambdaContext context)
            : base(accountID, context)
        {
            _orderSignedupID = orderSignedupID;
            FileType = FileTypes.TypeToString(FileTypes.Type.Html);

            if (FormatValue.NotEmptyValue(orderSignedupID))
            {
                string[] parts = orderSignedupID.Split('_');
                string signupID = parts[0];
                if (FormatValue.NotEmptyValue(signupID))
                {
                    SignupOrderItemDb dbOrderItem = DbCRUD<SignupOrderItemDb>.Read(signupID, context);
                    if (FormatValue.NotNull(dbOrderItem))
                    {
                        _orderID = dbOrderItem.OrderID;
                    }
                }
            }

            Folder = _orderID;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_orderSignedupID}.{FileType}";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{CLASS}/{GetAlias(_context)}/{Folder}/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{CLASS}/{Folder}/{GetFilename()}";
            }

            return key;
        }

        public override string GetBucket()
        {
            return $"{S3CloudStorage.GetContentBucket(_context)}-{FileTypes.TypeToString(FileTypes.Type.Html)}";
        }
    }

    public class ClassFileLocation : S3FileLocation
    {
        protected const string CLASS = "class";

        protected string _orderID = "";
        protected string _orderSignedupID = "";

        public ClassFileLocation(string accountID, string orderSignedupID, ILambdaContext context)
            : base(accountID, context)
        {
            _orderSignedupID = orderSignedupID;
            FileType = FileTypes.TypeToString(FileTypes.Type.Pdf);

            if (FormatValue.NotEmptyValue(orderSignedupID))
            {
                string[] parts = orderSignedupID.Split('_');
                string signupID = parts[0];
                if (FormatValue.NotEmptyValue(signupID))
                {
                    SignupOrderItemDb dbOrderItem = DbCRUD<SignupOrderItemDb>.Read(signupID, context);
                    if (FormatValue.NotNull(dbOrderItem))
                    {
                        _orderID = dbOrderItem.OrderID;
                    }
                }
            }

            Folder = _orderID;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_orderSignedupID}.{FileType}";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{CLASS}/{GetAlias(_context)}/{Folder}/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{CLASS}/{Folder}/{GetFilename()}";
            }

            return key;
        }
    }

    public class DonorContactFileLocation : S3FileLocation
    {
        protected const string CRM = "crm";

        public DonorContactFileLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.Csv);
            Folder = "donor-contact";
        }

        public override string GetFilename()
        {
            return $"{FormatValue.Date(DateTime.UtcNow, "yyyy.MM.ddHHmm")}.{FileType}";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{CRM}/{Folder}/files/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{CRM}/{Folder}/files/{GetFilename()}";
            }

            return key;
        }
    }

    public class OrganizationImageLocation : S3FileLocation
    {
        public OrganizationImageLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _accountID, ImageType.TypeToString(ImageType.Type.Organization), Folder, GetFilename());
        }
    }

    public class LogoImageLocation : S3FileLocation
    {
        public LogoImageLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, _accountID, ImageType.TypeToString(ImageType.Type.Logo), Folder, GetFilename());
        }
    }

    public class ImportContactFile : S3FileLocation
    {
        protected string _activityID = "";

        public ImportContactFile(string accountID, string activityID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.Csv);
            Folder = "csv";
            _activityID = activityID;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_accountID}.{FileType}";
        }

        public override string GetKey()
        {
            return $"{_accountID}/crm/donor-contact/files/import/{_accountID}.csv";
        }
    }

    public class CRMSignatureLocation : S3FileLocation
    {
        protected string _emailAddressID = "";

        public CRMSignatureLocation(string accountID, string emailAddressID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
            _emailAddressID = emailAddressID;
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_emailAddressID}.{FileType}";
        }

        public override string GetKey()
        {
            return $"{_accountID}/crm/email/signatures/{_emailAddressID}.{FileType}";
        }
    }

    public class RaffleQRCodeImageLocation : S3FileLocation
    {
        protected string _eventID = "";

        public RaffleQRCodeImageLocation(string accountID, string eventID, ILambdaContext context)
            : base(accountID, context)
        {
            _eventID = eventID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_eventID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_eventID}", $"{ImageType.TypeToString(ImageType.Type.QRCode)}/raffle", Folder, GetFilename());
        }
    }

    public class EventQRCodeImageLocation : S3FileLocation
    {
        protected string _eventID = "";

        public EventQRCodeImageLocation(string accountID, string eventID, ILambdaContext context)
            : base(accountID, context)
        {
            _eventID = eventID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_eventID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_eventID}", $"{ImageType.TypeToString(ImageType.Type.QRCode)}/event", Folder, GetFilename());
        }
    }

    public class StoreQRCodeImageLocation : S3FileLocation
    {
        protected string _eventID = "";

        public StoreQRCodeImageLocation(string accountID, string eventID, ILambdaContext context)
            : base(accountID, context)
        {
            _eventID = eventID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_eventID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_eventID}", $"{ImageType.TypeToString(ImageType.Type.QRCode)}/store", Folder, GetFilename());
        }
    }

    public class AuctionQRCodeImageLocation : S3FileLocation
    {
        protected string _eventID = "";

        public AuctionQRCodeImageLocation(string accountID, string eventID, ILambdaContext context)
            : base(accountID, context)
        {
            _eventID = eventID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_eventID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_eventID}", $"{ImageType.TypeToString(ImageType.Type.QRCode)}/auction", Folder, GetFilename());
        }
    }

    public class AuctionItemQRCodeImageLocation : S3FileLocation
    {
        protected string _itemID = "";

        public AuctionItemQRCodeImageLocation(string accountID, string itemID, ILambdaContext context)
            : base(accountID, context)
        {
            _itemID = itemID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_itemID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_itemID}", $"{ImageType.TypeToString(ImageType.Type.QRCode)}/auction-item", Folder, GetFilename());
        }
    }

    public class FlyerImageLocation : S3FileLocation
    {
        protected string _emailTemplateID = "";

        public FlyerImageLocation(string accountID, string emailTemplateID, ILambdaContext context)
            : base(accountID, context)
        {
            _emailTemplateID = emailTemplateID;

            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return FormatValue.NotEmptyValue(FileName) ? FileName : $"{_emailTemplateID}.{FileType}";
        }

        public override string GetKey()
        {
            return S3CloudStorage.FormatFileKey(_accountID, $"{_emailTemplateID}", "flyer", Folder, GetFilename());
        }
    }

    public class TOTPQRCodeLocation : S3FileLocation
    {
        public TOTPQRCodeLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
        }

        public override string GetFilename()
        {
            return $"TOTP.{FileType}";
        }

        public override string GetKey()
        {
            return $"{_accountID}/{Folder}/qrcode/{GetFilename()}";
        }
    }

    public class DeterminationLetterLocation : S3FileLocation
    {
        public DeterminationLetterLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "document";
            FileName = "Determination_Letter.png";
        }

        public override string GetFilename()
        {
            return FileName;
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"IRS/{GetAlias(_context)}/{Folder}/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/IRS/{Folder}/{GetFilename()}";
            }

            return key;
        }
    }

    public class TeamMemberProfileImageLocation : S3FileLocation
    {
        protected string _email = "";
        public TeamMemberProfileImageLocation(string email, ILambdaContext context)
            : base(AppConfigSettings.MASTER_ACCOUNT_ID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "team";
            _email = email.Trim();
        }

        public override string GetFilename()
        {
            return $"{_email}.png";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{Folder}/member/profile/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{Folder}/member/profile/{GetFilename()}";
            }

            return key;
        }
    }

    public class SponsoredCampaignImageLocation : S3FileLocation
    {
        protected string _campaignID = "";
        
        public SponsoredCampaignImageLocation(string accountID, string campaignID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.PngImage);
            Folder = "image";
            _campaignID = campaignID.Trim();
        }

        public override string GetFilename()
        {
            return $"{_campaignID}.png";
        }

        public override string GetKey()
        {
            // key maps to the actual pdf: place it in diff location based on whether the payer has an account or not
            string key = $"{Folder}/{GetFilename()}";

            if (FormatValue.NotEmptyValue(_accountID))
            {
                // has an account on gogiveanywhere
                key = $"{_accountID}/{Folder}/sponsored-campaigns/{GetFilename()}";
            }

            return key;
        }
    }

    public class TransportationServiceFileLocation : S3FileLocation
    {
        public TransportationServiceFileLocation(string accountID, ILambdaContext context)
            : base(accountID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.Json);
            Folder = "json";
            FileName = "transportation-service.json";
        }

        public override string GetFilename()
        {
            return FileName;
        }

        public override string GetKey()
        {
            return $"{_accountID}/{Folder}/{FileName}";
        }
    }

    public class TransportationDataFieldsFileLocation : S3FileLocation
    {
        public TransportationDataFieldsFileLocation(ILambdaContext context)
            : base(AppConfigSettings.MASTER_ACCOUNT_ID, context)
        {
            FileType = FileTypes.TypeToString(FileTypes.Type.Json);
            Folder = "json";
            FileName = "transportation-data-fields.json";
        }

        public override string GetFilename()
        {
            return FileName;
        }

        public override string GetKey()
        {
            return $"{_accountID}/{Folder}/{FileName}";
        }
    }

}