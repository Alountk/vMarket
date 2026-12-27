using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Videogames.API.Controllers;
using Videogames.Application.DTOs;
using Videogames.Application.Services;

namespace Videogames.Tests.API;

public class UsersControllerTests
{
    private static readonly Guid AuthenticatedUserId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private readonly Mock<IUserService> _serviceMock = new();
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _controller = new UsersController(_serviceMock.Object, Mock.Of<ILogger<UsersController>>());
        SetAuthenticatedUser(AuthenticatedUserId);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenRequestingAnotherUser()
    {
        var result = await _controller.GetById(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result.Result);
        _serviceMock.Verify(service => service.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetByEmail_ShouldReturnNotFound_WhenEmailBelongsToAnotherUser()
    {
        var otherUser = CreateUserDto(Guid.NewGuid());
        _serviceMock.Setup(service => service.GetByEmailAsync("other@example.com"))
            .ReturnsAsync(otherUser);

        var result = await _controller.GetByEmail("other@example.com");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenRequestingAnotherUser()
    {
        var result = await _controller.Update(Guid.NewGuid(), new UpdateUserDto(null, null, null, null, null, null, null, null));

        Assert.IsType<NotFoundResult>(result.Result);
        _serviceMock.Verify(service => service.UpdateAsync(It.IsAny<Guid>(), It.IsAny<UpdateUserDto>()), Times.Never);
    }

    [Fact]
    public async Task Delete_ShouldReturnNotFound_WhenRequestingAnotherUser()
    {
        var result = await _controller.Delete(Guid.NewGuid());

        Assert.IsType<NotFoundResult>(result);
        _serviceMock.Verify(service => service.DeleteAsync(It.IsAny<Guid>()), Times.Never);
    }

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

    private static UserDto CreateUserDto(Guid id) => new(
        id,
        "Other",
        "User",
        "other@example.com",
        "Address",
        "City",
        "Country",
        "Phone",
        true,
        DateTime.UtcNow,
        DateTime.UtcNow);
}
