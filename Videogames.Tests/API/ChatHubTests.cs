using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Moq;
using Videogames.Application.Services;
using Videogames.Infrastructure.RealTime;

namespace Videogames.Tests.API;

public class ChatHubTests
{
    [Fact]
    public async Task JoinConversation_ShouldNotJoinGroup_WhenUserIsNotParticipant()
    {
        var userId = Guid.NewGuid();
        var conversationId = Guid.NewGuid();
        var chatService = new Mock<IChatService>();
        chatService.Setup(service => service.EnsureConversationParticipantAsync(conversationId, userId))
            .ThrowsAsync(new UnauthorizedAccessException());

        var callerContext = new Mock<HubCallerContext>();
        callerContext.SetupGet(context => context.ConnectionId).Returns("connection-id");
        callerContext.SetupGet(context => context.User).Returns(new ClaimsPrincipal(new ClaimsIdentity(
            new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) },
            authenticationType: "TestAuth")));

        var groups = new Mock<IGroupManager>();
        var hub = new ChatHub(chatService.Object)
        {
            Context = callerContext.Object,
            Groups = groups.Object
        };

        await Assert.ThrowsAsync<HubException>(() => hub.JoinConversation(conversationId.ToString()));

        groups.Verify(
            manager => manager.AddToGroupAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
