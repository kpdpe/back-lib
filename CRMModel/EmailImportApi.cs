using Amazon.Lambda.Core;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.CRM.Model;

public sealed class EmailImportCommand
{
    [JsonProperty("request_id")] public string RequestId { get; set; } = "";
    [JsonProperty("job_id")] public string JobId { get; set; } = "";
    [JsonProperty("action")] public string Action { get; set; } = "preview";
    [JsonProperty("input")] public EmailImportInput Input { get; set; }
    [JsonProperty("session_id")] public string SessionId { get; set; } = "";
    [JsonProperty("html")] public string Html { get; set; } = "";
    [JsonProperty("template_id")] public string TemplateId { get; set; } = "";
}

public static class EmailImportApi
{
    public static async Task<object> ExecuteAsync(string organization, EmailImportCommand command, ILambdaContext context, string actor = "authorized-crm-service")
    {
        // Deployment must install restricted S3 policies and session lifecycle before enabling imports.
        if (command.Action is not ("original" or "cancel" or "status" or "cancel-job") && Environment.GetEnvironmentVariable("EMAIL_IMPORT_ENABLED") != "true")
            throw ResponseStatusFactory.BadRequest("HTML importing is not enabled in this environment yet.");
        try
        {
            if (command.Action == "status") return await EmailImportJobs.StatusAsync(organization, command.JobId, context);
            if (command.Action == "cancel-job") { await EmailImportJobs.CancelAsync(organization, command.JobId, context); return new { canceled = true }; }
            using var store = new EmailImportStore(organization, context, actor);
            await store.RequireRateSlotAsync(command.Action);
            if (command.Action == "original")
            {
                if (!string.IsNullOrEmpty(command.SessionId))
                    return new { original_html = (await store.ReadSessionAsync(command.SessionId)).OriginalHtml };
                var template = await CRMOperation.GetEmailTemplateAsync(organization, command.TemplateId, context, false);
                if (template == null || template.OrganizationID != organization)
                    throw new ArgumentException("The original HTML is unavailable to this organization.");
                return new { original_html = await store.ReadOriginalAsync(template.ImportSnapshotKey) };
            }
            if (command.Action == "cancel")
            {
                await store.CancelAsync(command.SessionId);
                return new { canceled = true };
            }
            if (command.Action == "convert")
            {
                var bundle = await store.ReadSessionAsync(command.SessionId);
                var conversion = EmailHtmlConversion.Convert(command.Html);
                bundle.Html = conversion.Html;
                return new { session_id = command.SessionId, editor_json = EmailDocumentRenderer.Serialize(conversion.Document),
                    template_html = bundle.PreviewHtml(), warnings = conversion.Warnings,
                    converted_blocks = conversion.ConvertedBlocks, preserved_html_blocks = conversion.PreservedHtmlBlocks };
            }
            if (command.Action != "preview") throw new ArgumentException("Unsupported import operation.");
            return await EmailImportJobs.StartAsync(organization, actor, command, context);
        }
        catch (UnauthorizedAccessException)
        {
            throw ResponseStatusFactory.Forbidden("This import is not available to the authorized organization.");
        }
        catch (Amazon.S3.AmazonS3Exception error) when (error.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw ResponseStatusFactory.BadRequest("The import session is unavailable or has expired.");
        }
        catch (Exception error) when (error is ArgumentException or InvalidDataException or HttpRequestException or TaskCanceledException)
        {
            throw ResponseStatusFactory.BadRequest(error is ArgumentException ? error.Message :
                "We couldn't import this design. Check the file or public HTTPS URL and try again.");
        }
    }
}
