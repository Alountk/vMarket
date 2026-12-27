using Videogames.Application.DTOs;
using Videogames.Application.Services;
using Videogames.Domain.Ports;

namespace Videogames.Infrastructure.Services;

public sealed class InMemoryChatService : IChatService
{
    private readonly IVideogameRepository _videogames;
    private readonly IUserRepository _users;
    private readonly object _sync = new();
    private readonly Dictionary<Guid, ConversationState> _conversations = new();

    public InMemoryChatService(IVideogameRepository videogames, IUserRepository users)
    {
        _videogames = videogames;
        _users = users;
    }

    public async Task<ConversationDto> StartConversationAsync(Guid videogameId, Guid buyerId)
    {
        var game = await _videogames.GetByIdAsync(videogameId)
            ?? throw new Exception("Game not found");
        var buyer = await _users.GetByIdAsync(buyerId);
        var seller = await _users.GetByIdAsync(game.SellerId);

        lock (_sync)
        {
            var existing = _conversations.Values.FirstOrDefault(c =>
                c.VideogameId == videogameId && c.BuyerId == buyerId);
            if (existing is not null)
            {
                return ToDto(existing);
            }

            var conversation = new ConversationState(
                Guid.NewGuid(), buyerId, GetName(buyer), game.SellerId,
                GetName(seller), videogameId, game.EnglishName, game.UrlImg, DateTime.UtcNow);
            _conversations.Add(conversation.Id, conversation);
            return ToDto(conversation);
        }
    }

    public Task EnsureConversationParticipantAsync(Guid conversationId, Guid userId)
    {
        lock (_sync)
        {
            EnsureParticipant(conversationId, userId);
        }

        return Task.CompletedTask;
    }

    public Task<MessageDto> SendMessageAsync(Guid conversationId, Guid senderId, string text)
    {
        lock (_sync)
        {
            var conversation = EnsureParticipant(conversationId, senderId);
            var message = new MessageDto(
                Guid.NewGuid(), conversationId, senderId, text, DateTime.UtcNow, false);
            conversation.Messages.Add(message);
            return Task.FromResult(message);
        }
    }

    public Task<IEnumerable<ConversationDto>> GetMyConversationsAsync(Guid userId)
    {
        lock (_sync)
        {
            IEnumerable<ConversationDto> result = _conversations.Values
                .Where(c => c.BuyerId == userId || c.SellerId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(ToDto)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<IEnumerable<MessageDto>> GetConversationMessagesAsync(Guid conversationId, Guid userId)
    {
        lock (_sync)
        {
            var conversation = EnsureParticipant(conversationId, userId);
            IEnumerable<MessageDto> messages = conversation.Messages
                .OrderBy(m => m.CreatedAt)
                .ToList();
            return Task.FromResult(messages);
        }
    }

    public Task MarkAsReadAsync(Guid conversationId, Guid userId)
    {
        lock (_sync)
        {
            var conversation = EnsureParticipant(conversationId, userId);
            for (var index = 0; index < conversation.Messages.Count; index++)
            {
                var message = conversation.Messages[index];
                if (message.SenderId != userId && !message.IsRead)
                {
                    conversation.Messages[index] = message with { IsRead = true };
                }
            }
        }

        return Task.CompletedTask;
    }

    private ConversationState EnsureParticipant(Guid conversationId, Guid userId)
    {
        if (!_conversations.TryGetValue(conversationId, out var conversation)
            || (conversation.BuyerId != userId && conversation.SellerId != userId))
        {
            throw new UnauthorizedAccessException();
        }

        return conversation;
    }

    private static ConversationDto ToDto(ConversationState conversation)
    {
        var lastMessage = conversation.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();
        return new ConversationDto(
            conversation.Id,
            conversation.BuyerId,
            conversation.BuyerName,
            conversation.SellerId,
            conversation.SellerName,
            conversation.VideogameId,
            conversation.VideogameName,
            conversation.VideogameUrlImg,
            conversation.CreatedAt,
            lastMessage);
    }

    private static string GetName(Videogames.Domain.Entities.User? user) =>
        user is null ? string.Empty : $"{user.FirstName} {user.LastName}".Trim();

    private sealed class ConversationState(
        Guid id,
        Guid buyerId,
        string buyerName,
        Guid sellerId,
        string sellerName,
        Guid videogameId,
        string videogameName,
        string? videogameUrlImg,
        DateTime createdAt)
    {
        public Guid Id { get; } = id;
        public Guid BuyerId { get; } = buyerId;
        public string BuyerName { get; } = buyerName;
        public Guid SellerId { get; } = sellerId;
        public string SellerName { get; } = sellerName;
        public Guid VideogameId { get; } = videogameId;
        public string VideogameName { get; } = videogameName;
        public string? VideogameUrlImg { get; } = videogameUrlImg;
        public DateTime CreatedAt { get; } = createdAt;
        public List<MessageDto> Messages { get; } = new();
    }
}
