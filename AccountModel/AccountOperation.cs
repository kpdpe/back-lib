using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Notification.Model;
using ScanPay.QRCode.Model;
using ScanPay.Queue.Model;
using ScanPay.Referral.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using ScanPay.Wallet.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using static ScanPay.Utility.Model.ResponseStatusException;
using EventType = ScanPay.DataModel.Model.EventType;

namespace ScanPay.Account.Model
{
    public class AccountOperation : BaseLambdaClass
    {
        public static async Task<bool> ExistsAsync(string accountID, ILambdaContext context)
        {
            AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            return FormatValue.NotNull(dbItem);
        }

        public static async Task<string> GetEmailAsync(string accountID, ILambdaContext context)
        {
            string email = "";

            if (FormatValue.NotEmptyValue(accountID))
            {
                AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbItem))
                {
                    email = dbItem.Email;
                }
            }

            return email;
        }

        public static async Task<Settings> GetSettingsAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            Settings settings = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    if (useCache)
                    {
                        settings = MemcachedStore.Get<Settings>(
                            MemcachedStore.GetCacheKey(MemcachedStore.USER_SETTINGS_FORMAT_KEY, accountID), context);
                    }

                    if (FormatValue.IsNull(settings))
                    {
                        var mySettingsItem = await DbCRUD<MySettingsDb>.ReadAsync(accountID, context);
                        if (FormatValue.IsNull(mySettingsItem))
                        {
                            // create it 
                            MySettingsDb mySettings = new MySettingsDb()
                            {
                                AccountID = accountID,
                                CreateDate = DefaultValue.UtcNow(),
                                Payment = JsonConvert.SerializeObject(settings.Payment),
                                Security = JsonConvert.SerializeObject(settings.Security),
                                Notification = JsonConvert.SerializeObject(settings.Notification),
                                AcceptPayment = JsonConvert.SerializeObject(settings.AcceptPayment),
                                Runway = AWSBaseClass.GetAlias(context)
                            };

                            await DbCRUD<MySettingsDb>.CreateAsync(mySettings, context);

                            mySettingsItem = await DbCRUD<MySettingsDb>.ReadAsync(accountID, context);
                        }

                        if (FormatValue.NotNull(mySettingsItem))
                        {
                            settings = new Settings()
                            {
                                Payment = FormatValue.EmptyValue(mySettingsItem.Payment) ? PaymentSettings.Create() : JsonConvert.DeserializeObject<PaymentSettings>(mySettingsItem.Payment),
                                Security = FormatValue.EmptyValue(mySettingsItem.Security) ? SecuritySettings.Create() : JsonConvert.DeserializeObject<Model.SecuritySettings>(mySettingsItem.Security),
                                Notification = FormatValue.EmptyValue(mySettingsItem.Notification) ? NotificationSettings.Create() : JsonConvert.DeserializeObject<NotificationSettings>(mySettingsItem.Notification),
                                AcceptPayment = FormatValue.EmptyValue(mySettingsItem.AcceptPayment) ? AcceptPaymentSettings.Create() : JsonConvert.DeserializeObject<AcceptPaymentSettings>(mySettingsItem.AcceptPayment)
                            };

                            if (useCache)
                            {
                                if (FormatValue.NotNull(settings))
                                {
                                    MemcachedStore.AddOrUpdate<Settings>(
                                        MemcachedStore.GetCacheKey(MemcachedStore.USER_SETTINGS_FORMAT_KEY, accountID), settings, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetAccountSettings", ex, context);
                throw;
            }
            return settings;
        }

        public static async Task<Profile> GetProfileAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            Profile profile = null;
            try
            {
                if (useCache)
                {
                    profile = MemcachedStore.Get<Profile>(
                        MemcachedStore.GetCacheKey(MemcachedStore.USER_PROFILE_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.IsNull(profile))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        if (FormatValue.NotEmptyValue(dbAccount.Profile))
                        {
                            profile = JsonConvert.DeserializeObject<Profile>(dbAccount.Profile);
                            if (FormatValue.NotNull(profile)) 
                            {
                                if (FormatValue.EmptyValue(profile.BioImage)) 
                                {
                                    profile.BioImage = S3FileLocation.DEFAULT_SPONSOR_IMAGE;
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(profile))
                                {
                                    bool updateNeeded = false;

                                    if (FormatValue.EmptyValue(profile.ReferralShortCode))
                                    {
                                        profile.ReferralShortCode = await AccountOperation.CreateReferralTinyUrlShortCodeAsync(accountID, context);
                                        updateNeeded = true;
                                    }

                                    if (FormatValue.EmptyValue(profile.SponsorUrl))
                                    {
                                        if ((AccountType.StringToType(dbAccount.AccountType) == AccountType.Type.User) ||
                                           (AccountType.StringToType(dbAccount.AccountType) == AccountType.Type.Individual))
                                        {
                                            string individualSponsorUrl = FormatValue.IndividualSponsorUrl(accountID, context);
                                            string shortCode = await DataOperation.CreateTinyUrlAsync(individualSponsorUrl, "individual_sponsor", accountID, context);
                                            string tinyUrl = FormatValue.TinyUrl(shortCode);
                                            profile.SponsorUrl = FormatValue.NotEmptyValue(tinyUrl) ? tinyUrl : "";
                                            updateNeeded = true;
                                        }
                                    }

                                    if (updateNeeded)
                                    {
                                        // update profile with the referral short code
                                        // update account
                                        await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                                        {
                                            Profile = JsonConvert.SerializeObject(profile),
                                            LastUpdate = DefaultValue.UtcNow()
                                        });
                                    }

                                    MemcachedStore.AddOrUpdate<Profile>(
                                        MemcachedStore.GetCacheKey(MemcachedStore.USER_PROFILE_FORMAT_KEY, accountID), profile, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetProfileAsync", ex, context);
                throw;
            }

            if (FormatValue.NotNull(profile))
            {
                if (FormatValue.EmptyValue(profile.BioImageUrl))
                {
                    profile.BioImageUrl = S3FileLocation.DEFAULT_SPONSOR_IMAGE;
                }
            }

            return profile;
        }

        public static async Task<string> UploadBioImageAsync(string accountID, string base64Image, ILambdaContext context)
        {
            string profileImageUrl = "";
            try
            {
                if (FormatValue.NotEmptyValue(base64Image))
                {
                    UploadImageRequest uploadImageRequest = new UploadImageRequest()
                    {
                        AccountID = accountID,
                        Image = base64Image,
                        Type = ImageType.TypeToString(ImageType.Type.BioImage)
                    };

                    ImageFileAttributes attribute = await FileOperation.UploadImageAsync(uploadImageRequest, context);
                    if (FormatValue.NotNull(attribute))
                    {
                        profileImageUrl = attribute.Url;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AccountOperation::UploadBioImageAsync", ex, context);
                throw;
            }

            return profileImageUrl;
        }

        public static void RefreshProfileCache(string accountID, Profile profile, ILambdaContext context)
        {
            try
            {
                Profile cachedProfile = MemcachedStore.Get<Profile>(
                    MemcachedStore.GetCacheKey(MemcachedStore.USER_PROFILE_FORMAT_KEY, accountID), context);

                if (FormatValue.NotNull(cachedProfile))
                {
                    MemcachedStore.AddOrUpdate<Profile>(
                     MemcachedStore.GetCacheKey(MemcachedStore.USER_PROFILE_FORMAT_KEY, accountID), profile, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::RefreshProfileCache", ex, context);
                throw;
            }
        }

        public static async Task<string> UploadProfileImageAsync(string accountID, string base64Image, ILambdaContext context)
        {
            string profileImageUrl = "";
            try
            {
                if (FormatValue.NotEmptyValue(base64Image))
                {
                    UploadImageRequest uploadImageRequest = new UploadImageRequest()
                    {
                        AccountID = accountID,
                        Image = base64Image,
                        Type = ImageType.TypeToString(ImageType.Type.Profile)
                    };

                    ImageFileAttributes attribute = await FileOperation.UploadImageAsync(uploadImageRequest, context);
                    if (FormatValue.NotNull(attribute))
                    {
                        profileImageUrl = attribute.Url;
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Please provide a base64 string for the image to upload!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AccountOperation::UploadProfileImageAsync", ex, context);
                throw;
            }

            return profileImageUrl;
        }

        public static async Task<string> ChangeProfileImageAsync(string accountID, string base64Image, ILambdaContext context)
        {
            string profileImageUrl = "";
            try
            {
                if (FormatValue.NotEmptyValue(base64Image))
                {
                    profileImageUrl = await UploadProfileImageAsync(accountID, base64Image, context);
                    if (FormatValue.NotEmptyValue(profileImageUrl))
                    {
                        // update profile with the path
                        Profile currentProfile = await GetProfileAsync(accountID, context);
                        if (FormatValue.NotNull(currentProfile))
                        {
                            currentProfile.ImageUrl = profileImageUrl;
                            await UpdateProfileAsync(accountID, currentProfile, context);
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Please provide a base64 string for the image to update!");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::ChangeProfileImageAsync", ex, context);
                throw;
            }

            return profileImageUrl;
        }

        public static async Task<Profile> UpdateProfileAsync(string accountID, Profile profile, ILambdaContext context)
        {
            Profile currentProfile = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    // A stored profile carries image URLs, not base64. Only
                    // upload when the caller supplied new base64 data; sending
                    // a URL to the upload Lambda fails Base-64 decoding and
                    // broke store checkout address saving (GIVE-3101).
                    string profileImageUrl = "";
                    if (FormatValue.NotEmptyValue(profile.Image) && !profile.Image.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        // upload the image 
                        profileImageUrl = await UploadProfileImageAsync(accountID, profile.Image, context);
                    }

                    string bioImageUrl = "";
                    if (FormatValue.NotEmptyValue(profile.BioImage) && !profile.BioImage.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        // upload the image 
                        bioImageUrl = await UploadBioImageAsync(accountID, profile.BioImage, context);
                    }

                    // only reset when the user has requested to delete the image and the image is empty (i.e. the user has not provided a new image to upload)
                    if ((profile.DeleteBioImage) && FormatValue.EmptyValue(profile.BioImage))
                    {
                        // default image for bio image
                        bioImageUrl = S3FileLocation.DEFAULT_SPONSOR_IMAGE;
                    }


                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        // get current profile
                        if (FormatValue.NotEmptyValue(dbAccount.Profile))
                        {
                            currentProfile = JsonConvert.DeserializeObject<Profile>(dbAccount.Profile);
                        }
                        else
                        {
                            currentProfile = new Profile();
                        }

                        currentProfile.Email = FormatValue.NotEmptyValue(profile.Email) ? profile.Email : currentProfile.Email;
                        currentProfile.Username = FormatValue.NotEmptyValue(profile.Username) ? profile.Username : currentProfile.Username;
                        currentProfile.CountryCode = FormatValue.NotEmptyValue(profile.CountryCode) ? profile.CountryCode : currentProfile.CountryCode;
                        currentProfile.ImageUrl = FormatValue.NotEmptyValue(profileImageUrl) ? profileImageUrl : currentProfile.ImageUrl;
                        currentProfile.Last4SSN = FormatValue.NotEmptyValue(profile.Last4SSN) ? profile.Last4SSN : currentProfile.Last4SSN;
                        currentProfile.ShippingAddresses = profile.ShippingAddresses.Count > 0 ? profile.ShippingAddresses : currentProfile.ShippingAddresses;

                        currentProfile.FirstName = profile.FirstName;
                        currentProfile.MiddleName = profile.MiddleName;
                        currentProfile.LastName = profile.LastName;
                        currentProfile.DateOfBirth = profile.DateOfBirth;
                        currentProfile.Address = profile.Address;
                        currentProfile.Sex = profile.Sex;
                        currentProfile.Phone = profile.Phone;
                        currentProfile.Last4SSN = profile.Last4SSN;
                        currentProfile.Location = profile.Location;
                        currentProfile.Notes = profile.Notes;
                        currentProfile.Bio = profile.Bio;
                        currentProfile.BioImageUrl = FormatValue.NotEmptyValue(bioImageUrl) ? bioImageUrl : currentProfile.BioImageUrl;
                        currentProfile.ReferralShortCode = FormatValue.NotEmptyValue(profile.ReferralShortCode) ? profile.ReferralShortCode : currentProfile.ReferralShortCode;

                        if ((profile.PinDigits >= 4) && (profile.PinDigits <= 6))
                        {
                            currentProfile.PinDigits = profile.PinDigits;
                        }
                        else
                        {
                            currentProfile.PinDigits = 4;
                        }

                        string pin = profile.Pin;
                        if (FormatValue.NotEmptyValue(pin))
                        {
                            // updating pin -- 4-6 digits
                            if ((pin.Length >= 4) && (pin.Length <= 6))
                            {
                                // hash it
                                HashData hashData = new HashData();
                                string hashedPin = hashData.Generate(pin);

                                // store hashed pin as custom attribute in cognito
                                currentProfile.Pin = hashedPin;
                            }
                        }

                        // update account
                        await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                        {
                            Profile = JsonConvert.SerializeObject(currentProfile),
                            LastUpdate = DefaultValue.UtcNow()
                        });

                        // refresh profile cache
                        RefreshProfileCache(accountID, currentProfile, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("AccountOperation::UpdateProfileAsync", ex, context);
                throw;
            }

            return currentProfile;
        }

        public static async Task<string> GetUsernameAsync(string accountID, ILambdaContext context)
        {
            string username = "";

            try
            {
                Profile profile = await GetProfileAsync(accountID, context);
                if (FormatValue.NotNull(profile))
                {
                    username = profile.Username;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetUsernameAsync", ex, context);
                throw;
            }

            return username;
        }

        public static async Task<MyWallet> GetWalletAsync(GetWalletRequest request, ILambdaContext context, string countryCode = "us")
        {
            return await WalletOperation.GetWalletAsync(request, context);
        }

        public static async Task<MyWallet> GetWalletAsync(string accountID, ILambdaContext context, string countryCode = "us")
        {
            return await WalletOperation.GetWalletAsync(accountID, new GetWalletContent(), context);
        }

        public static async Task<MyWallet> GetWalletAsync(string accountID, GetWalletContent walletContent, ILambdaContext context, string countryCode = "us")
        {
            MyWallet wallet = null;
            try
            {
                if (FormatValue.IsNull(wallet))
                {
                    GetWalletRequest request = new GetWalletRequest()
                    {
                        AccountID = accountID,
                        WalletContent = walletContent,
                    };

                    wallet = await GetWalletAsync(request, context, countryCode);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetWalletAsync", ex, context);
                throw;
            }

            return wallet;
        }

        public static async Task DisableCognitoAccountAsync(string accountID, ILambdaContext context)
        {
            try
            {
                string username = await BaseAccount.GetUsernameAsync(accountID, context);
                if (FormatValue.NotEmptyValue(username))
                {
                    CognitoSettings settings = await GetCognitoSettingsAsync(context);
                    if (FormatValue.NotNull(settings))
                    {
                        // this operation requires developer credential -- get it from settings
                        AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(context);
                        if (FormatValue.NotNull(credentials))
                        {
                            string decrptedSecret = await DataOperation.DecryptDataAsync(credentials.Secret, "", context);

                            AmazonCognitoIdentityProviderClient provider =
                                new AmazonCognitoIdentityProviderClient(credentials.Key, decrptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context)));

                            AdminDisableUserRequest request = new AdminDisableUserRequest()
                            {
                                Username = username,
                                UserPoolId = settings.PoolID
                            };

                            CancellationToken cancellationToken = default;
                            await provider.AdminDisableUserAsync(request, cancellationToken);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::DisableAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task<CognitoSettings> GetCognitoSettingsAsync(ILambdaContext context)
        {
            CognitoSettings cognitoSettings = null;
            try
            {
                if (FormatValue.IsNull(cognitoSettings))
                {
                    CognitoSettings settings = new CognitoSettings();
                    List<NameValue> nameValues = await AppConfigSettings.GetCognitoSettingsAsync(context);
                    if (FormatValue.NotNull(nameValues))
                    {
                        var htblCognitoSettings = new Hashtable(nameValues.ToDictionary(e => e.Name, e => e.Value));
                        if (FormatValue.NotNull(htblCognitoSettings))
                        {
                            if (htblCognitoSettings.ContainsKey("custom_domain"))
                            {
                                settings.Domain = htblCognitoSettings["custom_domain"].ToString();
                            }

                            if (htblCognitoSettings.ContainsKey("pool_id"))
                            {
                                settings.PoolID = htblCognitoSettings["pool_id"].ToString();
                            }

                            if (htblCognitoSettings.ContainsKey("pool_arn"))
                            {
                                settings.PoolARN = htblCognitoSettings["pool_arn"].ToString();
                            }

                            if (htblCognitoSettings.ContainsKey("app_id"))
                            {
                                settings.AppID = htblCognitoSettings["app_id"].ToString();
                            }

                            if (htblCognitoSettings.ContainsKey("app_secret"))
                            {
                                settings.AppSecret = htblCognitoSettings["app_secret"].ToString();
                            }
                        }
                    }

                    cognitoSettings = settings;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseAccountClass::GetCognitoSettingsAsync", ex, context);
                throw;
            }

            return cognitoSettings;
        }

        public static async Task DeleteCognitoAccountAsync(string accountID, ILambdaContext context)
        {
            try
            {
                string username = await BaseAccount.GetUsernameAsync(accountID, context);
                if (FormatValue.NotEmptyValue(username))
                {
                    CognitoSettings settings = await GetCognitoSettingsAsync(context);
                    if (FormatValue.NotNull(settings))
                    {
                        // this operation requires developer credential -- get it from settings
                        AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(context);
                        if (FormatValue.NotNull(credentials))
                        {
                            string decrptedSecret = await DataOperation.DecryptDataAsync(credentials.Secret, "", context);

                            AmazonCognitoIdentityProviderClient provider =
                                new AmazonCognitoIdentityProviderClient(credentials.Key, decrptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context)));

                            AdminDeleteUserRequest request = new AdminDeleteUserRequest()
                            {
                                Username = username,
                                UserPoolId = settings.PoolID
                            };

                            CancellationToken cancellationToken = default;
                            await provider.AdminDeleteUserAsync(request, cancellationToken);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::DeleteAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> GetAccountID(string username, ILambdaContext context)
        {
            string accountID = "";

            try
            {
                IDFromUsernameRequest idRequest = new IDFromUsernameRequest()
                {
                    Username = username
                };

                InvokeResponse response = await InvokeAsync("scanpay_id_from_username", JsonConvert.SerializeObject(idRequest), context);

                if (FormatValue.NotNull(response))
                {
                    if (FormatValue.NotNull(response.Payload))
                    {
                        IDFromUsernameResponse idResponse = JsonConvert.DeserializeObject<IDFromUsernameResponse>(MemoryStreamToString(response.Payload));
                        if (FormatValue.NotNull(idResponse))
                        {
                            accountID = idResponse.AccountID;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetAccountID", ex, context);
                throw;
            }

            return accountID;
        }

        public static async Task<string> GetAccountTypeAsync(string accountID, ILambdaContext context)
        {
            string accountType = AccountType.TypeToString(AccountType.Type.User);

            AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            if (FormatValue.NotNull(dbItem))
            {
                accountType = dbItem.AccountType;
            }

            return accountType;
        }

        public static async Task DeleteAsync(string accountID, ILambdaContext context)
        {
            try
            {
                // DeleteAccount only deletes cognito account and not the related resources like Wallet and such.  WipeOut attempts to all related resources by 
                // putting in processing queue to finish up account deletion - return quickly to avoid taking too long... causing timeout
                DeleteAccountPayloadData data = new DeleteAccountPayloadData()
                {
                    AccountID = accountID,
                    AccountType = await GetAccountTypeAsync(accountID, context)
                };

                QueuePayload payload = new QueuePayload()
                {
                    QueueName = QueueName.NameToString(QueueName.Name.ProcessAccount),
                    AppName = AWSBaseClass.GetAliasApp(context),
                    Runway = AWSBaseClass.GetAlias(context),
                    Data = JsonConvert.SerializeObject(data),
                    Type = PayloadType.TypeToString(PayloadType.Type.DeleteAccount)
                };

                await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessAccount, payload, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::WipeOutAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> FindByEmailAsync(string email, ILambdaContext context)
        {
            string accountID = "";
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_Email", new AttributeValue(email));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Account",
                    IndexName = "Email-index",
                    KeyConditionExpression = "Email = :v_Email",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<AccountDb> accounts = DbCRUD<AccountDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(accounts))
                {
                    DateTime createTime = DateTime.MinValue;
                    await foreach (AccountDb account in accounts)
                    {
                        if (FormatValue.EmptyValue(accountID))
                        {
                            accountID = account.AccountID;
                            createTime = account.CreateDate ?? DefaultValue.UtcNow();
                        }
                        else
                        {
                            if (account.CreateDate > createTime)
                            {
                                accountID = account.AccountID;
                                createTime = account.CreateDate ?? DefaultValue.UtcNow();
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::FindByEmail", ex, context);
                throw;
            }

            return accountID;
        }

        public static async Task<string> CreateContactUsAsync(ContactUs contactUs, ILambdaContext context)
        {
            string contactID = "";
            try
            {
                if (FormatValue.NotNull(contactUs))
                {
                    string caseNumber = FormatValue.GenerateCaseNumber();

                    contactID = FormatValue.NewID();
                    ContactUsDb dbContactUs = new ContactUsDb()
                    {
                        ContactID = contactID,
                        AppName = GetAliasApp(context),
                        Email = contactUs.Email,
                        Message = contactUs.Message,
                        Phone = contactUs.Phone,
                        Runway = GetAlias(context),
                        Subject = contactUs.Subject,
                        Username = contactUs.Username,
                        CaseNumber = caseNumber,
                        AboutOrganization = contactUs.AboutOrganization,
                        CompanyName = contactUs.CompanyName,
                        Country = contactUs.Country,
                        FirstName = contactUs.FirstName,
                        LastName = contactUs.LastName,
                        JobTitle = contactUs.JobTitle,
                        LinkedInProfile = contactUs.LinkedInProfile,
                        OrganizationType = contactUs.OrganizationType,
                        State = contactUs.State,
                        Website = contactUs.Website,
                    };

                    await DbCRUD<ContactUsDb>.CreateAsync(dbContactUs, context);

                    Dictionary<string, object> tokens = new Dictionary<string, object>();
                    tokens.Add(ContentToken.TypeToToken(ContentToken.Type.Sender), FormatValue.NotEmptyValue(contactUs.Username) ? contactUs.Username : contactUs.Email);
                    tokens.Add(ContentToken.TypeToToken(ContentToken.Type.CaseNumber), caseNumber);

                    MessageContent emailContent = new MessageContent()
                    {
                        Subject = "Acknowledgement of Your Message",
                        TemplateName = MessageTemplate.NameToString(MessageTemplate.Name.ContactUs),
                        TokenKeyValues = tokens
                    };

                    await NotificationOperation.SendEmailAsync(FromEmail.NameToString(FromEmail.Name.NoReply), contactUs.Email, emailContent, null, true, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::CreateContactus", ex, context);
                throw;
            }

            return contactID;
        }

        public static async Task<List<Category>> GetAvailableCategoriesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<Category> categories = null;
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        string accounType = dbAccount.AccountType;

                        if (useCache)
                        {
                            categories =
                                MemcachedStore.Get<List<Category>>(MemcachedStore.GetCacheKey(MemcachedStore.CATEGORIES_FORMAT_KEY, accounType), context);
                        }

                        if (FormatValue.IsNull(categories))
                        {
                            categories = new List<Category>();

                            var attrValues = new Dictionary<string, AttributeValue>();
                            attrValues.Add(":v_CategoryType", new AttributeValue(accounType));

                            QueryRequest request = new QueryRequest()
                            {
                                TableName = "Category",
                                IndexName = "CategoryType-index",
                                KeyConditionExpression = "CategoryType = :v_CategoryType",
                                ExpressionAttributeValues = attrValues
                            };

                            IAsyncEnumerable<CategoryDb> categoryDbs = DbCRUD<CategoryDb>.QueryAsync(request, context);
                            if (FormatValue.NotNull(categoryDbs))
                            {
                                await foreach (CategoryDb categoryDb in categoryDbs)
                                {
                                    Category category = new Category()
                                    {
                                        Name = categoryDb.Name,
                                        Description = categoryDb.Description,
                                        CategoryID = categoryDb.CategoryID,
                                        CategoryType = categoryDb.CategoryType
                                    };

                                    categories.Add(category);
                                }
                            }

                            if (useCache)
                            {
                                MemcachedStore.AddOrUpdate<List<Category>>(MemcachedStore.GetCacheKey(MemcachedStore.CATEGORIES_FORMAT_KEY, accounType), categories, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::AddOrganizationForProcessing", ex, context);
                throw;
            }

            return categories;
        }

        public static async Task<List<Message>> GetMessagesAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            List<Message> accountMessages = null;
            try
            {
                if (useCache)
                {
                    accountMessages = MemcachedStore.Get<List<Message>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ACCOUNT_MESSAGES_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.IsNull(accountMessages))
                {
                    accountMessages = new List<Message>();
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_AccountID", new AttributeValue(accountID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "MyMessage",
                        IndexName = "AccountID-index",
                        KeyConditionExpression = "AccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<MyMessageDb> messages = DbCRUD<MyMessageDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(messages))
                    {
                        accountMessages = new List<Message>();
                        await foreach (MyMessageDb message in messages)
                        {
                            Dictionary<string, object> tokenKeyValues = new Dictionary<string, object>();
                            if (FormatValue.NotEmptyValue(message.TokenKeyValues))
                            {
                                tokenKeyValues = JsonConvert.DeserializeObject<Dictionary<string, object>>(message.TokenKeyValues);
                            }

                            Message myMessage = new Message()
                            {
                                MessageID = message.MessageID,
                                AccountID = message.AccountID,
                                CreateDate = message.CreateDate,
                                FromAccountID = message.FromAccountID,
                                FromAccountName = message.FromAccountName,
                                MessageContent = message.Message,
                                Subject = message.Subject,
                                Status = message.StatusState,
                                TemplateName = message.TemplateName,
                                TokenKeyValues = tokenKeyValues
                            };

                            accountMessages.Add(myMessage);
                        }

                        if (useCache)
                        {
                            if (FormatValue.NotNull(accountMessages))
                            {
                                MemcachedStore.AddOrUpdate<List<Message>>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.ACCOUNT_MESSAGES_FORMAT_KEY, accountID), accountMessages, context);
                            }
                        }

                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetMessages", ex, context);
                throw;
            }

            return accountMessages;
        }

        public static async Task<Message> GetMessageAsync(string accountID, string messageID, ILambdaContext context, bool useCache = true)
        {
            Message message = null;
            try
            {
                List<Message> messages = await GetMessagesAsync(accountID, context);

                if (FormatValue.NotNull(messages))
                {
                    message = messages.Find(item => FormatValue.IsEqual(item.MessageID, messageID));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetMessage", ex, context);
                throw;
            }

            return message;
        }

        public static async Task<string> CreateMessageAsync(string fromAccountID, string toAccountID, string subject, string templateName, Dictionary<string, object> tokenKeyValues, ILambdaContext context)
        {
            string messageID = "";
            if (FormatValue.EmptyValue(toAccountID))
            {
                throw ResponseStatusFactory.BadRequest($"Can not create a message for a non existence account!");
            }

            if (FormatValue.EmptyValue(fromAccountID))
            {
                fromAccountID = AppConfigSettings.MASTER_ACCOUNT_ID;
            }

            messageID = FormatValue.NewID();
            MyMessageDb dbItem = new MyMessageDb
            {
                MessageID = messageID,
                AccountID = toAccountID,
                CreateDate = DefaultValue.UtcNow(),
                Subject = subject,
                StatusState = "new",
                FromAccountID = fromAccountID,
                TemplateName = templateName,
                TokenKeyValues = FormatValue.NotNull(tokenKeyValues) ? JsonConvert.SerializeObject(tokenKeyValues) : "",
                Runway = GetAlias(context)
            };

            await DbCRUD<MyMessageDb>.CreateAsync(dbItem, context);
            await RefreshMessageCacheAsync(toAccountID, context, false);

            return messageID;
        }

        public static async Task<string> CreateMessageAsync(string fromAccountID, string toAccountID, string subject, string message, ILambdaContext context)
        {
            string messageID = "";
            if (FormatValue.EmptyValue(toAccountID))
            {
                throw ResponseStatusFactory.BadRequest($"Can not create a message for a non existence account!!");
            }

            if (FormatValue.EmptyValue(fromAccountID))
            {
                fromAccountID = AppConfigSettings.MASTER_ACCOUNT_ID;
            }

            messageID = FormatValue.NewID();
            MyMessageDb dbItem = new MyMessageDb
            {
                MessageID = messageID,
                AccountID = toAccountID,
                CreateDate = DefaultValue.UtcNow(),
                Message = message,
                Subject = subject,
                StatusState = "new",
                FromAccountID = fromAccountID,
                Runway = GetAlias(context)
            };

            await DbCRUD<MyMessageDb>.CreateAsync(dbItem, context);
            await RefreshMessageCacheAsync(toAccountID, context, false);
            return messageID;
        }


        public static Task<string> CreateMessageAsync(string fromAccountID, string toAccountID, string subject, string messageContent, string fromAccountName, string templateName, Dictionary<string, object> keyValues, ILambdaContext context)
        {
            return CreateMessageAsync(fromAccountID, toAccountID, subject, messageContent,
                fromAccountName, templateName, keyValues, context, createSentCopy: false);
        }

        public static async Task<string> CreateMessageAsync(string fromAccountID, string toAccountID, string subject, string messageContent, string fromAccountName, string templateName, Dictionary<string, object> keyValues, ILambdaContext context, bool createSentCopy)
        {
            string messageID = "";
            if (FormatValue.EmptyValue(toAccountID))
            {
                throw ResponseStatusFactory.BadRequest($"Can not create a message for a non existence account!");
            }

            if (FormatValue.EmptyValue(fromAccountID))
            {
                fromAccountID = AppConfigSettings.MASTER_ACCOUNT_ID;
            }

            messageID = FormatValue.NewID();
            MyMessageDb dbItem = new MyMessageDb
            {
                MessageID = messageID,
                AccountID = toAccountID,
                CreateDate = DefaultValue.UtcNow(),
                Subject = subject,
                StatusState = "new",
                FromAccountID = fromAccountID,
                FromAccountName = fromAccountName,
                TokenKeyValues = FormatValue.NotNull(keyValues) ? JsonConvert.SerializeObject(keyValues) : "",
                Message = messageContent,
                TemplateName = templateName,
                Runway = GetAlias(context)
            };

            await DbCRUD<MyMessageDb>.CreateAsync(dbItem, context);
            await CacheCreatedMessageAsync(dbItem, context);

            // Each mailbox owns its own row so deleting a sent message cannot delete delivery.
            if (createSentCopy && !FormatValue.IsEqual(fromAccountID, toAccountID))
            {
                MyMessageDb sentMessage = new MyMessageDb
                {
                    MessageID = messageID + ":sent",
                    AccountID = fromAccountID,
                    FromAccountID = fromAccountID,
                    FromAccountName = fromAccountName,
                    CreateDate = dbItem.CreateDate,
                    Subject = subject,
                    Message = messageContent,
                    StatusState = "sent",
                    TemplateName = templateName,
                    TokenKeyValues = dbItem.TokenKeyValues,
                    Runway = dbItem.Runway
                };
                await DbCRUD<MyMessageDb>.CreateAsync(sentMessage, context);
                await CacheCreatedMessageAsync(sentMessage, context);
            }

            return messageID;
        }

        private static async Task CacheCreatedMessageAsync(MyMessageDb created, ILambdaContext context)
        {
            // The AccountID GSI is eventually consistent. Merge the confirmed write rather
            // than caching a refresh that can omit the message immediately after sending.
            List<Message> messages = await GetMessagesAsync(created.AccountID, context);
            messages.RemoveAll(message => FormatValue.IsEqual(message.MessageID, created.MessageID));
            messages.Add(new Message
            {
                MessageID = created.MessageID,
                AccountID = created.AccountID,
                FromAccountID = created.FromAccountID,
                FromAccountName = created.FromAccountName,
                CreateDate = created.CreateDate,
                Subject = created.Subject,
                MessageContent = created.Message,
                Status = created.StatusState,
                TemplateName = created.TemplateName,
                TokenKeyValues = FormatValue.NotEmptyValue(created.TokenKeyValues)
                    ? JsonConvert.DeserializeObject<Dictionary<string, object>>(created.TokenKeyValues)
                    : new Dictionary<string, object>()
            });
            MemcachedStore.AddOrUpdate<List<Message>>(
                MemcachedStore.GetCacheKey(MemcachedStore.ACCOUNT_MESSAGES_FORMAT_KEY, created.AccountID),
                messages, context);
        }

        public static async Task DeleteAllMessagesAsync(string accountID, ILambdaContext context)
        {
            try
            {
                List<Message> messages = await GetMessagesAsync(accountID, context, false);
                if (FormatValue.NotNull(messages))
                {
                    List<string> messageIDs = new List<string>();
                    foreach (Message message in messages)
                    {
                        messageIDs.Add(message.MessageID);
                    }

                    await DbCRUD<MyMessageDb>.DeleteAsync(messageIDs, context);
                    await RefreshMessageCacheAsync(accountID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::RemoveMessagesAsync", ex, context);
                throw;
            }
        }

        public static async Task DeleteMessageAsync(string accountID, string messageID, ILambdaContext context, bool useCache = true)
        {
            try
            {
                List<Message> messages = await GetMessagesAsync(accountID, context, useCache);
                if (FormatValue.NotNull(messages))
                {
                    Message message = messages.Find(item => FormatValue.IsEqual(item.MessageID, messageID));
                    if (FormatValue.NotNull(message))
                    {
                        await DbCRUD<MyMessageDb>.DeleteAsync(messageID, context);
                        await RefreshMessageCacheAsync(accountID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::RemoveMessagesAsync", ex, context);
                throw;
            }
        }

        public static async Task DeleteMessagesAsync(string accountID, List<string> messageIDs, ILambdaContext context, bool useCache = true)
        {
            try
            {
                List<Message> messages = await GetMessagesAsync(accountID, context, useCache);
                if (FormatValue.NotNull(messages))
                {
                    List<string> messageIDsToDelete = new List<string>();
                    foreach (string messageID in messageIDs)
                    {
                        Message message = messages.Find(item => FormatValue.IsEqual(item.MessageID, messageID));
                        if (FormatValue.NotNull(message))
                        {
                            messageIDsToDelete.Add(messageID);
                        }
                    }

                    await DbCRUD<MyMessageDb>.DeleteAsync(messageIDsToDelete, context);
                    await RefreshMessageCacheAsync(accountID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::RemoveMessagesAsync", ex, context);
                throw;
            }
        }

        public static async Task RefreshMessageCacheAsync(string accountID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<Message> messages = null;

            if (FormatValue.NotEmptyValue(accountID))
            {
                if (checkCacheExists)
                {
                    messages = MemcachedStore.Get<List<Message>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ACCOUNT_MESSAGES_FORMAT_KEY, accountID), context);
                }

                if (FormatValue.NotNull(messages) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    messages = await GetMessagesAsync(accountID, context, false);

                    if (messages.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<Message>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ACCOUNT_MESSAGES_FORMAT_KEY, accountID), messages, context);
                    }
                }
            }
        }

        public static async Task<string> CreateUserAsync(string email, string username, string password, ILambdaContext context)
        {
            string userID = "";

            try
            {
                Tuple<string, string, string> tplAccountInfo = await BaseAccount.ExistsInCognitoByNameAsync(username, context);
                if (FormatValue.NotNull(tplAccountInfo))
                {
                    userID = tplAccountInfo.Item2;
                }
                else
                {
                    Cognito cognito = await BaseAccount.GetCognitoInstanceAsync(context);
                    if (FormatValue.NotNull(cognito))
                    {
                        userID = await cognito.CreateUserAsync(email, username, password);

                        if (FormatValue.NotEmptyValue(userID))
                        {
                            Profile profile = new Profile()
                            {
                                Email = email,
                                Username = username,
                                ID = userID,
                                AccountType = AccountType.TypeToString(AccountType.Type.User)
                            };

                            var item = new Dictionary<string, AttributeValue>
                            {
                                ["AccountID"] = new AttributeValue { S = userID },
                                ["CreateDate"] = new AttributeValue { S = DefaultValue.UtcNow().ToString("o") },
                                ["Email"] = new AttributeValue { S = email ?? "" },
                                ["Username"] = new AttributeValue { S = username ?? "" },
                                ["AccountType"] = new AttributeValue { S = AccountType.TypeToString(AccountType.Type.User) },
                                ["AccountStatus"] = new AttributeValue { S = AccountStatus.StatusToString(AccountStatus.Status.Created) },
                                ["AppName"] = new AttributeValue { S = GetAliasApp(context) ?? "" },
                                ["Runway"] = new AttributeValue { S = GetAlias(context) ?? "" },
                                ["Profile"] = new AttributeValue { S = JsonConvert.SerializeObject(profile) }
                            };

                            // IMPORTANT:
                            // Do NOT add ProcessorToken at all here.

                            var db = PocoDynamoFactory.GetClient(context); // replace with your actual accessor
                            await db.DynamoDb.PutItemAsync(new PutItemRequest
                            {
                                TableName = "Account",
                                Item = item
                            });

                            CreateAccountPayloadData data = new CreateAccountPayloadData()
                            {
                                AccountID = userID,
                                Type = AccountType.TypeToString(AccountType.Type.User),
                            };

                            QueuePayload payload = new QueuePayload()
                            {
                                QueueName = QueueName.NameToString(QueueName.Name.ProcessAccount),
                                AppName = AWSBaseClass.GetAliasApp(context),
                                Runway = AWSBaseClass.GetAlias(context),
                                Data = JsonConvert.SerializeObject(data),
                                Type = PayloadType.TypeToString(PayloadType.Type.CreateAccount)
                            };

                            await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessAccount, payload, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::CreateUserAsync", ex, context);
                throw;
            }

            return userID;
        }
        private static void SanitizeIndexedFields(AccountDb item)
        {
            if (item == null)
                return;

            if (string.IsNullOrWhiteSpace(item.ProcessorToken))
            {
                item.ProcessorToken = null;
            }

            if (string.IsNullOrWhiteSpace(item.AccountID))
            {
                throw new ArgumentException("AccountID is required.");
            }
        }

        public static async Task<AccountInfo> FindAccountByEmailAsync(string email, ILambdaContext context, string accountType = "")
        {
            AccountInfo info = null;
            try
            {
                List<AccountInfo> infoList = await FindAccountsByEmailAsync(email, context);
                if (infoList.Count > 0)
                {
                    if (FormatValue.NotEmptyValue(accountType))
                    {
                        info = infoList.Find(item => FormatValue.IsEqual(item.Type, accountType));
                    }
                    else
                    {
                        info = infoList[0];
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::FindAccountByEmailAsync", ex, context);
                throw;
            }

            return info;
        }

        public static async Task<List<AccountInfo>> FindAccountsByEmailAsync(string email, ILambdaContext context)
        {
            List<AccountInfo> infoList = new List<AccountInfo>();
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_Email", new AttributeValue(email));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Account",
                    IndexName = "Email-index",
                    KeyConditionExpression = "Email = :v_Email",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<AccountDb> accounts = DbCRUD<AccountDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(accounts))
                {
                    await foreach (AccountDb account in accounts)
                    {
                        AccountInfo info = new AccountInfo()
                        {
                            AccountID = account.AccountID,
                            Status = account.AccountStatus,
                            Username = account.Username,
                            Type = account.AccountType,
                            Email = account.Email,
                            PhoneNumber = account.Phone,
                            AccountNumber = account.AccountNumber
                        };

                        infoList.Add(info);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::FindAccountsByEmailAsync", ex, context);
                throw;
            }
            return infoList;
        }

        public static async Task<AccountInfo> FindAccountByIDAsync(string id, ILambdaContext context)
        {
            AccountInfo info = null;
            try
            {
                if (FormatValue.NotEmptyValue(id))
                {
                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(id, context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        info = new AccountInfo()
                        {
                            AccountID = dbAccount.AccountID,
                            Status = dbAccount.AccountStatus,
                            Username = dbAccount.Username,
                            AccountNumber = dbAccount.AccountNumber,
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::FindAccountByIDAsync", ex, context);
                throw;
            }

            return info;
        }


        public static async Task<AccountInfo> FindUserByEmailAsync(string email, ILambdaContext context)
        {
            AccountInfo info = null;

            try
            {
                CognitoSettings cogSettings = await GetCognitoSettingsAsync(context);
                if (FormatValue.NotNull(cogSettings))
                {
                    var userPoolId = cogSettings.PoolID;

                    // Initialize the Cognito Identity Provider client
                    var cognitoClient = new AmazonCognitoIdentityProviderClient();

                    // Call ListUsers to search for the user by email attribute
                    var request = new ListUsersRequest
                    {
                        UserPoolId = userPoolId,
                        Filter = $"email = \"{email}\""
                    };

                    var response = await cognitoClient.ListUsersAsync(request);

                    if (response.Users.Count == 0)
                    {
                        throw ResponseStatusFactory.NotFound($"No users found with the given email address.");
                    }
                    else
                    {
                        UserType user = response.Users[0];
                        if (FormatValue.NotNull(user))
                        {
                            string accountID = "";

                            if (FormatValue.NotNull(user.Attributes))
                            {
                                accountID = user.Attributes.FirstOrDefault(a => a.Name == "sub")?.Value;
                            }

                            info = new AccountInfo()
                            {
                                Username = user.Username,
                                Status = user.UserStatus,
                                AccountID = accountID
                            };
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::FindUserByEmailAsync", ex, context);
                throw;
            }

            return info;
        }

        public static async Task<AccountInfo> FindUserByNameAsync(string username, ILambdaContext context)
        {
            AccountInfo info = null;

            try
            {
                CognitoSettings cogSettings = await GetCognitoSettingsAsync(context);
                if (FormatValue.NotNull(cogSettings))
                {
                    var userPoolId = cogSettings.PoolID;

                    // Initialize the Cognito Identity Provider client
                    var cognitoClient = new AmazonCognitoIdentityProviderClient();

                    var response = await cognitoClient.AdminGetUserAsync(new AdminGetUserRequest
                    {
                        UserPoolId = userPoolId,
                        Username = username
                    });

                    if (FormatValue.NotNull(response))
                    {
                        info = new AccountInfo()
                        {
                            Email = response.UserAttributes.FirstOrDefault(a => a.Name == "email")?.Value,
                            AccountID = response.UserAttributes.FirstOrDefault(a => a.Name == "sub")?.Value,
                            Status = response.UserStatus
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User {username} not found!", ex, context);
                throw;
            }

            return info;
        }


        public static async Task<string> GetReferralLinkAsync(string accountID, ILambdaContext context)
        {
            string referralLink = "";
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    ReferralInfo info = await ReferralOperation.GetReferralInfoAsync(accountID, context);
                    if (FormatValue.NotNull(info))
                    {
                        string runway = GetAlias(context);
                        if (RunwayType.StringToType(runway) == RunwayType.Type.Prod)
                        {
                            // prod
                            referralLink = $"https://gogiveanywhere.com/pricing?referral_code={info.ReferralCode}";
                        }
                        else
                        {
                            // stage
                            referralLink = $"https://stage.gogiveanywhere.com/pricing?referral_code={info.ReferralCode}";
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetReferralLinkAsync", ex, context);
                throw;
            }

            return referralLink;
        }

        public static async Task<string> FindAccountByReferralCodeAsync(string referralCode, ILambdaContext context)
        {
            string accountID = "";
            try
            {
                if (FormatValue.NotEmptyValue(referralCode))
                {
                    ReferralCodeDb dbReferralCode = await DbCRUD<ReferralCodeDb>.ReadAsync(referralCode, context);
                    if (FormatValue.NotNull(dbReferralCode))
                    {
                        accountID = dbReferralCode.AccountID;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::FindAccountByReferralCodeAsync", ex, context);
                throw;
            }

            return accountID;
        }

        public static async Task UpdateSettingsAsync(string accountID, Settings settings, ILambdaContext context, bool useCache = true)
        {
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    var mySettingsItem = await DbCRUD<MySettingsDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(mySettingsItem))
                    {
                        if (FormatValue.NotNull(settings))
                        {
                            mySettingsItem.Payment = JsonConvert.SerializeObject(settings.Payment);
                            mySettingsItem.Security = JsonConvert.SerializeObject(settings.Security);
                            mySettingsItem.Notification = JsonConvert.SerializeObject(settings.Notification);
                            mySettingsItem.AcceptPayment = JsonConvert.SerializeObject(settings.AcceptPayment);
                            await DbCRUD<MySettingsDb>.UpdateAsync(accountID, context, put: () => new MySettingsDb
                            {
                                AccountID = accountID,
                                Payment = mySettingsItem.Payment,
                                Security = mySettingsItem.Security,
                                Notification = mySettingsItem.Notification,
                                AcceptPayment = mySettingsItem.AcceptPayment,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                            MemcachedStore.AddOrUpdate<MySettingsDb>(
                                MemcachedStore.GetCacheKey(MemcachedStore.USER_SETTINGS_FORMAT_KEY, accountID), mySettingsItem, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::UpdateSettingsAsync", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateReferralTinyUrlShortCodeAsync(string accountID, ILambdaContext context)
        {
            string url = "";
            string shortCode = "";

            if (FormatValue.NotEmptyValue(accountID))
            {
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    ReferralInfo referralInfo = dbAccount.ReferralInfo;
                    if (FormatValue.NotNull(referralInfo))
                    {
                        string referralCode = referralInfo.ReferralCode;
                        string programID = referralInfo.ProgramID;
                        string accountTypeID = AccountType.StringToType(dbAccount.AccountType) == AccountType.Type.Organization ? "organizationid" : "individualid";

                        if (FormatValue.EmptyValue(dbAccount.ReferralShortCode))
                        {
                            url = FormatValue.ReferralUrl(accountID, accountTypeID, programID, referralCode, context);

                            TinyUrl tinyUrl = await DataOperation.GetTinyUrlFromUrlAsync(url, context);
                            shortCode = await DataOperation.CreateTinyUrlAsync(url, EventType.TypeToString(EventType.Type.Referral), accountID, context);

                            await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () =>
                                new AccountDb
                                {
                                    ReferralShortCode = shortCode,
                                    LastUpdate = DefaultValue.UtcNow()
                                });

                        }
                        else
                        {
                            shortCode = dbAccount.ReferralShortCode;
                        }
                    }
                }
            }

            return shortCode;
        }

        protected static async Task UpdateSignInAsync(string username, Profile profile, ILambdaContext context)
        {
            string firstName = DefaultValue.EMPTY_STRING;
            string lastName = DefaultValue.EMPTY_STRING;

            if (FormatValue.NotEmptyValue(profile.FirstName))
            {
                firstName = profile.FirstName;
            }

            if (FormatValue.NotEmptyValue(profile.LastName))
            {
                lastName = profile.LastName;
            }

            SignInDb item = await DbCRUD<SignInDb>.ReadAsync(username, context);
            if (FormatValue.NotNull(item))
            {
                await DbCRUD<SignInDb>.UpdateAsync(item.Username, context, put: () => new SignInDb
                {
                    LastSignedIn = item.SignedIn,
                    SignedIn = DefaultValue.UtcNow(),
                    FirstName = firstName,
                    LastName = lastName,
                    LastUpdate = DefaultValue.UtcNow()
                });
            }
            else
            {
                // create new 
                item = new SignInDb()
                {
                    Username = username,
                    FirstName = firstName,
                    LastName = lastName,
                    SocialLogin = DefaultValue.EMPTY_STRING,
                    Runway = GetAlias(context),
                };

                await DbCRUD<SignInDb>.CreateAsync(item, context);
            }
        }

        public static async Task<TokenResponse> AssignAppInfoToTokeAsync(string accountID, string username, TokenResponse tokenResponse, ILambdaContext context)
        {
            TokenResponse responseToken = tokenResponse;
            try
            {
                if (responseToken.StatusCode == (int)ResponseStatus.StatusCode.OK)
                {
                    AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        string dbAccountType = "";
                        if (FormatValue.NotNull(dbItem))
                        {
                            dbAccountType = dbItem.AccountType;
                            if ((AccountType.StringToType(dbAccountType) == AccountType.Type.User) ||
                                (AccountType.StringToType(dbAccountType) == AccountType.Type.Individual))
                            {
                                Profile profile = await AccountOperation.GetProfileAsync(accountID, context);
                                if (FormatValue.NotNull(profile))
                                {
                                    responseToken.FirstName = profile.FirstName;
                                    responseToken.ProfileInfo = JsonConvert.SerializeObject(profile);
                                }
                                await UpdateSignInAsync(username, profile, context);
                            }
                            else
                            {
                                if (AccountType.StringToType(dbAccountType) == AccountType.Type.Organization)
                                {
                                    OrganizationDb dbOrgItem = await DbCRUD<OrganizationDb>.ReadAsync(accountID, context);
                                    if (FormatValue.NotNull(dbOrgItem))
                                    {
                                        responseToken.Organization = dbOrgItem.Name;
                                        // update subscription info
                                        responseToken.SubscriptionInfo = dbItem.SubscriptionInfo;
                                        responseToken.RequireDeterminationLetter = dbOrgItem.TaxExemptVerificationFailed;
                                    }
                                }
                            }

                            responseToken.AccountID = accountID;
                            responseToken.TypeOfAccount = dbAccountType;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::AssignAppInfoToTokeAsync", ex, context);
                throw;
            }
            return responseToken;
        }

        // convert email of phone to account guid
        public static async Task<string> IDFromUsername(string username, ILambdaContext context)
        {
            string accountID = "";

            try
            {
                IDFromUsernameRequest idRequest = new IDFromUsernameRequest()
                {
                    Username = username
                };

                InvokeResponse response = await InvokeAsync("scanpay_id_from_username", JsonConvert.SerializeObject(idRequest), context);

                if (FormatValue.NotNull(response))
                {
                    if (FormatValue.NotNull(response.Payload))
                    {
                        IDFromUsernameResponse idResponse = JsonConvert.DeserializeObject<IDFromUsernameResponse>(MemoryStreamToString(response.Payload));
                        if (FormatValue.NotNull(idResponse))
                        {
                            accountID = idResponse.AccountID;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::IDFromUsername", ex, context);
                throw;
            }

            return accountID;
        }

        public static async Task<string> GetAccountNameAsync(string accountID, ILambdaContext context)
        {
            string name = "";

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                if (FormatValue.NotEmptyValue(dbAccount.Profile))
                {
                    Profile profile = JsonConvert.DeserializeObject<Profile>(dbAccount.Profile);
                    if (FormatValue.NotNull(profile))
                    {
                        name = $"{profile.FirstName} {profile.LastName}";
                    }
                }
            }

            return name;
        }

        public static async Task<string> GetDisplayNameAsync(string accountID, ILambdaContext context)
        {
            string name = await GetAccountNameAsync(accountID, context);
            if (FormatValue.EmptyValue(name.Trim())) 
            {
                name = await GetUsernameAsync(accountID, context);
            }

            return name;
        }


        public static async Task<string> GenerateAccountumberAsync(string accountID, string accountType, ILambdaContext context, int numberLength = 10)
        {
            string accountNumber = "";

            NumberToID numberToID = await DataOperation.GetNumberFromIDAsync(accountID, context);
            if (FormatValue.IsNull(numberToID))
            {
                // doesn't exist -- create it
                string first3 = accountType.Length >= 3 ? accountType.Substring(0, 3) : accountType;
                accountNumber = await DataOperation.GenerateUniqueNumberAsync(first3, accountID, IDType.TypeToString(IDType.Type.Account), context, numberLength);
            }
            else
            {
                accountNumber = numberToID.Number;
            }

            return accountNumber;
        }

        public static async Task<string> GetAccountNumberAsync(string accountID, ILambdaContext context)
        {
            string accountNumber = "";

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                if (FormatValue.NotEmptyValue(dbAccount.AccountNumber))
                {
                    accountNumber = dbAccount.AccountNumber;
                }
                else
                {
                    // empty - generate new
                    accountNumber = await GenerateAccountumberAsync(accountID, dbAccount.AccountType, context);
                    if (FormatValue.NotEmptyValue(accountNumber))
                    {
                        await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                        {
                            AccountNumber = accountNumber,
                            LastUpdate = DefaultValue.UtcNow()
                        });
                    }
                }
            }

            return accountNumber;
        }

        public static void NormalizeAccountForWrite(AccountDb db)
        {
            if (db == null) return;

            db.ProcessorToken ??= DefaultValue.EMPTY_STRING;

            // add other indexed fields here as needed
        }

        public static async Task<string> GetSponsoredCampaignUrlAsync(string individualID, string campaignID, ILambdaContext context)
        {
            string campaignUrl = "";

            SponsoredCampaignImageLocation campaignImageLocation = new SponsoredCampaignImageLocation(individualID, campaignID, context);
            campaignUrl = campaignImageLocation.GetUrl();

            // check if the campaign url is valid
            if (FormatValue.NotEmptyValue(campaignUrl))
            {
                bool isValid = await FormatValue.UrlFileExistsAsync(campaignUrl);
                if (!isValid)
                {
                    campaignUrl = "";
                }
            }

            return campaignUrl;
        }


        public static async Task<SponsoredCampaign> SponsoredCampaignFromDbAsync(SponsoredCampaignDb dbItem, ILambdaContext context)
        {
            SponsoredCampaign item = null;

            if (FormatValue.NotNull(dbItem))
            {
                string organizationName = dbItem.Organization;
                string imageUrl = dbItem.CampaignImageUrl;
                string tagline = dbItem.Tagline;
                string reason = dbItem.Reason;
                string videoUrl = dbItem.CampaignVideoUrl;

                if (FormatValue.NotEmptyValue(dbItem.CampaignID))
                {
                    CampaignInfo campaignInfo = await CampaignOperation.GetCampaignByIDAsync(dbItem.CampaignID, context);
                    if (FormatValue.NotNull(campaignInfo))
                    {
                        if (FormatValue.EmptyValue(organizationName))
                        {
                            organizationName = FormatValue.NotEmptyValue(campaignInfo.OwnerDisplayName) ? campaignInfo.OwnerDisplayName : campaignInfo.OwnerName;
                            if (FormatValue.NotEmptyValue(organizationName))
                            {
                                await DbCRUD<SponsoredCampaignDb>.UpdateAsync(dbItem.SponsoredCampaignID, context, put: () =>
                                    new SponsoredCampaignDb
                                    {
                                        Organization = organizationName,
                                        LastUpdate = DefaultValue.UtcNow()
                                    });
                            }
                        }

                        // campaign url
                        imageUrl = FormatValue.EmptyValue(imageUrl) ? campaignInfo?.ImageUrl : imageUrl;
                        videoUrl = FormatValue.EmptyValue(videoUrl) ? campaignInfo?.VideoUrl : videoUrl;
                        tagline = FormatValue.EmptyValue(tagline) ? campaignInfo?.TagLine : tagline;
                        reason = FormatValue.EmptyValue(reason) ? campaignInfo?.Description : reason;
                    }
                }

                string sponsoredCampaignUrl = await GetSponsoredCampaignUrlAsync(dbItem.IndividualID, dbItem.SponsoredCampaignID, context);
                if (FormatValue.NotEmptyValue(sponsoredCampaignUrl))
                {
                    imageUrl = sponsoredCampaignUrl;
                }
                else
                {
                    imageUrl = FormatValue.NotEmptyValue(imageUrl) ? imageUrl : S3FileLocation.DEFAULT_CAMPAIGN_IMAGE;
                }

                item = new SponsoredCampaign()
                {
                    SponsoredCampaignID = dbItem.SponsoredCampaignID,
                    IndividualID = dbItem.IndividualID,
                    CampaignID = dbItem.CampaignID,
                    CampaignName = dbItem.CampaignName,
                    CampaignImageUrl = imageUrl,
                    CampaignVideoUrl = videoUrl,
                    Reason = reason,
                    CreateDate = dbItem.CreateDate,
                    LastUpdate = dbItem.LastUpdate,
                    Runway = dbItem.Runway,
                    PosterUrl = dbItem.PosterUrl,
                    QRCodeUrl = dbItem.QRCodeUrl,
                    GiveNowUrl = dbItem.GiveNowUrl,
                    LearnMoreUrl = dbItem.LearnMoreUrl,
                    Organization = organizationName,
                    SponsoredAmount = dbItem.SponsoredAmount,
                    Tagline = tagline
                };
            }

            return item;
        }

        public static async Task<List<SponsoredCampaign>> GetSponsoredCampaignsAsync(string individualID, ILambdaContext context, bool useCache = true)
        {
            List<SponsoredCampaign> sponsoredCampaigns = null;
            try
            {
                if (FormatValue.NotEmptyValue(individualID))
                {
                    if (useCache)
                    {
                        sponsoredCampaigns = MemcachedStore.Get<List<SponsoredCampaign>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.SPONSORED_CAMPAIGNS_FORMAT_KEY, individualID), context);
                    }

                    if (FormatValue.IsNull(sponsoredCampaigns))
                    {
                        sponsoredCampaigns = new List<SponsoredCampaign>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_IndividualID", new AttributeValue(individualID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "SponsoredCampaign",
                            IndexName = "IndividualID-index",
                            KeyConditionExpression = "IndividualID = :v_IndividualID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<SponsoredCampaignDb> soponsoredCampaignDbs = DbCRUD<SponsoredCampaignDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(soponsoredCampaignDbs))
                        {
                            await foreach (SponsoredCampaignDb soponsoredCampaignDb in soponsoredCampaignDbs)
                            {
                                sponsoredCampaigns.Add(await SponsoredCampaignFromDbAsync(soponsoredCampaignDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(sponsoredCampaigns))
                                {
                                    if (sponsoredCampaigns.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<SponsoredCampaign>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.SPONSORED_CAMPAIGNS_FORMAT_KEY, individualID), sponsoredCampaigns, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::GetSponsoredCampaigns", ex, context);
                throw;
            }

            // get all transactions for the sponsor
            List<TransactionAmount> sponsoredTransactions = await GetSponsoredTransactionsAsync(individualID, context);

            for (int i = 0; i < sponsoredCampaigns.Count; i++)
            {
                var matching = sponsoredTransactions
                    .Where(x => IsTransactionForSponsoredCampaign(x, sponsoredCampaigns[i]))
                    .ToList();

                sponsoredCampaigns[i].SponsoredAmount = matching.Sum(x => x.Amount);
            }
            return sponsoredCampaigns;
        }

        private static decimal ComputeSponsoredAmount(
            SponsoredCampaign campaign,
            List<TransactionAmount> sponsoredTransactions)
        {
            if (campaign == null || sponsoredTransactions == null)
                return 0m;

            return sponsoredTransactions
                .Where(x => IsTransactionForSponsoredCampaign(x, campaign))
                .Sum(x => x.Amount);
        }

        private static bool IsTransactionForSponsoredCampaign(
            TransactionAmount transaction,
            SponsoredCampaign campaign)
        {
            if (transaction == null || campaign == null)
                return false;

            if (FormatValue.EmptyValue(campaign.CampaignID))
                return false;

            if (FormatValue.NotEmptyValue(transaction.CampaignID))
            {
                return FormatValue.IsEqual(
                    transaction.CampaignID,
                    campaign.CampaignID);
            }

            // Backward compatibility for old records
            bool isSupportedSource =
                FormatValue.IsEqual(transaction.Source, "offering") ||
                FormatValue.IsEqual(transaction.Source, "offer") ||
                FormatValue.IsEqual(transaction.Source, "donate");

            if (isSupportedSource)
            {
                return FormatValue.IsEqual(
                    transaction.SourceID,
                    campaign.CampaignID);
            }

            return false;
        }

        public static async Task<SponsoredCampaign> GetSponsoredCampaignAsync(string individualID, string sponsoredCampaignID, ILambdaContext context, bool useCache = true)
        {
            SponsoredCampaign campaign = null;

            List<SponsoredCampaign> campaigns = await GetSponsoredCampaignsAsync(individualID, context, useCache);
            if (FormatValue.NotNull(campaigns))
            {
                campaign = campaigns.Find(item => FormatValue.IsEqual(item.SponsoredCampaignID, sponsoredCampaignID));
            }

            return campaign;
        }

        public static async Task<SponsoredCampaign> GetSponsoredCampaignByIDAsync(string individualID, string campaignID, ILambdaContext context, bool useCache = true)
        {
            SponsoredCampaign campaign = null;

            List<SponsoredCampaign> campaigns = await GetSponsoredCampaignsAsync(individualID, context, useCache);
            if (FormatValue.NotNull(campaigns))
            {
                campaign = campaigns.Find(item => FormatValue.IsEqual(item.CampaignID, campaignID));
            }

            return campaign;
        }

        public static async Task UpdateSponsoredCampaignAsync(string individualID, string sponsoredCampaignID, SponsoredCampaign sponsoredCampaign, ILambdaContext context)
        {

            try
            {
                if (FormatValue.NotEmptyValue(sponsoredCampaignID))
                {
                    // does the default store exists?
                    SponsoredCampaignDb dbCampaign = await DbCRUD<SponsoredCampaignDb>.ReadAsync(sponsoredCampaignID, context);
                    if (FormatValue.NotNull(dbCampaign))
                    {
                        string imageUrl = dbCampaign.CampaignImageUrl;
                        if (FormatValue.NotEmptyValue(sponsoredCampaign.CampaignImage))
                        {
                            UploadImageRequest uploadImageRequest = new UploadImageRequest()
                            {
                                AccountID = individualID,
                                Image = sponsoredCampaign.CampaignImage,
                                Type = ImageType.TypeToString(ImageType.Type.SponsoredCampaign),
                                TypeID = sponsoredCampaignID
                            };

                            ImageFileAttributes attribute = await FileOperation.UploadImageAsync(uploadImageRequest, context);
                            if (FormatValue.NotNull(attribute))
                            {
                                imageUrl = attribute.Url;
                            }
                        }

                        // only reset when the user has requested to delete the image and the image is empty (i.e. the user has not provided a new image to upload)
                        if ((sponsoredCampaign.DeleteCampaignImage) && FormatValue.EmptyValue(sponsoredCampaign.CampaignImage) && FormatValue.NotEmptyValue(imageUrl))
                        {
                            // Delete the campaign image
                            imageUrl = S3FileLocation.DEFAULT_CAMPAIGN_IMAGE;
                        }

                        string runway = GetAlias(context);
                        await DbCRUD<SponsoredCampaignDb>.UpdateAsync(sponsoredCampaignID, context, put: () =>
                            new SponsoredCampaignDb
                            {
                                CampaignImageUrl = imageUrl,
                                CampaignVideoUrl = FormatValue.NotEmptyValue(sponsoredCampaign.CampaignVideoUrl) ? sponsoredCampaign.CampaignVideoUrl : dbCampaign.CampaignVideoUrl,
                                Reason = FormatValue.NotEmptyValue(sponsoredCampaign.Reason) ? sponsoredCampaign.Reason : dbCampaign.Reason,
                                Tagline = FormatValue.NotEmptyValue(sponsoredCampaign.Tagline) ? sponsoredCampaign.Tagline : dbCampaign.Tagline,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshSponsoredCampaignsCacheAsync(individualID, context, false);
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest($"Sponsored campaign({sponsoredCampaignID}) was not found!");
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::UpdateSponsoredCampaign", ex, context);
                throw;
            }
        }

        public static async Task RemoveSponsoredCampaignAsync(string individualID, string campaignID, ILambdaContext context)
        {
            try
            {
                SponsoredCampaign sponsoredCampaign = await GetSponsoredCampaignByIDAsync(individualID, campaignID, context);
                if (FormatValue.NotNull(sponsoredCampaign))
                {
                    SponsoredCampaignDb dbSponsoredCampaign = await DbCRUD<SponsoredCampaignDb>.ReadAsync(sponsoredCampaign.SponsoredCampaignID, context);
                    if (FormatValue.NotNull(dbSponsoredCampaign))
                    {
                        await DbCRUD<SponsoredCampaignDb>.DeleteAsync(sponsoredCampaign.SponsoredCampaignID, context);
                        await RefreshSponsoredCampaignsCacheAsync(individualID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::RemoveSponsoredCampaignAsync", ex, context);
                throw;
            }
        }

        public static async Task<SponsoredCampaign> SponsoredCampaignExists(string individualID, string campaignID, ILambdaContext context)
        {
            SponsoredCampaign campaign = null;
            List<SponsoredCampaign> campaigns = await GetSponsoredCampaignsAsync(individualID, context);
            if (FormatValue.NotNull(campaigns))
            {
                campaign = campaigns.Find(item => FormatValue.IsEqual(item.CampaignID, campaignID));
            }
            return campaign;
        }

        public static string AddUsernameToData(string url, string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return url;

            var uri = new Uri(url);

            var query =
                System.Web.HttpUtility.ParseQueryString(uri.Query);

            var data = query["data"];

            if (string.IsNullOrWhiteSpace(data))
                return url;

            // Avoid appending twice
            if (data.Split(':').Length == 5)
                return url;

            query["data"] = $"{data}:{username}";

            var builder = new UriBuilder(uri)
            {
                Query = query.ToString()
            };

            return builder.ToString();
        }

        public static async Task<SponsoredCampaign> CreateSponsoredCampaignAsync(string individualID, SponsoredCampaign sponsoredCampaign, ILambdaContext context)
        {
            string sponsoredCampaignID = "";
            try
            {
                if (FormatValue.EmptyValue(individualID))
                {
                    throw ResponseStatusFactory.BadRequest("Individual ID is required.");
                }

                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(individualID, context);
                if (FormatValue.IsNull(dbAccount))
                {
                    throw ResponseStatusFactory.BadRequest("Valid individual account is required to create sponsored campaign.");
                }

                if (FormatValue.NotNull(sponsoredCampaign))
                {
                    if (FormatValue.NotNull(await SponsoredCampaignExists(individualID, sponsoredCampaign.CampaignID, context)))
                    {
                        throw ResponseStatusFactory.Conflict($"Sponsored campaign already exists!");
                    }
                    else
                    {
                        // create QR code for the sponsored campaign
                        CreateCampaignSponsorQRCodeResponse qrCodeResponse = await QRCodeOperation.CreateSponsoredCampaignQRCodeAsync(new CreateCampaignSponsorQRCodeRequest()
                        {
                            AccountID = individualID,
                            QRCodeID = sponsoredCampaign.CampaignID,
                            SponsorUsername = dbAccount.Username
                        }, context);

                        string qrCodeUrl = "";
                        if (FormatValue.NotNull(qrCodeResponse))
                        {
                            qrCodeUrl = qrCodeResponse.Url;
                        }

                        // create poster for the sponsored campaign
                        await QRCodeOperation.PutCreatePosterOnQueueAsync(new CreatePosterRequest()
                        {
                            QRCodeID = sponsoredCampaign.CampaignID,
                            AccountID = individualID,
                            Message = sponsoredCampaign.Reason,
                            Sponsored = true,
                        }, context);

                        // poster location on S3
                        SponsorPosterFileLocation posterLocation = new SponsorPosterFileLocation(individualID, sponsoredCampaign.CampaignID, context);

                        sponsoredCampaignID = FormatValue.NewID();
                        string shortCode = await CreateSponsoredTinyUrlShortCodeAsync(individualID, sponsoredCampaign.CampaignID, sponsoredCampaignID, context);
                        CampaignInfo campaign = await CampaignOperation.GetCampaignByIDAsync(sponsoredCampaign.CampaignID, context);

                        string learnmoreUrl = "";
                        string givenowUrl = "";
                        if (FormatValue.NotNull(campaign))
                        {
                            learnmoreUrl = FormatValue.SponsorUrl(campaign.OwnerID, sponsoredCampaign.CampaignID, context);
                            if (FormatValue.HasQueryParameters(learnmoreUrl))
                            {
                                // append sponsoraccountid to url
                                learnmoreUrl = $"{learnmoreUrl}&sponsoraccountid={individualID}";
                            }
                            else
                            {
                                // add sponsoreaccountid to url
                                learnmoreUrl = $"{learnmoreUrl}?sponsoraccountid={individualID}";
                            }

                            string username = await GetUsernameAsync(individualID, context);
                            givenowUrl = AddUsernameToData(campaign.GiveNowUrl, username);
                        }

                        CampaignInfo campaignInfo = await CampaignOperation.GetCampaignByIDAsync(sponsoredCampaign.CampaignID, context);

                        SponsoredCampaignDb dbSponsoredCampaign = new SponsoredCampaignDb()
                        {
                            IndividualID = individualID,
                            CampaignID = sponsoredCampaign.CampaignID,
                            SponsoredCampaignID = sponsoredCampaignID,
                            CampaignName = sponsoredCampaign.CampaignName,
                            CampaignImageUrl = sponsoredCampaign.CampaignImageUrl,
                            CampaignVideoUrl = sponsoredCampaign.CampaignVideoUrl,
                            Reason = sponsoredCampaign.Reason,
                            Runway = GetAlias(context),
                            QRCodeUrl = qrCodeUrl,
                            PosterUrl = FormatValue.NotNull(posterLocation) ? posterLocation.GetUrl() : "",
                            LearnMoreUrl = learnmoreUrl,
                            GiveNowUrl = givenowUrl,
                            Organization = FormatValue.NotNull(campaignInfo) ? campaignInfo.OwnerDisplayName : ""
                        };

                        await DbCRUD<SponsoredCampaignDb>.CreateAsync(dbSponsoredCampaign, context);
                        await RefreshSponsoredCampaignsCacheAsync(individualID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"AccountOperation::CreateSponsoredCampaignAsync", ex, context);
                throw;
            }
            return FormatValue.NotEmptyValue(sponsoredCampaignID) ? await GetSponsoredCampaignAsync(individualID, sponsoredCampaignID, context) : null;
        }

        public static async Task RefreshSponsoredCampaignsCacheAsync(string individualID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<SponsoredCampaign> campaigns = null;

            if (FormatValue.NotEmptyValue(individualID))
            {
                if (checkCacheExists)
                {
                    campaigns = MemcachedStore.Get<List<SponsoredCampaign>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.SPONSORED_CAMPAIGNS_FORMAT_KEY, individualID), context);
                }

                if (FormatValue.NotNull(campaigns) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    campaigns = await GetSponsoredCampaignsAsync(individualID, context, false);

                    if (campaigns.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<SponsoredCampaign>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.SPONSORED_CAMPAIGNS_FORMAT_KEY, individualID), campaigns, context);
                    }
                }
            }
        }

        public static async Task<string> CreateSponsoredTinyUrlShortCodeAsync(string accountID, string campaignID, string sponsoredCampaignID, ILambdaContext context)
        {
            string shortCode = "";

            if (FormatValue.NotEmptyValue(accountID))
            {
                AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
                if (FormatValue.NotNull(dbAccount))
                {
                    SponsoredCampaign sponsoredCampaign = await GetSponsoredCampaignAsync(accountID, campaignID, context);
                    if (FormatValue.NotNull(sponsoredCampaign))
                    {
                        string url = FormatValue.SponsoredCampaignUrl(accountID, campaignID, context);
                        TinyUrl tinyUrl = await DataOperation.GetTinyUrlFromUrlAsync(url, context);
                        if (FormatValue.IsNull(tinyUrl))
                        {
                            shortCode = await DataOperation.CreateTinyUrlAsync(url, "sponsored_campaign", sponsoredCampaignID, context);
                        }
                        else
                        {
                            shortCode = tinyUrl.ShortCode;
                        }
                    }
                }
            }

            return shortCode;
        }

        public static async Task<GetSponsoredCampaignsDashboardInfoResponse> GetSponsoredCampaignsDashboardInfoAsync(string individualID, ILambdaContext context, bool useCache = true)
        {
            List<SponsoredCampaign> campaigns = await GetSponsoredCampaignsAsync(individualID, context, useCache);
            Profile profile = await GetProfileAsync(individualID, context, useCache);

            return new GetSponsoredCampaignsDashboardInfoResponse()
            {
                SponsoredCampaigns = FormatValue.NotNull(campaigns) ? campaigns : new List<SponsoredCampaign>(),
                IndividualID = individualID,
                image_url = FormatValue.NotNull(profile) ? profile.BioImageUrl : "",
                Message = FormatValue.NotNull(profile) ? profile.Bio : ""
            };
        }

        public static async Task<List<TransactionAmount>> GetSponsoredTransactionsAsync(
            string sponsoredAccountID,
            ILambdaContext context)
        {
            List<TransactionAmount> sponsoredTransactions = new List<TransactionAmount>();
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>
                {
                    [":v_SponsorAccountID"] = new AttributeValue(sponsoredAccountID)
                };

                QueryRequest request = new QueryRequest()
                {
                    TableName = "TransactionAmount",
                    IndexName = "SponsorAccountID-index",
                    KeyConditionExpression = "SponsorAccountID = :v_SponsorAccountID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<TransactionAmountDb> transactionDbs = DbCRUD<TransactionAmountDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(transactionDbs))
                {
                    await foreach (TransactionAmountDb transactionDb in transactionDbs)
                    {
                        TransactionAmount mapped = new TransactionAmount()
                        {
                            Amount = transactionDb.Amount,
                            CampaignName = transactionDb.Campaign,
                            CreateDate = transactionDb.CreateDate,
                            GivingRecord = transactionDb.GivingRecord,
                            OnetimePayRequest = transactionDb.OnetimePayRequestJson,
                            PayeeAccountID = transactionDb.PayeeAccountID,
                            PayeeAccountName = transactionDb.PayeeAccountName,
                            PayerAccountID = transactionDb.PayerAccountID,
                            PayerEmail = transactionDb.PayerEmail,
                            Processor = transactionDb.Processor,
                            Source = transactionDb.Source,
                            SourceID = transactionDb.SourceID,
                            SponsorAccountID = transactionDb.SponsorAccountID,
                            TransactionID = transactionDb.TransactionID,
                            TransactionNumber = transactionDb.TransactionNumber,
                            CampaignID = transactionDb.CampaignID
                        };

                        sponsoredTransactions.Add(mapped);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"PaymentOperation::GetSponsoredTransactionsAsync", ex, context);
                throw;
            }

            return sponsoredTransactions;
        }
    }
}
