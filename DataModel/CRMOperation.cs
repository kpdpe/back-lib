using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ScanPay.CRM.Model;

using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model
{
    public class CRMOperation : BaseLambdaClass
    {
        public static async Task<CRMEmailAddress> EmailAddressExistsAsync(string organizationID, string emailAddress, ILambdaContext context)
        {
            List<CRMEmailAddress> addresses = await GetEmailAddressesAsync(organizationID, context);
            CRMEmailAddress address = addresses.Find(item => FormatValue.IsEqual(item.EmailAddress, emailAddress));
            return address;
        }

        public static CRMEmailAddress CRMEmailAddressFromDb(CRMEmailAddressDb dbEmailAddress, ILambdaContext context)
        {
            CRMEmailAddress address = null;
            if (FormatValue.NotNull(dbEmailAddress))
            {
                address = new CRMEmailAddress()
                {
                    EmailAddress = dbEmailAddress.EmailAddress,
                    EmailAddressID = dbEmailAddress.EmailAddressID,
                    LastUpdate = dbEmailAddress.LastUpdate,
                    OrganizationID = dbEmailAddress.OrganizationID,
                    StatusState = dbEmailAddress.StatusState,
                    FirstName = dbEmailAddress.FirstName,
                    LastName = dbEmailAddress.LastName,
                    Title = dbEmailAddress.Title,
                    SignatureImageUrl = dbEmailAddress.SignatureImageUrl,
                    Runway = dbEmailAddress.Runway
                };
            }

            return address;
        }

        public static async Task<List<CRMEmailAddress>> GetEmailAddressesAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<CRMEmailAddress> addresses = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        addresses = MemcachedStore.Get<List<CRMEmailAddress>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EMAIL_ADDRESSES_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(addresses))
                    {
                        addresses = new List<CRMEmailAddress>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "CRMEmailAddress",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<CRMEmailAddressDb> addressDbs = DbCRUD<CRMEmailAddressDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(addressDbs))
                        {
                            await foreach (CRMEmailAddressDb addressDb in addressDbs)
                            {
                                addresses.Add(CRMEmailAddressFromDb(addressDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(addresses))
                                {
                                    if (addresses.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<CRMEmailAddress>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_EMAIL_ADDRESSES_FORMAT_KEY, organizationID), addresses, context);
                                    }
                                }
                            }
                        }
#if false
                        else 
                        {
                            await AddDefaultEmailAddressesAsync(organizationID, context, useCache);
                        }
