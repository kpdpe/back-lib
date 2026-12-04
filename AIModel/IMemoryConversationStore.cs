using ScanPay.AI.Model;
using ScanPay.DataModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public sealed class InMemoryConversationStore : IConversationStore
{
    private readonly Dictionary<string, ConversationDb> _conversations = new();
    private readonly Dictionary<string, List<ConversationMessage>> _messages = new();
    private readonly Dictionary<string, List<ConversationToolCall>> _toolCalls = new();

    private readonly TimeSpan _ttl = TimeSpan.FromDays(30);

    // ---------------------------
    // Get
    // ---------------------------
    public Task<ConversationState> GetAsync(string conversationId)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
            throw new ArgumentNullException(nameof(conversationId));

        var convo = GetOrCreate(conversationId, chatType: "web");

        return Task.FromResult(new ConversationState
        {
            Summary = convo.Summary ?? "",
            RecentMessages = convo.RecentMessages ?? new List<ChatMessage>()
        });
    }

    // ---------------------------
    // Save (state cache blob)
    // ---------------------------
    public Task SaveAsync(string conversationId, ConversationState state, string chatType)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
            throw new ArgumentNullException(nameof(conversationId));

        var convo = GetOrCreate(conversationId, chatType);

        convo.RecentMessages = state.RecentMessages ?? new List<ChatMessage>();
        convo.Summary = state.Summary ?? "";
        convo.ChatType = chatType;
        convo.LastUpdate = DateTime.UtcNow;
        convo.TtlEpochSeconds = DateTimeOffset.UtcNow.Add(_ttl).ToUnixTimeSeconds();

        if (string.IsNullOrWhiteSpace(convo.Title))
        {
            var firstUser = convo.RecentMessages
                .FirstOrDefault(m => m.Role.Equals("user", StringComparison.OrdinalIgnoreCase));

            if (firstUser != null && !string.IsNullOrWhiteSpace(firstUser.Content))
                convo.Title = MakeTitle(firstUser.Content, 60);
        }

        _conversations[conversationId] = convo;

        return Task.CompletedTask;
    }

    // ---------------------------
    // Append Message (timeline)
    // ---------------------------
    public Task AppendMessageAsync(string conversationId, ConversationMessage msg, string chatType)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
            throw new ArgumentNullException(nameof(conversationId));

        var convo = GetOrCreate(conversationId, chatType);

        if (!_messages.TryGetValue(conversationId, out var list))
        {
            list = new List<ConversationMessage>();
            _messages[conversationId] = list;
        }

        msg.CreateDateUtc = msg.CreateDateUtc == default ? DateTime.UtcNow : msg.CreateDateUtc;
        list.Add(msg);

        // Keep prompt window in sync
        convo.RecentMessages ??= new List<ChatMessage>();
        convo.RecentMessages.Add(new ChatMessage(msg.Role, msg.Content));

        TrimRecent(convo, 12);

        convo.LastUpdate = DateTime.UtcNow;
        convo.TtlEpochSeconds = DateTimeOffset.UtcNow.Add(_ttl).ToUnixTimeSeconds();

        if (string.IsNullOrWhiteSpace(convo.Title) &&
            msg.Role.Equals("user", StringComparison.OrdinalIgnoreCase))
        {
            convo.Title = MakeTitle(msg.Content, 60);
        }

        return Task.CompletedTask;
    }

    // ---------------------------
    // Append Tool Call (timeline)
    // ---------------------------
    public Task AppendToolCallAsync(string conversationId, ConversationToolCall tool, string chatType)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
            throw new ArgumentNullException(nameof(conversationId));

        var convo = GetOrCreate(conversationId, chatType);

        if (!_toolCalls.TryGetValue(conversationId, out var list))
        {
            list = new List<ConversationToolCall>();
            _toolCalls[conversationId] = list;
        }

        tool.CreateDateUtc = tool.CreateDateUtc == default ? DateTime.UtcNow : tool.CreateDateUtc;
        list.Add(tool);

        convo.LastUpdate = DateTime.UtcNow;
        convo.TtlEpochSeconds = DateTimeOffset.UtcNow.Add(_ttl).ToUnixTimeSeconds();

        return Task.CompletedTask;
    }

    // ---------------------------
    // Touch Conversation (header update)
    // ---------------------------
    public Task TouchConversationAsync(
        string conversationId,
        DateTime lastMessageUtc,
        int messageDelta,
        string? summary,
        string chatType)
    {
        if (string.IsNullOrWhiteSpace(conversationId))
            throw new ArgumentNullException(nameof(conversationId));

        var convo = GetOrCreate(conversationId, chatType);

        if (!string.IsNullOrWhiteSpace(summary))
            convo.Summary = summary;

        convo.LastUpdate = lastMessageUtc == default
            ? DateTime.UtcNow
            : lastMessageUtc;

        convo.ChatType = chatType;
        convo.TtlEpochSeconds = DateTimeOffset.UtcNow.Add(_ttl).ToUnixTimeSeconds();

        return Task.CompletedTask;
    }

    // ---------------------------
    // Helpers
    // ---------------------------
    private ConversationDb GetOrCreate(string conversationId, string chatType)
    {
        if (_conversations.TryGetValue(conversationId, out var convo))
            return convo;

        var now = DateTime.UtcNow;

        convo = new ConversationDb
        {
            ConversationID = conversationId,
            CreateDate = now,
            LastUpdate = now,
            ChatType = chatType,
            Summary = "",
            RecentMessages = new List<ChatMessage>(),
            TtlEpochSeconds = DateTimeOffset.UtcNow.Add(_ttl).ToUnixTimeSeconds()
        };

        _conversations[conversationId] = convo;
        return convo;
    }

    private static void TrimRecent(ConversationDb convo, int maxRecent)
    {
        if (convo.RecentMessages == null) return;
        if (convo.RecentMessages.Count <= maxRecent) return;

        convo.RecentMessages = convo.RecentMessages
            .Skip(convo.RecentMessages.Count - maxRecent)
            .ToList();
    }

    private static string MakeTitle(string text, int maxLen)
    {
        var t = (text ?? "").Trim();
        if (t.Length <= maxLen) return t;

        var cut = t.Substring(0, maxLen);
        var lastSpace = cut.LastIndexOf(' ');
        if (lastSpace >= 20) cut = cut.Substring(0, lastSpace);

        return cut + "…";
    }

    Task IConversationStore.TouchConversationAsync(string organizationId, string conversationId, DateTime lastMessageUtc, int messageDelta, string summary, string chatType)
    {
        throw new NotImplementedException();
    }
}
