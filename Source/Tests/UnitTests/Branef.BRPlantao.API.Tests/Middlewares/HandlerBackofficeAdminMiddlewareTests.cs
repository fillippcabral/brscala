using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.API.Middlewares;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Branef.BRPlantao.API.Tests.Middlewares;

public class HandlerBackofficeAdminMiddlewareTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly HandlerBackofficeAdminMiddleware _middleware;

    private const string AuthenticatorId = "test-authenticator-id-123";

    public HandlerBackofficeAdminMiddlewareTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _middleware = new HandlerBackofficeAdminMiddleware(_userRepositoryMock.Object);
    }

    #region Métodos não-escrita (GET, DELETE)

    [Theory]
    [InlineData("GET")]
    [InlineData("DELETE")]
    public async Task InvokeAsync_WhenMethodIsNotWriteMethod_ShouldCallNextWithoutValidation(string httpMethod)
    {
        // Arrange
        var context = CreateHttpContext(httpMethod, "/v1/users");
        ConfigureKeycloakHelper(context, authorizationHeader: null);
        var nextCalled = false;
        RequestDelegate next = _ => { nextCalled = true; return Task.CompletedTask; };

        // Act
        await _middleware.InvokeAsync(context, next);

        // Assert
        nextCalled.Should().BeTrue();
        _userRepositoryMock.Verify(r => r.GetUserByAutenticatorId(It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region Rotas de autenticação

    [Theory]
    [InlineData("POST", "/v1/auth/backoffice/login")]
    [InlineData("PUT", "/v1/auth/backoffice/change-password")]
    [InlineData("PATCH", "/v1/auth/backoffice/forgot-password")]
    public async Task InvokeAsync_WhenRouteIsAuthRoute_ShouldCallNextWithoutValidation(string httpMethod, string path)
    {
        // Arrange
        var context = CreateHttpContext(httpMethod, path);
        ConfigureKeycloakHelper(context, authorizationHeader: null);
        var nextCalled = false;
        RequestDelegate next = _ => { nextCalled = true; return Task.CompletedTask; };

        // Act
        await _middleware.InvokeAsync(context, next);

        // Assert
        nextCalled.Should().BeTrue();
        _userRepositoryMock.Verify(r => r.GetUserByAutenticatorId(It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region Requisições sem token

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    public async Task InvokeAsync_WhenWriteMethodAndNoToken_ShouldThrowAcessDenniedException(string httpMethod)
    {
        // Arrange
        var context = CreateHttpContext(httpMethod, "/v1/users");
        ConfigureKeycloakHelper(context, authorizationHeader: null);
        RequestDelegate next = _ => Task.CompletedTask;

        // Act
        var act = async () => await _middleware.InvokeAsync(context, next);

        // Assert
        await act.Should().ThrowAsync<AcessDenniedException>();
        _userRepositoryMock.Verify(r => r.GetUserByAutenticatorId(It.IsAny<string>()), Times.Never);
    }

    #endregion

    #region Usuário backoffice admin

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    public async Task InvokeAsync_WhenBackofficeUserIsAdmin_ShouldCallNext(string httpMethod)
    {
        // Arrange
        var adminUser = new UserBackoffice(true, "Admin", "admin@test.com", UserTypeEnum.BackOffice, null, AuthenticatorId);
        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(AuthenticatorId))
            .ReturnsAsync(adminUser);

        var context = CreateHttpContext(httpMethod, "/v1/users");
        ConfigureKeycloakHelper(context, CreateBearerToken(AuthenticatorId));
        var nextCalled = false;
        RequestDelegate next = _ => { nextCalled = true; return Task.CompletedTask; };

        // Act
        await _middleware.InvokeAsync(context, next);

        // Assert
        nextCalled.Should().BeTrue();
        _userRepositoryMock.Verify(r => r.GetUserByAutenticatorId(AuthenticatorId), Times.Once);
    }

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    public async Task InvokeAsync_WhenBackofficeUserIsNotAdmin_ShouldThrowAcessDenniedException(string httpMethod)
    {
        // Arrange
        var nonAdminUser = new UserBackoffice(false, "User", "user@test.com", UserTypeEnum.BackOffice, null, AuthenticatorId);
        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(AuthenticatorId))
            .ReturnsAsync(nonAdminUser);

        var context = CreateHttpContext(httpMethod, "/v1/users");
        ConfigureKeycloakHelper(context, CreateBearerToken(AuthenticatorId));
        RequestDelegate next = _ => Task.CompletedTask;

        // Act
        var act = async () => await _middleware.InvokeAsync(context, next);

        // Assert
        await act.Should().ThrowAsync<AcessDenniedException>();
        _userRepositoryMock.Verify(r => r.GetUserByAutenticatorId(AuthenticatorId), Times.Once);
    }

    #endregion

    #region Usuários não-backoffice (médico, instituição)

    [Theory]
    [InlineData("POST")]
    [InlineData("PUT")]
    [InlineData("PATCH")]
    public async Task InvokeAsync_WhenUserIsDoctor_ShouldCallNextWithoutAdminCheck(string httpMethod)
    {
        // Arrange
        var doctorUser = new UserDoctor();
        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(AuthenticatorId))
            .ReturnsAsync(doctorUser);

        var context = CreateHttpContext(httpMethod, "/v1/users");
        ConfigureKeycloakHelper(context, CreateBearerToken(AuthenticatorId));
        var nextCalled = false;
        RequestDelegate next = _ => { nextCalled = true; return Task.CompletedTask; };

        // Act
        await _middleware.InvokeAsync(context, next);

        // Assert
        nextCalled.Should().BeTrue();
    }

    #endregion

    #region Helpers

    private static DefaultHttpContext CreateHttpContext(string httpMethod, string path)
    {
        var context = new DefaultHttpContext();
        context.Request.Method = httpMethod;
        context.Request.Path = path;
        return context;
    }

    private static void ConfigureKeycloakHelper(DefaultHttpContext context, string? authorizationHeader)
    {
        if (authorizationHeader is not null)
            context.Request.Headers["Authorization"] = authorizationHeader;

        var accessorMock = new Mock<IHttpContextAccessor>();
        accessorMock.Setup(x => x.HttpContext).Returns(context);
        KeycloakJwtHelper.Configure(accessorMock.Object);
    }

    private static string CreateBearerToken(string sub)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = new JwtSecurityToken(claims: new[] { new Claim("sub", sub) });
        return "Bearer " + handler.WriteToken(token);
    }

    #endregion
}