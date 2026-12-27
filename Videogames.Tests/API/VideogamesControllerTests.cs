using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Videogames.API.Controllers;
using Videogames.Application.DTOs;
using Videogames.Application.Services;
using Videogames.Domain.Enums;
using Videogames.Domain.ValueObjects;

namespace Videogames.Tests.API;

public class VideogamesControllerTests
{
    private readonly Mock<IVideogameService> _serviceMock;
    private readonly VideogamesController _controller;

    public VideogamesControllerTests()
    {
        _serviceMock = new Mock<IVideogameService>();
        var loggerMock = new Mock<ILogger<VideogamesController>>();
        _controller = new VideogamesController(_serviceMock.Object, loggerMock.Object);
    }

    [Fact]
    public async Task GetMyItems_ShouldReturnUnauthorized_WhenUserClaimIsMissing()
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity())
            }
        };

        var result = await _controller.GetMyItems();

        Assert.IsType<UnauthorizedResult>(result);
        _serviceMock.Verify(
            s => s.GetBySellerIdAsync(It.IsAny<Guid>(), It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetMyItems_ShouldReturnPagedItems_WhenUserIsAuthenticated()
    {
        var sellerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        SetAuthenticatedUser(sellerId);

        var dto = new VideogameDto(
            Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            "Test Game",
            new List<LocalizedName>(),
            string.Empty,
            string.Empty,
            "Switch",
            new List<string>(),
            new List<string>(),
            GameState.Released,
            DateTime.UtcNow,
            "1.0",
            "desc",
            string.Empty,
            8.5m,
            50m,
            45m,
            40m,
            9m,
            1,
            new List<GameContent>());

        var paged = new PagedResultDto<VideogameDto>(new[] { dto }, 1, 1, 20, false);

        _serviceMock
            .Setup(s => s.GetBySellerIdAsync(sellerId, 1, 20))
            .ReturnsAsync(paged);

        var result = await _controller.GetMyItems(page: 1, pageSize: 20);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<PagedResultDto<VideogameDto>>(ok.Value);
        Assert.Single(payload.Items);
        Assert.Equal(1, payload.TotalCount);

        _serviceMock.Verify(s => s.GetBySellerIdAsync(sellerId, 1, 20), Times.Once);
    }

    [Fact]
    public async Task Update_ShouldPassAuthenticatedSellerIdToService()
    {
        var sellerId = Guid.NewGuid();
        var videogameId = Guid.NewGuid();
        SetAuthenticatedUser(sellerId);
        _serviceMock.Setup(service => service.UpdateAsync(videogameId, sellerId, It.IsAny<UpdateVideogameDto>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Update(videogameId, CreateUpdateDto());

        Assert.IsType<NoContentResult>(result);
        _serviceMock.Verify(service => service.UpdateAsync(videogameId, sellerId, It.IsAny<UpdateVideogameDto>()), Times.Once);
    }

    [Fact]
    public async Task Delete_ShouldReturnForbid_WhenServiceRejectsSellerOwnership()
    {
        var sellerId = Guid.NewGuid();
        var videogameId = Guid.NewGuid();
        SetAuthenticatedUser(sellerId);
        _serviceMock.Setup(service => service.DeleteAsync(videogameId, sellerId))
            .ThrowsAsync(new UnauthorizedAccessException());

        var result = await _controller.Delete(videogameId);

        Assert.IsType<ForbidResult>(result);
    }

    private static UpdateVideogameDto CreateUpdateDto() => new(
        "Game",
        new List<LocalizedName>(),
        string.Empty,
        string.Empty,
        "Switch",
        new List<string>(),
        new List<string>(),
        GameState.Released,
        DateTime.UtcNow.Date,
        "1.0",
        "Description",
        string.Empty,
        8,
        50,
        45,
        0,
        80,
        0,
        new List<GameContent>());

    private void SetAuthenticatedUser(Guid userId)
    {
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) },
                    authenticationType: "TestAuth"))
            }
        };
    }
}
