using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Videogames.Application.Services;
using Videogames.Domain.Entities;
using Videogames.Domain.Ports;
using Videogames.Infrastructure;
using Videogames.Infrastructure.Services;

namespace Videogames.Tests.Application;

public class InMemoryChatServiceTests
{
    [Fact]
    public void AddInfrastructure_RegistersChatService_WithoutDatabaseConnection()
    {
        var services = new ServiceCollection();
        services.AddInfrastructure(new ConfigurationBuilder().Build());

        using var provider = services.BuildServiceProvider();

        Assert.IsType<InMemoryChatService>(provider.GetRequiredService<IChatService>());
    }

    [Fact]
    public async Task InMemoryChatService_CreatesConversationSendsAndReadsMessages()
    {
        var buyerId = Guid.NewGuid();
        var sellerId = Guid.NewGuid();
        var gameId = Guid.NewGuid();
        var game = new Videogame
        {
            Id = gameId,
            SellerId = sellerId,
            EnglishName = "Example Game",
            UrlImg = "https://example.test/game.png"
        };
        var buyer = new User { Id = buyerId, FirstName = "Buyer", LastName = "One" };
        var seller = new User { Id = sellerId, FirstName = "Seller", LastName = "Two" };
        var games = new Mock<IVideogameRepository>();
        var users = new Mock<IUserRepository>();
        games.Setup(repository => repository.GetByIdAsync(gameId)).ReturnsAsync(game);
        users.Setup(repository => repository.GetByIdAsync(buyerId)).ReturnsAsync(buyer);
        users.Setup(repository => repository.GetByIdAsync(sellerId)).ReturnsAsync(seller);
        var service = new InMemoryChatService(games.Object, users.Object);

        var conversation = await service.StartConversationAsync(gameId, buyerId);
        var sameConversation = await service.StartConversationAsync(gameId, buyerId);
        var sent = await service.SendMessageAsync(conversation.Id, sellerId, "Hello buyer");
        await service.MarkAsReadAsync(conversation.Id, buyerId);
        var messages = await service.GetConversationMessagesAsync(conversation.Id, buyerId);
        var conversations = await service.GetMyConversationsAsync(buyerId);

        Assert.Equal(conversation.Id, sameConversation.Id);
        Assert.Equal("Buyer One", conversation.BuyerName);
        Assert.Equal("Seller Two", conversation.SellerName);
        var message = Assert.Single(messages);
        Assert.Equal(sent.Id, message.Id);
        Assert.True(message.IsRead);
        Assert.Equal(message, Assert.Single(conversations).LastMessage);
    }

    [Fact]
    public async Task InMemoryChatService_RejectsNonParticipant()
    {
        var buyerId = Guid.NewGuid();
        var sellerId = Guid.NewGuid();
        var gameId = Guid.NewGuid();
        var game = new Videogame { Id = gameId, SellerId = sellerId, EnglishName = "Example Game" };
        var games = new Mock<IVideogameRepository>();
        var users = new Mock<IUserRepository>();
        games.Setup(repository => repository.GetByIdAsync(gameId)).ReturnsAsync(game);
        var service = new InMemoryChatService(games.Object, users.Object);
        var conversation = await service.StartConversationAsync(gameId, buyerId);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => service.SendMessageAsync(conversation.Id, Guid.NewGuid(), "Not allowed"));
    }
}
