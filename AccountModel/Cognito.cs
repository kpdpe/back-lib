using Amazon;
using Amazon.CognitoIdentityProvider;
using Amazon.CognitoIdentityProvider.Model;
using Amazon.Extensions.CognitoAuthentication;
using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Amazon.Runtime;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;
using TooManyRequestsException = Amazon.CognitoIdentityProvider.Model.TooManyRequestsException;

namespace ScanPay.Account.Model
{
    public class TOTPMethodData
    {
        [JsonProperty("qrcode_url")]
        public string QRCodeUrl { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("qrcode_uri")]
        public string QRCodeUri { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("name")]
        public string Name { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("secret")]
        public string Secret { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("session")]
        public string Session { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class SetupMFAResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; } = false;

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("phone_number_confirmed")]
        public bool PhoneNumberConfirmed { get; set; } = false;

        [JsonProperty("totp_method_data")]
        public TOTPMethodData TOTPMethodData { get; set; } = null;

        [JsonProperty("sms_enabled")]
        public bool SMSEnabled { get; set; } = false;

        [JsonProperty("totp_enabled")]
        public bool TOTPEnabled { get; set; } = false;

        [JsonProperty("preferred_mfa")]
        public string PreferredMFA { get; set; } = DefaultValue.EMPTY_STRING;

