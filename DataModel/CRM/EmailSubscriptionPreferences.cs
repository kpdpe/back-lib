using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model;

public static class EmailSubscriptionPreferences
{
    public static async Task UnsubscribeAsync(CRMEmailDeliveryDb delivery, DateTime timestamp,
        string source, ILambdaContext context, IAmazonDynamoDB client)
    {
        string environment = EmailSendEligibilityService.EnvironmentName(AWSBaseClass.GetAlias(context));
        await new EmailSendEligibilityService(client,environment).SuppressAsync(delivery.ContactEmail,
            "unsubscribe",timestamp,delivery.EmailDeliveryID,delivery.OrganizationID,source:source);
        if (!string.IsNullOrWhiteSpace(delivery.ContactID))
        {
            bool completed=false;
            for(int attempt=0;attempt<8;attempt++)
            {
                var contact=await DbCRUD<DonorContactDb>.ReadConsistentAsync(delivery.ContactID,context,client);
                if(contact==null || contact.OrganizationID!=delivery.OrganizationID ||
                    !string.Equals(contact.Email?.Trim(),delivery.ContactEmail?.Trim(),StringComparison.OrdinalIgnoreCase) || !contact.EmailOptIn)
                {completed=true;break;}
                var changes=new Dictionary<string,object>{[nameof(contact.EmailOptIn)]=false,[nameof(contact.LastUpdateEmailOptin)]=timestamp};
                if(await DbCRUD<DonorContactDb>.TryPatchAsync(delivery.ContactID,delivery.OrganizationID,contact,changes,context,client))
                {completed=true;break;}
            }
            if(!completed)throw new InvalidOperationException("Unsubscribe contact projection conflicted; retry.");
        }
        string table=Environment.GetEnvironmentVariable("EMAIL_DELIVERY_EVENT_TABLE");
        if(string.IsNullOrWhiteSpace(table))throw new InvalidOperationException("Unsubscribe audit ledger is not configured.");
        try
        {
            await client.PutItemAsync(new PutItemRequest
            {
                TableName=table,ConditionExpression="attribute_not_exists(EventID)",Item=new()
                {
                    ["EventID"]=new(environment+"|unsubscribe|"+delivery.EmailDeliveryID),["EventType"]=new("Unsubscribe"),
                    ["OrganizationID"]=new(delivery.OrganizationID),["OrganizationKey"]=new(environment+"|"+delivery.OrganizationID),
                    ["Runway"]=new(environment),["RecipientEmail"]=new(EmailSendEligibilityService.Normalize(delivery.ContactEmail)),
                    ["RecipientKey"]=new(environment+"|"+EmailSendEligibilityService.Normalize(delivery.ContactEmail)),
                    ["SESMessageID"]=new(delivery.SESMessageID ?? ""),["EmailMessageID"]=new(delivery.EmailDeliveryID),
                    ["CampaignID"]=new(delivery.MarketingCampaignID ?? ""),["EventTimestampUtc"]=new(timestamp.ToUniversalTime().ToString("O")),
                    ["Source"]=new(source),["ProcessingStatus"]=new("complete"),
                    ["ExpiresAt"]=new(){N=DateTimeOffset.UtcNow.AddDays(90).ToUnixTimeSeconds().ToString()}
                }
            });
        }
        catch(ConditionalCheckFailedException){ /* Already audited; replay still repaired the contact projection. */ }
    }
}
