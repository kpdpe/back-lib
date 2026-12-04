using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.QRCode.Model
{
    public class GetQRCodeInfo
    {
        private ILambdaContext _context = null;

        private int _qrCodeType = 0;
        private string _qrCodeID = "";

        public GetQRCodeInfo(int qrCodeType, string qrCodeID, ILambdaContext context)
        {
            _context = context;
            _qrCodeType = qrCodeType;
            _qrCodeID = qrCodeID;
        }

        public GetQRCodeInfo(string qrCodeID, ILambdaContext context)
        {
            _context = context;
            _qrCodeID = qrCodeID;
        }

        protected async Task<string> GetAccountNameAsync(string id)
        {
            string accountName = "";

            try
            {
                if (FormatValue.NotEmptyValue(id))
                {
                    OrganizationDb dbItem = await DbCRUD<OrganizationDb>.ReadAsync(id, _context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        accountName = dbItem.Name;
                    }
                }
            }
            catch (Exception)
            {
            }

            return accountName;
        }

        protected async Task<string> GetLocationAsync(string id)
        {
            string location = "";

            try
            {
                if (FormatValue.NotEmptyValue(id))
                {
                    LocationDb dbItem = await DbCRUD<LocationDb>.ReadAsync(id, _context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        location = dbItem.Address.Street1;
                    }
                }
            }
            catch (Exception)
            {
            }

            return location;
        }

        public async Task<IntakeRules> GetOfferingIntakeRulesAsync(OfferingDb dbOffering)
        {
            IntakeRules intakeRules = null;

            if (FormatValue.NotNull(dbOffering))
            {
                if (FormatValue.NotEmptyValue(dbOffering.AccountID))
                {
                    intakeRules = await QRCodeOperation.GetIntakeRulesAsync(dbOffering.AccountID, _context);
                }
            }

            return intakeRules;
        }

        public async Task<IntakeRules> GetDonateIntakeRulesAsync(CampaignDb dbCampaign)
        {
            IntakeRules intakeRules = null;

            if (FormatValue.NotNull(dbCampaign))
            {
                if (FormatValue.NotEmptyValue(dbCampaign.AccountID))
                {
                    intakeRules = await QRCodeOperation.GetIntakeRulesAsync(dbCampaign.AccountID, _context);
                }
            }

            return intakeRules;
        }

        protected async Task<string> GetAccountTypeAsync(string accountID)
        {
            string accountType = AccountType.TypeToString(AccountType.Type.User);

            AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, _context);
            if (FormatValue.NotNull(dbItem))
            {
                accountType = dbItem.AccountType;
            }

            return accountType;
        }

        protected async Task<string> GetOfferingInfoAsync()
        {
            QROfferingInfo info = null;

            if (FormatValue.NotEmptyValue(_qrCodeID))
            {
                OfferingDb dbItem = await DbCRUD<OfferingDb>.ReadAsync(_qrCodeID, _context);
                if (FormatValue.NotNull(dbItem))
                {
                    CollectionResult collectionResult = CampaignOperation.GetCollectionResult(dbItem, _context);
                    if (FormatValue.NotNull(collectionResult))
                    {
                        info = new QROfferingInfo()
                        {
                            Type = QRCodeTypes.TypeToString(QRCodeTypes.Type.Offering, _context),
                            Owner = await GetAccountNameAsync(dbItem.AccountID),
                            OwnerID = dbItem.AccountID,
                            OwnerType = await GetAccountTypeAsync(dbItem.AccountID),
                            Location = await GetLocationAsync(dbItem.LocationID),
                            SmallLogoPath = await QRCodeOperation.GetIntakeLogoPathAsync(_qrCodeID, _context),
                            CollectedAmount = collectionResult.Amount,
                            GiftCount = collectionResult.GiftCount,
                            RedirectUrl = await QRCodeOperation.GetRedirectUrlAsync(_qrCodeID, _context),
                            IntakeRules = await GetOfferingIntakeRulesAsync(dbItem),
                            CampaignUrl = FormatValue.NotEmptyValue(dbItem.ImageUrl) ? dbItem.ImageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE,
                        };
                    }
                }
            }
            return JsonConvert.SerializeObject(info);
        }

        public static decimal GetCollectedAmount(string receiveAmount, ILambdaContext context)
        {
            decimal amount = 0;
            string alias = AWSBaseClass.GetAlias(context);

            if (FormatValue.NotEmptyValue(receiveAmount))
            {
                Dictionary<string, decimal> dictReceivedAmount = JsonConvert.DeserializeObject<Dictionary<string, decimal>>(receiveAmount);
                if (dictReceivedAmount.ContainsKey(alias))
                {
                    amount = dictReceivedAmount[alias];
                }
            }

            return amount;
        }

        public static long GetGiftCount(string giftCount, ILambdaContext context)
        {
            long count = 0;
            string alias = AWSBaseClass.GetAlias(context);

            if (FormatValue.NotEmptyValue(giftCount))
            {
                Dictionary<string, long> dictGiftCount = JsonConvert.DeserializeObject<Dictionary<string, long>>(giftCount);
                if (dictGiftCount.ContainsKey(alias))
                {
                    count = dictGiftCount[alias];
                }
            }

            return count;
        }

        protected async Task<string> GetDonateInfoAsync()
        {
            QRDonateInfo info = null;

            if (FormatValue.NotEmptyValue(_qrCodeID))
            {
                CampaignDb dbItem = await DbCRUD<CampaignDb>.ReadAsync(_qrCodeID, _context);
                if (FormatValue.NotNull(dbItem))
                {
                    CollectionResult collectionResult = CampaignOperation.GetCollectionResult(dbItem, _context);
                    if (FormatValue.NotNull(collectionResult))
                    {
                        info = new QRDonateInfo()
                        {
                            Type = QRCodeTypes.TypeToString(QRCodeTypes.Type.Campaign, _context),
                            Owner = await GetAccountNameAsync(dbItem.AccountID),
                            OwnerID = dbItem.AccountID,
                            OwnerType = await GetAccountTypeAsync(dbItem.AccountID),
                            RedirectUrl = await QRCodeOperation.GetRedirectUrlAsync(_qrCodeID, _context),
                            SmallLogoPath = await QRCodeOperation.GetIntakeLogoPathAsync(_qrCodeID, _context),
                            Campaign = dbItem.CampaignName,
                            Location = await GetLocationAsync(dbItem.LocationID),
                            CollectedAmount = collectionResult.Amount,
                            GiftCount = collectionResult.GiftCount,
                            GoalAmount = dbItem.GoalAmount,
                            IntakeRules = await GetDonateIntakeRulesAsync(dbItem),
                            CampaignUrl = FormatValue.NotEmptyValue(dbItem.ImageUrl) ? dbItem.ImageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE,
                        };
                    }
                }
            }
            return JsonConvert.SerializeObject(info);
        }

        public async Task<int> GetQRTypeAsync(string qrCodeID)
        {
            int qrType = 0;

            try
            {
                if (FormatValue.NotEmptyValue(qrCodeID))
                {
                    QRCodeDb dbItem = await DbCRUD<QRCodeDb>.ReadAsync(qrCodeID, _context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        if (FormatValue.NotEmptyValue(dbItem.Data))
                        {
                            string redirectUrl = QRCodeOperation.GetQRCodeEmbededData(dbItem.Data, "", _context);
                            string[] dataParts = dbItem.Data.Split(':');
                            qrType = int.Parse(dataParts[0]);
                        }
                    }
                }
            }
            catch (Exception)
            {
            }

            return qrType;
        }

        public async Task<GetQRInfoResponse> GetAsync()
        {
#if false
            FeeStructure payerCoverFee = new FeeStructure()
            {
                 PerTransactionAmount = 0.25M, 
                 PerTransactionPercent = 5M
            };

            PlatformSettings settings = AppConfigSettings.GetPlatformSettings(_context);
            if (FormatValue.NotNull(settings)) 
            {
                payerCoverFee = settings.PayerCoverFee;
            }
#endif

            if (_qrCodeType == 0)
            {
                _qrCodeType = await GetQRTypeAsync(_qrCodeID);
            }

            GetQRInfoResponse qrInfo = new GetQRInfoResponse()
            {
                SourceID = _qrCodeID,
                SourceType = _qrCodeType
            };

            switch ((QRCodeTypes.Type)_qrCodeType)
            {
                case QRCodeTypes.Type.Offering:
                    qrInfo.QRInfo = await GetOfferingInfoAsync();
                    break;

                case QRCodeTypes.Type.Campaign:
                    qrInfo.QRInfo = await GetDonateInfoAsync();
                    break;

                case QRCodeTypes.Type.Account:
                case QRCodeTypes.Type.SignIn:
                case QRCodeTypes.Type.DepositCash:
                case QRCodeTypes.Type.WithdrawCash:
                case QRCodeTypes.Type.RequestFund:
                case QRCodeTypes.Type.Transaction:
                case QRCodeTypes.Type.Receipt:
                case QRCodeTypes.Type.AtTheTable:
                case QRCodeTypes.Type.OfflineRetail:
                case QRCodeTypes.Type.OnlineRetail:
                case QRCodeTypes.Type.Payment:
                case QRCodeTypes.Type.Subscription:
                case QRCodeTypes.Type.SubscriptionAddOn:
                case QRCodeTypes.Type.Entertainment:
                case QRCodeTypes.Type.IoT:
                case QRCodeTypes.Type.GiftCard:
                case QRCodeTypes.Type.ReloadableCard:
                default:
                    break;
            }

#if false
            qrInfo.PayerCoverFee = payerCoverFee;
#endif
            return qrInfo;
        }

        protected GetQRCodeInfo()
        {
        }

        public static async Task<GetQRInfoResponse> GetInfoAsync(int qrCodeType, string qrCodeID, ILambdaContext context, bool useCache = true)
        {
            GetQRInfoResponse qrInforesponse = null;

            if (useCache)
            {
                qrInforesponse =
                    MemcachedStore.Get<GetQRInfoResponse>(MemcachedStore.GetCacheKey(MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrCodeID), context);
            }

            if (FormatValue.IsNull(qrInforesponse))
            {
                GetQRCodeInfo getQRCodeInfo = new GetQRCodeInfo(qrCodeType, qrCodeID, context);
                qrInforesponse = await getQRCodeInfo.GetAsync();

                if (FormatValue.NotNull(qrInforesponse))
                {
                    MemcachedStore.AddOrUpdate<GetQRInfoResponse>(MemcachedStore.GetCacheKey(MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrCodeID), qrInforesponse, context);
                }
            }

            return qrInforesponse;
        }

        public static async Task<Tuple<string, string, string>> GetOwnerInfoAsync(string qrCodeID, ILambdaContext context)
        {
            string accountID = "";
            string accountName = "";
            string accountType = AccountType.TypeToString(AccountType.Type.Organization);
            GetQRInfoResponse qrInfoResponse = await GetInfoAsync(qrCodeID, context);
            if (FormatValue.NotNull(qrInfoResponse))
            {
                if (qrInfoResponse.SourceType == (int)QRCodeTypes.Type.Campaign)
                {
                    QRDonateInfo qrInfo = JsonConvert.DeserializeObject<QRDonateInfo>(qrInfoResponse.QRInfo);
                    if (FormatValue.NotNull(qrInfo))
                    {
                        accountType = qrInfo.OwnerType;
                        accountID = qrInfo.OwnerID;
                        accountName = qrInfo.Owner;
                    }
                }
                else
                {
                    QROfferingInfo qrInfo = JsonConvert.DeserializeObject<QRDonateInfo>(qrInfoResponse.QRInfo);
                    if (FormatValue.NotNull(qrInfo))
                    {
                        accountType = qrInfo.OwnerType;
                        accountID = qrInfo.OwnerID;
                        accountName = qrInfo.Owner;
                    }
                }
            }
            return new Tuple<string, string, string>(accountID, accountType, accountName);
        }

        public static async Task<GetQRInfoResponse> GetInfoAsync(string qrCodeID, ILambdaContext context, bool useCache = true)
        {
            GetQRInfoResponse qrInforesponse = null;

            if (useCache)
            {
                qrInforesponse =
                    MemcachedStore.Get<GetQRInfoResponse>(MemcachedStore.GetCacheKey(MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrCodeID), context);
            }

            if (FormatValue.IsNull(qrInforesponse))
            {
                GetQRCodeInfo getQRCodeInfo = new GetQRCodeInfo(qrCodeID, context);
                qrInforesponse = await getQRCodeInfo.GetAsync();

                if (FormatValue.NotNull(qrInforesponse))
                {
                    MemcachedStore.AddOrUpdate<GetQRInfoResponse>(MemcachedStore.GetCacheKey(MemcachedStore.QRCODE_INFO_FORMAT_KEY, qrCodeID), qrInforesponse, context);
                }
            }

            return qrInforesponse;
        }
    }
}