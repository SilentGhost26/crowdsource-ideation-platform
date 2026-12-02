using System;
using System.Collections.Generic;
using System.Security.Claims;
using API.Application.Constants;
using API.Application.services.Impl;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace Test.application.services.impl;

public class CurrentUserServiceTests
{
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly CurrentUserService _sut;

    public CurrentUserServiceTests()
    {
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _sut = new CurrentUserService(_httpContextAccessorMock.Object);
    }

    private void SetupAuthenticatedUser(string userId, params string[] roles)
    {
        var claims = new List<Claim>
        {
            new Claim("id", userId)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim("roles", role));
        }

        var identity = new ClaimsIdentity(claims, authenticationType: "Bearer");
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext
        {
            User = claimsPrincipal
        };

        _httpContextAccessorMock
            .Setup(x => x.HttpContext)
            .Returns(httpContext);
    }

    private void SetupAnonymousUser()
    {
        var identity = new ClaimsIdentity();
        var claimsPrincipal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext
        {
            User = claimsPrincipal
        };

        _httpContextAccessorMock
            .Setup(x => x.HttpContext)
            .Returns(httpContext);
    }

    [Fact]
    public void UserId_WhenUserIsAuthenticated_ReturnsUserIdFromClaims()
    {
        var expectedUserId = "123";
        SetupAuthenticatedUser(expectedUserId);

        var result = _sut.UserId;

        Assert.Equal(expectedUserId, result);
    }

    [Fact]
    public void UserId_WhenUserIsAnonymous_ReturnsNull()
    {
        SetupAnonymousUser();

        var result = _sut.UserId;

        Assert.Null(result);
    }

    [Fact]
    public void UserId_WhenHttpContextIsNull_ReturnsNull()
    {
        _httpContextAccessorMock
            .Setup(x => x.HttpContext)
            .Returns((HttpContext?)null);

        var result = _sut.UserId;

        Assert.Null(result);
    }


    [Fact]
    public void IsAdmin_WhenUserHasAdminRole_ReturnsTrue()
    {
        SetupAuthenticatedUser("123", Roles.User, Roles.Admin);

        var result = _sut.IsAdmin;

        Assert.True(result);
    }

    [Fact]
    public void IsAdmin_WhenUserDoesNotHaveAdminRole_ReturnsFalse()
    {
        SetupAuthenticatedUser("123", Roles.User, Roles.Auditor);

        var result = _sut.IsAdmin;

        Assert.False(result);
    }

    [Fact]
    public void IsAdmin_WhenUserIsAnonymous_ReturnsFalse()
    {
        SetupAnonymousUser();

        var result = _sut.IsAdmin;

        Assert.False(result);
    }
}