        [JsonProperty("message")]
        public string Message { get; set; } = DefaultValue.EMPTY_STRING;
    }

    public class Cognito : BaseLambdaClass
    {
        protected CognitoSettings _settings = null;

        protected Cognito()
            : base()
        {
        }

        public Cognito(CognitoSettings settings, ILambdaContext context)
            : base(context)
        {
            _settings = settings;
        }

        public CognitoUser GetUserByID(string id)
        {
            CognitoUser user = null;
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(new AnonymousAWSCredentials());

                CognitoUserPool userPool = new CognitoUserPool(_settings.PoolID, _settings.AppID, provider);
                user = new CognitoUser(id, _settings.AppID, userPool, provider);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::GetUserByID", ex, _context);
                throw;
            }

            return user;
        }

        public CognitoUser GetUser(string username)
        {
            CognitoUser user = null;
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(new AnonymousAWSCredentials());

                CognitoUserPool userPool = new CognitoUserPool(_settings.PoolID, _settings.AppID, provider, _settings.AppSecret);
                user = new CognitoUser(username, _settings.AppID, userPool, provider, _settings.AppSecret, username);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::GetUser", ex, _context);
                throw;
            }

            return user;
        }

        public async Task UpdateAttributesAsync(string username, List<AttributeType> attributes)
        {
            AmazonCognitoIdentityProviderClient provider =
                new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(GetRegion(_context)));

            AdminUpdateUserAttributesRequest request = new AdminUpdateUserAttributesRequest()
            {
                Username = username,
                UserPoolId = _settings.PoolID,
                UserAttributes = attributes
            };

            await provider.AdminUpdateUserAttributesAsync(request);
        }

        public async Task<string> CreateAccountAsync(CreateAccountRequest request)
        {
            string accountID = "";

            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(
                        new AnonymousAWSCredentials(),
                        RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                SignUpRequest signUpRequest = new SignUpRequest()
                {
                    ClientId = _settings.AppID,
                    Username = request.Username,
                    Password = request.Password,
                    SecretHash = CognitoHashCalculator.GetSecretHash(request.Username, _settings.AppID, _settings.AppSecret),
                    UserAttributes = new List<AttributeType>()
                };

                if (FormatValue.NotEmptyValue(request.PhoneNumber))
                {
                    signUpRequest.UserAttributes.Add(Attribute.Get(Attribute.Name.Phone, request.PhoneNumber));
                }

                if (FormatValue.NotEmptyValue(request.FirstName))
                {
                    signUpRequest.UserAttributes.Add(Attribute.Get(Attribute.Name.FirstName, request.FirstName));
                }

                if (FormatValue.NotEmptyValue(request.LastName))
                {
                    signUpRequest.UserAttributes.Add(Attribute.Get(Attribute.Name.LastName, request.LastName));
                }

                if (FormatValue.NotEmptyValue(request.Email))
                {
                    signUpRequest.UserAttributes.Add(Attribute.Get(Attribute.Name.Email, request.Email));
                }

                SignUpResponse result = await provider.SignUpAsync(signUpRequest);
                if (FormatValue.NotNull(result))
                {
                    accountID = result.UserSub;
                }
            }
            catch (UsernameExistsException ex)
            {
                Logger.Error("Cognito::CreateAccount", ex, _context);
                throw ResponseStatusFactory.Conflict("Account already exists.");
            }
            catch (InvalidPasswordException ex)
            {
                Logger.Error("Cognito::CreateAccount", ex, _context);
                throw ResponseStatusFactory.BadRequest("Password does not meet requirements.");
            }
            catch (InvalidParameterException ex)
            {
                Logger.Error("Cognito::CreateAccount", ex, _context);
                throw ResponseStatusFactory.BadRequest(ex.Message);
            }
            catch (Amazon.CognitoIdentity.Model.TooManyRequestsException ex)
            {
                Logger.Error("Cognito::CreateAccount", ex, _context);
                throw ResponseStatusFactory.TooManyRequests("Too many requests. Please try again later.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::CreateAccount", ex, _context);
                throw;
            }

            return accountID;
        }

        public async Task VerifyCodeAsync(string username, string code)
        {
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(
                        new AnonymousAWSCredentials(),
                        RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                ConfirmSignUpRequest confirmSignUpRequest = new ConfirmSignUpRequest()
                {
                    Username = username,
                    ClientId = _settings.AppID,
                    ConfirmationCode = code,
                    ForceAliasCreation = true,
                    SecretHash = CognitoHashCalculator.GetSecretHash(username, _settings.AppID, _settings.AppSecret)
                };

                if (FormatValue.NotEmptyValue(code))
                {
                    confirmSignUpRequest.ConfirmationCode = code;
                }

                await provider.ConfirmSignUpAsync(confirmSignUpRequest);
            }
            catch (CodeMismatchException ex)
            {
                Logger.Error("Cognito::VerifyCode", ex, _context);
                throw ResponseStatusFactory.BadRequest("Invalid verification code.");
            }
            catch (ExpiredCodeException ex)
            {
                Logger.Error("Cognito::VerifyCode", ex, _context);
                throw ResponseStatusFactory.BadRequest("Verification code expired.");
            }
            catch (NotAuthorizedException ex)
            {
                Logger.Error("Cognito::VerifyCode", ex, _context);
                throw ResponseStatusFactory.Forbidden("Account is already confirmed.");
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::VerifyCode", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::VerifyCode", ex, _context);
                throw;
            }
        }

        public async Task VerifyEmailWithCodeAsync(string username, string code)
        {
            await VerifyCodeAsync(username, code);
        }

        public async Task ResendCodeAsync(string username, string codeType)
        {
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (VerificationCodeType.StringToType(codeType) == VerificationCodeType.Type.SignUp)
                {
                    ResendConfirmationCodeRequest resendConfirmationCodeRequest = new ResendConfirmationCodeRequest()
                    {
                        ClientId = _settings.AppID,
                        Username = username,
                        SecretHash = CognitoHashCalculator.GetSecretHash(username, _settings.AppID, _settings.AppSecret)
                    };

                    await provider.ResendConfirmationCodeAsync(resendConfirmationCodeRequest);
                }
                else if (VerificationCodeType.StringToType(codeType) == VerificationCodeType.Type.ForgetPassword)
                {
                    ForgotPasswordRequest forgotPasswordRequest = new ForgotPasswordRequest()
                    {
                        Username = username,
                        ClientId = _settings.AppID,
                        SecretHash = CognitoHashCalculator.GetSecretHash(username, _settings.AppID, _settings.AppSecret)
                    };

                    await provider.ForgotPasswordAsync(forgotPasswordRequest);
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Invalid code type: {codeType}");
                }
            }
            catch (TooManyRequestsException ex)
            {
                Logger.Error("Cognito::ResendCode", ex, _context);
                throw ResponseStatusFactory.TooManyRequests("Too many requests. Please try again later.");
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::ResendCode", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::ResendCode", ex, _context);
                throw;
            }
        }

        public async Task<Tuple<bool, string>> PhoneVerificationStatusAsync(string username)
        {
            bool verified = false;
            string phoneNumber = "";

            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                AdminGetUserRequest getUserRequest = new AdminGetUserRequest()
                {
                    Username = username,
                    UserPoolId = _settings.PoolID
                };

                AdminGetUserResponse response = await provider.AdminGetUserAsync(getUserRequest);
                if (FormatValue.NotNull(response))
                {
                    List<AttributeType> attributes = response.UserAttributes;
                    foreach (AttributeType attribute in attributes)
                    {
                        switch (Attribute.StringToName(attribute.Name))
                        {
                            case Attribute.Name.Phone:
                                phoneNumber = attribute.Value;
                                break;

                            case Attribute.Name.PhoneVerified:
                                verified = bool.Parse(attribute.Value);
                                break;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::PhoneVerificationStatusAsync", ex, _context);
                throw;
            }

            return new Tuple<bool, string>(verified, phoneNumber);
        }

        public async Task SetPasswordAsync(string username, string password)
        {
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                AdminSetUserPasswordRequest setUserPasswordRequest = new AdminSetUserPasswordRequest()
                {
                    Username = username,
                    UserPoolId = _settings.PoolID,
                    Password = password
                };

                await provider.AdminSetUserPasswordAsync(setUserPasswordRequest);
            }
            catch (InvalidPasswordException ex)
            {
                Logger.Error("Cognito::SetPassword", ex, _context);
                throw ResponseStatusFactory.BadRequest("Password does not meet requirements.");
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::SetPassword", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::SetPassword", ex, _context);
                throw;
            }
        }

        public async Task ResetPasswordAsync(string username)
        {
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                AdminResetUserPasswordRequest resetUserPasswordRequest = new AdminResetUserPasswordRequest()
                {
                    Username = username,
                    UserPoolId = _settings.PoolID
                };

                await provider.AdminResetUserPasswordAsync(resetUserPasswordRequest);
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::ResetPassword", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::ResetPassword", ex, _context);
                throw;
            }
        }

        public async Task<ResetPasswordResponse> ForgotPasswordAsync(string username)
        {
            AmazonCognitoIdentityProviderClient provider =
                new AmazonCognitoIdentityProviderClient(
                    RegionEndpoint.GetBySystemName(
                        AWSBaseClass.GetRegion(_context)));

            try
            {
                //
                // Get the Cognito user first so the caller knows the
                // current account state.
                //
                AdminGetUserResponse user =
                    await provider.AdminGetUserAsync(
                        new AdminGetUserRequest()
                        {
                            UserPoolId = _settings.PoolID,
                            Username = username
                        });

                string email = user.UserAttributes?
                    .FirstOrDefault(x =>
                        string.Equals(
                            x.Name,
                            "email",
                            StringComparison.OrdinalIgnoreCase))
                    ?.Value ?? "";

                bool emailVerified = string.Equals(
                    user.UserAttributes?
                        .FirstOrDefault(x =>
                            string.Equals(
                                x.Name,
                                "email_verified",
                                StringComparison.OrdinalIgnoreCase))
                        ?.Value,
                    "true",
                    StringComparison.OrdinalIgnoreCase);

                ResetPasswordResponse response =
                    new ResetPasswordResponse()
                    {
                        Username = username,
                        Status = user.UserStatus?.Value ?? "",
                        EmailVerified = emailVerified,
                        CodeSent = false
                    };

                //
                // A FORCE_CHANGE_PASSWORD user must complete the
                // NEW_PASSWORD_REQUIRED flow.
                //
                // Do NOT call ForgotPassword because Cognito will not
                // send a forgot-password verification code for this state.
                //
                if (user.UserStatus == UserStatusType.FORCE_CHANGE_PASSWORD)
                {
                    Logger.LogLine(
                        $"Cognito::ForgotPasswordAsync - User '{username}' " +
                        "requires first-time password change.",
                        _context);

                    return response;
                }

                //
                // Normal forgot-password flow.
                //
                ForgotPasswordRequest forgotPasswordRequest =
                    new ForgotPasswordRequest()
                    {
                        Username = username,
                        ClientId = _settings.AppID,
                        SecretHash =
                            CognitoHashCalculator.GetSecretHash(
                                username,
                                _settings.AppID,
                                _settings.AppSecret)
                    };

                try
                {
                    await provider.ForgotPasswordAsync(
                        forgotPasswordRequest);

                    response.CodeSent = true;
                }
                catch (InvalidParameterException ex)
                    when (IsMissingVerifiedRecoveryDestination(ex))
                {
                    Logger.Error(
                        "Cognito::ForgotPasswordAsync::MissingVerifiedRecoveryDestination",
                        ex,
                        _context);

                    //
                    // Backward compatibility:
                    //
                    // Older admin-created users may already be CONFIRMED
                    // but have an email address where email_verified was
                    // never set to true.
                    //
                    if (string.IsNullOrWhiteSpace(email))
                    {
                        throw ResponseStatusFactory.BadRequest(
                            "Cannot reset password because the account " +
                            "does not have an email address.");
                    }

                    if (!emailVerified)
                    {
                        await provider.AdminUpdateUserAttributesAsync(
                            new AdminUpdateUserAttributesRequest()
                            {
                                UserPoolId = _settings.PoolID,
                                Username = username,

                                UserAttributes =
                                    new List<AttributeType>()
                                    {
                                new AttributeType()
                                {
                                    Name = "email_verified",
                                    Value = "true"
                                }
                                    }
                            });

                        emailVerified = true;
                        response.EmailVerified = true;

                        Logger.LogLine(
                            $"Cognito::ForgotPasswordAsync::" +
                            $"EmailVerifiedForLegacyUser - " +
                            $"Email verification repaired for Cognito " +
                            $"user '{username}'.",
                            _context);
                    }

                    //
                    // Retry the normal Cognito password-reset flow.
                    //
                    await provider.ForgotPasswordAsync(
                        forgotPasswordRequest);

                    response.CodeSent = true;
                }

                return response;
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error(
                    "Cognito::ForgotPasswordAsync",
                    ex,
                    _context);

                throw ResponseStatusFactory.NotFound(
                    "Account not found.");
            }
            catch (InvalidParameterException ex)
            {
                Logger.Error(
                    "Cognito::ForgotPasswordAsync",
                    ex,
                    _context);

                throw ResponseStatusFactory.BadRequest(
                    ex.Message);
            }
            catch (TooManyRequestsException ex)
            {
                Logger.Error(
                    "Cognito::ForgotPasswordAsync",
                    ex,
                    _context);

                throw ResponseStatusFactory.TooManyRequests(
                    "Too many requests. Please try again later.");
            }
            catch (Exception ex)
                when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "Cognito::ForgotPasswordAsync",
                    ex,
                    _context);

                throw;
            }
        }

        private static bool IsMissingVerifiedRecoveryDestination(
            InvalidParameterException ex)
        {
            if (string.IsNullOrWhiteSpace(ex.Message))
                return false;

            return ex.Message.Contains(
                       "no registered/verified email",
                       StringComparison.OrdinalIgnoreCase)
                   ||
                   ex.Message.Contains(
                       "no registered/verified email or phone_number",
                       StringComparison.OrdinalIgnoreCase);
        }
        public async Task UpdatePasswordAsync(string username, string newPassword, string code)
        {
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(new AnonymousAWSCredentials());

                ConfirmForgotPasswordRequest passwordRequest = new ConfirmForgotPasswordRequest()
                {
                    ClientId = _settings.AppID,
                    Username = username,
                    ConfirmationCode = code,
                    Password = newPassword,
                    SecretHash = CognitoHashCalculator.GetSecretHash(username, _settings.AppID, _settings.AppSecret)
                };

                await provider.ConfirmForgotPasswordAsync(passwordRequest);
            }
            catch (CodeMismatchException ex)
            {
                Logger.Error("Cognito::UpdatePassword", ex, _context);
                throw ResponseStatusFactory.BadRequest("Invalid verification code.");
            }
            catch (ExpiredCodeException ex)
            {
                Logger.Error("Cognito::UpdatePassword", ex, _context);
                throw ResponseStatusFactory.BadRequest("Verification code expired.");
            }
            catch (InvalidPasswordException ex)
            {
                Logger.Error("Cognito::UpdatePassword", ex, _context);
                // Cognito password validation messages describe the failed policy requirement.
                throw ResponseStatusFactory.BadRequest(string.IsNullOrWhiteSpace(ex.Message)
                    ? "Password does not meet requirements."
                    : ex.Message);
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::UpdatePassword", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::UpdatePassword", ex, _context);
                throw;
            }
        }

        public async Task ChangePasswordAsync(string username, string curPassword, string newpassword)
        {
            try
            {
                CognitoUser user = await ValidateUserAsync(username, curPassword);
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(new AnonymousAWSCredentials());

                ChangePasswordRequest passwordRequest = new ChangePasswordRequest()
                {
                    AccessToken = user.SessionTokens.AccessToken,
                    PreviousPassword = curPassword,
                    ProposedPassword = newpassword
                };

                await provider.ChangePasswordAsync(passwordRequest);
            }
            catch (NotAuthorizedException ex)
            {
                Logger.Error("Cognito::ChangePassword", ex, _context);
                throw ResponseStatusFactory.Unauthorized("Incorrect current password.");
            }
            catch (InvalidPasswordException ex)
            {
                Logger.Error("Cognito::ChangePassword", ex, _context);
                throw ResponseStatusFactory.BadRequest("Password does not meet requirements.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::ChangePassword", ex, _context);
                throw;
            }
        }

        public async Task<CognitoUser> ValidateUserAsync(string username, string password)
        {
            CognitoUser user = GetUser(username);

            try
            {
                InitiateSrpAuthRequest authRequest = new InitiateSrpAuthRequest()
                {
                    Password = password
                };

                AuthFlowResponse authResponse = await user.StartWithSrpAuthAsync(authRequest);

                if (FormatValue.IsNull(authResponse?.AuthenticationResult) &&
                    FormatValue.EmptyValue(authResponse?.SessionID))
                {
                    throw ResponseStatusFactory.Unauthorized("Incorrect username or password.");
                }
            }
            catch (NotAuthorizedException ex)
            {
                Logger.Error("Cognito::ValidateUserAsync", ex, _context);
                throw ResponseStatusFactory.Unauthorized("Incorrect username or password.");
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::ValidateUserAsync", ex, _context);
                throw ResponseStatusFactory.Unauthorized("Incorrect username or password.");
            }
            catch (UserNotConfirmedException ex)
            {
                Logger.Error("Cognito::ValidateUserAsync", ex, _context);
                throw ResponseStatusFactory.Forbidden("Account is not verified.");
            }
            catch (PasswordResetRequiredException ex)
            {
                Logger.Error("Cognito::ValidateUserAsync", ex, _context);
                throw ResponseStatusFactory.Forbidden("Password reset is required.");
            }
            catch (TooManyRequestsException ex)
            {
                Logger.Error("Cognito::ValidateUserAsync", ex, _context);
                throw ResponseStatusFactory.TooManyRequests("Too many login attempts. Please try again later.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::ValidateUserAsync", ex, _context);
                throw;
            }

            return user;
        }

        public async Task TriggerEmailVerificationAsync(string username, string password)
        {
            try
            {
                CognitoUser user = await ValidateUserAsync(username, password);
                if (FormatValue.IsNull(user))
                {
                    throw ResponseStatusFactory.BadRequest("Invalid user credential.");
                }

                await user.GetAttributeVerificationCodeAsync(Attribute.GetAttribute(Attribute.Name.Email));
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::TriggerEmailVerification", ex, _context);
                throw;
            }
        }

        public async Task DeleteAccountAsync(string accountID)
        {
            try
            {
                string username = await BaseAccount.GetUsernameAsync(accountID, _context);
                if (FormatValue.NotEmptyValue(username))
                {
                    AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(_context);
                    if (FormatValue.NotNull(credentials))
                    {
                        string decryptedSecret = await DecryptDataAsync(credentials.Secret);

                        AmazonCognitoIdentityProviderClient provider =
                            new AmazonCognitoIdentityProviderClient(credentials.Key, decryptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                        AdminDeleteUserRequest request = new AdminDeleteUserRequest()
                        {
                            Username = username,
                            UserPoolId = _settings.PoolID
                        };

                        CancellationToken cancellationToken = default;
                        await provider.AdminDeleteUserAsync(request, cancellationToken);
                    }
                }
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::DeleteAccountAsync", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::DeleteAccountAsync", ex, _context);
                throw;
            }
        }

        public async Task SetUsernameAsync(string username, string newUsername)
        {
            try
            {
                if (FormatValue.NotEmptyValue(username))
                {
                    AccountCredentials credentials = AppConfigSettings.GetDevOpsSettings(_context);
                    if (FormatValue.NotNull(credentials))
                    {
                        string decryptedSecret = await DecryptDataAsync(credentials.Secret);

                        AmazonCognitoIdentityProviderClient provider =
                            new AmazonCognitoIdentityProviderClient(credentials.Key, decryptedSecret, RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                        AdminUpdateUserAttributesRequest request = new AdminUpdateUserAttributesRequest()
                        {
                            Username = username,
                            UserPoolId = _settings.PoolID,
                            UserAttributes = new List<AttributeType>
                            {
                                new AttributeType
                                {
                                    Name = "preferred_username",
                                    Value = newUsername
                                }
                            }
                        };

                        await provider.AdminUpdateUserAttributesAsync(request);
                    }
                }
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::SetUsernameAsync", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::SetUsernameAsync", ex, _context);
                throw;
            }
        }

        public static string FindAttributeValue(List<AttributeType> userAttributes, string attributeName)
        {
            string accountID = "";

            foreach (var attribute in userAttributes)
            {
                if (attribute.Name == attributeName)
                {
                    accountID = attribute.Value;
                }
            }

            return accountID;
        }

        public async Task<string> InviteStaffToSignupAsync(string accountID, string staffEmail, string username, string temporaryPassword)
        {
            string userID = "";
            try
            {
                if (FormatValue.NotEmptyValue(accountID))
                {
                    string accountType = await BaseAccount.GetAccountTypeAsync(accountID, _context);
                    if (AccountType.StringToType(accountType) != AccountType.Type.Organization)
                    {
                        throw ResponseStatusFactory.BadRequest($"Unable to signup a user. Account({accountID}) must be an organization account!");
                    }

                    userID = await CreateUserAsync(staffEmail, username, temporaryPassword);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::InviteStaffToSignup", ex, _context);
                throw;
            }

            return userID;
        }

        public async Task UpdateUsernameAndPassword(string username, string newUsername, string newPassword)
        {
            await SetUsernameAsync(username, newUsername);

            if (FormatValue.NotEmptyValue(newPassword))
            {
                await SetPasswordAsync(username, newPassword);
            }
        }

        public async Task<string> CreateUserAsync(
            string email,
            string username,
            string temporaryPassword)
        {
            string userID = "";

            try
            {
                AccountCredentials credentials =
                    AppConfigSettings.GetDevOpsSettings(_context);

                if (FormatValue.NotNull(credentials))
                {
                    string decryptedSecret =
                        await DecryptDataAsync(credentials.Secret);

                    AmazonCognitoIdentityProviderClient provider =
                        new AmazonCognitoIdentityProviderClient(
                            credentials.Key,
                            decryptedSecret,
                            RegionEndpoint.GetBySystemName(
                                AWSBaseClass.GetRegion(_context)));

                    var userAttributes = new List<AttributeType>
            {
                new AttributeType
                {
                    Name = "email",
                    Value = email
                },

                // Staff users are provisioned by an authorized organization admin.
                // Treat the supplied email as trusted so Cognito can use it for
                // password reset and other email-based account operations.
                new AttributeType
                {
                    Name = "email_verified",
                    Value = "true"
                }
            };

                    var createUserRequest = new AdminCreateUserRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username,
                        TemporaryPassword = temporaryPassword,
                        UserAttributes = userAttributes,

                        // GiveAnywhere sends its own staff invitation,
                        // so suppress Cognito's default invitation email.
                        MessageAction = "SUPPRESS"
                    };

                    var createUserResponse =
                        await provider.AdminCreateUserAsync(createUserRequest);

                    if (FormatValue.NotNull(createUserResponse?.User))
                    {
                        List<AttributeType> attributeTypes =
                            createUserResponse.User.Attributes;

                        userID =
                            FindAttributeValue(
                                attributeTypes,
                                "sub");
                    }

                    var initiateAuthRequest =
                        new AdminInitiateAuthRequest
                        {
                            UserPoolId = _settings.PoolID,
                            ClientId = _settings.AppID,
                            AuthFlow = AuthFlowType.ADMIN_NO_SRP_AUTH,

                            AuthParameters =
                                new Dictionary<string, string>
                                {
                            {
                                "USERNAME",
                                username
                            },
                            {
                                "PASSWORD",
                                temporaryPassword
                            },
                            {
                                "SECRET_HASH",
                                CognitoHashCalculator.GetSecretHash(
                                    username,
                                    _settings.AppID,
                                    _settings.AppSecret)
                            }
                                }
                        };

                    await provider.AdminInitiateAuthAsync(
                        initiateAuthRequest);
                }
            }
            catch (UsernameExistsException ex)
            {
                Logger.Error(
                    "Cognito::CreateUserAsync",
                    ex,
                    _context);

                throw ResponseStatusFactory.Conflict(
                    "User already exists.");
            }
            catch (InvalidPasswordException ex)
            {
                Logger.Error(
                    "Cognito::CreateUserAsync",
                    ex,
                    _context);

                throw ResponseStatusFactory.BadRequest(
                    "Temporary password does not meet requirements.");
            }
            catch (InvalidParameterException ex)
            {
                Logger.Error(
                    "Cognito::CreateUserAsync",
                    ex,
                    _context);

                throw ResponseStatusFactory.BadRequest(
                    ex.Message);
            }
            catch (Exception ex)
                when (ex is not ResponseStatusException)
            {
                Logger.Error(
                    "Cognito::CreateUserAsync",
                    ex,
                    _context);

                throw;
            }

            return userID;
        }

        public async Task<SetupMFAResponse> SetupSMSMFAAsync(string username, string accessToken, bool enable)
        {
            SetupMFAResponse setupResponse = null;

            try
            {
                var (hasPhone, phoneNumber, isVerified) = await GetDetailedPhoneStatusAsync(username);
                bool isMFAEnabled = await Is2FAEnabledAsync(MFAType.SMS, username);

                LogLine($"SetupSMSMFAAsync - 2FAEnabled={isMFAEnabled}");

                if (!isMFAEnabled)
                {
                    if (!isVerified)
                    {
                        LogLine("SetupSMSMFAAsync - not verified");

                        setupResponse = new SetupMFAResponse
                        {
                            Success = true,
                            PhoneNumber = phoneNumber,
                            PhoneNumberConfirmed = false,
                            Message = "Pending verification!",
                            SMSEnabled = false
                        };
                    }
                    else
                    {
                        LogLine("SetupSMSMFAAsync - verified");

                        await SetMFAPreferenceAsync(MFAType.SMS, username, enable);
                        if (enable)
                        {
                            setupResponse = new SetupMFAResponse
                            {
                                Success = true,
                                PhoneNumber = phoneNumber,
                                PhoneNumberConfirmed = true,
                                Message = "SMS MFA enabled!",
                                SMSEnabled = true
                            };
                        }
                        else
                        {
                            setupResponse = new SetupMFAResponse
                            {
                                Success = true,
                                PhoneNumber = phoneNumber,
                                PhoneNumberConfirmed = true,
                                Message = "SMS MFA disabled!",
                                SMSEnabled = false
                            };
                        }
                    }
                }
                else
                {
                    await SetMFAPreferenceAsync(MFAType.SMS, username, false);
                    setupResponse = new SetupMFAResponse
                    {
                        PhoneNumber = phoneNumber,
                        PhoneNumberConfirmed = true,
                        Success = true,
                        Message = "MFA enabled!",
                        SMSEnabled = true
                    };
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::SetupSMSMFAAsync", ex, _context);
                throw;
            }

            return setupResponse;
        }

        public async Task<SetupMFAResponse> SetupTOTPMFAAsync(string username, string accessToken, string issuer = "GiveAnywhere")
        {
            SetupMFAResponse setupResponse = null;
            try
            {
                string accountID = await AccountOperation.IDFromUsername(username, _context);
                if (FormatValue.NotEmptyValue(accountID))
                {
                    TOTPMethodData totpMethodData = await CreateTOTPQRCodeAsync(accountID, accessToken, issuer);
                    if (FormatValue.NotNull(totpMethodData))
                    {
                        setupResponse = new SetupMFAResponse()
                        {
                            Success = true,
                            TOTPMethodData = totpMethodData
                        };
                    }
                    else
                    {
                        setupResponse = new SetupMFAResponse()
                        {
                            Success = false,
                            Message = "Failed to create qrcode to setup TOTP MFA!"
                        };
                    }
                }
                else
                {
                    setupResponse = new SetupMFAResponse()
                    {
                        Success = true,
                        Message = "MFA already enabled!"
                    };
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::SetupTOTPMFAAsync", ex, _context);
                throw;
            }

            return setupResponse;
        }

        public async Task<TokenResponse> OnSignedIn(string username, AuthenticationResultType resultType)
        {
            TokenResponse responseToken = null;
            if (FormatValue.NotNull(resultType))
            {
                string name = "";
                string accountType = "";
                string accountID = await AccountOperation.IDFromUsername(username, _context);
                if (FormatValue.NotEmptyValue(accountID))
                {
                    AccountDb dbItem = await DbCRUD<AccountDb>.ReadAsync(accountID, _context);
                    if (FormatValue.NotNull(dbItem))
                    {
                        accountID = dbItem.AccountID;
                        name = await BaseAccount.GetNameAsync(accountID, _context);
                    }

                    TokenResponse tokenResponse = new TokenResponse
                    {
                        Username = username,
                        Token = resultType.IdToken,
                        RefreshToken = resultType.RefreshToken,
                        ExpiresIn = resultType.ExpiresIn.Value,
                        AccessToken = resultType.AccessToken,
                        TimeIssue = DateTime.UtcNow,
                        StatusOfAccount = AccountStatus.StatusToString(AccountStatus.Status.Confirmed),
                        AccountID = accountID,
                        TypeOfAccount = accountType,
                        FirstName = name,
                    };

                    responseToken = await AccountOperation.AssignAppInfoToTokeAsync(accountID, username, tokenResponse, _context);
                }
            }

            return responseToken;
        }

        public async Task<TokenResponse> VerifyTOTPMFAAsync(string username, string accessToken, string session, string mfaCode)
        {
            TokenResponse tokenResponse = null;

            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    if (FormatValue.EmptyValue(session))
                    {
                        var verifyRequest = new VerifySoftwareTokenRequest
                        {
                            AccessToken = accessToken,
                            UserCode = mfaCode
                        };

                        var verifyResponse = await provider.VerifySoftwareTokenAsync(verifyRequest);
                        if (verifyResponse.Status == VerifySoftwareTokenResponseType.SUCCESS)
                        {
                            if (!await Is2FAEnabledAsync(MFAType.TOTP, username))
                            {
                                await SetMFAPreferenceAsync(MFAType.TOTP, username, true);
                            }
                        }
                        else
                        {
                            throw ResponseStatusFactory.Unauthorized("Invalid MFA code.");
                        }
                    }
                    else
                    {
                        var mfaResp = await provider.AdminRespondToAuthChallengeAsync(new AdminRespondToAuthChallengeRequest
                        {
                            UserPoolId = _settings.PoolID,
                            ClientId = _settings.AppID,
                            ChallengeName = ChallengeNameType.SOFTWARE_TOKEN_MFA,
                            Session = session,
                            ChallengeResponses = new Dictionary<string, string>
                            {
                                ["USERNAME"] = username,
                                ["SECRET_HASH"] = CognitoHashCalculator.GetSecretHash(username, _settings.AppID, _settings.AppSecret),
                                ["SOFTWARE_TOKEN_MFA_CODE"] = mfaCode
                            }
                        });

                        if (FormatValue.NotNull(mfaResp?.AuthenticationResult))
                        {
                            tokenResponse = await OnSignedIn(username, mfaResp.AuthenticationResult);

                            if (!await Is2FAEnabledAsync(MFAType.TOTP, username))
                            {
                                await SetMFAPreferenceAsync(MFAType.TOTP, username, true);
                            }
                        }
                        else
                        {
                            throw ResponseStatusFactory.Unauthorized("Failed to verify TOTP MFA.");
                        }
                    }
                }
            }
            catch (CodeMismatchException ex)
            {
                Logger.Error("Cognito::VerifyTOTPMFAAsync", ex, _context);
                throw ResponseStatusFactory.Unauthorized("Invalid MFA code.");
            }
            catch (EnableSoftwareTokenMFAException ex)
            {
                Logger.Error("Cognito::VerifyTOTPMFAAsync", ex, _context);
                throw ResponseStatusFactory.BadRequest("Unable to enable TOTP MFA.");
            }
            catch (NotAuthorizedException ex)
            {
                Logger.Error("Cognito::VerifyTOTPMFAAsync", ex, _context);
                throw ResponseStatusFactory.Unauthorized("Invalid MFA code.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::VerifyTOTPMFAAsync", ex, _context);
                throw;
            }

            return tokenResponse;
        }

        public async Task<TokenResponse> VerifySMSMFAAsync(string username, string accessToken, string session, string otpCode)
        {
            TokenResponse tokenResponse = null;

            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    if (FormatValue.EmptyValue(session))
                    {
                        var confirmRequest = new VerifyUserAttributeRequest
                        {
                            AccessToken = accessToken,
                            AttributeName = "phone_number",
                            Code = otpCode
                        };

                        await provider.VerifyUserAttributeAsync(confirmRequest);

                        if (!await Is2FAEnabledAsync(MFAType.SMS, username) && !await Is2FAEnabledAsync(MFAType.TOTP, username))
                        {
                            await SetMFAPreferenceAsync(MFAType.SMS, username, true);
                        }
                    }
                    else
                    {
                        var mfaResp = await provider.AdminRespondToAuthChallengeAsync(new AdminRespondToAuthChallengeRequest
                        {
                            UserPoolId = _settings.PoolID,
                            ClientId = _settings.AppID,
                            ChallengeName = ChallengeNameType.SMS_MFA,
                            Session = session,
                            ChallengeResponses = new Dictionary<string, string>
                            {
                                ["USERNAME"] = username,
                                ["SMS_MFA_CODE"] = otpCode,
                                ["SECRET_HASH"] = CognitoHashCalculator.GetSecretHash(username, _settings.AppID, _settings.AppSecret)
                            }
                        });

                        if (FormatValue.NotNull(mfaResp?.AuthenticationResult))
                        {
                            tokenResponse = await OnSignedIn(username, mfaResp.AuthenticationResult);

                            if (FormatValue.NotNull(tokenResponse))
                            {
                                if (!await Is2FAEnabledAsync(MFAType.SMS, username) && !await Is2FAEnabledAsync(MFAType.TOTP, username))
                                {
                                    await SetMFAPreferenceAsync(MFAType.SMS, username, true);
                                }
                            }
                            else
                            {
                                throw ResponseStatusFactory.Unauthorized("Failed to verify SMS MFA.");
                            }
                        }
                        else
                        {
                            throw ResponseStatusFactory.Unauthorized("Failed to verify SMS MFA.");
                        }
                    }
                }
            }
            catch (CodeMismatchException ex)
            {
                Logger.Error("Cognito::VerifySMSMFAAsync", ex, _context);
                throw ResponseStatusFactory.Unauthorized("Invalid MFA code.");
            }
            catch (ExpiredCodeException ex)
            {
                Logger.Error("Cognito::VerifySMSMFAAsync", ex, _context);
                throw ResponseStatusFactory.BadRequest("MFA code expired.");
            }
            catch (NotAuthorizedException ex)
            {
                Logger.Error("Cognito::VerifySMSMFAAsync", ex, _context);
                throw ResponseStatusFactory.Unauthorized("Invalid MFA code.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::VerifySMSMFAAsync", ex, _context);
                throw;
            }

            return tokenResponse;
        }

        public async Task SetMFAPreferenceAsync(string mfaType, string username, bool enable)
        {
            AmazonCognitoIdentityProviderClient provider =
                new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

            if (FormatValue.NotNull(provider))
            {
                if (mfaType.Equals(MFAType.SMS, StringComparison.OrdinalIgnoreCase))
                {
                    var setMfaRequest = new AdminSetUserMFAPreferenceRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username,
                        SMSMfaSettings = new SMSMfaSettingsType
                        {
                            Enabled = enable,
                            PreferredMfa = enable
                        }
                    };
                    await provider.AdminSetUserMFAPreferenceAsync(setMfaRequest);
                }
                else if (mfaType.Equals(MFAType.TOTP, StringComparison.OrdinalIgnoreCase))
                {
                    var setMfaRequest = new AdminSetUserMFAPreferenceRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username,
                        SoftwareTokenMfaSettings = new SoftwareTokenMfaSettingsType
                        {
                            Enabled = enable,
                            PreferredMfa = enable
                        }
                    };
                    await provider.AdminSetUserMFAPreferenceAsync(setMfaRequest);
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest("Invalid MFA type");
                }
            }
        }

        public async Task<bool> Is2FAEnabledAsync(string mfaType, string username)
        {
            bool mfaEnabled = false;

            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    var request = new AdminGetUserRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username
                    };

                    var response = await provider.AdminGetUserAsync(request);

                    if (mfaType.Equals(MFAType.SMS, StringComparison.OrdinalIgnoreCase))
                    {
                        if (FormatValue.NotNull(response.UserMFASettingList))
                        {
                            mfaEnabled = response.UserMFASettingList.Contains("SMS_MFA");
                        }
                    }
                    else if (mfaType.Equals(MFAType.TOTP, StringComparison.OrdinalIgnoreCase))
                    {
                        if (FormatValue.NotNull(response.UserMFASettingList))
                        {
                            mfaEnabled = response.UserMFASettingList.Contains("SOFTWARE_TOKEN_MFA");
                        }
                    }
                    else
                    {
                        throw ResponseStatusFactory.BadRequest("Invalid MFA type.");
                    }
                }
            }
            catch (UserNotFoundException ex)
            {
                Logger.Error("Cognito::Is2FAEnabledAsync", ex, _context);
                throw ResponseStatusFactory.NotFound("Account not found.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::Is2FAEnabledAsync", ex, _context);
                throw;
            }

            return mfaEnabled;
        }

        public async Task<string> GetPreferredMFAAsync(string username)
        {
            string preferredMFA = MFAType.SMS;

            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    var request = new AdminGetUserRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username
                    };

                    var response = await provider.AdminGetUserAsync(request);
                    if (FormatValue.NotNull(response))
                    {
                        preferredMFA = response.PreferredMfaSetting;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::GetPreferredMFAAsync", ex, _context);
                throw;
            }

            return preferredMFA;
        }

        public async Task VerifyPhoneNumberAsync(string username, string phoneNumber, string accessToken)
        {
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    await provider.AdminUpdateUserAttributesAsync(new AdminUpdateUserAttributesRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username,
                        UserAttributes = new List<AttributeType>
                        {
                            new AttributeType { Name = "phone_number", Value = phoneNumber }
                        }
                    });

                    var request = new GetUserAttributeVerificationCodeRequest
                    {
                        AccessToken = accessToken,
                        AttributeName = "phone_number"
                    };

                    await provider.GetUserAttributeVerificationCodeAsync(request);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::VerifyPhoneNumberAsync", ex, _context);
                throw;
            }
        }

        public async Task Resend2FACodeAsync(string username)
        {
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    var request = new ResendConfirmationCodeRequest
                    {
                        ClientId = _settings.AppID,
                        Username = username,
                        SecretHash = CognitoHashCalculator.GetSecretHash(username, _settings.AppID, _settings.AppSecret)
                    };

                    await provider.ResendConfirmationCodeAsync(request);
                }
            }
            catch (TooManyRequestsException ex)
            {
                Logger.Error("Cognito::Resend2FACodeAsync", ex, _context);
                throw ResponseStatusFactory.TooManyRequests("Too many requests. Please try again later.");
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::Resend2FACodeAsync", ex, _context);
                throw;
            }
        }

        public async Task<bool> IsPhoneNumberVerifiedAsync(string username)
        {
            bool isVerified = false;
            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    var request = new AdminGetUserRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username
                    };

                    var response = await provider.AdminGetUserAsync(request);

                    var phoneVerifiedAttribute = response.UserAttributes.FirstOrDefault(attr => attr.Name == "phone_number_verified");

                    isVerified = phoneVerifiedAttribute != null &&
                                 bool.TryParse(phoneVerifiedAttribute.Value, out bool verified) &&
                                 verified;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::IsPhoneNumberVerifiedAsync", ex, _context);
                throw;
            }

            return isVerified;
        }

        public async Task<(bool hasPhone, string phoneNumber, bool isVerified)> GetDetailedPhoneStatusAsync(string username)
        {
            bool hasPhone = false;
            bool isVerified = false;
            string phoneNumber = "";

            try
            {
                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    var request = new AdminGetUserRequest
                    {
                        UserPoolId = _settings.PoolID,
                        Username = username
                    };

                    var response = await provider.AdminGetUserAsync(request);

                    var phoneAttribute = response.UserAttributes.FirstOrDefault(attr => attr.Name == "phone_number");
                    var phoneVerifiedAttribute = response.UserAttributes.FirstOrDefault(attr => attr.Name == "phone_number_verified");

                    hasPhone = phoneAttribute != null;
                    phoneNumber = phoneAttribute?.Value;

                    isVerified = phoneVerifiedAttribute != null &&
                                 bool.TryParse(phoneVerifiedAttribute.Value, out bool verified) &&
                                 verified;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::GetDetailedPhoneStatusAsync", ex, _context);
                throw;
            }

            return (hasPhone, phoneNumber, isVerified);
        }

        public async Task<TOTPMethodData> CreateTOTPQRCodeAsync(string accountID, string accessToken, string issuer)
        {
            TOTPMethodData methodData = null;

            string qrCodeUrl = "";
            string qrCodeUri = "";
            string name = "";
            string secretCode = "";
            string session = "";

            try
            {
                TOTPQRCodeLocation qrCodeLocation = new TOTPQRCodeLocation(accountID, _context);
                if (await qrCodeLocation.FileExistsAsync())
                {
                    qrCodeUrl = qrCodeLocation.GetUrl();
                }

                AmazonCognitoIdentityProviderClient provider =
                    new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                if (FormatValue.NotNull(provider))
                {
                    var request = new AssociateSoftwareTokenRequest
                    {
                        AccessToken = accessToken
                    };

                    var response = await provider.AssociateSoftwareTokenAsync(request);
                    if (FormatValue.NotNull(response))
                    {
                        string username = await AccountOperation.GetUsernameAsync(accountID, _context);

                        name = $"{issuer}";
                        secretCode = response.SecretCode;
                        session = response.Session;
                        qrCodeUri = $"otpauth://totp/{username}?secret={secretCode}&issuer={name}";

                        if (FormatValue.EmptyValue(qrCodeUrl))
                        {
                            CreateQRCodeRequest createRequest = new CreateQRCodeRequest()
                            {
                                Data = qrCodeUri,
                                Height = 250,
                                Width = 250
                            };

                            InvokeResponse responseCreate = await InvokeAsync("scanpay_create_qrcode", JsonConvert.SerializeObject(createRequest), _context);
                            if (FormatValue.NotNull(responseCreate))
                            {
                                string createQRResponse = MemoryStreamToString(responseCreate.Payload);
                                if (FormatValue.NotEmptyValue(createQRResponse))
                                {
                                    CreateQRCodeResponse createResponse = JsonConvert.DeserializeObject<CreateQRCodeResponse>(createQRResponse);
                                    if (FormatValue.NotNull(createResponse))
                                    {
                                        UploadImageRequest uploadRequest = new UploadImageRequest()
                                        {
                                            AccountID = accountID,
                                            Image = createResponse.QRCode,
                                            Type = ImageType.TypeToString(ImageType.Type.TOTP),
                                        };

                                        ImageFileAttributes attributes = await FileOperation.UploadImageAsync(uploadRequest, _context);
                                        if (FormatValue.NotNull(attributes))
                                        {
                                            qrCodeUrl = attributes.Url;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::CreateTOTPQRCodeAsync", ex, _context);
                throw;
            }

            methodData = new TOTPMethodData
            {
                Secret = secretCode,
                QRCodeUrl = qrCodeUrl,
                QRCodeUri = qrCodeUri,
                Name = name,
                Session = session,
            };

            return methodData;
        }

        public async Task<bool> AccountExistsAsync(string email)
        {
            bool exists = false;

            try
            {
                if (FormatValue.NotEmptyValue(email))
                {
                    AmazonCognitoIdentityProviderClient provider =
                        new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                    if (FormatValue.NotNull(provider))
                    {
                        var request = new AdminGetUserRequest
                        {
                            UserPoolId = _settings.PoolID,
                            Username = email
                        };

                        try
                        {
                            var response = await provider.AdminGetUserAsync(request);
                            if (FormatValue.NotNull(response))
                            {
                                exists = true;
                            }
                        }
                        catch (UserNotFoundException)
                        {
                            exists = false;
                        }

                        var getUsersRequest = new ListUsersRequest
                        {
                            UserPoolId = _settings.PoolID,
                            Filter = $"email = \"{email}\""
                        };

                        var getUsersResponse = await provider.ListUsersAsync(getUsersRequest);
                        if (FormatValue.NotNull(getUsersResponse))
                        {
                            exists = getUsersResponse.Users.Count > 0;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::AccountExistsAsync", ex, _context);
                throw;
            }

            return exists;
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            bool exists = false;

            try
            {
                if (FormatValue.NotEmptyValue(username))
                {
                    AmazonCognitoIdentityProviderClient provider =
                        new AmazonCognitoIdentityProviderClient(RegionEndpoint.GetBySystemName(AWSBaseClass.GetRegion(_context)));

                    if (FormatValue.NotNull(provider))
                    {
                        var request = new AdminGetUserRequest
                        {
                            UserPoolId = _settings.PoolID,
                            Username = username
                        };

                        try
                        {
                            var response = await provider.AdminGetUserAsync(request);
                            if (FormatValue.NotNull(response))
                            {
                                exists = true;
                            }
                        }
                        catch (UserNotFoundException)
                        {
                            exists = false;
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("Cognito::UsernameExistsAsync", ex, _context);
                throw;
            }

            return exists;
        }
    }
}