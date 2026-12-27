using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Videogames.Application.Services;
using System.Security.Claims;

namespace Videogames.Infrastructure.RealTime;

[Authorize]
public class ChatHub : Hub
{
    private readonly IChatService _chatService;

    public ChatHub(IChatService chatService)
    {
        _chatService = chatService;
    }

    public async Task JoinConversation(string conversationId)
    {
        if (!Guid.TryParse(conversationId, out var parsedConversationId))
        {
            throw new HubException("Invalid conversation ID");
        }

        var userId = GetAuthenticatedUserId();
        try
        {
            await _chatService.EnsureConversationParticipantAsync(parsedConversationId, userId);
        }
        catch (UnauthorizedAccessException)
        {
            throw new HubException("You are not a participant in this conversation");
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, parsedConversationId.ToString().ToLowerInvariant());
    }

    public async Task LeaveConversation(string conversationId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId);
    }

    public async Task SendMessage(Guid conversationId, string text)
    {
        var userId = GetAuthenticatedUserId();

        var messageDto = await _chatService.SendMessageAsync(conversationId, userId, text);
        
        // Broadcast to the conversation group
        await Clients.Group(conversationId.ToString().ToLower()).SendAsync("ReceiveMessage", messageDto);
        
        // Optionally notify conversation list update for participants
        // This could be achieved by sending to users directly if we tracked connections by userId
    }

    private Guid GetAuthenticatedUserId()
    {
        var userIdString = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdString, out var userId))
        {
            throw new HubException("User not authenticated");
        }

        return userId;
    }
}
