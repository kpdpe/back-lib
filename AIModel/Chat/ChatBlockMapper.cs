using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScanPay.AI.Model;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ScanPay.AI.Model
{
    public static class ChatBlockMapper
    {
        public static List<ChatBlock> BuildPlainTextBlocks(string content)
        {
            return new List<ChatBlock>
            {
                new ChatBlock
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Type = "text",
                    Data = new JObject
                    {
                        ["text"] = content ?? ""
                    }
                }
            };
        }

        public static List<ChatBlock> ParseAssistantBlocks(
            string content)
        {
            if (string.IsNullOrWhiteSpace(
                    content))
            {
                return new List<ChatBlock>();
            }

            try
            {
                JToken token =
                    JToken.Parse(
                        content);

                if (token is JArray array)
                {
                    List<ChatBlock>? parsedBlocks =
                        array.ToObject<List<ChatBlock>>();

                    if (parsedBlocks != null &&
                        parsedBlocks.Count > 0)
                    {
                        return parsedBlocks;
                    }
                }
            }
            catch (JsonException)
            {
            }

            var blocks =
                TryParseJourneyResponse(
                    content);

            if (blocks.Count > 0)
            {
                return blocks;
            }

            blocks =
                TryParseToolJsonBlocks(
                    content);

            if (blocks.Count > 0)
            {
                return blocks;
            }

            return new List<ChatBlock>
    {
        CreateTextBlock(
            content)
    };
        }

        private static List<ChatBlock> TryParseToolJsonBlocks(
            string content)
        {
            try
            {
                var obj = JObject.Parse(content);

                var mode =
                    obj["mode"]?.ToString();

                if (!string.Equals(
                        mode,
                        "tool_json",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return new List<ChatBlock>();
                }

                var blocks =
                    new List<ChatBlock>();

                var assistantText =
                    obj["assistant_text"]?.ToString();

                if (!string.IsNullOrWhiteSpace(assistantText))
                {
                    blocks.Add(
                        CreateTextBlock(
                            assistantText));
                }

                var toolResults =
                    obj["tool_results"] as JArray;

                if (toolResults != null)
                {
                    foreach (var toolResult in toolResults)
                    {
                        if (toolResult is JObject tr)
                        {
                            blocks.Add(
                                MapToolResultTokenToBlock(
                                    tr));
                        }
                    }
                }
                return blocks;
            }
            catch
            {
                return new List<ChatBlock>();
            }
        }

        private static ChatBlock CreateTextBlock(
            string text)
        {
            return new ChatBlock
            {
                Id = Guid.NewGuid().ToString("N"),
                Type = "text",
                Data = JObject.FromObject(new
                {
                    text = text ?? ""
                }),
                Meta = null
            };
        }

        private static List<ChatBlock> TryParseToolMessage(
            string content)
        {
            try
            {
                var obj = JObject.Parse(content);

                var type =
                    obj["type"]?.ToString();

                if (string.Equals(type, "tool_call", StringComparison.OrdinalIgnoreCase))
                {
                    return new List<ChatBlock>
            {
                new ChatBlock
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Type = "tool_call",
                    Data = obj,
                    Meta = null
                }
            };
                }

                if (string.Equals(type, "tool_result", StringComparison.OrdinalIgnoreCase))
                {
                    return new List<ChatBlock>
            {
                new ChatBlock
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Type = "tool_result",
                    Data = obj,
                    Meta = null
                }
            };
                }

                return new List<ChatBlock>();
            }
            catch
            {
                return new List<ChatBlock>();
            }
        }

        private static List<ChatBlock> TryParseJourneyResponse(
            string content)
        {
            try
            {
                JourneyResponse? journeyResponse =
                    JsonConvert.DeserializeObject<JourneyResponse>(content);

                if (journeyResponse is not { ResultType: { Length: > 0 } resultType })
                {
                    return new List<ChatBlock>();
                }

                JToken result =
                    journeyResponse.Result is JToken token
                        ? token
                        : JToken.FromObject(journeyResponse.Result ?? new { }); return new List<ChatBlock>
        {
            new ChatBlock
            {
                Id = Guid.NewGuid().ToString("N"),
                Type = resultType,
                Data = JObject.FromObject(new
                {
                    message = journeyResponse.Message ?? "",
                    result
                }),
                Meta = JObject.FromObject(new
                {
                    journey_type = journeyResponse.JourneyType ?? "",
                    stage = journeyResponse.Stage ?? ""
                })
            }
        };
            }
            catch
            {
                return new List<ChatBlock>();
            }
        }
        public static ChatBlock MapToolResultTokenToBlock(JObject tr)
        {
            var tool = tr["tool"]?.Value<string>() ?? "";
            var ok = tr["ok"]?.Value<bool?>() ?? false;
            var output = tr["output"];
            var args = tr["arguments"];
            var error = tr["error"]?.Value<string>() ?? "";

            if (string.Equals(tool, "get_campaigns", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(tool, "get_campaigns_bystatus", StringComparison.OrdinalIgnoreCase))
                return BuildCollectionBlock("campaign_list", "Campaigns", tool, ok, output);

            if (string.Equals(tool, "get_stores", StringComparison.OrdinalIgnoreCase))
                return BuildCollectionBlock("store_list", "Stores", tool, ok, output);

            if (string.Equals(tool, "get_events", StringComparison.OrdinalIgnoreCase))
                return BuildCollectionBlock("event_list", "Events", tool, ok, output);

            if (string.Equals(tool, "get_raffles", StringComparison.OrdinalIgnoreCase))
                return BuildCollectionBlock("raffle_list", "Raffles", tool, ok, output);

            if (string.Equals(tool, "get_auctions", StringComparison.OrdinalIgnoreCase))
                return BuildCollectionBlock("auction_list", "Auctions", tool, ok, output);

            if (string.Equals(tool, "get_classes", StringComparison.OrdinalIgnoreCase))
                return BuildCollectionBlock("class_list", "Classes", tool, ok, output);

            return new ChatBlock
            {
                Id = Guid.NewGuid().ToString("N"),
                Type = "tool_result",
                Label = tool,
                Data = new JObject
                {
                    ["ok"] = ok,
                    ["arguments"] = args ?? JValue.CreateNull(),
                    ["output"] = output ?? JValue.CreateNull(),
                    ["error"] = error
                },
                Meta = new JObject
                {
                    ["source_tool"] = tool,
                    ["ok"] = ok
                }
            };
        }

        public static ChatBlock BuildCollectionBlock(
            string blockType,
            string label,
            string tool,
            bool ok,
            JToken? output)
        {
            var items = ExtractItemsArray(output);
            var query = ExtractString(output, "query", "Query");

            return new ChatBlock
            {
                Id = Guid.NewGuid().ToString("N"),
                Type = blockType,
                Label = label,
                Data = new JObject
                {
                    ["query"] = query,
                    ["count"] = items.Count,
                    ["items"] = items
                },
                Meta = new JObject
                {
                    ["source_tool"] = tool,
                    ["ok"] = ok
                }
            };
        }

        private static string ExtractString(JToken? token, params string[] names)
        {
            if (token is not JObject obj)
                return "";

            foreach (var name in names)
            {
                var value = obj[name]?.Value<string>();
                if (!string.IsNullOrWhiteSpace(value))
                    return value;
            }

            return "";
        }


        public static JArray ExtractItemsArray(JToken? token)
        {
            if (token == null || token.Type == JTokenType.Null)
                return new JArray();

            if (token is JArray arr)
                return arr;

            if (token is JObject obj)
            {
                if (obj["items"] is JArray items)
                    return items;

                if (obj["output"] is JArray outputArr)
                    return outputArr;

                if (obj["output"] is JObject outputObj &&
                    outputObj["items"] is JArray nestedItems)
                    return nestedItems;
            }

            return new JArray();
        }

        public static ChatBlock BuildErrorBlock(string text, string? details = null)
        {
            var data = new JObject
            {
                ["text"] = text ?? "Something went wrong."
            };

            if (!string.IsNullOrWhiteSpace(details))
                data["details"] = details;

            return new ChatBlock
            {
                Id = Guid.NewGuid().ToString("N"),
                Type = "error",
                Data = data
            };
        }

        private static List<ChatBlock> BuildJourneyBlocks(
            JourneyResponse journeyReply)
        {
            ArgumentNullException.ThrowIfNull(
                journeyReply);

            /*
             * Structured form response.
             */
            if (journeyReply.UI != null)
            {
                return new List<ChatBlock>
        {
            new ChatBlock
            {
                Id =
                    Guid.NewGuid().ToString("N"),

                Type =
                    "journey_form",

                Label =
                    DefaultValue.EMPTY_STRING,

                Data =
                    JObject.FromObject(
                        new
                        {
                            message =
                                journeyReply.Message,

                            status =
                                journeyReply.Status,

                            result_type =
                                journeyReply.ResultType,

                            journey_instance_id =
                                journeyReply.JourneyInstanceID,

                            conversation_id =
                                journeyReply.ConversationID,

                            organization_id =
                                journeyReply.OrganizationID,

                            account_id =
                                journeyReply.AccountID,

                            journey_type =
                                journeyReply.JourneyType,

                            stage =
                                journeyReply.Stage,

                            status_state =
                                journeyReply.StatusState,

                            parameters =
                                journeyReply.Parameters,

                            missing_parameters =
                                journeyReply.MissingParameters,

                            journey_completion_percent =
                                journeyReply
                                    .JourneyCompletionPercent,

                            ui =
                                journeyReply.UI
                        }),

                Meta =
                    null
            }
        };
            }

            /*
             * Normal text response.
             */
            return new List<ChatBlock>
            {
                new ChatBlock
                {
                    Id =
                        Guid.NewGuid().ToString("N"),

                    Type =
                        "text",

                    Label =
                        DefaultValue.EMPTY_STRING,

                    Data =
                        JObject.FromObject(
                            new
                            {
                                text =
                                    journeyReply.Message ??
                                    DefaultValue.EMPTY_STRING,

                                result_type =
                                    journeyReply.ResultType,

                                journey_type =
                                    journeyReply.JourneyType,

                                stage =
                                    journeyReply.Stage,

                                status_state =
                                    journeyReply.StatusState,

                                journey_completion_percent =
                                    journeyReply
                                        .JourneyCompletionPercent,

                                missing_parameters =
                                    journeyReply.MissingParameters,

                                parameters =
                                    journeyReply.Parameters
                            }),

                    Meta =
                        null
                }
            };
        }


        private static List<ChatBlock> BuildJourneyFormBlock(
            JourneyResponse journeyReply)
        {
            ArgumentNullException.ThrowIfNull(
                journeyReply);

            ArgumentNullException.ThrowIfNull(
                journeyReply.UI);

            return new List<ChatBlock>
            {
                new ChatBlock
                {
                    Id =
                        Guid.NewGuid().ToString("N"),

                    Type =
                        "journey_form",

                    Data =
                        JObject.FromObject(
                            new
                            {
                                message =
                                    journeyReply.Message,

                                status =
                                    journeyReply.Status,

                                journey_instance_id =
                                    journeyReply.JourneyInstanceID,

                                conversation_id =
                                    journeyReply.ConversationID,

                                journey_type =
                                    journeyReply.JourneyType,

                                stage =
                                    journeyReply.Stage,

                                status_state =
                                    journeyReply.StatusState,

                                parameters =
                                    journeyReply.Parameters,

                                missing_parameters =
                                    journeyReply.MissingParameters,

                                journey_completion_percent =
                                    journeyReply
                                        .JourneyCompletionPercent,

                                ui =
                                    journeyReply.UI
                            })
                }
            };
        }

        private static ChatBlock BuildJourneyDraftBlock(
            JourneyResponse journeyReply)
        {
            var blockType =
                !string.IsNullOrWhiteSpace(journeyReply.DraftType)
                    ? journeyReply.DraftType
                    : "journey_draft";

            return new ChatBlock
            {
                Id = Guid.NewGuid().ToString("N"),
                Type = blockType,
                Label = GetJourneyBlockLabel(blockType),

                Data = JObject.FromObject(new
                {
                    text = journeyReply.Message ?? "",
                    journey_type = journeyReply.JourneyType,
                    stage = journeyReply.Stage,
                    status_state = journeyReply.StatusState,
                    journey_completion_percent = journeyReply.JourneyCompletionPercent,
                    parameters = journeyReply.Parameters,
                    missing_parameters = journeyReply.MissingParameters,
                    draft = journeyReply.Draft,
                }),

                Meta = new JObject
                {
                    ["source"] = "journey",
                    ["journey_type"] = journeyReply.JourneyType ?? "",
                    ["stage"] = journeyReply.Stage ?? "",
                    ["block_type"] = blockType
                }
            };
        }

        private static List<JourneyAction> ExtractJourneyActions(
            object result)
        {
            if (result == null)
                return new List<JourneyAction>();

            var property =
                result.GetType().GetProperty("Actions");

            if (property == null)
                return new List<JourneyAction>();

            var value =
                property.GetValue(result);

            return value as List<JourneyAction>
                ?? new List<JourneyAction>();
        }

        private static ChatBlock BuildJourneyResultBlock(
            JourneyResponse journeyReply)
        {
            var blockType =
                !string.IsNullOrWhiteSpace(journeyReply.ResultType)
                    ? journeyReply.ResultType
                    : "journey_result";

            JObject? resultObject =
                journeyReply.Result != null
                    ? JObject.FromObject(journeyReply.Result)
                    : null;

            if (resultObject != null)
            {
                NormalizeResultActions(resultObject);
            }

            return new ChatBlock
            {
                Id = Guid.NewGuid().ToString("N"),
                Type = blockType,
                Label = GetJourneyBlockLabel(blockType),

                Data = JObject.FromObject(new
                {
                    text = journeyReply.Message ?? "",
                    journey_type = journeyReply.JourneyType,
                    stage = journeyReply.Stage,
                    status_state = journeyReply.StatusState,
                    journey_completion_percent = journeyReply.JourneyCompletionPercent,
                    parameters = journeyReply.Parameters,
                    result = resultObject
                }),

                Meta = new JObject
                {
                    ["source"] = "journey",
                    ["journey_type"] = journeyReply.JourneyType ?? "",
                    ["stage"] = journeyReply.Stage ?? "",
                    ["block_type"] = blockType
                }
            };
        }

        private static void NormalizeResultActions(
            JObject resultObject)
        {
            if (resultObject == null)
                return;

            JToken? actionsToken =
                resultObject["actions"];

            if (actionsToken == null ||
                actionsToken.Type != JTokenType.Array)
            {
                return;
            }

            JArray actions =
                (JArray)actionsToken;

            Dictionary<string, JObject> deduped =
                new Dictionary<string, JObject>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (JToken token in actions)
            {
                if (token is not JObject action)
                    continue;

                string actionType =
                    action["action_type"]?.ToString() ?? "";

                string label =
                    action["label"]?.ToString() ?? "";

                string key =
                    $"{actionType}|{label}";

                // Keep the richer/later payload.
                deduped[key] =
                    action;
            }

            resultObject["actions"] =
                new JArray(deduped.Values);
        }
        private static List<ChatBlock> BuildJourneyTextBlocks(
            JourneyResponse journeyReply)
        {
            return new List<ChatBlock>
    {
        new ChatBlock
        {
            Id = Guid.NewGuid().ToString("N"),
            Type = "text",
            Label = "Message",

            Data = JObject.FromObject(new
            {
                text = journeyReply.Message ?? "",
                journey_type = journeyReply.JourneyType,
                stage = journeyReply.Stage,
                status_state = journeyReply.StatusState,
                journey_completion_percent = journeyReply.JourneyCompletionPercent,
                parameters = journeyReply.Parameters,
                missing_parameters = journeyReply.MissingParameters,
            }),

            Meta = new JObject
            {
                ["source"] = "journey",
                ["journey_type"] = journeyReply.JourneyType ?? "",
                ["stage"] = journeyReply.Stage ?? ""
            }
        }
    };
        }

        private static string GetJourneyBlockLabel(
            string blockType)
        {
            return blockType switch
            {
                "campaign_draft_review" =>
                    "Campaign Draft",

                "campaign_publish_success" =>
                    "Campaign Published",

                "campaign_publish_failed" =>
                    "Campaign Publish Failed",

                "store_draft" =>
                    "Store Draft",

                "store_product_draft" =>
                    "Product Draft",

                "event_draft" =>
                    "Event Draft",

                "event_publish_success" =>
                    "Event Published",

                "event_publish_failed" =>
                    "Event Publish Failed",

                _ =>
                    "AI Journey"
            };
        }
    }
}