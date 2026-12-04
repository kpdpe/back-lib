using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.SimpleEmailV2.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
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
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using EventType = ScanPay.DataModel.Model.EventType;

namespace ScanPay.Account.Model
{
    public class GetAccountQRCodeRequest
    {
        [JsonProperty("account_id")]
        public string AccountID { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class AccountStatusInfo
    {
        [JsonProperty("status")]
        public string Status { get; set; } = "";

        [JsonProperty("last_modified")]
        public DateTime LastModified { get; set; } = DefaultValue.UtcNow();

        [JsonProperty("created")]
        public DateTime Created { get; set; } = DefaultValue.UtcNow();
    }

    public class BaseAccount : BaseLambdaClass
    {
        private static CognitoSettings _cognitoSettings = null;

        protected AccountStatusInfo _statusInfo = null;
        protected AccountInfo _accountInfo = null;

        protected List<AttributeType> _attributes = new List<AttributeType>();
        protected List<AttributeType> _modifiedAttributes = new List<AttributeType>();

        protected string _username = "";
        protected bool _isUsername = false;

        protected BaseAccount()
            : base()
        {
        }

        public BaseAccount(ILambdaContext context)
        : base(context)
        {
        }

        public BaseAccount(string id, ILambdaContext context)
            : base(context)
        {
            ID = id;
        }

        public BaseAccount(string usernameOrID, bool isUsername, ILambdaContext context)
         : base(context)
        {
            _username = usernameOrID;
            _isUsername = isUsername;

            if (!_isUsername)
            {
                ID = usernameOrID;
            }
        }

        public BaseAccount(AccountInfo accountInfo, ILambdaContext context)
            : base(context)
        {
            _accountInfo = accountInfo;
            ID = accountInfo.AccountID;
        }

        public string ID { get; set; } = DefaultValue.EMPTY_STRING;

        public static async Task<bool> ExistsAsync(string accountID, ILambdaContext context)
        {
            AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            return FormatValue.NotNull(dbItem);
        }

        public async Task<string> GetNameAsync()
        {
            string name = "";

            if (await IsOrganizationAccountAsync(ID, _context))
            {
                name = await GetOrganizationNameAsync(ID, _context);
            }
            else
            {
                Profile profile = await AccountOperation.GetProfileAsync(ID, _context);
                if (FormatValue.NotNull(profile))
                {

                    if (FormatValue.NotEmptyValue(profile.FirstName) || FormatValue.NotEmptyValue(profile.LastName))
                    {
                        if (FormatValue.NotEmptyValue(profile.FirstName) && (FormatValue.NotEmptyValue(profile.LastName)))
                        {
                            name = $"{profile.FirstName} {profile.LastName}";
                        }
                        else if (FormatValue.NotEmptyValue(profile.FirstName))
                        {
                            name = profile.LastName;
                        }
                        else if (FormatValue.NotEmptyValue(profile.LastName))
                        {
                            name = profile.FirstName;
                        }
                    }
                    else
                    {
                        name = profile.Username;
                    }
                }
            }

            return name;
        }
        public static async Task<CognitoSettings> GetCognitoSettingsAsync(ILambdaContext context)
        {
            if (FormatValue.IsNull(_cognitoSettings))
            {
                _cognitoSettings = await AccountOperation.GetCognitoSettingsAsync(context);
            }

            return _cognitoSettings;
        }

        protected void SetAttribute(Attribute.Name name, string value)
        {
            AttributeType attribute = Attribute.Get(name, value);
            _modifiedAttributes.Add(attribute);
        }

        protected AttributeType GetAttribute(Attribute.Name name)
        {
            //!TODO:
            //Prepend custom: for custom attributes

            AttributeType attribute = null;

            foreach (AttributeType attrib in _attributes)
            {
                if (FormatValue.IsEqual(attrib.Name, Attribute.GetAttribute(name)))
                {
                    attribute = attrib;
                    break;
                }
            }

            if (FormatValue.IsNull(attribute))
            {
                attribute = new AttributeType()
                {
                    Name = Attribute.GetAttribute(name),
                    Value = ""
                };
            }
            return attribute;
        }

        public async Task<Profile> GetProfileAsync()
        {
            return await GetProfileAsync(ID, _context);
        }

        public static async Task<string> GetProfileImageAsync(string accountID, ILambdaContext context)
        {
            string profileImageUrl = "https://gany-content-145505076425.s3.amazonaws.com/00000000-0000-0000-0000-000000000000/image/profile/default-profile.png";

            if (FormatValue.NotEmptyValue(accountID))
            {
                Profile profile = await GetProfileAsync(accountID, context);
                if (FormatValue.NotNull(profile))
                {
                    profileImageUrl = profile.ImageUrl;
                }
            }

            return profileImageUrl;
        }

        public static async Task<Profile> GetProfileAsync(string accountID, ILambdaContext context, bool useCache = true)
        {
            return await AccountOperation.GetProfileAsync(accountID, context, useCache);
        }

        public async Task<MyWallet> GetWalletAsync(string countryCode = "us")
        {
            return await GetWalletAsync(ID, new GetWalletContent(), _context, countryCode);
        }

        public static async Task<MyWallet> GetWalletAsync(string accountID, GetWalletContent walletContent, ILambdaContext context, string countryCode = "us")
        {
            return await AccountOperation.GetWalletAsync(accountID, walletContent, context, countryCode);
        }

        public static async Task<MyWallet> GetWalletAsync(string accountID, ILambdaContext context, string countryCode = "us")
        {
            return await GetWalletAsync(accountID, new GetWalletContent(), context, countryCode);
        }

        public static async Task<MyWallet> GetWalletAsync(GetWalletRequest request, ILambdaContext context, string countryCode = "us")
        {
            return await WalletOperation.GetWalletAsync(request, context);
        }


        public static async Task<string> GetQRCodeAsync(string accountID, ILambdaContext context)
        {
            string base64QRCode = "";

            try
            {
                GetAccountQRCodeRequest getRequest = new GetAccountQRCodeRequest()
                {
                    AccountID = accountID
                };

                InvokeResponse response = await InvokeAsync("scanpay_get_account_qrcode", JsonConvert.SerializeObject(getRequest), context);
                if (FormatValue.NotNull(response))
                {
                    base64QRCode = MemoryStreamToString(response.Payload);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Account::GetQRCodeUrlAsync", ex, context);
                throw;
            }
            return base64QRCode;
        }

        public async Task DeleteAccountAsync(string accountID)
        {
            try
            {
                string username = await BaseAccount.GetUsernameAsync(accountID, _context);
                if (FormatValue.NotEmptyValue(username))
                {
                    CognitoSettings settings = await GetCognitoSettingsAsync(_context);
                    if (FormatValue.NotNull(settings))
                    {
                        // this operation requires developer credential -- get it from settings
                        AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(_context);
                        if (FormatValue.NotNull(credentials))
                        {
                            string decrptedSecret = await DecryptDataAsync(credentials.Secret);

                            AmazonCognitoIdentityProviderClient provider =
                                new AmazonCognitoIdentityProviderClient(credentials.Key, decrptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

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
                Logger.Error($"Cognito::DeleteAccountAsync", ex, _context);
                throw;
            }
        }


        protected void SendTextMessage(string subject, string message)
        {
            try
            {
                MessageContent messageContent = new MessageContent()
                {
                    Message = message,
                    Subject = subject
                };

                // Fire and forget
                Task.Run(async () => await Publisher.PublishTextMessageAsync(ID, messageContent, _context));
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseLambdaClass::SendTextMessage", ex, _context);
                throw;
            }
        }

        protected void SendEmailMessage(string subject, string message, List<MessageTag> tags, bool asHtml)
        {
            try
            {
                MessageContent messageContent = new MessageContent()
                {
                    Message = message,
                    Subject = subject
                };

                // Fire and forget
                Task.Run(async () => await Publisher.PublishEmailMessageAsync(ID, messageContent, tags, asHtml, _context));
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseLambdaClass::SendEmailMessage", ex, _context);
                throw;
            }
        }

        protected void SendTemplateMessage(string templateName, string subject, Dictionary<string, object> tokenKeyValues, List<MessageTag> tags, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(templateName))
                {
                    MessageContent content = new MessageContent()
                    {
                        Subject = subject,
                        TemplateName = templateName,
                        TokenKeyValues = tokenKeyValues
                    };

                    Task.Run(async () => await Publisher.PublishMessageAsync(ID, content, tags, context));
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseLambdaClass::SendEmailMessage", ex, context);
                throw;
            }
        }

        protected void PushMessage(string subject, string message)
        {
            try
            {
                MessageContent messageContent = new MessageContent()
                {
                    Message = message,
                    Subject = subject
                };

                // Fire and forget
                Task.Run(async () => await Publisher.PublishPushMessageAsync(ID, messageContent, _context));
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseLambdaClass::PushMessage", ex, _context);
                throw;
            }
        }

        public bool IsEmailVerified(string usernameOrEmail)
        {
            string value = GetAttribute(Attribute.Name.EmailVerified).Value;
            return string.Compare(value, "false") == 0;
        }

        public bool IsPhoneVerified(string usernameOrEmail)
        {
            string value = GetAttribute(Attribute.Name.PhoneVerified).Value;
            return string.Compare(value, "false") == 0;
        }

        public void PublishNotification(string subject, string message, List<MessageTag> tags, bool asHtml, string notifyBy = "")
        {
            string notifyMethod = NotificationType.TypeToString(NotificationType.Type.TextNotification);

            if (FormatValue.NotEmptyValue(notifyBy))
            {
                notifyMethod = notifyBy;
            }

            switch (NotificationType.StringToType(notifyBy))
            {
                case NotificationType.Type.TextNotification:
                    SendTextMessage(subject, message);
                    break;

                case NotificationType.Type.EmailNotification:
                    SendEmailMessage(subject, message, tags, asHtml);
                    break;

                case NotificationType.Type.PushNotification:
                    PushMessage(subject, message);
                    break;

                default:
                    SendTextMessage(subject, message);
                    break;
            }
        }


        protected async Task RemoveWalletsAsync(DeleteAccountPayloadData data)
        {
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_AccountID", new AttributeValue(data.AccountID));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "MyWallet",
                    IndexName = "AccountID-index",
                    KeyConditionExpression = "AccountID = :v_AccountID",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<WalletDb> wallets = DbCRUD<WalletDb>.QueryAsync(request, _context);
                if (FormatValue.NotNull(wallets))
                {
                    List<string> walletIDs = new List<string>();
                    await foreach (WalletDb wallet in wallets)
                    {
                        walletIDs.Add(wallet.WalletID);
                    }

                    // remove wallets attached to the account
                    await DbCRUD<WalletDb>.DeleteAsync(walletIDs, _context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseAccount::RemoveMyWallet", ex, _context);
                throw;
            }
        }

        protected async Task RemoveS3esourcesAsync(DeleteAccountPayloadData data)
        {
            await S3CloudStorage.DeleteAccountResources(data.AccountID, _context);
        }

        protected virtual async Task DeleteAsync()
        {
            // account type to override to remove resources
            await Task.FromResult(0);
        }

        protected async Task RemoveResourcesAsync(DeleteAccountPayloadData data)
        {
            if (FormatValue.NotNull(data))
            {
                // remove account type resources
                await DeleteAsync();

                // remove wallets associated to the account
                await RemoveWalletsAsync(data);

                // remove s3 resources for the account 
                await RemoveS3esourcesAsync(data);

                // remove from cognito
                await DeleteAccountAsync(data.AccountID);

                // delete it as an account after all resources have been scrubbed
                await DbCRUD<AccountDb>.DeleteAsync(data.AccountID, _context);
            }
        }

        public async Task ProcessDeleteAccount(DeleteAccountPayloadData data)
        {
            if (FormatValue.NotNull(data))
            {
                // free up resources tied to the account
                await RemoveResourcesAsync(data);
            }
        }

        public static async Task RemoveAsync(string accountID, ILambdaContext context)
        {
            await AccountOperation.DeleteAsync(accountID, context);
        }

        public static async Task DeleteAccountAsync(string accountID, ILambdaContext context)
        {
            try
            {
#if false
                RemoveAccountRequest request = new RemoveAccountRequest()
                {
                    AccountID = accountID
                };

                InvokeResponse responseImage = await InvokeAsync("scanpay_remove_account", JsonConvert.SerializeObject(request), context);
#else
                await AccountOperation.DeleteAsync(accountID, context);
#endif
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseAccount::DeleteAccountAsync", ex, context);
                throw;
            }
        }

        public static async Task DeleteAccountsAsync(List<string> accountIDs, ILambdaContext context)
        {
            foreach (string accountID in accountIDs)
            {
                await DeleteAccountAsync(accountID, context);
            }
        }

        public async Task RemoveExistingAccountsAsync(string phoneNumber)
        {
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_Phone", new AttributeValue(phoneNumber));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Account",
                    IndexName = "Phone-index",
                    KeyConditionExpression = "Phone = :v_Phone",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<AccountDb> accounts = DbCRUD<AccountDb>.QueryAsync(request, _context);
                if (FormatValue.NotNull(accounts))
                {
                    List<string> accountIDsToRemove = new List<string>();
                    await foreach (AccountDb account in accounts)
                    {
                        accountIDsToRemove.Add(account.AccountID);
                    }

                    await DeleteAccountsAsync(accountIDsToRemove, _context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User::RemoveExistingAccountsAsync", ex, _context);
                throw;
            }
        }

        public static async Task<string> FindByPhoneAsync(string phoneNumber, ILambdaContext context)
        {
            string accountID = "";
            try
            {
                var attrValues = new Dictionary<string, AttributeValue>();
                attrValues.Add(":v_Phone", new AttributeValue(phoneNumber));

                QueryRequest request = new QueryRequest()
                {
                    TableName = "Account",
                    IndexName = "Phone-index",
                    KeyConditionExpression = "Phone = :v_Phone",
                    ExpressionAttributeValues = attrValues
                };

                IAsyncEnumerable<AccountDb> accounts = DbCRUD<AccountDb>.QueryAsync(request, context);
                if (FormatValue.NotNull(accounts))
                {
                    DateTime? createTime = null;
                    await foreach (AccountDb account in accounts)
                    {
                        if (FormatValue.EmptyValue(accountID))
                        {
                            accountID = account.AccountID;
                            createTime = account.CreateDate;
                        }
                        else
                        {
                            if (account.CreateDate > createTime)
                            {
                                accountID = account.AccountID;
                                createTime = account.CreateDate;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User::Exists", ex, context);
                throw;
            }

            return accountID;
        }

        public static async Task<string> FindByEmailAsync(string email, ILambdaContext context)
        {
            return await AccountOperation.FindByEmailAsync(email, context);
        }

        protected static string GetAccountID(List<AttributeType> attributes)
        {
            string accountID = "";

            foreach (AttributeType attribute in attributes)
            {
                if (FormatValue.IsEqual(attribute.Name, Attribute.GetAttribute(Attribute.Name.ID)))
                {
                    accountID = attribute.Value;

                }
            }

            return accountID;
        }

        public static async Task<string> GetOrganizationNameAsync(string organizationID, ILambdaContext context)
        {
            string organizationName = "";

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrg = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrg))
                {
                    organizationName = dbOrg.Name;

                    if (FormatValue.NotEmptyValue(dbOrg.DisplayName))
                    {
                        // not empty and not equal to organization name, org name = display name
                        if (FormatValue.NotEqual(dbOrg.Name, dbOrg.DisplayName))
                        {
                            organizationName = dbOrg.DisplayName;
                        }
                    }
                }
            }

            return organizationName;
        }

        protected static string GetEmail(List<AttributeType> attributes)
        {
            string email = "";

            foreach (AttributeType attribute in attributes)
            {
                if (FormatValue.IsEqual(attribute.Name, Attribute.GetAttribute(Attribute.Name.Email)))
                {
                    email = attribute.Value;

                }
            }

            return email;
        }

        public static async Task<string> GetAccountIDByEmailAsync(string email, ILambdaContext context)
        {
            string accountID = "";
            try
            {
                if (FormatValue.IsEmail(email))
                {
                    CognitoSettings settings = await GetCognitoSettingsAsync(context);

                    AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(context);
                    if (FormatValue.NotNull(credentials))
                    {
                        string decrptedSecret = await DataOperation.DecryptDataAsync(credentials.Secret, "", context);

                        AmazonCognitoIdentityProviderClient provider =
                            new AmazonCognitoIdentityProviderClient(credentials.Key, decrptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context)));

                        ListUsersRequest usersRequest = new ListUsersRequest()
                        {
                            Filter = $"email = \"{email}\"",
                            UserPoolId = settings.PoolID
                        };

                        ListUsersResponse usersResponse = await provider.ListUsersAsync(usersRequest);
                        if (usersResponse.Users.Count >= 1)
                        {
                            // just take the 1st as there might be multiple 
                            accountID = usersResponse.Users[0].Attributes.Find(attr => attr.Name == "sub").Value;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User::GetAccountIDByEmailAsync", ex, context);
                throw;
            }
            return accountID;
        }

        public static async Task<string> ExistsInCognitoByPhoneNumberAsync(string phoneNumber, string countryCode, ILambdaContext context)
        {
            string accountID = "";
            try
            {
                if (FormatValue.EmptyValue(countryCode))
                {
                    return "";
                }

                Dictionary<string, object> htbl = await CountryList.GetCountriesTableByCodeAsync(context);
                if (FormatValue.NotNull(htbl))
                {
                    string upperCaseCountryCode = countryCode.ToUpper();
                    string dialCode = "";

                    if (htbl.ContainsKey(upperCaseCountryCode))
                    {
                        Country country = (Country)htbl[upperCaseCountryCode];
                        dialCode = country.DialCode;
                    }

                    if (FormatValue.NotEmptyValue(dialCode))
                    {
                        if (FormatValue.ValidPhoneNumber(ref phoneNumber, dialCode))
                        {
                            CognitoSettings settings = await GetCognitoSettingsAsync(context);

                            AmazonCognitoIdentityProviderClient provider =
                                new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(GetRegion(context)));

                            ListUsersRequest usersRequest = new ListUsersRequest()
                            {
                                Filter = string.Format("{0} = \"{1}\"", "phone_number", phoneNumber),
                                UserPoolId = settings.PoolID
                            };

                            ListUsersResponse usersResponse = await provider.ListUsersAsync(usersRequest);

                            if (usersResponse.Users.Count == 1)
                            {
                                accountID = usersResponse.Users[0].Attributes[(int)Attribute.Name.ID].Value;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //Logger.LogError("User::ExistsInCognitoByPhoneNumberAsync", ex, context);
            }

            return accountID;
        }

        public static async Task<Tuple<string, string, string>> ExistsInCognitoByNameAsync(
            string usernameOrEmail,
            ILambdaContext context)
        {
            if (string.IsNullOrWhiteSpace(usernameOrEmail))
                return null;

            usernameOrEmail = usernameOrEmail.Trim();

            try
            {
                CognitoSettings settings = await GetCognitoSettingsAsync(context);
                if (settings == null || FormatValue.EmptyValue(settings.PoolID))
                    throw ResponseStatusFactory.BadRequest("Cognito settings not found.");

                var region = RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context));

                // Uses Lambda execution role automatically.
                using var provider = new AmazonCognitoIdentityProviderClient(region);

                try
                {
                    var userResponse = await provider.AdminGetUserAsync(new AdminGetUserRequest
                    {
                        UserPoolId = settings.PoolID,
                        Username = usernameOrEmail
                    });

                    if (userResponse != null)
                    {
                        return new Tuple<string, string, string>(
                            userResponse.UserStatus,
                            GetAccountID(userResponse.UserAttributes),
                            GetEmail(userResponse.UserAttributes));
                    }
                }
                catch (UserNotFoundException)
                {
                    // Continue to email lookup.
                }

                if (usernameOrEmail.Contains("@"))
                {
                    string email = usernameOrEmail
                        .Trim()
                        .ToLowerInvariant()
                        .Replace("\\", "\\\\")
                        .Replace("\"", "\\\"");

                    var listResponse = await provider.ListUsersAsync(new ListUsersRequest
                    {
                        UserPoolId = settings.PoolID,
                        Filter = $"email = \"{email}\"",
                        Limit = 1
                    });

                    var matchedUser = listResponse.Users?.FirstOrDefault();

                    if (matchedUser != null)
                    {
                        return new Tuple<string, string, string>(
                            matchedUser.UserStatus,
                            GetAccountID(matchedUser.Attributes),
                            GetEmail(matchedUser.Attributes));
                    }
                }

                return null;
            }
            catch (UserNotFoundException)
            {
                return null;
            }
            catch (ResponseStatusException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.Error($"User::ExistsInCognitoByNameAsync usernameOrEmail={usernameOrEmail}", ex, context);
                throw;
            }
        }
        public static async Task<string> GetUsernameAsync(string accountID, ILambdaContext context)
        {
            string username = "";

            try
            {
                CognitoSettings settings = await GetCognitoSettingsAsync(context);
                AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(context);
                if (FormatValue.NotNull(credentials))
                {
                    string decrptedSecret = await DataOperation.DecryptDataAsync(credentials.Secret, "", context);

                    AmazonCognitoIdentityProviderClient provider =
                        new AmazonCognitoIdentityProviderClient(credentials.Key, decrptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(context)));
                    ListUsersRequest usersRequest = new ListUsersRequest()
                    {
                        Filter = $"sub = \"{accountID}\"",
                        UserPoolId = settings.PoolID
                    };

                    ListUsersResponse usersResponse = await provider.ListUsersAsync(usersRequest);
                    if (FormatValue.NotNull(usersResponse))
                    {
                        if (usersResponse.Users.Count != 1)
                        {
                            throw ResponseStatusFactory.NotFound($"Invalid id={accountID}, no user found or more than 1 user match the id.");                            
                        }

                        if (FormatValue.NotNull(usersResponse.Users))
                        {
                            username = usersResponse.Users[0].Username;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User::GetUsernameAsync", ex, context);
                throw;
            }

            return username;
        }

        public async Task<string> IDToUsernameAsync(string id)
        {
            try
            {
                if (!_isUsername)
                {
                    string username = await GetUsernameAsync(id, _context);
                    if (FormatValue.NotEmptyValue(username))
                    {
                        _username = username;
                        _isUsername = true;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User::IDToUsername", ex, _context);
                throw;
            }

            return _username;
        }

        protected async Task<Tuple<List<AttributeType>, AccountStatusInfo>> GetAccountAttributesAsync(string usernameOrEmail)
        {
            Tuple<List<AttributeType>, AccountStatusInfo> tpl = null;

            try
            {
                List<AttributeType> attributes = null;

                CognitoSettings settings = await GetCognitoSettingsAsync(_context);
                AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(_context);
                if (FormatValue.NotNull(credentials))
                {
                    string decrptedSecret = await DataOperation.DecryptDataAsync(credentials.Secret, "", _context);

                    AmazonCognitoIdentityProviderClient provider =
                        new AmazonCognitoIdentityProviderClient(credentials.Key, decrptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                    AdminGetUserRequest userRequest = new AdminGetUserRequest()
                    {
                        Username = usernameOrEmail,
                        UserPoolId = settings.PoolID
                    };

                    AdminGetUserResponse userResponse = await provider.AdminGetUserAsync(userRequest);

                    if (FormatValue.NotNull(userResponse))
                    {
                        AccountStatusInfo status = new AccountStatusInfo()
                        {
                            Created = userResponse.UserCreateDate.Value,
                            LastModified = userResponse.UserLastModifiedDate.Value,
                            Status = userResponse.UserStatus
                        };

                        attributes = userResponse.UserAttributes;

                        tpl = new Tuple<List<AttributeType>, AccountStatusInfo>(attributes, status);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User::LoadUserAttributes", ex, _context);
                throw;
            }

            return tpl;
        }

#if false
        public async Task<MyCryptoWallet> GetCryptoWalletAsync(string countryCode="us")
        {
            return await GetCryptoWalletAsync(ID, _context, countryCode);
        }
#endif


        public async Task InitializeAsync()
        {
            if ((!_isUsername) || FormatValue.EmptyValue(_username))
            {
                // is an accountID 
                _username = await IDToUsernameAsync(ID);
            }

            Tuple<List<AttributeType>, AccountStatusInfo> tpl = await GetAccountAttributesAsync(_username);

            _attributes = tpl.Item1;
            _statusInfo = tpl.Item2;

            if (FormatValue.EmptyValue(ID))
            {
                ID = GetAccountID(tpl.Item1);
            }
        }

        public static async Task<BaseAccount> GetAccountByIDAsync(string id, ILambdaContext context)
        {
            BaseAccount account = null;

            try
            {
                account = new BaseAccount(id, false, context);
                await account.InitializeAsync();
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Account::GetAccountByIDAsync", ex, context);
                throw;
            }

            return account;
        }

        public static async Task<BaseAccount> GetAccountByUsernameAsync(string username, ILambdaContext context)
        {
            BaseAccount account = null;

            try
            {
                account = new BaseAccount(username, true, context);
                await account.InitializeAsync();
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Account::GetAccountByUsernameAsync", ex, context);
                throw;
            }

            return account;
        }


        protected void SendWelcomeMessage(string firstName)
        {
#if false
            Hashtable tokenValueKeys = new Hashtable()
            {
                {ContentToken.TypeToToken(ContentToken.Type.FirstName), firstName }
            };

            SendTemplateMessage(PlatformContentTemplate.TemplateToName(PlatformContentTemplate.Template.Welcome),
                "Welcome",
                tokenValueKeys, _context);
#endif
        }

        protected static async Task<Profile> GetProfileObjectAsync(string accountID, ILambdaContext context)
        {
            Profile profile = null;

            AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(accountID, context);
            if (FormatValue.NotNull(dbAccount))
            {
                string profileJson = dbAccount.Profile;
                if (FormatValue.NotEmptyValue(profileJson))
                {
                    profile = JsonConvert.DeserializeObject<Profile>(profileJson);
                }
                else
                {
                    // first time - initial setting 
                    profile = new Profile()
                    {
                        AccountStatus = dbAccount.AccountStatus,
                        AccountType = dbAccount.AccountType,
                        ID = accountID,
                        Email = dbAccount.Email,
                        Username = dbAccount.Username,
                        Phone = dbAccount.Phone
                    };

                    // update account
                    await DbCRUD<AccountDb>.UpdateAsync(accountID, context, put: () => new AccountDb
                    {
                        Profile = JsonConvert.SerializeObject(profile),
                        LastUpdate = DefaultValue.UtcNow()
                    });
                }
            }

            return profile;
        }

        public async Task CreateAccountAsync(CreateAccountPayloadData data)
        {
            if (FormatValue.NotNull(data))
            {
                Profile profile = await GetProfileAsync(ID, _context);
                if (FormatValue.NotNull(profile))
                {
                    CreateAccountQRCodeResponse qrCodeResponse = null;

                    string walletID = DefaultValue.EMPTY_STRING;
                    string qrCodeID = DefaultValue.EMPTY_STRING;

                    AccountDb dbAccount = await DbCRUD<AccountDb>.ReadAsync(ID, _context);
                    if (FormatValue.NotNull(dbAccount))
                    {
                        // update
                        walletID = dbAccount.WalletID;
                        if (FormatValue.EmptyValue(walletID))
                        {
                            walletID = await WalletOperation.CreateWalletAsync(ID, data.Currency, _context);
                        }

                        qrCodeID = dbAccount.QRCodeID;
                        if (FormatValue.EmptyValue(qrCodeID))
                        {
                            qrCodeResponse = await QRCodeOperation.CreateAccountQRCodeAsync(data.AccountID, _context);
                            if (FormatValue.NotNull(qrCodeResponse))
                            {
                                qrCodeID = qrCodeResponse.QRCodeID;
                            }
                        }

                        await DbCRUD<AccountDb>.UpdateAsync(ID, _context, put: () => new AccountDb
                        {
                            AccountType = data.Type,
                            QRCodeID = qrCodeID,
                            WalletID = walletID,
                            Preference = JsonConvert.SerializeObject(new Dictionary<string, object>()),
                            Phone = FormatValue.NotEmptyValue(profile.Phone) ? profile.Phone : DefaultValue.EMPTY_STRING,
                            AccountStatus = AccountStatus.StatusToString(AccountStatus.Status.Confirmed),
                            LastUpdate = DefaultValue.UtcNow()
                        });
                    }
                    else
                    {
                        // creates
                        walletID = await WalletOperation.CreateWalletAsync(ID, data.Currency, _context);
                        qrCodeResponse = await QRCodeOperation.CreateAccountQRCodeAsync(data.AccountID, _context);
                        if (FormatValue.NotNull(qrCodeResponse))
                        {
                            qrCodeID = qrCodeResponse.QRCodeID;
                        }

                        AccountDb dbItem = new AccountDb()
                        {
                            AccountID = ID,
                            CreateDate = DefaultValue.UtcNow(),
                            AccountType = data.Type,
                            QRCodeID = qrCodeID,
                            WalletID = walletID,
                            Preference = JsonConvert.SerializeObject(new Dictionary<string, object>()),
                            Phone = FormatValue.NotEmptyValue(profile.Phone) ? profile.Phone : DefaultValue.EMPTY_STRING,
                            Username = profile.Username,
                            Email = FormatValue.NotEmptyValue(profile.Email) ? profile.Email : DefaultValue.EMPTY_STRING,
                            CountryCode = data.Country,
                            CurrencyCode = data.Currency,
                            AccountStatus = AccountStatus.StatusToString(AccountStatus.Status.Confirmed),
                            Notes = data.Notes,
                            Partner = FormatValue.NotEmptyValue(data.Partner) ? data.Partner : DefaultValue.EMPTY_STRING,
                            Runway = GetAlias(_context),
                            AppName = AppNames.ToFriendlyString(GetAliasApp(_context))
                        };

                        AccountOperation.NormalizeAccountForWrite(dbItem);
                        await DbCRUD<AccountDb>.CreateAsync(dbItem, _context);
                    }

                    // attach referral info for the account 
                    await ReferralOperation.GetReferralInfoAsync(ID, _context);
                }
            }
        }

        public async Task RequestInviteAsync(List<string> contactAccountIDs)
        {
            try
            {
                InviteRequest requestInvite = new InviteRequest()
                {
                    AccountID = ID,
                    ContactAccountIDs = contactAccountIDs
                };

                await InvokeAsync("scanpay_request_invite", JsonConvert.SerializeObject(requestInvite), _context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"User::RequestInviteAsync", ex, _context);
                throw;
            }
        }

        public virtual async Task CompleteCreateAccountAsync(CreateAccountPayloadData payload)
        {
            await Task.FromResult(0);
        }

        // lambda trigger to continue account creation process
        public async Task ProcessCreateAccountAsync(CreateAccountPayloadData data)
        {
            if (FormatValue.NotNull(data))
            {
                // created successfully in Cognito - now create cupport in scanpay
                await CreateAccountAsync(data);

                // user and organization account to override to finish up the needed supporting resources 
                await CompleteCreateAccountAsync(data);

                // CRM trigger notification
                await NotificationOperation.TriggerCRMEventAsync(data.AccountID, CRMTriggerType.TypeToString(CRMTriggerType.Type.OpenAccount),
                    EventType.TypeToString(EventType.Type.Account), data.AccountID, _context);

                if (FormatValue.NotEmptyValue(data.ReferralProgramCode)) 
                {
                    ReferralProgram program = await ReferralOperation.GetReferralProgramByCodeAsync(data.ReferralProgramCode, _context);
                    if (FormatValue.NotNull(program)) 
                    {
                        // update referrer program
                        await ReferralOperation.UpdateReferrerProgramAsync(data.AccountID, program, _context);
                    }
                }
            }
        }

        public async Task PostCreateAsync(string id, string firstname, string countryCode, string currencyCode, string type, string notes, string orgInfo, string partner, bool silentMode, string referralProgramCode)
        {
            try
            {
                if (AccountType.StringToType(type) == AccountType.Type.User ||
                    AccountType.StringToType(type) == AccountType.Type.Individual ||
                    AccountType.StringToType(type) == AccountType.Type.Member ||
                    AccountType.StringToType(type) == AccountType.Type.Admin ||
                    AccountType.StringToType(type) == AccountType.Type.Investor ||
                    AccountType.StringToType(type) == AccountType.Type.Sponsor ||
                    AccountType.StringToType(type) == AccountType.Type.Staff)
                {
                    // put in processing queue to finish up account creation - return quickly to avoid taking too long... causing timeout
                    CreateAccountPayloadData data = new CreateAccountPayloadData()
                    {
                        AccountID = id,
                        FirstName = firstname,
                        Country = countryCode,
                        Currency = currencyCode,
                        Type = type,
                        Notes = notes,
                        Partner = partner,
                        SilentMode = silentMode,
                        OrgInfo = orgInfo,
                        ReferralProgramCode = referralProgramCode
                    };

                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessAccount),
                        AppName = AWSBaseClass.GetAliasApp(_context),
                        Runway = AWSBaseClass.GetAlias(_context),
                        Data = JsonConvert.SerializeObject(data),
                        Type = PayloadType.TypeToString(PayloadType.Type.CreateAccount)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessAccount, payload, _context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Account::PostCreate", ex, _context);
                throw;
            }
        }

        protected async Task<Settings> GetAccountSettingsAsync()
        {
            return await AccountOperation.GetSettingsAsync(ID, _context);
        }

        public static async Task<string> GetAccountTypeAsync(string accountID, ILambdaContext context)
        {
            return await AccountOperation.GetAccountTypeAsync(accountID, context);
        }

        public async Task MoneyMovementNotificationAsync(SettingTypes.MoneyMovement movement, string subject, string message)
        {
            try
            {
                Settings settings = await GetAccountSettingsAsync();
                if (FormatValue.IsNull(settings))
                {
                    return;
                }

                NotificationSettings notificationSettings = settings.Notification;
                switch (movement)
                {
                    case SettingTypes.MoneyMovement.MoneyPaid:
                        {
                            ScanPay.Account.Model.Notification emailSettings = notificationSettings.GetEmailNotificationSettings();
                            if (emailSettings.IsSet(SettingTypes.NotificationSetting.EmailOnPayment))
                            {
                                await PublishNotificationByEmailAsync(ID, subject, message, null);
                            }

                            ScanPay.Account.Model.Notification textSettings = notificationSettings.GetTextNotificationSettings();
                            if (textSettings.IsSet(SettingTypes.NotificationSetting.TextOnPayment))
                            {
                                await PublishNotificationByTextAsync(ID, subject, message);
                            }

                            ScanPay.Account.Model.Notification pushSettings = notificationSettings.GetPushNotificationSettings();
                            if (textSettings.IsSet(SettingTypes.NotificationSetting.PushOnPayment))
                            {
                                await PublishNotificationByPushAsync(ID, subject, message);
                            }
                        }
                        break;

                    case SettingTypes.MoneyMovement.MoneyDeposited:
                    case SettingTypes.MoneyMovement.MoneyReceived:
                        {
                            ScanPay.Account.Model.Notification emailSettings = notificationSettings.GetEmailNotificationSettings();
                            if (emailSettings.IsSet(SettingTypes.NotificationSetting.EmailOnMoneyReceived))
                            {
                                await PublishNotificationByEmailAsync(ID, subject, message, null);
                            }

                            ScanPay.Account.Model.Notification textSettings = notificationSettings.GetTextNotificationSettings();
                            if (textSettings.IsSet(SettingTypes.NotificationSetting.TextOnMoneyReceived))
                            {
                                await PublishNotificationByTextAsync(ID, subject, message);
                            }

                            ScanPay.Account.Model.Notification pushSettings = notificationSettings.GetPushNotificationSettings();
                            if (textSettings.IsSet(SettingTypes.NotificationSetting.PushOnMoneyReceived))
                            {
                                await PublishNotificationByPushAsync(ID, subject, message);
                            }
                        }
                        break;

                    case SettingTypes.MoneyMovement.MoneyRequested:
                        {
                            ScanPay.Account.Model.Notification emailSettings = notificationSettings.GetEmailNotificationSettings();
                            if (emailSettings.IsSet(SettingTypes.NotificationSetting.EmailOnMoneyRequested))
                            {
                                await PublishNotificationByEmailAsync(ID, subject, message, null);
                            }
                        }
                        break;

                    case SettingTypes.MoneyMovement.MoneyRequestDeclined:
                        {
                            ScanPay.Account.Model.Notification emailSettings = notificationSettings.GetEmailNotificationSettings();
                            if (emailSettings.IsSet(SettingTypes.NotificationSetting.EmailOnDeclinedRequest))
                            {
                                await PublishNotificationByEmailAsync(ID, subject, message, null);
                            }
                        }
                        break;

                    case SettingTypes.MoneyMovement.MoneyWithdraw:
                    case SettingTypes.MoneyMovement.MoneySent:
                        {
                            ScanPay.Account.Model.Notification emailSettings = notificationSettings.GetEmailNotificationSettings();
                            if (emailSettings.IsSet(SettingTypes.NotificationSetting.EmailOnMoneySent))
                            {
                                await PublishNotificationByEmailAsync(ID, subject, message, null);
                            }

                            ScanPay.Account.Model.Notification textSettings = notificationSettings.GetTextNotificationSettings();
                            if (textSettings.IsSet(SettingTypes.NotificationSetting.TextOnMoneySent))
                            {
                                await PublishNotificationByTextAsync(ID, subject, message);
                            }

                            ScanPay.Account.Model.Notification pushSettings = notificationSettings.GetPushNotificationSettings();
                            if (textSettings.IsSet(SettingTypes.NotificationSetting.PushOnMoneySent))
                            {
                                await PublishNotificationByPushAsync(ID, subject, message);
                            }
                        }
                        break;

                    default:
                        break;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"FundingAPIService::MoneyMovementNotificationAsync", ex, _context);
                throw;
            }
        }

        protected async Task PublishNotificationByPushAsync(string accountID, string subject, string message)
        {
            // FOR NOW: Text Messaging... Push Later
            MessageContent content = new MessageContent()
            {
                Message = message,
                Subject = subject
            };

            await Publisher.PublishTextMessageAsync(accountID, content, _context);
        }

        public virtual async Task<string> GetEmailAsync()
        {
            string email = "";

            string accountType = await GetAccountTypeAsync(ID, _context);
            if (AccountType.StringToType(accountType) != AccountType.Type.Organization)
            {
                Profile profile = await GetProfileAsync(ID, _context);
                if (FormatValue.NotNull(profile))
                {
                    email = profile.Email;
                }
            }

            return email;
        }

        public virtual async Task<string> GetPhoneNumberAsync()
        {
            string phone = "";

            string accountType = await GetAccountTypeAsync(ID, _context);
            if (AccountType.StringToType(accountType) != AccountType.Type.Organization)
            {
                Profile profile = await GetProfileAsync(ID, _context);
                if (FormatValue.NotNull(profile))
                {
                    phone = profile.Phone;
                }
            }

            return phone;
        }

        public virtual async Task<string> GetUsernameAsync()
        {
            string username = "";

            string accountType = await GetAccountTypeAsync(ID, _context);
            if (AccountType.StringToType(accountType) != AccountType.Type.Organization)
            {
                Profile profile = await GetProfileAsync(ID, _context);
                if (FormatValue.NotNull(profile))
                {
                    username = profile.Username;
                }
            }

            return username;
        }

        protected async Task PublishNotificationByEmailAsync(string accountID, string subject, string message, List<MessageTag> tags)
        {
            string email = await GetEmailAsync();
            if (FormatValue.NotEmptyValue(email))
            {
                MessageContent content = new MessageContent()
                {
                    Message = message,
                    Subject = subject
                };

                await Publisher.PublishMessageAsync(accountID, content, tags, _context);
            }
        }

        protected async Task PublishNotificationByTextAsync(string accountID, string subject, string message)
        {
            string phoneNumber = await GetPhoneNumberAsync();
            if (FormatValue.NotEmptyValue(phoneNumber))
            {
                MessageContent content = new MessageContent()
                {
                    Message = message,
                    Subject = subject
                };

                await Publisher.PublishTextMessageAsync(accountID, content, _context);
            }
        }

        public static async Task<bool> IsOrganizationAccountAsync(string accountID, ILambdaContext context)
        {
            string type = "";
            try
            {
                type = await GetAccountTypeAsync(accountID, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Account::IsOrganization", ex, context);
                throw;
            }

            return AccountType.StringToType(type) == AccountType.Type.Organization || AccountType.StringToType(type) == AccountType.Type.Merchant || AccountType.StringToType(type) == AccountType.Type.Company;
        }

        public static async Task<bool> IsIndividualAccountAsync(string accountID, ILambdaContext context)
        {
            string type = "";
            try
            {
                type = await GetAccountTypeAsync(accountID, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Account::IsIndividual", ex, context);
                throw;
            }

            return AccountType.StringToType(type) == AccountType.Type.Individual;
        }

        public static async Task<bool> IsStaffAccountAsync(string accountID, ILambdaContext context)
        {
            string type = "";
            try
            {
                type = await GetAccountTypeAsync(accountID, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"Account::IsIndividual", ex, context);
                throw;
            }

            return AccountType.StringToType(type) == AccountType.Type.Staff;
        }

        public static async Task<Cognito> GetCognitoInstanceAsync(ILambdaContext context)
        {
            CognitoSettings settings = await BaseAccount.GetCognitoSettingsAsync(context);
            return new Cognito(settings, context);
        }

        public static async Task<string> CreateAsync(CreateAccountRequest request, ILambdaContext context)
        {
            string id = "";

            Cognito cognito = await BaseAccount.GetCognitoInstanceAsync(context);
            if (FormatValue.NotNull(cognito))
            {
                id = await cognito.CreateAccountAsync(request);

                // create the account in accountDb
                if (FormatValue.NotEmptyValue(id))
                {
                    Profile profile = new Profile()
                    {
                        Email = request.Email,
                        Phone = request.PhoneNumber,
                        Username = request.Username,
                        ID = id,
                        AccountType = request.AccountType
                    };

                    AccountDb item = new AccountDb()
                    {
                        AccountID = id,
                        CreateDate = DefaultValue.UtcNow(),
                        Email = request.Email,
                        Username = request.Username,
                        AccountType = request.AccountType,
                        AccountStatus = AccountStatus.StatusToString(AccountStatus.Status.Created),
                        AppName = GetAliasApp(context),
                        Runway = GetAlias(context),
                        CountryCode = request.CountryCode,
                        CurrencyCode = request.CurrenyCode,
                        Phone = request.PhoneNumber,
                        Partner = request.Partner,
                        Notes = request.Notes,
                        Profile = JsonConvert.SerializeObject(profile)
                    };

                    AccountOperation.NormalizeAccountForWrite(item); 
                    await DbCRUD<AccountDb>.CreateAsync(item, context);

                    // attach referral info for the account
                    await ReferralOperation.GetReferralInfoAsync(id, context);
                }
            }
            return id;
        }

        public static async Task<string> CreateCognitoAccountAsync(string accountType, string username, string password, string email, string phoneNumber, string referralProgramCode, ILambdaContext context, bool throwExists = true)
        {
            string accountID = "";

            try
            {
                // check if an account already exists 
                Tuple<string, string, string> tpl = await BaseAccount.ExistsInCognitoByNameAsync(username, context);
                if (FormatValue.IsNull(tpl))
                {
                    CreateAccountRequest request = new CreateAccountRequest()
                    {
                        AccountType = accountType,
                        Username = username,
                        Password = password,
                        Email = email,
                        PhoneNumber = phoneNumber
                    };

#if false
                    InvokeResponse response = await InvokeAsync("scanpay_create_account", JsonConvert.SerializeObject(request), context);
                    if (FormatValue.NotNull(response))
                    {
                        accountID = MemoryStreamToString(response.Payload);
                    }
#else
                    accountID = await CreateAsync(request, context);
                    if (FormatValue.NotEmptyValue(accountID))
                    {
                        OrganizationInfo orgInfo = new OrganizationInfo();
                        if ((AccountType.StringToType(request.AccountType) == AccountType.Type.Organization) ||
                            (AccountType.StringToType(request.AccountType) == AccountType.Type.Company) ||
                             (AccountType.StringToType(request.AccountType) == AccountType.Type.Merchant))
                        {
                            AccountInfo accountInfo = new AccountInfo()
                            {
                                Email = request.Email,
                                CountryCode = request.CountryCode,
                                FirstName = request.FirstName,
                                LastName = request.LastName,
                                PhoneNumber = request.PhoneNumber,
                                Type = request.AccountType,
                                Username = request.Username
                            };

                            orgInfo = new OrganizationInfo()
                            {
                                AccountInfo = accountInfo,
                                Email = request.Email,
                            };
                        }

                        BaseAccount account = new BaseAccount(accountID, false, context);
                        await account.PostCreateAsync(accountID, request.FirstName, request.CountryCode, request.CurrenyCode, request.AccountType, request.Notes, JsonConvert.SerializeObject(orgInfo), request.Partner, request.SilentMode, referralProgramCode);
                    }
#endif
                }
                else
                {
                    string foundAccountID = tpl.Item2;
                    string foundEmail = tpl.Item3;

                    // most likely a repeated request - return with the foundAccountID
                    accountID = foundAccountID;

                    if (throwExists)
                    {
                        if (FormatValue.NotEqual(email, foundEmail))
                        {
                            throw ResponseStatusFactory.BadRequest($"There is already an account with username {username}.");
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"BaseAccount::CreateCognitoAccountAsync", ex, context);
                throw;
            }

            return accountID;
        }

        public static async Task<string> ConvertStaffToOrganizationAsync(string accountID, ILambdaContext context)
        {
            string organizationID = accountID;
            string accounType = await GetAccountTypeAsync(accountID, context);

            if (FormatValue.NotEmptyValue(accounType))
            {
                if (AccountType.StringToType(accounType) == AccountType.Type.Staff)
                {
                    OrganizationStaffDb dbStaff = await DbCRUD<OrganizationStaffDb>.ReadAsync(accountID, context);
                    if (FormatValue.NotNull(dbStaff))
                    {
                        organizationID = dbStaff.OrganizationID;
                    }
                }
            }

            return organizationID;
        }

        public static async Task<bool> IsOrganizationSuspended(string organizationID, ILambdaContext context)
        {
            bool isSuspended = false;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                OrganizationDb dbOrganization = await DbCRUD<OrganizationDb>.ReadAsync(organizationID, context);
                if (FormatValue.NotNull(dbOrganization))
                {
                    isSuspended = (StatusStateType.StringToStatus(dbOrganization.StatusState) == StatusStateType.Type.Suspended);
                }
            }

            return isSuspended;
        }

        public static async Task<string> GetNameAsync(string accountID, ILambdaContext context)
        {
            string name = "";
            string accountType = await GetAccountTypeAsync(accountID, context);
            if (AccountType.StringToType(accountType) == AccountType.Type.Organization || AccountType.StringToType(accountType) == AccountType.Type.Merchant || AccountType.StringToType(accountType) == AccountType.Type.Company)
            {
                name = await GetOrganizationNameAsync(accountID, context);
            }
            else
            {
                name = await AccountOperation.GetAccountNameAsync(accountID, context);
            }

            return name;
        }
    }
}