#endif
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetEmailAddresses", ex, context);
                throw;
            }

            return addresses;
        }

        // within an org
        public static async Task<List<CRMEmailAddress>> GetEmailAddressesAsync(string organizationID, string statusState, ILambdaContext context, bool useCache = true)
        {
            List<CRMEmailAddress> statusStateAddresses = new List<CRMEmailAddress>();
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    List<CRMEmailAddress> addresses = await GetEmailAddressesAsync(organizationID, context, useCache);
                    if (FormatValue.NotNull(addresses))
                    {
                        foreach (CRMEmailAddress address in addresses)
                        {
                            if (FormatValue.IsEqual(address.StatusState, statusState))
                            {
                                statusStateAddresses.Add(address);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetEmailAddresses", ex, context);
                throw;
            }

            return statusStateAddresses;
        }

        // accross all orgs
        public static async Task<CRMEmailAddress> GetEmailAddressByEmailAsync(string email, ILambdaContext context)
        {
            CRMEmailAddress address = null;
            try
            {
                List<CRMEmailAddress> addresses = await GetEmailAddressesByStatusAsync(StatusStateType.StatusToString(StatusStateType.Type.Verified), context);
                address = addresses.Find(item => FormatValue.IsEqual(item.EmailAddress, email));
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetEmailAddressesByEmail", ex, context);
                throw;
            }

            return address;
        }

        // accross all orgs
        public static async Task<List<CRMEmailAddress>> GetEmailAddressesByStatusAsync(string statusState, ILambdaContext context)
        {
            List<CRMEmailAddress> addresses = new List<CRMEmailAddress>();
            try
            {
                if (FormatValue.NotEmptyValue(statusState))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_StatusState", new AttributeValue(statusState));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "CRMEmailAddress",
                        IndexName = "StatusState-index",
                        KeyConditionExpression = "StatusState = :v_StatusState",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<CRMEmailAddressDb> addressDbs = DbCRUD<CRMEmailAddressDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(addressDbs))
                    {
                        await foreach (CRMEmailAddressDb addressDb in addressDbs)
                        {
                            addresses.Add(CRMEmailAddressFromDb(addressDb, context));
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetEmailAddresses", ex, context);
                throw;
            }

            return addresses;
        }

        public static async Task<CRMEmailAddress> GetEmailAddressAsync(string organizationID, string addressID, ILambdaContext context, bool useCache = true)
        {
            CRMEmailAddress address = null;

            List<CRMEmailAddress> addresses = await GetEmailAddressesAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(addresses))
            {
                address = addresses.Find(item => FormatValue.IsEqual(item.EmailAddressID, addressID));
                if (FormatValue.IsNull(address)) 
                {
                    // we are providing the email addressID from MASTER_ACCOUNT_ID as default -- check for it. 
                    List<CRMEmailAddress> defaultAddresses = await GetEmailAddressesAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context, useCache);
                    if (FormatValue.NotNull(defaultAddresses)) 
                    {
                        if (defaultAddresses.Count > 0) 
                        {
                            address = defaultAddresses.Find(item => FormatValue.IsEqual(item.EmailAddressID, addressID));
                        }
                    }
                }
            }

            return address;
        }

        public static async Task RefreshEmailAddressCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<CRMEmailAddress> addresses = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    addresses = MemcachedStore.Get<List<CRMEmailAddress>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EMAIL_ADDRESSES_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.NotNull(addresses) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    addresses = await GetEmailAddressesAsync(organizationID, context, false);

                    if (addresses.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<CRMEmailAddress>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_EMAIL_ADDRESSES_FORMAT_KEY, organizationID), addresses, context);
                    }
                }
            }
        }

        public static async Task<string> CreateEmailAddressAsync(string organizationID, CRMEmailAddress address, string base64Signature, ILambdaContext context)
        {
            string addressID = "";
            try
            {
                if (FormatValue.NotNull(address))
                {
                    if (FormatValue.NotNull(await EmailAddressExistsAsync(organizationID, address.EmailAddress, context)))
                    {
                        throw ResponseStatusFactory.Conflict($"Email address already exist!");                        
                    }
                    else
                    {
                        addressID = FormatValue.NewID();
                        string eSignatureImageUrl = "";

                        if (FormatValue.NotEmptyValue(base64Signature))
                        {
                            UploadImageRequest uploadImageRequest = new UploadImageRequest()
                            {
                                AccountID = organizationID,
                                Image = base64Signature,
                                Type = ImageType.TypeToString(ImageType.Type.eSignature),
                                TypeID = addressID
                            };

                            ImageFileAttributes attribute = await FileOperation.UploadImageAsync(uploadImageRequest, context);
                            if (FormatValue.NotNull(attribute))
                            {
                                eSignatureImageUrl = attribute.Url;
                            }
                        }

                        CRMEmailAddressDb dbEmailAddress = new CRMEmailAddressDb()
                        {
                            OrganizationID = organizationID,
                            EmailAddress = address.EmailAddress,
                            EmailAddressID = addressID,
                            FirstName = address.FirstName,
                            LastName = address.LastName,
                            Title = address.Title,
                            SignatureImageUrl = eSignatureImageUrl,
                            StatusState = address.StatusState,
                            Runway = GetAlias(context)
                        };

                        await DbCRUD<CRMEmailAddressDb>.CreateAsync(dbEmailAddress, context);

                        await RefreshEmailAddressCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::CreateEmailAddress", ex, context);
                throw;
            }
            return addressID;
        }

        public static async Task UpdateEmailAddressAsync(string organizationID, string emailAddressID, CRMEmailAddress address, string base64Signature, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(emailAddressID))
                {
                    // does the default store exists?
                    CRMEmailAddressDb dbEmailAddress = await DbCRUD<CRMEmailAddressDb>.ReadAsync(emailAddressID, context);
                    if (FormatValue.NotNull(dbEmailAddress))
                    {
                        if (FormatValue.NotEmptyValue(address.EmailAddress))
                        {
                            if (FormatValue.NotEqual(address.EmailAddress, dbEmailAddress.EmailAddress))
                            {
                                throw ResponseStatusFactory.Forbidden($"Cannot update a verified email address to {address.EmailAddress}!");
                            }
                        }

                        string eSignatureImageUrl = dbEmailAddress.SignatureImageUrl;
                        if (FormatValue.NotEmptyValue(base64Signature))
                        {
                            UploadImageRequest uploadImageRequest = new UploadImageRequest()
                            {
                                AccountID = organizationID,
                                Image = base64Signature,
                                Type = ImageType.TypeToString(ImageType.Type.eSignature),
                                TypeID = emailAddressID
                            };

                            ImageFileAttributes attribute = await FileOperation.UploadImageAsync(uploadImageRequest, context);
                            if (FormatValue.NotNull(attribute))
                            {
                                eSignatureImageUrl = attribute.Url;
                            }
                        }

                        string runway = GetAlias(context);
                        await DbCRUD<CRMEmailAddressDb>.UpdateAsync(emailAddressID, context, put: () =>
                            new CRMEmailAddressDb
                            {
                                FirstName = FormatValue.NotEmptyValue(address.FirstName) ? address.FirstName : dbEmailAddress.FirstName,
                                LastName = FormatValue.NotEmptyValue(address.LastName) ? address.LastName : dbEmailAddress.LastName,
                                Title = FormatValue.NotEmptyValue(address.Title) ? address.Title : dbEmailAddress.Title,
                                StatusState = FormatValue.NotEmptyValue(address.StatusState) ? address.StatusState : dbEmailAddress.StatusState,
                                LastUpdate = DefaultValue.UtcNow(),
                                SignatureImageUrl = eSignatureImageUrl,
                                Runway = FormatValue.EmptyValue(dbEmailAddress.Runway) ? runway : dbEmailAddress.Runway
                            });

                        await RefreshEmailAddressCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateEmailAddress", ex, context);
                throw;
            }
        }

        public static async Task<string> RemoveEmailAddressAsync(string organizationID, string addressID, ILambdaContext context)
        {
            string emailAddress = "";
            try
            {
                if (FormatValue.NotEmptyValue(addressID))
                {
                    CRMEmailAddressDb dbAddress = await DbCRUD<CRMEmailAddressDb>.ReadAsync(addressID, context);
                    if (FormatValue.NotNull(dbAddress))
                    {
                        emailAddress = dbAddress.EmailAddress;

                        await DbCRUD<CRMEmailAddressDb>.DeleteAsync(addressID, context);
                        await RefreshEmailAddressCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveEmailAddress", ex, context);
                throw;
            }
            return emailAddress;
        }

        public static async Task<string> RecordActivityAsync(string byAccountID, string organizationID, CRMAction action, ILambdaContext context)
        {
            string activityID = FormatValue.NewID();
            CRMActivityDb dbActivity = new CRMActivityDb()
            {
                AccountID = organizationID,
                ByAccountID = byAccountID,
                CRMActivityID = activityID,
                CRMAction = action
            };

            await DbCRUD<CRMActivityDb>.CreateAsync(dbActivity, context);

            return activityID;
        }

        public static async Task<List<string>> GetGroupIDsAsync(string organizationID, string contactID, ILambdaContext context)
        {
            List<string> groupIDs = new List<string>();
            List<DonorContactGroup> groups = await GetGroupsContainContactAsync(organizationID, contactID, context);
            if (FormatValue.NotNull(groups))
            {
                foreach (DonorContactGroup group in groups)
                {
                    groupIDs.Add(group.DonorContactGroupID);
                }
            }

            return groupIDs;
        }

        public static async Task<List<string>> GetContactIDsAsync(string organizationID, string groupID, ILambdaContext context)
        {
            List<string> contactIDs = new List<string>();
            List<DonorContact> contacts = await GetContactsInGroupAsync(organizationID, groupID, context);
            if (FormatValue.NotNull(contacts))
            {
                foreach (DonorContact contact in contacts)
                {
                    contactIDs.Add(contact.DonorContactID);
                }
            }

            return contactIDs;
        }

        public static DonorContact DonorContactFromDb(DonorContactDb dbDonorContact, ILambdaContext context)
        {
            DonorContact contact = null;

            if (FormatValue.NotNull(dbDonorContact))
            {
                contact = new DonorContact()
                {
                    State = dbDonorContact.State,
                    PreferredContactMethod = dbDonorContact.PreferredContactMethod,
                    PostalCode = dbDonorContact.PostalCode,
                    PhoneOptIn = dbDonorContact.PhoneOptIn,
                    UserID = dbDonorContact.UserID,
                    Phone = FormatValue.RemoveInternationalPrefix(dbDonorContact.Phone),
                    MaritalStatus = dbDonorContact.MaritalStatus,
                    AddressLine1 = dbDonorContact.AddressLine1,
                    AddressLine2 = dbDonorContact.AddressLine2,
                    City = dbDonorContact.City,
                    Country = dbDonorContact.Country,
                    DOB = dbDonorContact.DOB,
                    Email = dbDonorContact.Email,
                    EmailOptIn = dbDonorContact.EmailOptIn,
                    FirstName = dbDonorContact.FirstName,
                    Gender = dbDonorContact.Gender,
                    LastContactDate = dbDonorContact.LastContactDate,
                    CreateDate = dbDonorContact.CreateDate,
                    LastName = dbDonorContact.LastName,
                    MailOptIn = dbDonorContact.MailOptIn,
                    DonorContactID = dbDonorContact.DonorContactID,
                    OrganizationID = dbDonorContact.OrganizationID,
                    ContactType = dbDonorContact.ContactType,
                    ContactOwner = dbDonorContact.ContactOwner,
                    StatusState = dbDonorContact.StatusState,
                    StatusReason = dbDonorContact.StatusReason,
                    EmailDeliveryStatus = dbDonorContact.EmailDeliveryStatus,
                    LastUpdate = dbDonorContact.LastUpdate,
                    RequireAction = dbDonorContact.RequireAction,
                    TextOptIn = dbDonorContact.TextOptIn,
                    ProfessionalProfile = dbDonorContact.ProfessionalProfile,
                    Runway = dbDonorContact.Runway,
                    SocialHandle = dbDonorContact.SocialHandle,
                    IsActive = dbDonorContact.IsActive,
                    IsArchived = dbDonorContact.IsArchived,
                    IsSuppressed = dbDonorContact.IsSuppressed,
                    IsSubscribed = dbDonorContact.IsSubscribed
                };
            }

            return contact;
        }

        public static async Task<List<DonorContact>> GetDonorContactsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<DonorContact> contacts = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        // list of contact IDs
                        List<string> contactIDs = MemcachedStore.Get<List<string>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), context);

                        if (FormatValue.NotNull(contactIDs))
                        {
                            // fetch each contact from cache
                            contacts = new List<DonorContact>();
                            foreach (string contactID in contactIDs)
                            {
                                // store each contact in cache
                                var contact = MemcachedStore.Get<DonorContact>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contactID), context);

                                if (FormatValue.NotNull(contact))
                                {
                                    contacts.Add(contact);
                                }
                                else
                                {
                                    // individual contact not found in cache, it might have expired.  So, check if it's in db.  If so, reload into cache.
                                    DonorContactDb dbContact = await DbCRUD<DonorContactDb>.ReadAsync(contactID, context);
                                    if (FormatValue.NotNull(dbContact))
                                    {
                                        contact = DonorContactFromDb(dbContact, context);
                                        if (FormatValue.NotNull(contact))
                                        {
                                            contacts.Add(contact);

                                            // reload into cache
                                            MemcachedStore.AddOrUpdate<DonorContact>(MemcachedStore.GetCacheKey(
                                                MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contact.DonorContactID), contact, context);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    // try fetching from DB
                    if (FormatValue.IsNull(contacts))
                    {
                        contacts = new List<DonorContact>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DonorContact",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };


                        IAsyncEnumerable<DonorContactDb> contactDbs = DbCRUD<DonorContactDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(contactDbs))
                        {
                            await foreach (DonorContactDb contactDb in contactDbs)
                            {
                                DonorContact contact = DonorContactFromDb(contactDb, context);
                                if (FormatValue.NotNull(contact))
                                {
                                    contacts.Add(contact);
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(contacts))
                                {
                                    if (contacts.Count > 0)
                                    {
                                        // list of contact IDs 
                                        List<string> contactIDs = new List<string>();

                                        foreach (DonorContact contact in contacts)
                                        {
                                            if (FormatValue.NotEmptyValue(contact.DonorContactID))
                                            {
                                                MemcachedStore.AddOrUpdate<DonorContact>(MemcachedStore.GetCacheKey(
                                                    MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contact.DonorContactID), contact, context);

                                                contactIDs.Add(contact.DonorContactID);
                                            }
                                        }

                                        if (contactIDs.Count > 0)
                                        {
                                            MemcachedStore.AddOrUpdate<List<string>>(MemcachedStore.GetCacheKey(
                                                    MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), contactIDs, context);
                                        }
                                    }
                                    else 
                                    {
                                        // no contacts
                                        MemcachedStore.AddOrUpdate<List<string>>(MemcachedStore.GetCacheKey(
                                                MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), new List<string>(), context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetContacts", ex, context);
                throw;
            }

            return contacts;
        }

        public static async Task<string> DonorContactByEmailAsync(string organizationID, string email, ILambdaContext context)
        {
            string contactID = "";
            try
            {
                List<DonorContact> contacts = await GetDonorContactsByEmailAsync(email, context);
                if(FormatValue.NotNull(contacts))
                {
                    DonorContact contact = contacts.Find(item => FormatValue.IsEqual(item.OrganizationID, organizationID));
                    if (FormatValue.NotNull(contact))
                    {
                        contactID = contact.DonorContactID;
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::DonorContactByEmailAsync", ex, context);
                throw;
            }
            return contactID;
        }

        public static async Task<List<DonorContact>> GetDonorContactsByEmailAsync(string email, ILambdaContext context)
        {
            List<DonorContact> contacts = new List<DonorContact>();
            try
            {
                if (FormatValue.NotEmptyValue(email))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_Email", new AttributeValue(email));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "DonorContact",
                        IndexName = "Email-index",
                        KeyConditionExpression = "Email = :v_Email",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<DonorContactDb> contactDbs = DbCRUD<DonorContactDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(contactDbs))
                    {
                        await foreach (DonorContactDb contactDb in contactDbs)
                        {
                            DonorContact contact = DonorContactFromDb(contactDb, context);
                            if (FormatValue.NotNull(contact))
                            {
                                contacts.Add(contact);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetDonorContactsByEmailAsync", ex, context);
                throw;
            }
            return contacts;
        }

        public static async Task<string> ContactExistsAsync(string organizationID, string email, ILambdaContext context)
        {
            string contactID = await DonorContactByEmailAsync(organizationID, email, context);
            return contactID;
        }

        public static async Task<string> AddDonorContactAsync(string organizationID, DonorContact contact, ILambdaContext context)
        {
            string contactID = "";
            try
            {
                if (FormatValue.NotNull(contact))
                {
                    contactID = await ContactExistsAsync(organizationID, contact.Email, context);
                    if (FormatValue.NotEmptyValue(contactID))
                    {
                        // throw new Exception($"A donor contact with email - {contact.Email} already exist!");

                        // GIVE-2196 -- update existing instead of throwing an error. 
                        await UpdateDonorContactAsync(organizationID, contactID, contact, context);
                    }
                    else
                    {
                        contactID = FormatValue.NotEmptyValue(contact.DonorContactID) ? contact.DonorContactID : FormatValue.NewID();
                        DonorContactDb dbContact = new DonorContactDb()
                        {
                            DOB = contact.DOB,
                            Email = contact.Email,
                            UserID = contact.UserID,
                            AddressLine1 = contact.AddressLine1,
                            AddressLine2 = contact.AddressLine2,
                            City = contact.City,
                            Country = contact.Country,
                            DonorContactID = contactID,
                            EmailOptIn = FormatValue.NotNull(contact.EmailOptIn) ? contact.EmailOptIn.Value : true,
                            FirstName = contact.FirstName,
                            Gender = contact.Gender,
                            LastContactDate = contact.LastContactDate,
                            LastName = contact.LastName,
                            MailOptIn = FormatValue.NotNull(contact.MailOptIn) ? contact.MailOptIn.Value : false,
                            MaritalStatus = contact.MaritalStatus,
                            OrganizationID = organizationID,
                            Phone = FormatValue.RemoveInternationalPrefix(contact.Phone),
                            PhoneOptIn = FormatValue.NotNull(contact.PhoneOptIn) ? contact.PhoneOptIn.Value : false,
                            PostalCode = contact.PostalCode,
                            PreferredContactMethod = contact.PreferredContactMethod,
                            State = contact.State,
                            ContactType = contact.ContactType,
                            ContactOwner = contact.ContactOwner,
                            StatusState = StatusStateType.StatusToString(StatusStateType.Type.Created),
                            Runway = GetAlias(context),
                            SocialHandle = contact.SocialHandle,
                            IsSuppressed = contact.IsSuppressed,
                            IsSubscribed = contact.IsSubscribed,
                            IsActive = contact.IsActive,
                            IsArchived = contact.IsArchived
                        };

                        // add to database
                        await DbCRUD<DonorContactDb>.CreateAsync(dbContact, context);

                        // add to cache
                        MemcachedStore.AddOrUpdate<DonorContact>(
                            MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contactID), DonorContactFromDb(dbContact, context), context);

                        // update contact list cache
                        List<string> contactIDs = MemcachedStore.Get<List<string>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), context);

                        if (FormatValue.IsNull(contactIDs))
                        {
                            contactIDs = new List<string>();
                        }
                        contactIDs.Add(contactID);
                        MemcachedStore.AddOrUpdate<List<string>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), contactIDs, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::AddDonorContact", ex, context);
                throw;
            }
            return contactID;
        }

        public static async Task RefreshDonorContactCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DonorContact> contacts = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    List<string> contactIDs = MemcachedStore.Get<List<string>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), context);

                    if (FormatValue.NotNull(contactIDs))
                    {
                        contacts = new List<DonorContact>();
                        foreach (string contactID in contactIDs)
                        {
                            var contact = MemcachedStore.Get<DonorContact>(
                                MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contactID), context);

                            contacts.Add(contact);
                        }
                    }
                }

                if (FormatValue.NotNull(contacts) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    contacts = await GetDonorContactsAsync(organizationID, context, false);

                    if (FormatValue.NotNull(contacts))
                    {
                        if (contacts.Count > 0)
                        {
                            // list of contact IDs 
                            List<string> contactIDs = new List<string>();

                            foreach (DonorContact contact in contacts)
                            {
                                MemcachedStore.AddOrUpdate<DonorContact>(MemcachedStore.GetCacheKey(
                                    MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contact.DonorContactID), contact, context);

                                contactIDs.Add(contact.DonorContactID);
                            }

                            MemcachedStore.AddOrUpdate<List<string>>(MemcachedStore.GetCacheKey(
                                MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), contactIDs, context);
                        }
                    }
                }
            }
        }

        public static async Task RemoveDonorContactAsync(string organizationID, string contactID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    DonorContactDb dbContact = await DbCRUD<DonorContactDb>.ReadAsync(contactID, context);
                    if (FormatValue.NotNull(dbContact))
                    {
                        // remove from db
                        await DbCRUD<DonorContactDb>.DeleteAsync(contactID, context);

                        // get cache list
                        List<string> contactIDs = MemcachedStore.Get<List<string>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), context);

                        if (FormatValue.NotNull(contactIDs))
                        {
                            // update contact list
                            contactIDs.RemoveAll(item => FormatValue.IsEqual(item, contactID));

                            if (contactIDs.Count > 0)
                            {
                                // update cache list
                                MemcachedStore.AddOrUpdate<List<string>>(MemcachedStore.GetCacheKey(
                                    MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), contactIDs, context);
                            }
                            else
                            {
                                // delete cache list
                                MemcachedStore.Delete(MemcachedStore.GetCacheKey(
                                    MemcachedStore.ORGANIZATION_DONOR_CONTACTS_FORMAT_KEY, organizationID), context);
                            }

                            // delete contact from cache
                            MemcachedStore.Delete(MemcachedStore.GetCacheKey(
                                MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contactID), context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorContact", ex, context);
                throw;
            }
        }

        public static void RemoveContactInGroupCache(string organizationID, string contactID, string groupID, ILambdaContext context)
        {
            try
            {
                List<string> contactIDs = MemcachedStore.Get<List<string>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), context);
                if (FormatValue.NotNull(contactIDs))
                {
                    int contactIndex = contactIDs.FindIndex(item => FormatValue.IsEqual(item, contactID));
                    if (contactIndex >= 0)
                    {
                        contactIDs.RemoveAt(contactIndex);

                        MemcachedStore.AddOrUpdate<List<string>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), contactIDs, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveContactInGroupCacheAsync", ex, context);
                throw;
            }
        }

        public static void AddContactToGroupCache(string organizationID, string contactID, string groupID, ILambdaContext context)
        {
            try
            {
                List<string> contactIDs = MemcachedStore.Get<List<string>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), context);

                if (FormatValue.NotNull(contactIDs))
                {
                    contactIDs.Add(contactID);
                }
                else
                {
                    contactIDs = new List<string>();
                    contactIDs.Add(contactID);
                }

                MemcachedStore.AddOrUpdate<List<string>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), contactIDs, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::AddContactToGroupCache", ex, context);
                throw;
            }
        }

        public static async Task RemoveContactFromGroupsAsync(string organizationID, string contactID, ILambdaContext context)
        {
            try
            {
                List<DonorContactGroup> groups = await GetGroupsContainContactAsync(organizationID, contactID, context);
                foreach (var group in groups)
                {
                    List<DonorContact> donorContacts = await GetContactsInGroupAsync(organizationID, group.DonorContactGroupID, context);
                    DonorContact contact = donorContacts.Find(item => FormatValue.IsEqual(item.DonorContactID, contactID));
                    if (FormatValue.NotNull(contact))
                    {
                        // in the group -- remove it.  
                        if (FormatValue.NotEmptyValue(contact.DonorGroupContactID))
                        {
                            await DbCRUD<DonorGroupContactDb>.DeleteAsync(contact.DonorGroupContactID, context);
                            RemoveContactInGroupCache(organizationID, contactID, group.DonorContactGroupID, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveContactToGroups", ex, context);
                throw;
            }
        }

        public static async Task RemoveDonorContactsAsync(string organizationID, List<string> contactIDs, ILambdaContext context)
        {
            try
            {
                List<string> ids = contactIDs;
                if (FormatValue.IsNull(ids))
                {
                    ids = new List<string>();
                    List<DonorContact> contacts = await GetDonorContactsAsync(organizationID, context);
                    if (FormatValue.NotNull(contacts))
                    {
                        if (contacts.Count > 0)
                        {
                            foreach (DonorContact contact in contacts)
                            {
                                ids.Add(contact.DonorContactID);
                            }
                        }
                    }
                }

                if (ids.Count > 0)
                {
                    foreach (string contactID in ids)
                    {
                        // clean up all asociated items first
                        await RemoveDonorContactAsync(organizationID, contactID, context);

                        // associated notes
                        await RemoveDonorContactNotesAsync(contactID, null, context);

                        // associated pledges
                        await RemoveDonorPledgesAsync(contactID, null, context);

                        // associated documents 
                        await RemoveDonorContactDocumentsAsync(contactID, null, context);

                        // remove from group(s)
                        await RemoveContactFromGroupsAsync(organizationID, contactID, context);
                    }

                    // batch delete
                    await DbCRUD<DonorContactDb>.DeleteAsync(contactIDs, context);
#if false
                    await RefreshDonorContactCacheAsync(organizationID, context, false);
#endif
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorContact", ex, context);
                throw;
            }
        }

        public static async Task<DonorContact> GetDonorContactAsync(string organizationID, string contactID, ILambdaContext context, bool useCache = true)
        {
            DonorContact contact = null;

            List<DonorContact> contacts = await GetDonorContactsAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(contacts))
            {
                contact = contacts.Find(item => FormatValue.IsEqual(item.DonorContactID, contactID));
                if (FormatValue.NotNull(contact))
                {
                    contact.GroupIDs = await CRMOperation.GetGroupIDsAsync(organizationID, contactID, context);
                }
            }

            return contact;
        }

        public static async Task<DonorContact> GetDonorContactByEmailAsync(string organizationID, string email, ILambdaContext context, bool useCache = true)
        {
            DonorContact contact = null;

            List<DonorContact> contacts = await GetDonorContactsAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(contacts))
            {
                contact = contacts.Find(item => FormatValue.IsEqual(item.Email, email));
                if (FormatValue.NotNull(contact))
                {
                    contact.GroupIDs = await CRMOperation.GetGroupIDsAsync(organizationID, contact.DonorContactID, context);
                }
            }

            return contact;
        }

        public static void UpdateDonorContactCache(string organizationID, string contactID, DonorContact contact, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    if (FormatValue.NotNull(contact))
                    {
                        MemcachedStore.AddOrUpdate<DonorContact>(MemcachedStore.GetCacheKey(
                            MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contactID), contact, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateDonorContactCacheAsync", ex, context);
                throw;
            }
        }

        public static async Task UpdateDonorContactAsync(string organizationID, string contactID, DonorContact contact, List<string> groupIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    // does the default store exists?
                    DonorContactDb dbContact = await DbCRUD<DonorContactDb>.ReadAsync(contactID, context);
                    if (FormatValue.NotNull(dbContact))
                    {
                        DonorContactDb updatedDb = new DonorContactDb()
                        {
                            DonorContactID = dbContact.DonorContactID,
                            FirstName = FormatValue.NotEmptyValue(contact.FirstName) ? contact.FirstName : dbContact.FirstName,
                            LastName = FormatValue.NotEmptyValue(contact.LastName) ? contact.LastName : dbContact.LastName,
                            AddressLine1 = FormatValue.NotEmptyValue(contact.AddressLine1) ? contact.AddressLine1 : dbContact.AddressLine1,
                            AddressLine2 = FormatValue.NotEmptyValue(contact.AddressLine2) ? contact.AddressLine2 : dbContact.AddressLine2,
                            UserID = FormatValue.NotEmptyValue(contact.UserID) ? contact.UserID : dbContact.UserID,
                            City = FormatValue.NotEmptyValue(contact.City) ? contact.City : dbContact.City,
                            Country = FormatValue.NotEmptyValue(contact.Country) ? contact.Country : dbContact.Country,
                            DOB = FormatValue.NotNull(contact.DOB) && contact.DOB != DateTime.MinValue ? contact.DOB : dbContact.DOB,
                            Email = FormatValue.NotEmptyValue(contact.Email) ? contact.Email : dbContact.Email,
                            EmailOptIn = contact.EmailOptIn ?? dbContact.EmailOptIn,
                            LastUpdateEmailOptin = FormatValue.NotNull(contact.EmailOptIn) ? DefaultValue.UtcNow() : dbContact.LastUpdateEmailOptin,
                            Gender = FormatValue.NotEmptyValue(contact.Gender) ? contact.Gender : dbContact.Gender,
                            MailOptIn = contact.MailOptIn ?? dbContact.MailOptIn,
                            LastUpdateMailOptin = FormatValue.NotNull(contact.MailOptIn) ? DefaultValue.UtcNow() : dbContact.LastUpdateMailOptin,
                            MaritalStatus = FormatValue.NotEmptyValue(contact.MaritalStatus) ? contact.MaritalStatus : dbContact.MaritalStatus,
                            Phone = FormatValue.NotEmptyValue(contact.Phone) ? FormatValue.RemoveInternationalPrefix(contact.Phone) : FormatValue.RemoveInternationalPrefix(dbContact.Phone),
                            PhoneOptIn = contact.PhoneOptIn ?? dbContact.PhoneOptIn,
                            LastUpdatePhoneOptin = FormatValue.NotNull(contact.PhoneOptIn) ? DefaultValue.UtcNow() : dbContact.LastUpdatePhoneOptin,
                            LastContactDate = DefaultValue.UtcNow(),
                            PostalCode = FormatValue.NotEmptyValue(contact.PostalCode) ? contact.PostalCode : dbContact.PostalCode,
                            PreferredContactMethod = FormatValue.NotEmptyValue(contact.PreferredContactMethod) ? contact.PreferredContactMethod : dbContact.PreferredContactMethod,
                            State = FormatValue.NotEmptyValue(contact.State) ? contact.State : dbContact.State,
                            ContactType = FormatValue.NotEmptyValue(contact.ContactType) ? contact.ContactType : dbContact.ContactType,
                            ContactOwner = FormatValue.NotEmptyValue(contact.ContactOwner) ? contact.ContactOwner : dbContact.ContactOwner,
                            StatusState = FormatValue.NotEmptyValue(contact.StatusState) ? contact.StatusState : dbContact.StatusState,
                            LastUpdate = DefaultValue.UtcNow(),
                            Activity = dbContact.Activity,
                            EmailDeliveryStatus = dbContact.EmailDeliveryStatus,
                            OrganizationID = dbContact.OrganizationID,
                            RequireAction = dbContact.RequireAction,
                            StatusReason = dbContact.StatusReason,
                            CreateDate = dbContact.CreateDate,
                            ProfessionalProfile = FormatValue.NotNull(contact.ProfessionalProfile) ? contact.ProfessionalProfile : dbContact.ProfessionalProfile,
                            Runway = FormatValue.EmptyValue(dbContact.Runway) ? GetAlias(context) : dbContact.Runway,
                            SocialHandle = FormatValue.NotEmptyValue(contact.SocialHandle) ? contact.SocialHandle : dbContact.SocialHandle,
                            IsActive = contact.IsActive != dbContact.IsActive ? contact.IsActive : dbContact.IsActive,
                            IsArchived = contact.IsArchived != dbContact.IsArchived ? contact.IsArchived : dbContact.IsArchived,
                            IsSuppressed = contact.IsSuppressed != dbContact.IsSuppressed ? contact.IsSuppressed : dbContact.IsSuppressed,
                            IsSubscribed = contact.IsSubscribed != dbContact.IsSubscribed ? contact.IsSubscribed : dbContact.IsSubscribed,
                        };

                        await DbCRUD<DonorContactDb>.UpdateAsync(contactID, context, put: () => updatedDb);

                        UpdateDonorContactCache(organizationID, contactID, DonorContactFromDb(updatedDb, context), context);

                        if (FormatValue.NotNull(groupIDs))
                        {
                            // remove existing groups
                            List<string> existingGroupIDs = await GetGroupIDsAsync(organizationID, contactID, context);
                            await RemoveContactFromGroupsAsync(organizationID, contactID, existingGroupIDs, context);

                            // add new groups
                            await AddContactToGroupsAsync(organizationID, contactID, groupIDs, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateDonorContact", ex, context);
                throw;
            }
        }

        public static async Task UpdateDonorContactAsync(string organizationID, string contactID, DonorContact contact, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    // does the default store exists?
                    DonorContactDb dbContact = await DbCRUD<DonorContactDb>.ReadAsync(contactID, context);
                    if (FormatValue.NotNull(dbContact))
                    {
                        DonorContactDb updatedDb = new DonorContactDb()
                        {
                            DonorContactID = dbContact.DonorContactID,
                            FirstName = FormatValue.NotEmptyValue(contact.FirstName) ? contact.FirstName : dbContact.FirstName,
                            LastName = FormatValue.NotEmptyValue(contact.LastName) ? contact.LastName : dbContact.LastName,
                            AddressLine1 = FormatValue.NotEmptyValue(contact.AddressLine1) ? contact.AddressLine1 : dbContact.AddressLine1,
                            AddressLine2 = FormatValue.NotEmptyValue(contact.AddressLine2) ? contact.AddressLine2 : dbContact.AddressLine2,
                            UserID = FormatValue.NotEmptyValue(contact.UserID) ? contact.UserID : dbContact.UserID,
                            City = FormatValue.NotEmptyValue(contact.City) ? contact.City : dbContact.City,
                            Country = FormatValue.NotEmptyValue(contact.Country) ? contact.Country : dbContact.Country,
                            DOB = FormatValue.NotNull(contact.DOB) && contact.DOB != DateTime.MinValue ? contact.DOB : dbContact.DOB,
                            Email = FormatValue.NotEmptyValue(contact.Email) ? contact.Email : dbContact.Email,
                            EmailOptIn = contact.EmailOptIn ?? dbContact.EmailOptIn,
                            LastUpdateEmailOptin = FormatValue.NotNull(contact.EmailOptIn) ? DefaultValue.UtcNow() : dbContact.LastUpdateEmailOptin,
                            Gender = FormatValue.NotEmptyValue(contact.Gender) ? contact.Gender : dbContact.Gender,
                            MailOptIn = contact.MailOptIn ?? dbContact.MailOptIn,
                            LastUpdateMailOptin = FormatValue.NotNull(contact.MailOptIn) ? DefaultValue.UtcNow() : dbContact.LastUpdateMailOptin,
                            MaritalStatus = FormatValue.NotEmptyValue(contact.MaritalStatus) ? contact.MaritalStatus : dbContact.MaritalStatus,
                            Phone = FormatValue.NotEmptyValue(contact.Phone) ? FormatValue.RemoveInternationalPrefix(contact.Phone) : FormatValue.RemoveInternationalPrefix(dbContact.Phone),
                            PhoneOptIn = contact.PhoneOptIn ?? dbContact.PhoneOptIn,
                            LastUpdatePhoneOptin = FormatValue.NotNull(contact.PhoneOptIn) ? DefaultValue.UtcNow() : dbContact.LastUpdatePhoneOptin,
                            LastContactDate = DefaultValue.UtcNow(),
                            PostalCode = FormatValue.NotEmptyValue(contact.PostalCode) ? contact.PostalCode : dbContact.PostalCode,
                            PreferredContactMethod = FormatValue.NotEmptyValue(contact.PreferredContactMethod) ? contact.PreferredContactMethod : dbContact.PreferredContactMethod,
                            State = FormatValue.NotEmptyValue(contact.State) ? contact.State : dbContact.State,
                            ContactType = FormatValue.NotEmptyValue(contact.ContactType) ? contact.ContactType : dbContact.ContactType,
                            ContactOwner = FormatValue.NotEmptyValue(contact.ContactOwner) ? contact.ContactOwner : dbContact.ContactOwner,
                            StatusState = FormatValue.NotEmptyValue(contact.StatusState) ? contact.StatusState : dbContact.StatusState,
                            LastUpdate = DefaultValue.UtcNow(),
                            Activity = dbContact.Activity,
                            EmailDeliveryStatus = dbContact.EmailDeliveryStatus,
                            OrganizationID = dbContact.OrganizationID,
                            RequireAction = dbContact.RequireAction,
                            StatusReason = dbContact.StatusReason,
                            CreateDate = dbContact.CreateDate,
                            ProfessionalProfile = FormatValue.NotNull(contact.ProfessionalProfile) ? contact.ProfessionalProfile : dbContact.ProfessionalProfile,
                            Runway = FormatValue.EmptyValue(dbContact.Runway) ? GetAlias(context) : dbContact.Runway
                        };

                        await DbCRUD<DonorContactDb>.UpdateAsync(contactID, context, put: () => updatedDb);
                        await RefreshDonorContactCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateDonorContact", ex, context);
                throw;
            }
        }

        public static async Task<SetOptInResponse> SetContactOptInAsync(string organizationID, string contactID, string type, bool optIn, ILambdaContext context)
        {
            string organization = "";
            string email = "";
            string phone = "";
            string mail = "";
            string status = "";
            string message = "";
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    // does the default store exists?
                    DonorContactDb dbContact = await DbCRUD<DonorContactDb>.ReadAsync(contactID, context);
                    if (FormatValue.NotNull(dbContact))
                    {
                        organization = await OrganizationOperation.GetOrganizationDisplayNameAsync(organization, context);
                        switch (OptInType.StringToType(type))
                        {
                            case OptInType.Type.Mail:
                                dbContact.MailOptIn = optIn;
                                dbContact.LastUpdateMailOptin = DefaultValue.UtcNow();
                                message = optIn
                                    ? $"You have opted in for receiving mails from {organization}!"
                                    : $"You have opted out to receive mails from {organization}!";
                                mail = dbContact.AddressLine1;
                                break;

                            case OptInType.Type.Phone:
                                dbContact.PhoneOptIn = optIn;
                                dbContact.LastUpdatePhoneOptin = DefaultValue.UtcNow();
                                message = optIn
                                  ? $"You have opted in for {organization} to call you!"
                                  : $"You have opted out from {organization} calling!";
                                phone = dbContact.Phone;
                                break;

                            case OptInType.Type.Text:
                                dbContact.TextOptIn = optIn;
                                dbContact.LastUpdateTextOptin = DefaultValue.UtcNow();
                                message = optIn
                                  ? $"You have opted in for receiving text messages from {organization}!"
                                  : $"You have opted out to receive text messages from {organization}!";
                                phone = dbContact.Phone;
                                break;

                            case OptInType.Type.Email:
                            default:
                                dbContact.EmailOptIn = optIn;
                                dbContact.LastUpdateEmailOptin = DefaultValue.UtcNow();
                                message = optIn
                                    ? $"You have opted in for receiving emails from {organization}!"
                                    : $"You have opted out to receive emails from {organization}!";
                                phone = dbContact.Email;
                                break;
                        }

                        dbContact.EmailOptIn = optIn;
                        dbContact.LastUpdateEmailOptin = DefaultValue.UtcNow();
                        await DbCRUD<DonorContactDb>.UpdateAsync(contactID, context, put: () => new DonorContactDb()
                        {
                            EmailOptIn = dbContact.EmailOptIn,
                            LastUpdateEmailOptin = dbContact.LastUpdateEmailOptin,
                            MailOptIn = dbContact.MailOptIn,
                            LastUpdateMailOptin = dbContact.LastUpdateMailOptin,
                            PhoneOptIn = dbContact.PhoneOptIn,
                            LastUpdatePhoneOptin = dbContact.LastUpdatePhoneOptin,
                            TextOptIn = dbContact.TextOptIn,
                            LastUpdateTextOptin = dbContact.LastUpdateTextOptin
                        });
                        
                        UpdateDonorContactCache(organizationID, contactID, DonorContactFromDb(dbContact, context), context);

                        status = StatusStateType.StatusToString(StatusStateType.Type.Success);
                    }
                }
            }
            catch (Exception ex)
            {
                status = StatusStateType.StatusToString(StatusStateType.Type.Failed);
                Logger.Error($"CRMOperation::SetContactEmailOptInAsync", ex, context);
                throw;
            }

            return new SetOptInResponse()
            {
                Email = email,
                Mail = mail,
                Phone = phone,
                Message = message,
                Status = status,
                Organization = organization
            };
        }

        public static async Task<string> CreateDonorContactGroupAsync(string organizationID, DonorContactGroup group, ILambdaContext context)
        {
            string groupID = "";
            try
            {
                if (FormatValue.NotNull(group))
                {
                    if (await ContactGroupExistsAsync(organizationID, group.Name, context))
                    {
                        throw ResponseStatusFactory.BadRequest($"A donor contact group with name - {group.Name} already exist!");
                    }
                    else
                    {
                        groupID = FormatValue.NewID();
                        DonorContactGroupDb dbContactGroup = new DonorContactGroupDb()
                        {
                            DonorContactGroupID = groupID,
                            Name = group.Name,
                            OrganizationID = organizationID,
                            Description = group.Description,
                            PrivacyState = group.PrivacyState,
                            GroupType = group.GroupType
                        };

                        await DbCRUD<DonorContactGroupDb>.CreateAsync(dbContactGroup, context);
                        await RefreshDonorContactGroupCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::CreateDonorContactGroup", ex, context);
                throw;
            }

            return groupID;
        }


        public static async Task<List<DonorContactGroup>> GetAccountDonorContactGroupsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<DonorContactGroup> contactGroups = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        contactGroups = MemcachedStore.Get<List<DonorContactGroup>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_DONOR_CONTACT_GROUPS_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(contactGroups))
                    {
                        contactGroups = new List<DonorContactGroup>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DonorContactGroup",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<DonorContactGroupDb> contactGroupDbs = DbCRUD<DonorContactGroupDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(contactGroupDbs))
                        {
                            await foreach (DonorContactGroupDb contactGroupDb in contactGroupDbs)
                            {
                                contactGroups.Add(DonorContactGroupFromDb(contactGroupDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(contactGroups))
                                {
                                    if (contactGroups.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<DonorContactGroup>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_DONOR_CONTACT_GROUPS_FORMAT_KEY, organizationID), contactGroups, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetAccountDonorContactGroups", ex, context);
                throw;
            }

            return contactGroups;
        }

        public static async Task<List<DonorContactGroup>> GetDonorContactGroupsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<DonorContactGroup> groups = new List<DonorContactGroup>();
            try
            {
                List<DonorContactGroup> defaultGroups = await GetAccountDonorContactGroupsAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context, useCache);
                groups = await GetAccountDonorContactGroupsAsync(organizationID, context, useCache);
                if (FormatValue.NotNull(groups))
                {
                    groups.AddRange(defaultGroups);
                }
                else
                {
                    groups = defaultGroups;
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetDonorContactGroups", ex, context);
                throw;
            }
            return groups;
        }

        public static async Task<List<DonorContactGroup>> GetDonorContactGroupsByTypeAsync(string organizationID, string byType, ILambdaContext context, bool useCache = true)
        {
            List<DonorContactGroup> groupsByType = new List<DonorContactGroup>();
            try
            {
                List<DonorContactGroup> groups = await GetDonorContactGroupsAsync(organizationID, context, useCache);
                if (FormatValue.NotNull(groups))
                {
                    foreach (DonorContactGroup group in groups)
                    {
                        if (FormatValue.IsEqual(group.GroupType, byType))
                        {
                            groupsByType.Add(group);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetDonorContactGroupsByType", ex, context);
                throw;
            }

            return groupsByType;
        }

        public static async Task<bool> ContactGroupExistsAsync(string organizationID, string name, ILambdaContext context)
        {
            List<DonorContactGroup> contactGroups = await GetDonorContactGroupsAsync(organizationID, context);
            DonorContactGroup contactGroup = contactGroups.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(contactGroup);
        }

        public static async Task RefreshDonorContactGroupCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DonorContactGroup> contactGroups = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    contactGroups = MemcachedStore.Get<List<DonorContactGroup>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_DONOR_CONTACT_GROUPS_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.NotNull(contactGroups) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    contactGroups = await GetAccountDonorContactGroupsAsync(organizationID, context, false);

                    if (contactGroups.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DonorContactGroup>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_DONOR_CONTACT_GROUPS_FORMAT_KEY, organizationID), contactGroups, context);
                    }
                }
            }
        }

        public static DonorContactGroup DonorContactGroupFromDb(DonorContactGroupDb dbDonorContactGroup, ILambdaContext context)
        {
            DonorContactGroup contactGroup = null;

            if (FormatValue.NotNull(dbDonorContactGroup))
            {
                contactGroup = new DonorContactGroup()
                {
                    Name = dbDonorContactGroup.Name,
                    Description = dbDonorContactGroup.Description,
                    OrganizationID = dbDonorContactGroup.OrganizationID,
                    DonorContactGroupID = dbDonorContactGroup.DonorContactGroupID,
                    LastUpdateDate = dbDonorContactGroup.LastUpdateDate,
                    CreateDate = dbDonorContactGroup.CreateDate,
                    GroupType = dbDonorContactGroup.GroupType,
                    SelectionCriteria = dbDonorContactGroup.SelectionCriteria,
                    PrivacyState = dbDonorContactGroup.PrivacyState
                };
            }

            return contactGroup;
        }

        public static async Task RemoveDonorContactGroupAsync(string organizationID, string contactGroupID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactGroupID))
                {
                    DonorContactGroupDb dbContactGroup = await DbCRUD<DonorContactGroupDb>.ReadAsync(contactGroupID, context);
                    if (FormatValue.NotNull(dbContactGroup))
                    {
                        await DbCRUD<DonorContactGroupDb>.DeleteAsync(contactGroupID, context);
                        await RefreshDonorContactGroupCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorContactGroup", ex, context);
                throw;
            }
        }

        public static async Task<DonorContactGroup> GetDonorContactGroupAsync(string organizationID, string contactGroupID, ILambdaContext context, bool useCache = true)
        {
            DonorContactGroup contactGroup = null;

            List<DonorContactGroup> contacts = await GetDonorContactGroupsAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(contacts))
            {
                contactGroup = contacts.Find(item => FormatValue.IsEqual(item.DonorContactGroupID, contactGroupID));
            }

            return contactGroup;
        }

        public static async Task UpdateDonorContactGroupAsync(string organizationID, string contactGroupID, DonorContactGroup contactGroup, List<string> contactIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactGroupID))
                {
                    // does the default store exists?
                    DonorContactGroupDb dbContactGroup = await DbCRUD<DonorContactGroupDb>.ReadAsync(contactGroupID, context);
                    if (FormatValue.NotNull(dbContactGroup))
                    {
                        // update group attributes
                        await DbCRUD<DonorContactGroupDb>.UpdateAsync(contactGroupID, context, put: () =>
                            new DonorContactGroupDb
                            {
                                Name = FormatValue.NotEmptyValue(contactGroup.Name) ? contactGroup.Name : dbContactGroup.Name,
                                Description = FormatValue.NotEmptyValue(contactGroup.Description) ? contactGroup.Description : dbContactGroup.Description,
                                OrganizationID = FormatValue.NotEmptyValue(organizationID) ? organizationID : dbContactGroup.OrganizationID,
                                PrivacyState = FormatValue.NotEmptyValue(contactGroup.PrivacyState) ? contactGroup.PrivacyState : dbContactGroup.PrivacyState,
                                LastUpdateDate = DefaultValue.UtcNow()
                            });

                        await RefreshDonorContactGroupCacheAsync(organizationID, context, false);

                        if (FormatValue.NotNull(contactIDs))
                        {
                            // new group contacts

                            // remove existing contact ids
                            List<string> existingContactIDs = await GetContactIDsAsync(organizationID, contactGroupID, context);
                            await RemoveContactsFromGroupAsync(organizationID, contactGroupID, existingContactIDs, context);

                            // add new 
                            await AddContactsToGroupAsync(organizationID, contactGroupID, contactIDs, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateDonorContactGroup", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateDonorContactNoteAsync(string organizationID, string donorContactID, DonorContactNote contactNote, ILambdaContext context)
        {
            string noteID = "";
            try
            {
                if (FormatValue.NotNull(contactNote))
                {
                    if (await ContactNoteExistsAsync(organizationID, donorContactID, contactNote.Title, context))
                    {
                        throw ResponseStatusFactory.Conflict($"A donor contact note with name - {contactNote.Title} already exist!");
                    }
                    else
                    {
                        noteID = FormatValue.NewID();
                        DonorContactNoteDb dbContactNote = new DonorContactNoteDb()
                        {
                            DonorContactNoteID = noteID,
                            DonorContactID = donorContactID,
                            Title = contactNote.Title,
                            OrganizationID = organizationID,
                            Note = contactNote.Note
                        };

                        await DbCRUD<DonorContactNoteDb>.CreateAsync(dbContactNote, context);
                        await RefreshDonorContactNoteCacheAsync(donorContactID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::CreateDonorContactNote", ex, context);
                throw;
            }
            return noteID;
        }

        public static async Task<List<DonorContactNote>> GetDonorContactNotesAsync(string donorContactID, ILambdaContext context, bool useCache = true)
        {
            List<DonorContactNote> contactNotes = null;
            try
            {
                if (FormatValue.NotEmptyValue(donorContactID))
                {
                    if (useCache)
                    {
                        contactNotes = MemcachedStore.Get<List<DonorContactNote>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_NOTES_FORMAT_KEY, donorContactID), context);
                    }

                    if (FormatValue.IsNull(contactNotes))
                    {
                        contactNotes = new List<DonorContactNote>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_DonorContactID", new AttributeValue(donorContactID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DonorContactNote",
                            IndexName = "DonorContactID-index",
                            KeyConditionExpression = "DonorContactID = :v_DonorContactID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<DonorContactNoteDb> contactNoteDbs = DbCRUD<DonorContactNoteDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(contactNoteDbs))
                        {
                            await foreach (DonorContactNoteDb contactNoteDb in contactNoteDbs)
                            {
                                contactNotes.Add(DonorContactNoteFromDb(contactNoteDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(contactNotes))
                                {
                                    if (contactNotes.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<DonorContactNote>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.DONOR_CONTACT_NOTES_FORMAT_KEY, donorContactID), contactNotes, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetDonorContactNotes", ex, context);
                throw;
            }
            return contactNotes;
        }

        public static async Task<bool> ContactNoteExistsAsync(string organizationID, string donorContactID, string title, ILambdaContext context)
        {
            List<DonorContactNote> contactNotes = await GetDonorContactNotesAsync(donorContactID, context);
            DonorContactNote contactNote = contactNotes.Find(item => FormatValue.IsEqual(item.Title, title));
            return FormatValue.NotNull(contactNote);
        }

        public static async Task RefreshDonorContactNoteCacheAsync(string donorContactID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DonorContactNote> contactNotes = null;

            if (FormatValue.NotEmptyValue(donorContactID))
            {
                if (checkCacheExists)
                {
                    contactNotes = MemcachedStore.Get<List<DonorContactNote>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_NOTES_FORMAT_KEY, donorContactID), context);
                }

                if (FormatValue.NotNull(contactNotes) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    contactNotes = await GetDonorContactNotesAsync(donorContactID, context, false);

                    if (contactNotes.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DonorContactNote>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.DONOR_CONTACT_NOTES_FORMAT_KEY, donorContactID), contactNotes, context);
                    }
                }
            }
        }

        public static DonorContactNote DonorContactNoteFromDb(DonorContactNoteDb dbDonorContactNote, ILambdaContext context)
        {
            DonorContactNote contactNote = null;

            if (FormatValue.NotNull(dbDonorContactNote))
            {
                contactNote = new DonorContactNote()
                {
                    Title = dbDonorContactNote.Title,
                    OrganizationID = dbDonorContactNote.OrganizationID,
                    Note = dbDonorContactNote.Note,
                    DonorContactID = dbDonorContactNote.DonorContactID,
                    DonorContactNoteID = dbDonorContactNote.DonorContactNoteID,
                    LastUpdate = dbDonorContactNote.LastUpdate,
                    CreateDate = dbDonorContactNote.CreateDate
                };
            }

            return contactNote;
        }

        public static async Task RemoveDonorContactNoteAsync(string organizationID, string donorContactID, string contactNoteID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactNoteID))
                {
                    DonorContactNoteDb dbContactNote = await DbCRUD<DonorContactNoteDb>.ReadAsync(contactNoteID, context);
                    if (FormatValue.NotNull(dbContactNote))
                    {
                        await DbCRUD<DonorContactNoteDb>.DeleteAsync(contactNoteID, context);
                        await RefreshDonorContactNoteCacheAsync(donorContactID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorContactNote", ex, context);
                throw;
            }
        }

        public static async Task RemoveDonorContactNotesAsync(string donorContactID, List<string> contactNoteIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(contactNoteIDs))
                {
                    if (contactNoteIDs.Count > 0)
                    {
                        // remove all items with their ids. 
                        await DbCRUD<DonorContactNoteDb>.DeleteAsync(contactNoteIDs, context);

                        // refresh cache
                        await RefreshDonorContactNoteCacheAsync(donorContactID, context, false);
                    }
                }
                else
                {
                    // remove all
                    List<DonorContactNote> notes = await GetDonorContactNotesAsync(donorContactID, context);
                    if (FormatValue.NotNull(notes))
                    {
                        List<string> ids = new List<string>();
                        foreach (DonorContactNote note in notes)
                        {
                            ids.Add(note.DonorContactNoteID);
                        }

                        if (ids.Count > 0)
                        {
                            await DbCRUD<DonorPledgeDb>.DeleteAsync(ids, context);
                            await RefreshDonorPledgesCacheAsync(donorContactID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorContactNote", ex, context);
                throw;
            }
        }

        public static async Task<DonorContactNote> GetDonorContactNoteAsync(string donorContactID, string contactNoteID, ILambdaContext context, bool useCache = true)
        {
            DonorContactNote contactNote = null;

            List<DonorContactNote> notes = await GetDonorContactNotesAsync(donorContactID, context, useCache);
            if (FormatValue.NotNull(notes))
            {
                contactNote = notes.Find(item => FormatValue.IsEqual(item.DonorContactNoteID, contactNoteID));
            }

            return contactNote;
        }

        public static async Task UpdateDonorContactNoteAsync(string organizationID, string donorContactID, string noteID, DonorContactNote contactNote, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(noteID))
                {
                    // does the default store exists?
                    DonorContactNoteDb dbContactNote = await DbCRUD<DonorContactNoteDb>.ReadAsync(noteID, context);
                    if (FormatValue.NotNull(dbContactNote))
                    {
                        await DbCRUD<DonorContactNoteDb>.UpdateAsync(noteID, context, put: () =>
                            new DonorContactNoteDb
                            {
                                Note = FormatValue.NotEmptyValue(contactNote.Note) ? contactNote.Note : dbContactNote.Note,
                                DonorContactID = FormatValue.NotEmptyValue(contactNote.DonorContactID) ? contactNote.DonorContactID : dbContactNote.DonorContactID,
                                Title = FormatValue.NotEmptyValue(contactNote.Title) ? contactNote.Title : dbContactNote.Title,
                                OrganizationID = FormatValue.NotEmptyValue(organizationID) ? organizationID : dbContactNote.OrganizationID,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshDonorContactNoteCacheAsync(donorContactID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateDonorContactNote", ex, context);
                throw;
            }
        }

        public static async Task<string> CreateDonorPledgeAsync(string contactID, DonorPledge pledge, ILambdaContext context)
        {
            string pledgeID = "";
            try
            {
                if (FormatValue.NotNull(pledge))
                {
                    // since accountID can be an individual or organization and we need the campaign organization info - get it through the campaign
                    if (FormatValue.NotEmptyValue(pledge.CampaignID))
                    {
                        string organizationID = "";
                        CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(pledge.CampaignID, context);
                        if (FormatValue.NotNull(dbCampaign))
                        {
                            organizationID = dbCampaign.AccountID;
                        }
                        else
                        {
                            OfferingDb dbOffering = await DbCRUD<OfferingDb>.ReadAsync(pledge.CampaignID, context);
                            if (FormatValue.NotNull(dbOffering))
                            {
                                organizationID = dbOffering.AccountID;
                            }
                        }

                        if (FormatValue.NotEmptyValue(organizationID))
                        {
                            // does the default store exists?
                            DateTime? dueDate = pledge.DueDate;
                            if (FormatValue.NotNull(dueDate) && dueDate > DateTime.MinValue)
                            {
                                // setting a due date that has passed already! -- not allow. 
                                if (dueDate < DateTime.UtcNow)
                                {
                                    throw ResponseStatusFactory.BadRequest($"Cannot set due date early than today!");
                                }
                                else
                                {
                                    dueDate = pledge.DueDate;
                                }
                            }

                            pledgeID = FormatValue.NewID();
                            DonorPledgeDb dbPledge = new DonorPledgeDb()
                            {
                                Campaign = pledge.Campaign,
                                DonorContactID = contactID,
                                CampaignID = pledge.CampaignID,
                                DonationAmount = pledge.DonationAmount,
                                DonorPledgeID = pledgeID,
                                DueDate = pledge.DueDate,
                                OrganizationID = organizationID,
                                PledgeAmount = pledge.PledgeAmount,
                                Organization = await OrganizationOperation.GetOrganizationDisplayNameAsync(organizationID, context),
                                BalanceAmount = pledge.PledgeAmount,
                                EmailLink = pledge.EmailLink,
                                PaymentSourceID = pledge.PaymentSourceID,
                                PaymentSourceName = pledge.PaymentSourceName,
                                PaymentSourceType = pledge.PaymentSourceType
                            };

                            await DbCRUD<DonorPledgeDb>.CreateAsync(dbPledge, context);
                            await RefreshDonorPledgesCacheAsync(contactID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::CreateDonorPledge", ex, context);
                throw;
            }
            return pledgeID;
        }

        public static async Task<List<DonorPledge>> GetOrganizationDonorPledgesAsync(string organizationID, ILambdaContext context)
        {
            List<DonorPledge> pledges = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (FormatValue.IsNull(pledges))
                    {
                        pledges = new List<DonorPledge>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DonorPledge",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<DonorPledgeDb> pledgeDbs = DbCRUD<DonorPledgeDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(pledgeDbs))
                        {
                            await foreach (DonorPledgeDb pledgeDb in pledgeDbs)
                            {
                                pledges.Add(await DonorPledgeFromDbAsync(pledgeDb, context));
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetOrganizationDonorPledges", ex, context);
                throw;
            }

            return pledges;
        }

        public static async Task<List<DonorPledge>> GetDonorPledgesAsync(string contactID, ILambdaContext context, bool useCache = true)
        {
            List<DonorPledge> pledges = null;
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    if (useCache)
                    {
                        pledges = MemcachedStore.Get<List<DonorPledge>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_PLEDGES_FORMAT_KEY, contactID), context);
                    }

                    if (FormatValue.IsNull(pledges))
                    {
                        pledges = new List<DonorPledge>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_DonorContactID", new AttributeValue(contactID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DonorPledge",
                            IndexName = "DonorContactID-index",
                            KeyConditionExpression = "DonorContactID = :v_DonorContactID",
                            ExpressionAttributeValues = attrValues
                        };


                        IAsyncEnumerable<DonorPledgeDb> pledgeDbs = DbCRUD<DonorPledgeDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(pledgeDbs))
                        {
                            await foreach (DonorPledgeDb pledgeDb in pledgeDbs)
                            {
                                pledges.Add(await DonorPledgeFromDbAsync(pledgeDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(pledges))
                                {
                                    MemcachedStore.AddOrUpdate<List<DonorPledge>>(MemcachedStore.GetCacheKey(
                                        MemcachedStore.DONOR_CONTACT_PLEDGES_FORMAT_KEY, contactID), pledges, context);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetDonorPledges", ex, context);
                throw;
            }
            return pledges;
        }

        public static async Task RefreshDonorPledgesCacheAsync(string contactID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DonorPledge> pledges = null;

            if (FormatValue.NotEmptyValue(contactID))
            {
                if (checkCacheExists)
                {
                    pledges = MemcachedStore.Get<List<DonorPledge>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_PLEDGES_FORMAT_KEY, contactID), context);
                }

                if (FormatValue.NotNull(pledges) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    pledges = await GetDonorPledgesAsync(contactID, context, false);

                    if (pledges.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DonorPledge>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.DONOR_CONTACT_PLEDGES_FORMAT_KEY, contactID), pledges, context);
                    }
                }
            }
        }

        public static async Task<DonorPledge> DonorPledgeFromDbAsync(DonorPledgeDb dbDonorPledge, ILambdaContext context)
        {
            DonorPledge pledge = null;

            if (FormatValue.NotNull(dbDonorPledge))
            {
                pledge = new DonorPledge()
                {
                    Campaign = dbDonorPledge.Campaign,
                    CampaignID = dbDonorPledge.CampaignID,
                    DonationAmount = dbDonorPledge.DonationAmount,
                    DonorContactID = dbDonorPledge.DonorContactID,
                    DueDate = dbDonorPledge.DueDate,
                    OrganizationID = dbDonorPledge.OrganizationID,
                    Organization = FormatValue.NotEmptyValue(dbDonorPledge.Organization) ? dbDonorPledge.Organization : await OrganizationOperation.GetOrganizationDisplayNameAsync(dbDonorPledge.OrganizationID, context),
                    PledgeAmount = dbDonorPledge.PledgeAmount,
                    DonorPledgeID = dbDonorPledge.DonorPledgeID,
                    CreateDate = dbDonorPledge.CreateDate,
                    EmailLink = dbDonorPledge.EmailLink,
                    PaymentSourceID = dbDonorPledge.PaymentSourceID,
                    PaymentSourceName = dbDonorPledge.PaymentSourceName,
                    PaymentSourceType = dbDonorPledge.PaymentSourceType,
                    BalanceAmount = dbDonorPledge.BalanceAmount
                };
            }

            return pledge;
        }

        public static async Task RemoveDonorPledgeAsync(string contactID, string pledgeID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(pledgeID))
                {
                    List<DonorPledge> pledges = await GetDonorPledgesAsync(contactID, context);
                    if (FormatValue.NotNull(pledges))
                    {
                        DonorPledge pledge = pledges.Find(item => FormatValue.IsEqual(item.DonorPledgeID, pledgeID));
                        if (FormatValue.NotNull(pledge))
                        {
                            await DbCRUD<DonorPledgeDb>.DeleteAsync(pledgeID, context);
                            await RefreshDonorPledgesCacheAsync(contactID, context, false);
                        }
                        else
                        {
                            throw ResponseStatusFactory.NotFound($"Encountered error while removing pledge - pledge id ({pledgeID}) does not exist!");
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorPledge", ex, context);
                throw;
            }
        }

        public static async Task RemoveDonorPledgesAsync(string contactID, List<string> pledgeIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(pledgeIDs))
                {
                    if (pledgeIDs.Count > 0)
                    {
                        await DbCRUD<DonorPledgeDb>.DeleteAsync(pledgeIDs, context);
                        await RefreshDonorPledgesCacheAsync(contactID, context, false);
                    }
                }
                else
                {
                    // remove all
                    List<DonorPledge> pledges = await GetDonorPledgesAsync(contactID, context);
                    if (FormatValue.NotNull(pledges))
                    {
                        List<string> ids = new List<string>();
                        foreach (DonorPledge pledge in pledges)
                        {
                            ids.Add(pledge.DonorPledgeID);
                        }

                        if (ids.Count > 0)
                        {
                            await DbCRUD<DonorPledgeDb>.DeleteAsync(ids, context);
                            await RefreshDonorPledgesCacheAsync(contactID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorPledges", ex, context);
                throw;
            }
        }

        public static async Task<DonorPledge> GetDonorPledgeAsync(string contactID, string pledgeID, ILambdaContext context, bool useCache = true)
        {
            DonorPledge pledge = null;

            List<DonorPledge> pledges = await GetDonorPledgesAsync(contactID, context, useCache);
            if (FormatValue.NotNull(pledges))
            {
                pledge = pledges.Find(item => FormatValue.IsEqual(item.DonorPledgeID, pledgeID));
            }

            return pledge;
        }

        public static async Task UpdateDonorPledgeAsync(string contactID, string pledgeID, DonorPledge pledge, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(pledgeID))
                {
                    // does the default store exists?
                    DonorPledgeDb dbPledge = await DbCRUD<DonorPledgeDb>.ReadAsync(pledgeID, context);
                    if (FormatValue.NotNull(dbPledge))
                    {
                        DateTime? dueDate = pledge.DueDate;
                        if (FormatValue.NotNull(dueDate) && dueDate > DateTime.MinValue)
                        {
                            // setting a due date that has passed already! -- not allow. 
                            if (dueDate < DateTime.UtcNow)
                            {
                                throw ResponseStatusFactory.BadRequest($"Cannot set due date early than today!");
                            }
                            else
                            {
                                dueDate = pledge.DueDate;
                            }
                        }
                        else 
                        {
                            dueDate = dbPledge.DueDate;
                        }

                        await DbCRUD<DonorPledgeDb>.UpdateAsync(pledgeID, context, put: () =>
                            new DonorPledgeDb
                            {
                                CampaignID = FormatValue.NotEmptyValue(pledge.CampaignID) ? pledge.CampaignID : dbPledge.CampaignID,
                                Campaign = FormatValue.NotEmptyValue(pledge.Campaign) ? pledge.Campaign : dbPledge.Campaign,
                                DonationAmount = pledge.DonationAmount > 0 ? pledge.DonationAmount : dbPledge.DonationAmount,
                                DonorContactID = FormatValue.NotEmptyValue(contactID) ? contactID : dbPledge.DonorContactID,
                                DueDate = dueDate,
                                PledgeAmount = pledge.PledgeAmount > 0 ? pledge.PledgeAmount : dbPledge.PledgeAmount,
                                BalanceAmount = pledge.BalanceAmount > 0 ? pledge.BalanceAmount : dbPledge.BalanceAmount,
                                LastUpdate = DefaultValue.UtcNow(),
                                EmailLink = pledge.EmailLink,
                                PaymentSourceID = dbPledge.PaymentSourceID,
                                PaymentSourceName = dbPledge.PaymentSourceName,
                                PaymentSourceType = dbPledge.PaymentSourceType
                            });

                        await RefreshDonorPledgesCacheAsync(contactID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateDonorPledge", ex, context);
                throw;
            }
        }

        public static async Task<ScheduleNotification> ScheduleNotificationFromDbAsync(ScheduleNotificationDb dbScheduleNotification, ILambdaContext context)
        {
            ScheduleNotification scheduleNotification = null;

            if (FormatValue.NotNull(dbScheduleNotification))
            {
                scheduleNotification = new ScheduleNotification()
                {
                    EmailTemplateID = dbScheduleNotification.EmailTemplateID,
                    DonorContactGroupIDs = dbScheduleNotification.DonorContactGroupIDs,
                    GroupType = dbScheduleNotification.GroupType,
                    EmailType = dbScheduleNotification.EmailType,
                    Detail = dbScheduleNotification.Detail,
                    StatusState = dbScheduleNotification.StatusState,
                    AppName = dbScheduleNotification.AppName,
                    FromEmailAddressID = dbScheduleNotification.FromEmailAddressID,
                    FromEmailAddress = FormatValue.NotEmptyValue(dbScheduleNotification.FromEmailAddress) ? dbScheduleNotification.FromEmailAddress : await GetScheduleEmailAddressAsync(dbScheduleNotification.OrganizationID, dbScheduleNotification.FromEmailAddressID, context),
                    NotifyDate = dbScheduleNotification.NotifyDate,
                    OrganizationID = dbScheduleNotification.OrganizationID,
                    Runway = dbScheduleNotification.Runway,
                    ScheduleNotificationID = dbScheduleNotification.ScheduleNotificationID,
                    DonorContactGroupNames = dbScheduleNotification.DonorContactGroupNames.Count > 0 ? dbScheduleNotification.DonorContactGroupNames : await GetGroupNamesAsync(dbScheduleNotification.OrganizationID, dbScheduleNotification.DonorContactGroupIDs, context),
                    EmailTemplateName = FormatValue.NotEmptyValue(dbScheduleNotification.EmailTemplateName) ? dbScheduleNotification.EmailTemplateName : await GetEmailTemplateNameAsync(dbScheduleNotification.OrganizationID, dbScheduleNotification.EmailTemplateID, context),
                    Subject = FormatValue.NotEmptyValue(dbScheduleNotification.Subject) ? dbScheduleNotification.Subject : await GetEmailTemplateSubjectAsync(dbScheduleNotification.OrganizationID, dbScheduleNotification.EmailTemplateID, context),
                    RecipientCount = dbScheduleNotification.RecipientCount > 0 ? dbScheduleNotification.RecipientCount : await GetRecipientCountAsync(dbScheduleNotification.OrganizationID, dbScheduleNotification.DonorContactGroupIDs, dbScheduleNotification.GroupType, context),
                    EventID = dbScheduleNotification.EventID,
                    EventType = dbScheduleNotification.EventType,
                };
            }

            return scheduleNotification;
        }

        public static async Task<List<ScheduleNotification>> GetScheduleNotificationsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<ScheduleNotification> scheduleNotifications = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        scheduleNotifications = MemcachedStore.Get<List<ScheduleNotification>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SCHEDULE_NOTIFICATION_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(scheduleNotifications))
                    {
                        scheduleNotifications = new List<ScheduleNotification>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "ScheduleNotification",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<ScheduleNotificationDb> notificationDbs = DbCRUD<ScheduleNotificationDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(notificationDbs))
                        {
                            await foreach (ScheduleNotificationDb notificationDb in notificationDbs)
                            {
                                scheduleNotifications.Add(await ScheduleNotificationFromDbAsync(notificationDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(scheduleNotifications))
                                {
                                    if (scheduleNotifications.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<ScheduleNotification>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_SCHEDULE_NOTIFICATION_FORMAT_KEY, organizationID), scheduleNotifications, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetScheduleNotifications", ex, context);
                throw;
            }

            return scheduleNotifications;
        }

        public static async Task<List<ScheduleNotification>> GetScheduleNotificationsAsync(string organizationID, string status, ILambdaContext context, bool useCache = true)
        {
            List<ScheduleNotification> statusNotifications = null;
            try
            {
                List<ScheduleNotification> scheduleNotifications = await GetScheduleNotificationsAsync(organizationID, context, useCache);
                foreach (ScheduleNotification scheduleNotification in scheduleNotifications)
                {
                    if (FormatValue.IsEqual(scheduleNotification.StatusState, status))
                    {
                        statusNotifications.Add(scheduleNotification);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetScheduleNotifications with status", ex, context);
                throw;
            }

            return statusNotifications;
        }

        public static async Task<string> GetEmailTemplateNameAsync(string organizationID, string templateID, ILambdaContext context)
        {
            string templateName = "";

            CRMEmailTemplate template = await GetEmailTemplateAsync(organizationID, templateID, context);
            if (FormatValue.NotNull(template))
            {
                templateName = template.Name;
            }

            return templateName;
        }

        public static async Task<string> GetEmailTemplateSubjectAsync(string organizationID, string templateID, ILambdaContext context)
        {
            string subject = "";

            CRMEmailTemplate template = await GetEmailTemplateAsync(organizationID, templateID, context);
            if (FormatValue.NotNull(template))
            {
                subject = template.Subject;
            }

            return subject;
        }

        public static async Task<string> GetScheduleEmailAddressAsync(string organizationID, string addressID, ILambdaContext context)
        {
            string email = "";

            CRMEmailAddress address = await GetEmailAddressAsync(organizationID, addressID, context);
            if (FormatValue.NotNull(address))
            {
                email = address.EmailAddress;
            }

            return email;
        }

        public static async Task<List<string>> GetGroupNamesAsync(string organizationID, List<string> groupIDs, ILambdaContext context)
        {
            List<string> groupNames = new List<string>();

            List<DonorContactGroup> groups = await GetDonorContactGroupsAsync(organizationID, context);
            foreach (string groupID in groupIDs)
            {
                if (FormatValue.IsEqual(groupID, organizationID))
                {
                    // all contacts
                    groupNames.Add("All Contacts");
                }
                else
                {
                    DonorContactGroup group = groups.Find(item => FormatValue.IsEqual(item.DonorContactGroupID, groupID));
                    if (FormatValue.NotNull(group))
                    {
                        groupNames.Add(group.Name);
                    }
                }
            }

            return groupNames;
        }

        public static async Task<long> GetRecipientCountAsync(string organizationID, List<string> groupIDs, string groupType, ILambdaContext context)
        {
            long count = 0;

            if (DonorGroupType.StringToType(groupType) == DonorGroupType.Type.All)
            {
                List<DonorContact> contacts = await GetDonorContactsAsync(organizationID, context);
                count = contacts.Count;
            }
            else if (DonorGroupType.StringToType(groupType) == DonorGroupType.Type.Managed)
            {
                List<DonorContactGroup> groups = await GetDonorContactGroupsAsync(organizationID, context);
                foreach (string groupID in groupIDs)
                {
                    List<DonorContact> contacts = await GetContactsInGroupAsync(organizationID, groupID, context);
                    if (FormatValue.NotNull(contacts))
                    {
                        count += contacts.Count;
                    }
                }
            }
            else if (DonorGroupType.StringToType(groupType) == DonorGroupType.Type.Segmented)
            {
                foreach (string groupID in groupIDs)
                {
                    List<string> emails = await GetDonorEmailsWithCriteriaAsync(organizationID, groupID, context);
                    if (FormatValue.NotNull(emails))
                    {
                        count += emails.Count;
                    }
                }
            }

            return count;
        }

        public static async Task<string> CreateScheduleNotificationAsync(string organizationID, ScheduleNotification notification, ILambdaContext context)
        {
            string notificationID = "";
            try
            {
                string dateString = notification.NotifyDate;
                if (FormatValue.NotEmptyValue(dateString))
                {
                    // convert date string from YYYY-M-d to YYYY-MM-dd
                    DateTime date = DateTime.ParseExact(notification.NotifyDate, "yyyy-M-d", null);
                    if (FormatValue.NotNull(date))
                    {
                        dateString = FormatValue.Date(date, "yyyy-MM-dd");
                    }

                    if (FormatValue.NotNull(notification))
                    {
                        notificationID = FormatValue.NewID();
                        ScheduleNotificationDb dbNotification = new ScheduleNotificationDb()
                        {
                            AppName = GetAliasApp(context),
                            Detail = notification.Detail,
                            DonorContactGroupIDs = notification.DonorContactGroupIDs,
                            GroupType = notification.GroupType,
                            EmailType = notification.EmailType,
                            EmailTemplateID = notification.EmailTemplateID,
                            FromEmailAddressID = notification.FromEmailAddressID,
                            FromEmailAddress = FormatValue.EmptyValue(notification.FromEmailAddress) ? await GetScheduleEmailAddressAsync(organizationID, notification.FromEmailAddressID, context) : notification.FromEmailAddress,
                            NotifyDate = dateString,
                            OrganizationID = organizationID,
                            Runway = GetAlias(context),
                            ScheduleNotificationID = notificationID,
                            StatusState = notification.StatusState,
                            Subject = await GetEmailTemplateSubjectAsync(organizationID, notification.EmailTemplateID, context),
                            EmailTemplateName = await GetEmailTemplateNameAsync(organizationID, notification.EmailTemplateID, context),
                            DonorContactGroupNames = FormatValue.NotNull(notification.DonorContactGroupIDs) ? await GetGroupNamesAsync(organizationID, notification.DonorContactGroupIDs, context) : notification.DonorContactGroupNames,
                            RecipientCount = await GetRecipientCountAsync(organizationID, notification.DonorContactGroupIDs, notification.GroupType, context),
                            EventType = notification.EventType,
                            EventID = notification.EventID,
                        };

                        await DbCRUD<ScheduleNotificationDb>.CreateAsync(dbNotification, context);
                        await RefreshScheduleNotificationCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::AddScheduleNotification", ex, context);
                throw;
            }

            return notificationID;
        }

        public static async Task RefreshScheduleNotificationCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<ScheduleNotification> notifications = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    notifications = MemcachedStore.Get<List<ScheduleNotification>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SCHEDULE_NOTIFICATION_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.NotNull(notifications) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    notifications = await GetScheduleNotificationsAsync(organizationID, context, false);

                    if (notifications.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<ScheduleNotification>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_SCHEDULE_NOTIFICATION_FORMAT_KEY, organizationID), notifications, context);
                    }
                }
            }
        }

        public static async Task RemoveScheduleNotificationAsync(string organizationID, string notificationID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(notificationID))
                {
                    ScheduleNotificationDb dbNotification = await DbCRUD<ScheduleNotificationDb>.ReadAsync(notificationID, context);
                    if (FormatValue.NotNull(dbNotification))
                    {
                        await DbCRUD<ScheduleNotificationDb>.DeleteAsync(notificationID, context);
                        await RefreshScheduleNotificationCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveScheduleNotification", ex, context);
                throw;
            }
        }

        public static async Task<ScheduleNotification> GetScheduleNotificationAsync(string organizationID, string scheduleNotificationID, ILambdaContext context, bool useCache = true)
        {
            ScheduleNotification notification = null;

            List<ScheduleNotification> notifications = await GetScheduleNotificationsAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(notifications))
            {
                notification = notifications.Find(item => FormatValue.IsEqual(item.ScheduleNotificationID, scheduleNotificationID));
            }

            return notification;
        }

        public static async Task UpdateScheduleNotificationAsync(string organizationID, string notificationID, ScheduleNotification notification, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(notificationID))
                {
                    // does the default store exists?
                    ScheduleNotificationDb dbScheduleNotification = await DbCRUD<ScheduleNotificationDb>.ReadAsync(notificationID, context);
                    if (FormatValue.NotNull(dbScheduleNotification))
                    {
                        long count = 0;
                        if (FormatValue.NotNull(notification.DonorContactGroupIDs))
                        {
                            count = await GetRecipientCountAsync(organizationID, notification.DonorContactGroupIDs, notification.GroupType, context);
                        }

                        List<string> groupNames = dbScheduleNotification.DonorContactGroupNames;
                        if(FormatValue.NotNull(notification.DonorContactGroupIDs))
                        {
                            groupNames = await GetGroupNamesAsync(organizationID, notification.DonorContactGroupIDs, context);
                        }

                        string templateName = dbScheduleNotification.EmailTemplateName;
                        string subject = dbScheduleNotification.Subject;

                        if (FormatValue.NotEmptyValue(notification.EmailTemplateID))
                        {
                            templateName = await GetEmailTemplateNameAsync(organizationID, notification.EmailTemplateID, context);
                            subject = await GetEmailTemplateSubjectAsync(organizationID, notification.EmailTemplateID, context);
                        }

                        await DbCRUD<ScheduleNotificationDb>.UpdateAsync(notificationID, context, put: () =>
                            new ScheduleNotificationDb
                            {
                                Detail = FormatValue.NotNull(notification.Detail) ? notification.Detail : dbScheduleNotification.Detail,
                                DonorContactGroupIDs = FormatValue.NotNull(notification.DonorContactGroupIDs) ? notification.DonorContactGroupIDs : dbScheduleNotification.DonorContactGroupIDs,
                                GroupType = FormatValue.NotEmptyValue(notification.GroupType) ? notification.GroupType : dbScheduleNotification.GroupType,
                                EmailType = FormatValue.NotEmptyValue(notification.EmailType) ? notification.EmailType : dbScheduleNotification.EmailType,
                                EmailTemplateID = FormatValue.NotEmptyValue(notification.EmailTemplateID) ? notification.EmailTemplateID : dbScheduleNotification.EmailTemplateID,
                                FromEmailAddress = FormatValue.NotEmptyValue(notification.FromEmailAddress) ? notification.FromEmailAddress : dbScheduleNotification.FromEmailAddress,
                                NotifyDate = FormatValue.NotEmptyValue(notification.NotifyDate) ? notification.NotifyDate : dbScheduleNotification.NotifyDate,
                                StatusState = FormatValue.NotEmptyValue(notification.StatusState) ? notification.StatusState : dbScheduleNotification.StatusState,
                                DonorContactGroupNames = groupNames,
                                EmailTemplateName = templateName,
                                RecipientCount = FormatValue.NotNull(notification.DonorContactGroupIDs) ? count : dbScheduleNotification.RecipientCount,
                                LastUpdate = DefaultValue.UtcNow(),
                                Subject = subject
                            });

                        await RefreshScheduleNotificationCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateScheduleNotification", ex, context);
                throw;
            }
        }

        public static async Task UpdateEmailTemplateAsync(string organizationID, string templateID, CRMEmailTemplate template, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(templateID))
                {
                    // does the default store exists?
                    CRMEmailTemplateDb dbTemplate = await DbCRUD<CRMEmailTemplateDb>.ReadAsync(templateID, context);
                    if (FormatValue.NotNull(dbTemplate))
                    {
                        if (FormatValue.IsEqual(dbTemplate.OrganizationID, AppConfigSettings.MASTER_ACCOUNT_ID))
                        {
                            throw ResponseStatusFactory.Forbidden($"Cannot update a default image template!");
                        }

                        if (FormatValue.NotEqual(template.Name, dbTemplate.Name)) 
                        {
                            if (FormatValue.NotEmptyValue(template.Name)) 
                            {
                                // is filename unique
                                if (await EmailTemplateExistsAsync(organizationID, template.Name, context)) 
                                {
                                    throw ResponseStatusFactory.Conflict($"There is already a template with the name - {template.Name}!");
                                }
                            }
                        }

                        string flyerImageUrl = "";
                        if (FormatValue.NotEmptyValue(template.FlyerImage))
                        {
                            // upload it
                            UploadImageRequest uploadRequest = new UploadImageRequest()
                            {
                                AccountID = organizationID,
                                Image = template.FlyerImage,
                                TypeID = templateID,
                                Type = ImageType.TypeToString(ImageType.Type.Flyer)
                            };

                            // upload the image
                            ImageFileAttributes attributes = await FileOperation.UploadImageAsync(uploadRequest, context);
                            if (FormatValue.NotNull(attributes))
                            {
                                flyerImageUrl = attributes.Url;
                            }
                        }

                        CallToActionSection actionSection = await FormatCallToActionSectionAsync(template.ActionSection, context);
                        await DbCRUD<CRMEmailTemplateDb>.UpdateAsync(templateID, context, put: () =>
                            new CRMEmailTemplateDb
                            {
                                Name = FormatValue.NotEmptyValue(template.Name) ? template.Name : dbTemplate.Name,
                                Description = FormatValue.NotEmptyValue(template.Description) ? template.Description : dbTemplate.Description,
                                Hints = FormatValue.NotEmptyValue(template.Hints) ? template.Hints : dbTemplate.Hints,
                                Message = FormatValue.NotEmptyValue(template.Message) ? template.Message : dbTemplate.Message,
                                OrganizationID = FormatValue.NotEmptyValue(template.OrganizationID) ? template.OrganizationID : dbTemplate.OrganizationID,
                                Subject = FormatValue.NotEmptyValue(template.Subject) ? template.Subject : dbTemplate.Subject,
                                EmailType = FormatValue.NotEmptyValue(template.EmailType) ? template.EmailType : dbTemplate.EmailType,
                                Tokens = FormatValue.NotNull(template.Tokens) ? template.Tokens : dbTemplate.Tokens,
                                LastUpdate = DefaultValue.UtcNow(),
                                ActionSection = FormatValue.NotNull(actionSection) && actionSection.Actions.Count() > 0 ? actionSection : dbTemplate.ActionSection,
                                FlyerImageUrl = FormatValue.NotEmptyValue(flyerImageUrl) ? flyerImageUrl : dbTemplate.FlyerImageUrl
                            });

                        await RefreshEmailTemplateCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateEmailTemplate", ex, context);
                throw;
            }
        }

        public static async Task RemoveEmailTemplateAsync(string organizationID, string templateID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(templateID))
                {
                    CRMEmailTemplateDb dbTemplate = await DbCRUD<CRMEmailTemplateDb>.ReadAsync(templateID, context);
                    if (FormatValue.NotNull(dbTemplate))
                    {
                        if (FormatValue.IsEqual(dbTemplate.OrganizationID, AppConfigSettings.MASTER_ACCOUNT_ID))
                        {
                            throw ResponseStatusFactory.Forbidden($"Cannot remove a default image template!");
                        }

                        await DbCRUD<CRMEmailTemplateDb>.DeleteAsync(templateID, context);
                        await RefreshEmailTemplateCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveEmailTemplate", ex, context);
                throw;
            }
        }

        public static async Task<CRMEmailTemplate> CRMEmailTemplateFromDbAsync(CRMEmailTemplateDb dbEmailTemplate, ILambdaContext context)
        {
            CRMEmailTemplate template = null;

            if (FormatValue.NotNull(dbEmailTemplate))
            {
                CallToActionSection actionSection = await FormatCallToActionSectionAsync(dbEmailTemplate.ActionSection, context);
                template = new CRMEmailTemplate()
                {
                    Hints = dbEmailTemplate.Hints,
                    Description = dbEmailTemplate.Description,
                    EmailTemplateID = dbEmailTemplate.EmailTemplateID,
                    Message = dbEmailTemplate.Message,
                    Name = dbEmailTemplate.Name,
                    OrganizationID = dbEmailTemplate.OrganizationID,
                    Subject = dbEmailTemplate.Subject,
                    Tokens = dbEmailTemplate.Tokens,
                    EmailType = dbEmailTemplate.EmailType,
                    TemplateType = dbEmailTemplate.TemplateType,
                    TemplateTypeID = dbEmailTemplate.TemplateTypeID,
                    ActionSection = dbEmailTemplate.ActionSection,
                    LastUpdate = dbEmailTemplate.LastUpdate,
                    TriggerType = dbEmailTemplate.TriggerType,
                    SelectionCriteria = dbEmailTemplate.SelectionCriteria,
                    EventType = dbEmailTemplate.EventType,
                    FlyerImageUrl = dbEmailTemplate.FlyerImageUrl,
                    Sendable = dbEmailTemplate.Sendable
                };
            }

            return template;
        }

        public static async Task<CRMEmailTemplate> GetEmailTemplateAsync(string organizationID, string templateID, ILambdaContext context, bool useCache = true)
        {
            CRMEmailTemplate template = null;

            List<CRMEmailTemplate> templates = await GetAccountEmailTemplatesAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(templates))
            {
                template = templates.Find(item => FormatValue.IsEqual(item.EmailTemplateID, templateID));
            }

            return template;
        }

        public static async Task<List<CRMEmailTemplate>> GetAccountEmailTemplatesAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<CRMEmailTemplate> templates = null;
            try
            {
                List<CRMEmailTemplate> defaultTemplates = await GetEmailTemplatesAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context, useCache);
                templates = await GetEmailTemplatesAsync(organizationID, context, useCache);
                templates.InsertRange(0, defaultTemplates);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetAccountEmailTemplates", ex, context);
                throw;
            }
            return templates;
        }

        public static async Task<List<CRMEmailTemplate>> GetAccountEmailTemplatesByTypeAsync(string organizationID, string type, ILambdaContext context, bool useCache = true)
        {
            List<CRMEmailTemplate> templates = null;
            try
            {
                List<CRMEmailTemplate> defaultTemplates = await GetEmailTemplatesByTypeAsync(AppConfigSettings.MASTER_ACCOUNT_ID, type, context, useCache);
                templates = await GetEmailTemplatesByTypeAsync(organizationID, type, context, useCache);
                templates.InsertRange(0, defaultTemplates);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetAccountEmailTemplatesByType", ex, context);
                throw;
            }

            return templates;
        }

        public static async Task<List<CRMEmailTemplate>> GetEmailTemplatesAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<CRMEmailTemplate> templates = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        templates = MemcachedStore.Get<List<CRMEmailTemplate>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EMAIL_TEMPLATES_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(templates))
                    {
                        templates = new List<CRMEmailTemplate>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "CRMEmailTemplate",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<CRMEmailTemplateDb> templateDbs = DbCRUD<CRMEmailTemplateDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(templateDbs))
                        {
                            await foreach (CRMEmailTemplateDb templateDb in templateDbs)
                            {
                                templates.Add(await CRMEmailTemplateFromDbAsync(templateDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(templates))
                                {
                                    if (templates.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<CRMEmailTemplate>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_EMAIL_TEMPLATES_FORMAT_KEY, organizationID), templates, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetEmailTemplates", ex, context);
                throw;
            }
            return templates;
        }

        public static async Task<List<CRMEmailTemplate>> GetEmailTemplatesByTypeAsync(string organizationID, string emailType, ILambdaContext context, bool useCache = true)
        {
            List<CRMEmailTemplate> typeTemplates = new List<CRMEmailTemplate>();
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    List<CRMEmailTemplate> templates = await GetEmailTemplatesAsync(organizationID, context, useCache);
                    foreach (var template in templates)
                    {
                        if (FormatValue.IsEqual(template.EmailType, emailType))
                        {
                            typeTemplates.Add(template);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetEmailTemplatesByType", ex, context);
                throw;
            }
            return typeTemplates;
        }

        public static async Task<bool> EmailTemplateExistsAsync(string organizationID, string name, ILambdaContext context)
        {
            List<CRMEmailTemplate> templates = await GetAccountEmailTemplatesAsync(organizationID, context);
            CRMEmailTemplate template = templates.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(template);
        }

        public static async Task RefreshEmailTemplateCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<CRMEmailTemplate> templates = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    templates = MemcachedStore.Get<List<CRMEmailTemplate>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_EMAIL_TEMPLATES_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.NotNull(templates) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    templates = await GetEmailTemplatesAsync(organizationID, context, false);

                    if (templates.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<CRMEmailTemplate>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_EMAIL_TEMPLATES_FORMAT_KEY, organizationID), templates, context);
                    }
                }
            }
        }

        public static async Task<string> GetNonTrackableActionIDAsync(ILambdaContext context)
        {
            string nontrackableActionID = "";
            List<CallToAction> actions = await CRMOperation.GetCallToActionsAsync(AppConfigSettings.MASTER_ACCOUNT_ID, false, context);
            if (FormatValue.NotNull(actions))
            {
                if (actions.Count > 0)
                {
                    nontrackableActionID = actions[0].ActionID;
                }
            }
            return nontrackableActionID;
        }

        public static async Task<bool> HasActionSectionAsync(string organizationID, string emailTemplateID, ILambdaContext context)
        {
            bool hasActionSection = false;
            if (FormatValue.NotEmptyValue(emailTemplateID))
            {
                CRMEmailTemplate emailTemplate = await GetEmailTemplateAsync(organizationID, emailTemplateID, context);
                if (FormatValue.NotNull(emailTemplate))
                {
                    if (FormatValue.NotNull(emailTemplate.ActionSection))
                    {
                        if (emailTemplate.ActionSection.Actions.Count > 0)
                        {
                            hasActionSection = true;
                        }
                    }
                }
            }
            return hasActionSection;

        }

        public static async Task<bool> HasTrackableActionAsync(string organizationID, string emailTemplateID, ILambdaContext context)
        {
            bool hasTrackableAction = false;

            if (FormatValue.NotEmptyValue(emailTemplateID))
            {
                CRMEmailTemplate emailTemplate = await GetEmailTemplateAsync(organizationID, emailTemplateID, context);
                if (FormatValue.NotNull(emailTemplate))
                {
                    if (FormatValue.NotNull(emailTemplate.ActionSection))
                    {
                        if (emailTemplate.ActionSection.Actions.Count > 0)
                        {
                            foreach (CallToAction action in emailTemplate.ActionSection.Actions)
                            {
                                if (FormatValue.NotNull(action))
                                {
                                    if (action.Trackable)
                                    {
                                        hasTrackableAction = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return hasTrackableAction;
        }


        protected static async Task<CallToActionSection> FormatCallToActionSectionAsync(CallToActionSection actionSection, ILambdaContext context) 
        {
            CallToActionSection validatedActionSection = actionSection;
            if (FormatValue.NotNull(validatedActionSection)) 
            {
                string nontrackableActionID = await GetNonTrackableActionIDAsync(context);

                if (FormatValue.NotEmptyValue(nontrackableActionID))
                {
                    // need to validate the action section for nontrackable actions.
                    if (FormatValue.NotNull(validatedActionSection.Actions))
                    {
                        for (int i = 0; i < validatedActionSection.Actions.Count; i++)
                        {
                            if (!validatedActionSection.Actions[i].Trackable)
                            {
                                if (FormatValue.EmptyValue(validatedActionSection.Actions[i].ActionID))
                                {
                                    validatedActionSection.Actions[i].ActionID = nontrackableActionID;
                                }
                            }
                        }
                    }
                }
            }

            return validatedActionSection;
        }

        public static async Task<string> CreateEmailTemplateAsync(string organizationID, CRMEmailTemplate template, ILambdaContext context)
        {
            string templateID = "";
            try
            {
                if (FormatValue.NotNull(template))
                {
                    if (await EmailTemplateExistsAsync(organizationID, template.Name, context))
                    {
                        throw ResponseStatusFactory.BadRequest($"Template name already exist!");
                    }
                    else
                    {
                        templateID = FormatValue.NewID();

                        string flyerImageUrl = "";
                        if (FormatValue.NotEmptyValue(template.FlyerImage))
                        {
                            // upload it
                            UploadImageRequest uploadRequest = new UploadImageRequest()
                            {
                                AccountID = organizationID,
                                Image = template.FlyerImage,
                                TypeID = templateID,
                                Type = ImageType.TypeToString(ImageType.Type.Flyer)
                            };

                            // upload the image
                            ImageFileAttributes attributes = await FileOperation.UploadImageAsync(uploadRequest, context);
                            if (FormatValue.NotNull(attributes))
                            {
                                flyerImageUrl = attributes.Url;
                            }
                        }

                        CallToActionSection actionSection = await FormatCallToActionSectionAsync(template.ActionSection, context);

                        CRMEmailTemplateDb dbEmailTemplate = new CRMEmailTemplateDb()
                        {
                            OrganizationID = organizationID,
                            Description = template.Description,
                            EmailTemplateID = templateID,
                            Message = template.Message,
                            Name = template.Name,
                            Subject = template.Subject,
                            Tokens = template.Tokens,
                            EmailType = template.EmailType,
                            TriggerType = template.TriggerType,
                            SelectionCriteria = template.SelectionCriteria,
                            TemplateType = template.TemplateType,
                            TemplateTypeID = template.TemplateTypeID,
                            ActionSection = actionSection,
                            EventType = template.EventType,
                            Hints = template.Hints,
                            FlyerImageUrl = flyerImageUrl
                        };

                        await DbCRUD<CRMEmailTemplateDb>.CreateAsync(dbEmailTemplate, context);
                        await RefreshEmailTemplateCacheAsync(organizationID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::CreateEmailTemplate", ex, context);
                throw;
            }

            return templateID;
        }

        public static async Task<AddContactDocumentResponse> AddDonorContactDocumentAsync(string organizationID, string donorContactID, DonorContactDocument contactDocument, string filename, ILambdaContext context)
        {
            AddContactDocumentResponse addResponse = null;
            try
            {
                if (FormatValue.NotNull(contactDocument))
                {
                    if (await ContactDocumentExistsAsync(donorContactID, contactDocument.Name, context))
                    {
                        throw ResponseStatusFactory.Conflict($"A donor contact document with name - {contactDocument.Name} already exist!");
                    }
                    else
                    {
                        string documentID = FormatValue.NewID();

                        string documentUrl = "";
                        string documentUri = "";
                        string bucket = "";
                        string key = "";

                        if (FormatValue.NotEmptyValue(filename))
                        {
                            UploadDocumentRequest uploadRequest = new UploadDocumentRequest()
                            {
                                AccountID = organizationID,
                                FilePath = filename,
                                TypeID = documentID
                            };

                            DocumentAttributes attribute = await FileOperation.UploadDocumentAsync(uploadRequest, context);
                            if (FormatValue.NotNull(attribute))
                            {
                                documentUrl = attribute.Url;
                                documentUri = attribute.Uri;
                                bucket = attribute.Bucket;
                                key = attribute.Key;
                            }
                        }

                        DonorContactDocumentDb dbContactDocument = new DonorContactDocumentDb()
                        {
                            DonorContactDocumentID = documentID,
                            DonorContactID = donorContactID,
                            Name = contactDocument.Name,
                            OrganizationID = organizationID,
                            Description = contactDocument.Description,
                            DocumentUrl = documentUrl,
                            DocumentUri = documentUri,
                            Bucket = bucket,
                            BucketKey = key
                        };
                        await DbCRUD<DonorContactDocumentDb>.CreateAsync(dbContactDocument, context);
                        await RefreshDonorContactDocumentCacheAsync(donorContactID, context, false);

                        addResponse = new AddContactDocumentResponse()
                        {
                            AccountID = organizationID,
                            DocumentID = documentID,
                            Bucket = bucket,
                            BucketKey = key,
                            PresignedUrl = documentUrl
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::AddDonorContactDocument", ex, context);
                throw;
            }

            return addResponse;
        }

        public static async Task<List<DonorContactDocument>> GetDonorContactDocumentsAsync(string donorContactID, ILambdaContext context, bool useCache = true)
        {
            List<DonorContactDocument> contactDocuments = null;
            try
            {
                if (FormatValue.NotEmptyValue(donorContactID))
                {
                    if (useCache)
                    {
                        contactDocuments = MemcachedStore.Get<List<DonorContactDocument>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_DOCUMENTS_FORMAT_KEY, donorContactID), context);
                    }

                    if (FormatValue.IsNull(contactDocuments))
                    {
                        contactDocuments = new List<DonorContactDocument>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_DonorContactID", new AttributeValue(donorContactID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DonorContactDocument",
                            IndexName = "DonorContactID-index",
                            KeyConditionExpression = "DonorContactID = :v_DonorContactID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<DonorContactDocumentDb> documentDbs = DbCRUD<DonorContactDocumentDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(documentDbs))
                        {
                            await foreach (DonorContactDocumentDb documentDb in documentDbs)
                            {
                                contactDocuments.Add(DonorContactDocumentFromDb(documentDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(contactDocuments))
                                {
                                    if (contactDocuments.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<DonorContactDocument>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.DONOR_CONTACT_DOCUMENTS_FORMAT_KEY, donorContactID), contactDocuments, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetDonorContactDocuments", ex, context);
                throw;
            }

            return contactDocuments;
        }

        public static async Task<bool> ContactDocumentExistsAsync(string donorContactID, string name, ILambdaContext context)
        {
            List<DonorContactDocument> contactDocuments = await GetDonorContactDocumentsAsync(donorContactID, context);
            DonorContactDocument contactDocument = contactDocuments.Find(item => FormatValue.IsEqual(item.Name, name));
            return FormatValue.NotNull(contactDocument);
        }

        public static async Task RefreshDonorContactDocumentCacheAsync(string donorContactID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DonorContactDocument> contactDocuments = null;

            if (FormatValue.NotEmptyValue(donorContactID))
            {
                if (checkCacheExists)
                {
                    contactDocuments = MemcachedStore.Get<List<DonorContactDocument>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_DOCUMENTS_FORMAT_KEY, donorContactID), context);
                }

                if (FormatValue.NotNull(contactDocuments) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    contactDocuments = await GetDonorContactDocumentsAsync(donorContactID, context, false);

                    if (contactDocuments.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<DonorContactDocument>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.DONOR_CONTACT_DOCUMENTS_FORMAT_KEY, donorContactID), contactDocuments, context);
                    }
                }
            }
        }

        public static DonorContactDocument DonorContactDocumentFromDb(DonorContactDocumentDb dbDonorContactDocument, ILambdaContext context)
        {
            DonorContactDocument contactDocment = null;

            if (FormatValue.NotNull(dbDonorContactDocument))
            {
                contactDocment = new DonorContactDocument()
                {
                    Name = dbDonorContactDocument.Name,
                    OrganizationID = dbDonorContactDocument.OrganizationID,
                    Description = dbDonorContactDocument.Description,
                    DonorContactID = dbDonorContactDocument.DonorContactID,
                    DonorContactDocumentID = dbDonorContactDocument.DonorContactDocumentID,
                    DocumentUrl = dbDonorContactDocument.DocumentUrl,
                    DocumentUri = dbDonorContactDocument.DocumentUri,
                    Bucket = dbDonorContactDocument.Bucket,
                    BucketKey = dbDonorContactDocument.BucketKey,
                    LastUpdate = dbDonorContactDocument.LastUpdate,
                    CreateDate = dbDonorContactDocument.CreateDate
                };
            }

            return contactDocment;
        }

        public static async Task RemoveDonorContactDocumentAsync(string donorContactID, string contactDocumentID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactDocumentID))
                {
                    DonorContactDocumentDb dbContactDocument = await DbCRUD<DonorContactDocumentDb>.ReadAsync(contactDocumentID, context);
                    if (FormatValue.NotNull(dbContactDocument))
                    {
                        if (FormatValue.NotEmptyValue(dbContactDocument.Bucket) && FormatValue.NotEmptyValue(dbContactDocument.BucketKey))
                        {
                            // remove document on S3 storage 
                            await S3CloudStorage.DeletObjectAsync(dbContactDocument.Bucket, dbContactDocument.BucketKey, context);
                            await DbCRUD<DonorContactDocumentDb>.DeleteAsync(contactDocumentID, context);
                            await RefreshDonorContactDocumentCacheAsync(donorContactID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorContactDocument", ex, context);
                throw;
            }
        }

        public static async Task RemoveDonorContactDocumentsAsync(string donorContactID, List<string> contactDocumentIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(contactDocumentIDs))
                {
                    if (contactDocumentIDs.Count > 0)
                    {
                        // clean up S3
                        foreach (var contactDocumentID in contactDocumentIDs)
                        {
                            DonorContactDocumentDb dbContactDocument = await DbCRUD<DonorContactDocumentDb>.ReadAsync(contactDocumentID, context);
                            if (FormatValue.NotNull(dbContactDocument))
                            {
                                if (FormatValue.NotEmptyValue(dbContactDocument.Bucket) && FormatValue.NotEmptyValue(dbContactDocument.BucketKey))
                                {
                                    // remove document on S3 storage 
                                    await S3CloudStorage.DeletObjectAsync(dbContactDocument.Bucket, dbContactDocument.BucketKey, context);
                                }
                            }
                        }
                        await DbCRUD<DonorContactDocumentDb>.DeleteAsync(contactDocumentIDs, context);
                        await RefreshDonorContactDocumentCacheAsync(donorContactID, context, false);
                    }
                }
                else
                {
                    // remove all
                    List<DonorContactDocument> documents = await GetDonorContactDocumentsAsync(donorContactID, context);
                    if (FormatValue.NotNull(documents))
                    {
                        List<string> ids = new List<string>();
                        foreach (DonorContactDocument document in documents)
                        {
                            ids.Add(document.DonorContactDocumentID);
                        }

                        if (ids.Count > 0)
                        {
                            // clean up S3
                            foreach (var contactDocumentID in ids)
                            {
                                DonorContactDocumentDb dbContactDocument = await DbCRUD<DonorContactDocumentDb>.ReadAsync(contactDocumentID, context);
                                if (FormatValue.NotNull(dbContactDocument))
                                {
                                    if (FormatValue.NotEmptyValue(dbContactDocument.Bucket) && FormatValue.NotEmptyValue(dbContactDocument.BucketKey))
                                    {
                                        // remove document on S3 storage 
                                        await S3CloudStorage.DeletObjectAsync(dbContactDocument.Bucket, dbContactDocument.BucketKey, context);
                                    }
                                }
                            }
                            await DbCRUD<DonorContactDocumentDb>.DeleteAsync(ids, context);
                            await RefreshDonorContactDocumentCacheAsync(donorContactID, context, false);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemoveDonorContactDocuments", ex, context);
                throw;
            }
        }

        public static async Task<DonorContactDocument> GetDonorContactDocumentAsync(string donorContactID, string contactDocumentID, ILambdaContext context, bool useCache = true)
        {
            DonorContactDocument contactDocument = null;

            List<DonorContactDocument> documents = await GetDonorContactDocumentsAsync(donorContactID, context, useCache);
            if (FormatValue.NotNull(documents))
            {
                contactDocument = documents.Find(item => FormatValue.IsEqual(item.DonorContactDocumentID, contactDocumentID));
            }

            return contactDocument;
        }

        public static async Task UpdateDonorContactDocumentAsync(string organizationID, string donorContactID, string documentID, DonorContactDocument contactDocument, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(documentID))
                {
                    // does the default store exists?
                    DonorContactDocumentDb dbContactDocument = await DbCRUD<DonorContactDocumentDb>.ReadAsync(documentID, context);
                    if (FormatValue.NotNull(dbContactDocument))
                    {
                        await DbCRUD<DonorContactDocumentDb>.UpdateAsync(documentID, context, put: () =>
                            new DonorContactDocumentDb
                            {
                                Name = FormatValue.NotEmptyValue(contactDocument.Name) ? contactDocument.Name : dbContactDocument.Name,
                                Description = FormatValue.NotEmptyValue(contactDocument.Description) ? contactDocument.Description : dbContactDocument.Description,
                                LastUpdate = DefaultValue.UtcNow()
                            });

                        await RefreshDonorContactDocumentCacheAsync(donorContactID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdateDonorContactDocument", ex, context);
                throw;
            }
        }

        public static async Task<List<DonorContact>> GetContactsInGroupAsync(string organizationID, string groupID, ILambdaContext context, bool useCache = true)
        {
            List<DonorContact> contacts = null;
            try
            {
                if (FormatValue.NotEmptyValue(groupID))
                {
                    List<string> contactIDs = null;
                    if (useCache)
                    {
                        contactIDs = MemcachedStore.Get<List<string>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), context);

                        if (FormatValue.NotNull(contactIDs))
                        {
                            contacts = new List<DonorContact>();
                            foreach (string contactID in contactIDs)
                            {
                                DonorContact contact = MemcachedStore.Get<DonorContact>(
                                    MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contactID), context);
                                if (FormatValue.NotNull(contact))
                                {
                                    contact.DonorGroupContactID = groupID;
                                    contacts.Add(contact);
                                }
                            }
                        }
                    }

                    if (FormatValue.IsNull(contactIDs))
                    {
                        contacts = new List<DonorContact>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_ContactGroupID", new AttributeValue(groupID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "DonorGroupContact",
                            IndexName = "ContactGroupID-index",
                            KeyConditionExpression = "ContactGroupID = :v_ContactGroupID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<DonorGroupContactDb> contactDbs = DbCRUD<DonorGroupContactDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(contactDbs))
                        {
                            contactIDs = new List<string>();
                            await foreach (DonorGroupContactDb contactDb in contactDbs)
                            {
                                if (FormatValue.NotEmptyValue(contactDb.ContactID))
                                {
                                    DonorContactDb dbContact = await DbCRUD<DonorContactDb>.ReadAsync(contactDb.ContactID, context);
                                    if (FormatValue.NotNull(dbContact))
                                    {
                                        DonorContact contact = DonorContactFromDb(dbContact, context);
                                        if (FormatValue.NotNull(contact))
                                        {
                                            // associate reference to table here
                                            contact.DonorGroupContactID = contactDb.DonorGroupContactID;
                                            contacts.Add(contact);
                                            contactIDs.Add(contact.DonorContactID);
                                        }
                                    }
                                }
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(contacts))
                                {
                                    if (contacts.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<string>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), contactIDs, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::GetContactsInGroup", ex, context);
                throw;
            }

            return contacts;
        }

        public static async Task RefreshContactsInGroupCacheAsync(string organizationID, string groupID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<DonorContact> contactsInGroup = null;

            if (FormatValue.NotEmptyValue(groupID))
            {
                if (checkCacheExists)
                {
                    List<string> contactIDs = MemcachedStore.Get<List<string>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), context);
                    if (FormatValue.NotNull(contactIDs))
                    {
                        contactsInGroup = new List<DonorContact>();
                        foreach (string contactID in contactIDs)
                        {
                            DonorContact contact = MemcachedStore.Get<DonorContact>(
                                MemcachedStore.GetCacheKey(MemcachedStore.DONOR_CONTACT_FORMAT_KEY, contactID), context);

                            contactsInGroup.Add(contact);
                        }
                    }
                }

                if (FormatValue.NotNull(contactsInGroup) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    contactsInGroup = await GetContactsInGroupAsync(organizationID, groupID, context, false);
                    if (contactsInGroup.Count >= 0)
                    {
                        List<string> contactIDs = new List<string>();
                        foreach (DonorContact contact in contactsInGroup)
                        {
                            contactIDs.Add(contact.DonorContactID);
                        }

                        MemcachedStore.AddOrUpdate<List<string>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), contactIDs, context);
                    }
                }
            }
        }


        public static async Task<List<DonorContactGroup>> GetGroupsContainContactAsync(string accountID, string contactID, ILambdaContext context)
        {
            List<DonorContactGroup> groups = new List<DonorContactGroup>();

            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    List<DonorContactGroup> allGroups = await GetAccountDonorContactGroupsAsync(accountID, context);
                    foreach (DonorContactGroup group in allGroups)
                    {
                        if (DonorGroupType.StringToType(group.GroupType) == DonorGroupType.Type.Managed)
                        {
                            List<DonorContact> contacts = await GetContactsInGroupAsync(accountID, group.DonorContactGroupID, context);
                            if (FormatValue.NotNull(contacts))
                            {
                                DonorContact contact = contacts.Find(item => FormatValue.IsEqual(item.DonorContactID, contactID));
                                if (FormatValue.NotNull(contact))
                                {
                                    groups.Add(group);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::GetGroupsContainContact", ex, context);
                throw;
            }

            return groups;
        }

        public static CallToAction CallToActionFromDb(CallToActionDb dbAction, ILambdaContext context)
        {
            CallToAction action = null;

            if (FormatValue.NotNull(dbAction))
            {
                action = new CallToAction()
                {
                    ActionID = dbAction.ActionID,
                    ActionLabel = dbAction.ActionLabel,
                    ActionUrl = dbAction.ActionUrl,
                    Description = dbAction.Description,
                    Name = dbAction.Name,
                    Trackable = dbAction.Trackable
                };
            }

            return action;
        }

        public static async Task<List<CallToAction>> GetCallToActionsAsync(string organizationID, bool? trackable, ILambdaContext context, bool useCache = true)
        {
            List<CallToAction> actions = null;
            List<CallToAction> filteredActions = new List<CallToAction>();
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        actions = MemcachedStore.Get<List<CallToAction>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_TRACKABLE_ACTIONS_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(actions))
                    {
                        actions = new List<CallToAction>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "CallToAction",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<CallToActionDb> actionDbs = DbCRUD<CallToActionDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(actionDbs))
                        {
                            await foreach (CallToActionDb actionDb in actionDbs)
                            {
                                // cache all call to actions for the organization
                                actions.Add(CallToActionFromDb(actionDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(actions))
                                {
                                    if (actions.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<CallToAction>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_TRACKABLE_ACTIONS_FORMAT_KEY, organizationID), actions, context);
                                    }
                                }
                            }

                        }

                    }

                    // now only return based on trackable
                    if(trackable == null)
                    {
                        filteredActions = actions;
                    }
                    else if (trackable == true)
                    {
                        // return only trackable
                        foreach (CallToAction action in actions)
                        {
                            if (action.Trackable)
                            {
                                filteredActions.Add(action);
                            }
                        }
                    }
                    else if (trackable == false)
                    {
                        // return only non-trackable
                        foreach (CallToAction action in actions)
                        {
                            if (!action.Trackable)
                            {
                                filteredActions.Add(action);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetCallToActions", ex, context);
                throw;
            }
            return filteredActions;
        }

        public static async Task<CallToAction> GetCallToActionAsync(string organizationID, string actionID, ILambdaContext context, bool useCache = true)
        {
            CallToAction action = null;

            // need to include defaults as well....
            List<CallToAction> actionsDefault = await GetCallToActionsAsync(AppConfigSettings.MASTER_ACCOUNT_ID, null, context, useCache);

            List<CallToAction> actions = await GetCallToActionsAsync(organizationID, null, context, useCache);
            if (FormatValue.IsNull(actions) || actions.Count == 0)
            {
                actions = actionsDefault;
            }
            else
            {
                if (FormatValue.NotNull(actionsDefault) && actionsDefault.Count > 0)
                {
                    actions.AddRange(actionsDefault);
                }
            }

            if (FormatValue.NotNull(actions))
            {
                action = actions.Find(item => FormatValue.IsEqual(item.ActionID, actionID));
            }

            return action;
        }

        public static async Task PutSendEmailsOnQueueAsync(SendGroupEmailsRequest request, ILambdaContext context)
        {
            try
            {
                // put in queue for processing
                if (FormatValue.NotNull(request))
                {
                    QueuePayload payload = new QueuePayload()
                    {
                        QueueName = QueueName.NameToString(QueueName.Name.ProcessCRM),
                        AppName = AWSBaseClass.GetAliasApp(context),
                        Runway = AWSBaseClass.GetAlias(context),
                        Data = JsonConvert.SerializeObject(request),
                        Type = PayloadType.TypeToString(PayloadType.Type.ProcessGroupEmails)
                    };

                    await QueueHandling.PutOnQueueAsync(QueueName.Name.ProcessCRM, payload, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::PutSendEmailsOnQueueAsync", ex, context);
                throw;
            }
        }

        public static async Task<CRMSentEmail> SentEmailFromDbAsync(string organizationID, CRMSentEmailDb dbSentEmail, ILambdaContext context)
        {
            CRMSentEmail sentEmail = null;

            if (FormatValue.NotNull(dbSentEmail))
            {
                sentEmail = new CRMSentEmail()
                {
                    AppName = dbSentEmail.AppName,
                    BouncedEmails = dbSentEmail.BouncedEmails,
                    ContactID = dbSentEmail.ContactID,
                    DeliveredEmails = dbSentEmail.DeliveredEmails,
                    EmailType = dbSentEmail.EmailType,
                    EmailTypeID = dbSentEmail.EmailTypeID,
                    EmailTemplateID = dbSentEmail.EmailTemplateID,
                    FromEmailAddress = dbSentEmail.FromEmailAddress,
                    FromEmailAddressID = dbSentEmail.FromEmailAddressID,
                    GroupIDs = dbSentEmail.GroupIDs,
                    Subject = FormatValue.NotEmptyValue(dbSentEmail.Subject) ? dbSentEmail.Subject : await GetEmailTemplateSubjectAsync(organizationID, dbSentEmail.EmailTemplateID, context),
                    GroupNames = dbSentEmail.GroupNames.Count > 0 ? dbSentEmail.GroupNames : await GetGroupNamesAsync(organizationID, dbSentEmail.GroupIDs, context),
                    GroupType = dbSentEmail.GroupType,
                    OpenedEmails = dbSentEmail.OpenedEmails,
                    OrganizationID = dbSentEmail.OrganizationID,
                    Runway = dbSentEmail.Runway,
                    SentEmailID = dbSentEmail.SentEmailID,
                    SentEmails = dbSentEmail.SentEmails,
                    SentMonth = dbSentEmail.SentMonth,
                    SentTimeStamp = dbSentEmail.SentTimeStamp
                };
            }

            return sentEmail;
        }

        public static async Task RefreshSentEmailCacheAsync(string organizationID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<CRMSentEmail> sentEmails = null;

            if (FormatValue.NotEmptyValue(organizationID))
            {
                if (checkCacheExists)
                {
                    sentEmails = MemcachedStore.Get<List<CRMSentEmail>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SENT_EMAILS_FORMAT_KEY, organizationID), context);
                }

                if (FormatValue.NotNull(sentEmails) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    sentEmails = await GetSentEmailsAsync(organizationID, context, false);

                    if (sentEmails.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<CRMSentEmail>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.ORGANIZATION_SENT_EMAILS_FORMAT_KEY, organizationID), sentEmails, context);
                    }
                }
            }
        }

        public static async Task<List<CRMSentEmail>> GetSentEmailsAsync(string organizationID, ILambdaContext context, bool useCache = true)
        {
            List<CRMSentEmail> sentEmails = null;
            try
            {
                if (FormatValue.NotEmptyValue(organizationID))
                {
                    if (useCache)
                    {
                        sentEmails = MemcachedStore.Get<List<CRMSentEmail>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.ORGANIZATION_SENT_EMAILS_FORMAT_KEY, organizationID), context);
                    }

                    if (FormatValue.IsNull(sentEmails))
                    {
                        sentEmails = new List<CRMSentEmail>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_OrganizationID", new AttributeValue(organizationID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "CRMSentEmail",
                            IndexName = "OrganizationID-index",
                            KeyConditionExpression = "OrganizationID = :v_OrganizationID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<CRMSentEmailDb> sentEmailDbs = DbCRUD<CRMSentEmailDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(sentEmailDbs))
                        {
                            await foreach (CRMSentEmailDb sentEmailDb in sentEmailDbs)
                            {
                                sentEmails.Add(await SentEmailFromDbAsync(organizationID, sentEmailDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(sentEmails))
                                {
                                    if (sentEmails.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<CRMSentEmail>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.ORGANIZATION_SENT_EMAILS_FORMAT_KEY, organizationID), sentEmails, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetSentEmails", ex, context);
                throw;
            }
            return sentEmails;
        }

        public static async Task<List<CRMSentEmail>> GetSentEmailsByMonthAsync(string organizationID, string yearMonth, ILambdaContext context, bool useCache = true)
        {
            List<CRMSentEmail> sentEmails = null;
            try
            {
                List<CRMSentEmail> orgSentEmails = await GetSentEmailsAsync(organizationID, context, useCache);
                if (FormatValue.NotNull(orgSentEmails))
                {
                    foreach (var sentEmail in orgSentEmails)
                    {
                        if (FormatValue.IsEqual(sentEmail.SentMonth, yearMonth))
                        {
                            sentEmails.Add(sentEmail);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetSentEmailsByMonth", ex, context);
                throw;
            }

            return sentEmails;
        }

        public static async Task<List<CRMSentEmail>> GetSentEmailsAsync(string organizationID, string emailType, ILambdaContext context, bool useCache = true)
        {
            List<CRMSentEmail> sentEmails = null;
            try
            {
                List<CRMSentEmail> orgSentEmails = await GetSentEmailsAsync(organizationID, context, useCache);
                if (FormatValue.NotNull(orgSentEmails))
                {
                    foreach (var sentEmail in orgSentEmails)
                    {
                        if (FormatValue.IsEqual(sentEmail.EmailType, emailType))
                        {
                            sentEmails.Add(sentEmail);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetSentEmails", ex, context);
                throw;
            }
            return sentEmails;
        }

        public static async Task<string> CreateSentEmailAsync(string organizationID, CRMSentEmail sentEmail, ILambdaContext context)
        {
            string sentEmailID = "";
            try
            {
                if (FormatValue.NotNull(sentEmail))
                {
                    sentEmailID = FormatValue.NewID();
                    CRMSentEmailDb dbSentEmail = new CRMSentEmailDb()
                    {
                        AppName = GetAliasApp(context),
                        ContactID = sentEmail.ContactID,
                        EmailType = sentEmail.EmailType,
                        EmailTypeID = sentEmail.EmailTypeID,
                        FromEmailAddress = sentEmail.FromEmailAddress,
                        FromEmailAddressID = sentEmail.FromEmailAddressID,
                        GroupIDs = sentEmail.GroupIDs,
                        EmailTemplateID = sentEmail.EmailTemplateID,
                        GroupType = sentEmail.GroupType,
                        OrganizationID = organizationID,
                        Subject = FormatValue.NotEmptyValue(sentEmail.Subject) ? sentEmail.Subject : await GetEmailTemplateSubjectAsync(organizationID, sentEmail.EmailTemplateID, context),
                        GroupNames = sentEmail.GroupNames.Count > 0 ? sentEmail.GroupNames : await GetGroupNamesAsync(organizationID, sentEmail.GroupIDs, context),
                        Runway = sentEmail.Runway,
                        SentEmailID = sentEmail.SentEmailID,
                        SentEmails = sentEmail.SentEmails,
                        SentMonth = sentEmail.SentMonth,
                        SentTimeStamp = DefaultValue.UtcNow()
                    };

                    await DbCRUD<CRMSentEmailDb>.CreateAsync(dbSentEmail, context);
                    await RefreshSentEmailCacheAsync(organizationID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::CreateSentEmailAsync", ex, context);
                throw;
            }

            return sentEmailID;
        }

        public static async Task<CRMSentEmail> GetSentEmailAsync(string organizationID, string sentEmailID, ILambdaContext context, bool useCache = true)
        {
            CRMSentEmail sentEmail = null;

            List<CRMSentEmail> sentEmails = await GetSentEmailsAsync(organizationID, context, useCache);
            if (FormatValue.NotNull(sentEmails))
            {
                sentEmail = sentEmails.Find(item => FormatValue.IsEqual(item.SentEmailID, sentEmailID));
                if (FormatValue.NotNull(sentEmail))
                {
                    // update with latest email delivery status
                    EmailDeliveryOutcome outcome = await GetEmailDeliveryOutcomeAsync(sentEmailID, context);
                    if (FormatValue.NotNull(outcome))
                    {
                        sentEmail.BouncedEmails = outcome.BouncedCount;
                        sentEmail.DeliveredEmails = outcome.DeliveredCount;
                        sentEmail.OpenedEmails = outcome.OpenedCount;
                    }
                }
            }

            return sentEmail;
        }

        public static async Task<string> GetSelectionCriteriaAsync(string triggerType, ILambdaContext context, bool useCache = true)
        {
            string criteria = "";

            List<CRMEmailTemplate> defaultTemplates = await GetEmailTemplatesAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context, useCache);
            foreach (CRMEmailTemplate template in defaultTemplates)
            {
                if (FormatValue.IsEqual(template.TriggerType, triggerType))
                {
                    criteria = template.SelectionCriteria;
                    break;
                }
            }

            return criteria;
        }

        public static async Task<EmailDeliveryOutcome> GetEmailDeliveryOutcomeAsync(string sentEmailID, ILambdaContext context)
        {
            EmailDeliveryOutcome deliverOutcome = null;
            try
            {
                if (FormatValue.NotEmptyValue(sentEmailID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>();
                    attrValues.Add(":v_SentEmailID", new AttributeValue(sentEmailID));

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "CRMEmailDelivery",
                        IndexName = "SentEmailID-index",
                        KeyConditionExpression = "SentEmailID = :v_SentEmailID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<CRMEmailDeliveryDb> emailDeliveryDbs = DbCRUD<CRMEmailDeliveryDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(emailDeliveryDbs))
                    {
                        deliverOutcome = new EmailDeliveryOutcome();
                        deliverOutcome.SentEmailID = sentEmailID;
                        deliverOutcome.SentCount = await emailDeliveryDbs.CountAsync();

                        await foreach (CRMEmailDeliveryDb emailDeliveryDb in emailDeliveryDbs)
                        {
                            switch (EmailDeliveryStatus.StringToStatus(emailDeliveryDb.DeliveryStatus))
                            {
                                case EmailDeliveryStatus.Status.Bounce: deliverOutcome.BouncedCount++; break;
                                case EmailDeliveryStatus.Status.Delivery: deliverOutcome.DeliveredCount++; break;
                                case EmailDeliveryStatus.Status.Reject: deliverOutcome.RejectedCount++; break;
                                case EmailDeliveryStatus.Status.Send: deliverOutcome.SentCount++; break;
                                case EmailDeliveryStatus.Status.Complaint: deliverOutcome.ComplainedCount++; break;
                                default: break;
                            }

                            if (EmailReadStatus.StringToStatus(emailDeliveryDb.ReadStatus) == EmailReadStatus.Status.Read)
                            {
                                deliverOutcome.OpenedCount++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetEmailDeliveryOutcome", ex, context);
                throw;
            }
            return deliverOutcome;
        }

        public static async Task<List<string>> GetDonorEmailsWithCriteriaAsync(string organizationID, string groupID, ILambdaContext context)
        {
            List<string> giverEmails = new List<string>();
            try
            {
                await Task.FromResult(0);
#if false
                if (FormatValue.NotEmptyValue(groupID))
                {
                    //!TODO execute query.
                    // 1) replace [ORGANIZATION_ID] in query 
                    // 2) execute query
                    // 3) fetch donor emails 

                    DonorContactGroup group = await GetDonorContactGroupAsync(organizationID, groupID, context);
                    if (FormatValue.NotNull(group))
                    {
                        string selectionCriteria = group.SelectionCriteria;
                        if (FormatValue.NotEmptyValue(selectionCriteria))
                        {
                            string runway = GetAlias(context);
                            Hashtable htblTokens = new Hashtable();
                            htblTokens.Add("[ORGANIZATION_ID]", organizationID);

                            selectionCriteria = FormatValue.ReplaceContentToken(selectionCriteria, htblTokens);

                            ExecuteCommandRequest request = new ExecuteCommandRequest()
                            {
                                Datasource = "athena",
                                Database = ((RunwayType.StringToType(runway) == RunwayType.Type.Dev) || (RunwayType.StringToType(runway) == RunwayType.Type.Development)) ? "giveanywheredev" : "gaiveanywhere",
                                OutputLocation = "s3://gany-transactionaldata/operations/",
                                SqlStatement = selectionCriteria
                            };

                            InvokeResponse response = await InvokeAsync("scanpay_execute_command", JsonConvert.SerializeObject(request), context);
                            if (FormatValue.NotNull(response))
                            {
                                string responsePayload = MemoryStreamToString(response.Payload);
                                if (FormatValue.NotEmptyValue(responsePayload))
                                {
                                    ExecuteCommandResponse queryResponse = JsonConvert.DeserializeObject<ExecuteCommandResponse>(responsePayload);
                                    if (FormatValue.NotNull(queryResponse))
                                    {
                                        List<Dictionary<string, string>> dataSet = queryResponse.DataSet;
                                        for (int i = 0; i < dataSet.Count; i++)
                                        {
                                            if (i > 0)
                                            {
                                                string email = dataSet[i]["giveremail"];
                                                if (FormatValue.NotEmptyValue(email))
                                                {
                                                    giverEmails.Add(email);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
#endif
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetDonorEmailsWithQueryAsync", ex, context);
                throw;
            }
            return giverEmails;
        }

        public static PledgePayment PledgePaymentFromDb(PledgePaymentDb dbPledgePayment, ILambdaContext context)
        {
            PledgePayment pledgePayment = null;

            if (FormatValue.NotNull(dbPledgePayment))
            {
                pledgePayment = new PledgePayment()
                {
                    PledgeAmount = dbPledgePayment.Amount,
                    ContactID = dbPledgePayment.ContactID,
                    CreateDate = dbPledgePayment.CreateDate,
                    OrganizationID = dbPledgePayment.OrganizationID,
                    PaymentID = dbPledgePayment.PaymentID,
                    PledgeID = dbPledgePayment.PledgeID,
                    TransactionID = dbPledgePayment.TransactionID,
                    TargetSourceType = dbPledgePayment.TargetSourceType,
                    TargetSourceTypeID = dbPledgePayment.TargetSourceTypeID,
                    AcceptedManually = dbPledgePayment.AcceptedManually
                };
            }

            return pledgePayment;
        }

        public static async Task<List<PledgePayment>> GetPledgePaymentsAsync(string pledgeID, ILambdaContext context, bool useCache = true)
        {
            List<PledgePayment> payments = null;
            try
            {
                if (FormatValue.NotEmptyValue(pledgeID))
                {
                    if (useCache)
                    {
                        payments = MemcachedStore.Get<List<PledgePayment>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.PLEDGE_PAYMENTS_FORMAT_KEY, pledgeID), context);
                    }

                    if (FormatValue.IsNull(payments))
                    {
                        payments = new List<PledgePayment>();

                        var attrValues = new Dictionary<string, AttributeValue>();
                        attrValues.Add(":v_PledgeID", new AttributeValue(pledgeID));

                        QueryRequest request = new QueryRequest()
                        {
                            TableName = "PledgePayment",
                            IndexName = "PledgeID-index",
                            KeyConditionExpression = "PledgeID = :v_PledgeID",
                            ExpressionAttributeValues = attrValues
                        };

                        IAsyncEnumerable<PledgePaymentDb> paymentDbs = DbCRUD<PledgePaymentDb>.QueryAsync(request, context);
                        if (FormatValue.NotNull(paymentDbs))
                        {
                            await foreach (PledgePaymentDb paymentDb in paymentDbs)
                            {
                                payments.Add(PledgePaymentFromDb(paymentDb, context));
                            }

                            if (useCache)
                            {
                                if (FormatValue.NotNull(payments))
                                {
                                    if (payments.Count > 0)
                                    {
                                        MemcachedStore.AddOrUpdate<List<PledgePayment>>(MemcachedStore.GetCacheKey(
                                            MemcachedStore.PLEDGE_PAYMENTS_FORMAT_KEY, pledgeID), payments, context);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::GetPledgePayments", ex, context);
                throw;
            }

            return payments;
        }

        public static async Task<PledgePayment> GetPledgePaymentAsync(string pledgeID, string paymentID, ILambdaContext context, bool useCache = true)
        {
            PledgePayment payment = null;

            List<PledgePayment> payments = await GetPledgePaymentsAsync(pledgeID, context, useCache);
            if (FormatValue.NotNull(payments))
            {
                payment = payments.Find(item => FormatValue.IsEqual(item.PaymentID, paymentID));
            }

            return payment;
        }

        public static async Task RefreshPledgePaymentCacheAsync(string pledgeID, ILambdaContext context, bool checkCacheExists = true)
        {
            // update cache
            List<PledgePayment> payments = null;

            if (FormatValue.NotEmptyValue(pledgeID))
            {
                if (checkCacheExists)
                {
                    payments = MemcachedStore.Get<List<PledgePayment>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.PLEDGE_PAYMENTS_FORMAT_KEY, pledgeID), context);
                }

                if (FormatValue.NotNull(payments) || (!checkCacheExists))
                {
                    // cache exists, refresh it
                    payments = await GetPledgePaymentsAsync(pledgeID, context, false);

                    if (payments.Count >= 0)
                    {
                        MemcachedStore.AddOrUpdate<List<PledgePayment>>(MemcachedStore.GetCacheKey(
                            MemcachedStore.PLEDGE_PAYMENTS_FORMAT_KEY, pledgeID), payments, context);
                    }
                }
            }
        }

        public static async Task<string> CreatePledgePaymentAsync(string organizationID, string contactID, string pledgeID, PledgePayment payment, ILambdaContext context)
        {
            string paymentID = "";
            try
            {
                if (FormatValue.NotNull(payment))
                {
                    paymentID = FormatValue.NewID();
                    PledgePaymentDb dbPledgePayment = new PledgePaymentDb()
                    {
                        Amount = payment.PledgeAmount,
                        ContactID = contactID,
                        OrganizationID = organizationID,
                        PaymentID = paymentID,
                        PledgeID = pledgeID,
                        TransactionID = payment.TransactionID,
                        AcceptedManually = payment.AcceptedManually,
                        TargetSourceType = payment.TargetSourceType,
                        TargetSourceTypeID = payment.TargetSourceTypeID
                    };

                    await DbCRUD<PledgePaymentDb>.CreateAsync(dbPledgePayment, context);
                    await RefreshPledgePaymentCacheAsync(pledgeID, context, false);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::CreatePledgePayment", ex, context);
                throw;
            }
            return paymentID;
        }

        public static async Task UpdatePledgePaymentAsync(string pledgeID, string paymentID, PledgePayment payment, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(paymentID))
                {
                    // does the default store exists?
                    PledgePaymentDb dbPledgePayment = await DbCRUD<PledgePaymentDb>.ReadAsync(paymentID, context);
                    if (FormatValue.NotNull(dbPledgePayment))
                    {
                        await DbCRUD<PledgePaymentDb>.UpdateAsync(paymentID, context, put: () =>
                            new PledgePaymentDb
                            {
                                LastUpdate = DefaultValue.UtcNow(),
                                Amount = payment.PledgeAmount,
                                AcceptedManually = payment.AcceptedManually
                            });

                        await RefreshPledgePaymentCacheAsync(pledgeID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::UpdatePledgeAmount", ex, context);
                throw;
            }
        }

        public static async Task RemovePledgePayment(string pledgeID, string paymentID, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(paymentID))
                {
                    PledgePaymentDb dbPayment = await DbCRUD<PledgePaymentDb>.ReadAsync(paymentID, context);
                    if (FormatValue.NotNull(dbPayment))
                    {
                        await DbCRUD<PledgePaymentDb>.DeleteAsync(paymentID, context);
                        await RefreshPledgePaymentCacheAsync(pledgeID, context, false);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMOperation::RemovePledgeAmount", ex, context);
                throw;
            }
        }

        public static async Task AddContactToGroupsAsync(string organizationID, string contactID, List<string> groupIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    foreach (var groupID in groupIDs)
                    {
                        List<DonorContact> donorContacts = await CRMOperation.GetContactsInGroupAsync(organizationID, groupID, context);
                        DonorContact contact = donorContacts.Find(item => FormatValue.IsEqual(item.DonorContactID, contactID));
                        if (FormatValue.IsNull(contact))
                        {
                            // not in the group - add it
                            DonorGroupContactDb dbGroup = new DonorGroupContactDb()
                            {
                                ContactGroupID = groupID,
                                ContactID = contactID,
                                DonorGroupContactID = FormatValue.NewID(),
                            };

                            await DbCRUD<DonorGroupContactDb>.CreateAsync(dbGroup, context);
                            AddContactToGroupCache(organizationID, contactID, groupID, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::AddContactToGroups", ex, context);
                throw;
            }
        }

        public static async Task RemoveContactFromGroupsAsync(string organizationID, string contactID, List<string> groupIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotEmptyValue(contactID))
                {
                    foreach (var groupID in groupIDs)
                    {
                        List<DonorContact> donorContacts = await CRMOperation.GetContactsInGroupAsync(organizationID, groupID, context);
                        DonorContact contact = donorContacts.Find(item => FormatValue.IsEqual(item.DonorContactID, contactID));
                        if (FormatValue.NotNull(contact))
                        {
                            // in the group
                            if (FormatValue.NotEmptyValue(contact.DonorGroupContactID))
                            {
                                // find the group id and contact id 
                                await DbCRUD<DonorGroupContactDb>.DeleteAsync(contact.DonorGroupContactID, context);
                                RemoveContactInGroupCache(organizationID, contactID, groupID, context);
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::RemoveContactToGroups", ex, context);
                throw;
            }
        }

        public static async Task UpdateDonorContactAsync(string organizationID, UpdateDonorContactRequest request, ILambdaContext context)
        {
            try
            {
                await CRMOperation.UpdateDonorContactAsync(organizationID, request.ContactID, request.Contact, request.GroupIDs, context);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::UpdateDonorContact", ex, context);
                throw;
            }
        }

        public static async Task AddContactsToGroupAsync(string organizationID, string groupID, List<string> contactIDs, ILambdaContext context)
        {
            try
            {
                if (FormatValue.NotNull(contactIDs))
                {
                    // current contacts in the group
                    List<DonorContact> donorContacts = await CRMOperation.GetContactsInGroupAsync(organizationID, groupID, context);
                    foreach (var contactID in contactIDs)
                    {
                        DonorContact contact = donorContacts.Find(item => FormatValue.IsEqual(item.DonorContactID, contactID));
                        if (FormatValue.IsNull(contact))
                        {
                            // not in the group - add it
                            DonorGroupContactDb dbGroup = new DonorGroupContactDb()
                            {
                                ContactGroupID = groupID,
                                ContactID = contactID,
                                DonorGroupContactID = FormatValue.NewID(),
                            };

                            await DbCRUD<DonorGroupContactDb>.CreateAsync(dbGroup, context);
                            AddContactToGroupCache(organizationID, contactID, groupID, context);
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::AddContactsToGroup", ex, context);
                throw;
            }
        }

        public static async Task RemoveContactsFromGroupAsync(string organizationID, string groupID, List<string> contactIDs, ILambdaContext context)
        {
            try
            {
                List<string> groupContactIDs = MemcachedStore.Get<List<string>>(
                        MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), context);

                if (FormatValue.IsNull(groupContactIDs))
                {
                    groupContactIDs = new List<string>();

                    List<DonorContact> donorContacts = await CRMOperation.GetContactsInGroupAsync(organizationID, groupID, context);
                    if (FormatValue.NotNull(groupContactIDs))
                    {
                        foreach (DonorContact donorContact in donorContacts)
                        {
                            groupContactIDs.Add(donorContact.DonorContactID);
                        }
                    }
                }

                if (FormatValue.NotNull(groupContactIDs))
                {
                    bool dirty = false;
                    List<DonorContact> donorContacts = await CRMOperation.GetContactsInGroupAsync(organizationID, groupID, context);
                    foreach (var contactID in contactIDs)
                    {
                        int contactIndex = groupContactIDs.FindIndex(item => FormatValue.IsEqual(item, contactID));
                        if (contactIndex >= 0)
                        {
                            DonorContact donorContact = donorContacts.Find(item => FormatValue.IsEqual(item.DonorContactID, contactID));
                            if (FormatValue.NotNull(donorContact))
                            {
                                await DbCRUD<DonorGroupContactDb>.DeleteAsync(donorContact.DonorGroupContactID, context);
                                groupContactIDs.RemoveAt(contactIndex);
                                dirty = true;
                            }
                        }
                    }

                    if (dirty)
                    {
                        MemcachedStore.AddOrUpdate<List<string>>(
                            MemcachedStore.GetCacheKey(MemcachedStore.GROUP_DONOR_CONTACTS_FORMAT_KEY, groupID), groupContactIDs, context);
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::RemoveContactsFromGroup", ex, context);
                throw;
            }
        }

        public static async Task UpdateActionsTrackingAsync(string organizationID, string actionID, string emailID, string campaignID, decimal amount, string outcome, ILambdaContext context)
        {
            try
            {
                if(FormatValue.NotEmptyValue(actionID) && FormatValue.NotEmptyValue(emailID))
                {
                    // is there actions being track for this email?
                    CRMEmailDeliveryDb dbEmail = await DbCRUD<CRMEmailDeliveryDb>.ReadAsync(emailID, context);
                    if (FormatValue.NotNull(dbEmail))
                    {
                        CallToAction callToAction = await CRMOperation.GetCallToActionAsync(organizationID, actionID, context);
                        if (FormatValue.NotNull(callToAction))
                        {
                            var actionsTracking = dbEmail.ActionsTracking;
                            if (FormatValue.IsNull(actionsTracking))
                            {
                                actionsTracking = new List<ActionTracking>();
                            }

                            var foundAction = actionsTracking.FirstOrDefault(item => (item.ActionID == actionID) && (item.CampaignID == campaignID));
                            if (FormatValue.NotNull(foundAction))
                            {
                                // update existing - this should always be the case as click through will create an action tracking object
                                foundAction.ActionAmount += amount;
                                foundAction.ActionOutcome = outcome;
                                foundAction.CampaignID = campaignID;
                                foundAction.ActionName = FormatValue.NotNull(callToAction) ? callToAction.Name : "";
                                foundAction.TransactionDate = DefaultValue.UtcNow();
                            }
                            else 
                            {
                                // is there an action w/o campaignid -- normal case... just update
                                foundAction = actionsTracking.FirstOrDefault(item => (item.ActionID == actionID) && (FormatValue.EmptyValue(item.CampaignID)));
                                if (FormatValue.NotNull(foundAction))
                                {
                                    // update existing for the campaign id
                                    foundAction.ActionAmount = amount;
                                    foundAction.ActionOutcome = outcome;
                                    foundAction.CampaignID = campaignID;
                                    foundAction.ActionName = FormatValue.NotNull(callToAction) ? callToAction.Name : "";
                                    foundAction.TransactionDate = DefaultValue.UtcNow();
                                }
                                else
                                {
                                    // create new as it's for another campaignid - splitting store/event/raffle purchase scenarios
                                    actionsTracking.Add(new ActionTracking()
                                    {
                                        ActionAmount = amount,
                                        ActionID = actionID,
                                        ActionOutcome = outcome,
                                        CampaignID = campaignID,
                                        ActionName = FormatValue.NotNull(callToAction) ? callToAction.Name : "",
                                        TransactionDate = DefaultValue.UtcNow()
                                    });
                                }
                            }

                            if (FormatValue.NotNull(actionsTracking))
                            {
                                // update dynamoDb
                                await DbCRUD<CRMEmailDeliveryDb>.UpdateAsync(emailID, context, put: () =>
                                    new CRMEmailDeliveryDb
                                    {
                                        ReadStatus = EmailReadStatus.StatusToString(EmailReadStatus.Status.Read),
                                        ActionsTracking = actionsTracking,
                                        LastUpdate = DefaultValue.UtcNow()
                                    });

                                // update postgres
                                try 
                                {
                                    Dictionary<string, object> updateActionsTrackingTokenValues = new Dictionary<string, object>()
                                    {
                                        {"[emaildeliveryid]", $"'{emailID}'"},
                                        {"[readstatus]",$"'{EmailReadStatus.StatusToString(EmailReadStatus.Status.Read)}'"},
                                        {"[actionstracking]", $"'{JsonConvert.SerializeObject(actionsTracking)}'"},
                                    };
                                    ExecuteCommandRequest updateActionsTrackingRequest = new ExecuteCommandRequest()
                                    {
                                        SQLCommandID = "update-email-actionstracking",
                                        TokenValues = updateActionsTrackingTokenValues,
                                    };
                                    await DataStoreOperation.ExecuteSqlAsync(updateActionsTrackingRequest, context);
                                }
                                catch (Exception ex) when (ex is not ResponseStatusException)
                                {
                                    Logger.Error($"CRMOperations::UpdatePostgresAsync", ex, context);
                                    throw;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"CRMManager::UpdateActionsTrackingAsync", ex, context);
                throw;
            }
        }

        public static async Task<CRMEmailTemplate> GetEmailTemplateByTriggerTypeAsync(string organizationID, string triggerType, ILambdaContext context)
        {
            // see if there is an override for template for the organization
            List<CRMEmailTemplate> templates = await GetEmailTemplatesAsync(organizationID, context);

            CRMEmailTemplate template = templates.Find(item => FormatValue.IsEqual(item.TriggerType, triggerType));
            if (FormatValue.IsNull(template))
            {
                // no override - get the default template
                List<CRMEmailTemplate> defaultTemplates = await GetEmailTemplatesAsync(AppConfigSettings.MASTER_ACCOUNT_ID, context);
                template = defaultTemplates.Find(item => FormatValue.IsEqual(item.TriggerType, triggerType));
            }

            return template;
        }

        public static async Task<EmailSuppressed> GetSuppressedEmailAsync(string email, ILambdaContext context)
        {
            EmailSuppressed suppressedEmail = null;

            EmailSuppressionListDb dbSuppressedEmail = await DbCRUD<EmailSuppressionListDb>.ReadAsync(email.ToLower().Trim(), context);
            if(FormatValue.NotNull(dbSuppressedEmail))
            {
                suppressedEmail = new EmailSuppressed()
                {
                    Email = dbSuppressedEmail.Email,
                    Reason = dbSuppressedEmail.Reason,
                    Source = dbSuppressedEmail.Source,
                    CreateDate = dbSuppressedEmail.CreateDate
                };
            }

            return suppressedEmail;
        }

        public static async Task AddSuppressedEmailAsync(string email, string reason, string source, ILambdaContext context)
        {
            EmailSuppressed suppressedEmail = await GetSuppressedEmailAsync(email, context);
            if (FormatValue.IsNull(suppressedEmail)) 
            {
                EmailSuppressionListDb dbSuppressedEmail = new EmailSuppressionListDb()
                {
                    Email = email.ToLower().Trim(),
                    Reason = reason,
                    Source = source,
                };
                await DbCRUD<EmailSuppressionListDb>.CreateAsync(dbSuppressedEmail, context);
            }
            else
            {
                // update reason and source
                await DbCRUD<EmailSuppressionListDb>.UpdateAsync(email.ToLower().Trim(), context, put: () =>
                    new EmailSuppressionListDb
                    {
                        Reason = reason,
                        Source = source,
                        LastUpdate = DefaultValue.UtcNow()
                    });
            }
        }
    }
}
