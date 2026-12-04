using Newtonsoft.Json.Linq;
using ScanPay.AI.Model;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;

namespace ScanPay.AI.Model
{
    public static class WebSearchBlockMapper
    {
        public static List<ChatBlock> BuildBlocksFromToolResult(JObject tr)
        {
            var tool = tr["tool"]?.Value<string>() ?? "";
            var ok = tr["ok"]?.Value<bool?>() ?? false;
            var output = tr["output"];
            var error = tr["error"]?.Value<string>() ?? "";

            if (!ok)
            {
                return new List<ChatBlock>
                {
                    ChatBlockMapper.BuildErrorBlock($"Web tool failed: {tool}", error)
                };
            }

            if (string.Equals(tool, "search_web", StringComparison.OrdinalIgnoreCase))
            {
                return new List<ChatBlock>
                {
                    new ChatBlock
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        Type = "web_search_results",
                        Label = "Web Results",
                        Data = new JObject
                        {
                            ["query"] = output?["query"] ?? "",
                            ["count"] = output?["count"] ?? 0,
                            ["items"] = output?["items"] ?? new JArray()
                        },
                        Meta = new JObject
                        {
                            ["source_tool"] = tool,
                            ["ok"] = ok
                        }
                    }
                };
            }

            if (string.Equals(tool, "fetch_pages", StringComparison.OrdinalIgnoreCase))
            {
                return new List<ChatBlock>
                {
                    new ChatBlock
                    {
                        Id = Guid.NewGuid().ToString("N"),
                        Type = "web_page_extracts",
                        Label = "Fetched Pages",
                        Data = new JObject
                        {
                            ["items"] = output?["items"] ?? new JArray()
                        },
                        Meta = new JObject
                        {
                            ["source_tool"] = tool,
                            ["ok"] = ok
                        }
                    }
                };
            }

            return new List<ChatBlock>
            {
                new ChatBlock
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Type = "tool_result",
                    Label = tool,
                    Data = tr
                }
            };
        }
    }
}