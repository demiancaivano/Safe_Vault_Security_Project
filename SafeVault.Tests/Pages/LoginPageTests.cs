using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using FluentAssertions;
using SafeVault.Data;
using SafeVault.Services;
using System.Net;

namespace SafeVault.Tests.Pages;

[TestFixture]
public class LoginPageTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private const string TestUsername = "testuser";
    private const string TestPassword = "Password123!";
    private const string AdminUsername = "adminuser";
    private const string AdminPassword = "AdminPass123!";

    [SetUp]
    public void Setup()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    var descriptor = services.SingleOrDefault(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

                    if (descriptor != null)
                    {
                        services.Remove(descriptor);
                    }

                    services.AddDbContext<ApplicationDbContext>(options =>
                    {
                        options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid());
                    });
                });
            });

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        SeedTestUsers().Wait();
    }

    private async Task SeedTestUsers()
    {
        using var scope = _factory.Services.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<AuthService>();

        await authService.RegisterAsync(TestUsername, "test@example.com", TestPassword, "user");
        await authService.RegisterAsync(AdminUsername, "admin@example.com", AdminPassword, "admin");
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task LoginPage_Get_ShouldReturnSuccess()
    {
        // Act
        var response = await _client.GetAsync("/Login");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Login");
        content.Should().Contain("Username");
        content.Should().Contain("Password");
    }

    [Test]
    public async Task LoginPage_PostWithValidUserCredentials_ShouldRedirectToIndex()
    {
        // Arrange
        var loginData = new Dictionary<string, string>
        {
            { "Username", TestUsername },
            { "Password", TestPassword }
        };
        var content = new FormUrlEncodedContent(loginData);

        // Act
        var response = await _client.PostAsync("/Login", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Be("/");
    }

    [Test]
    public async Task LoginPage_PostWithValidAdminCredentials_ShouldRedirectToAdminDashboard()
    {
        // Arrange
        var loginData = new Dictionary<string, string>
        {
            { "Username", AdminUsername },
            { "Password", AdminPassword }
        };
        var content = new FormUrlEncodedContent(loginData);

        // Act
        var response = await _client.PostAsync("/Login", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Be("/Admin/Dashboard");
    }

    [Test]
    public async Task LoginPage_PostWithInvalidUsername_ShouldReturnError()
    {
        // Arrange
        var loginData = new Dictionary<string, string>
        {
            { "Username", "nonexistentuser" },
            { "Password", TestPassword }
        };
        var content = new FormUrlEncodedContent(loginData);

        // Act
        var response = await _client.PostAsync("/Login", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Invalid username or password");
    }

    [Test]
    public async Task LoginPage_PostWithInvalidPassword_ShouldReturnError()
    {
        // Arrange
        var loginData = new Dictionary<string, string>
        {
            { "Username", TestUsername },
            { "Password", "WrongPassword123!" }
        };
        var content = new FormUrlEncodedContent(loginData);

        // Act
        var response = await _client.PostAsync("/Login", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Invalid username or password");
    }

    [Test]
    public async Task LoginPage_PostWithEmptyUsername_ShouldReturnError()
    {
        // Arrange
        var loginData = new Dictionary<string, string>
        {
            { "Username", "" },
            { "Password", TestPassword }
        };
        var content = new FormUrlEncodedContent(loginData);

        // Act
        var response = await _client.PostAsync("/Login", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Username is required");
    }

    [Test]
    public async Task LoginPage_PostWithEmptyPassword_ShouldReturnError()
    {
        // Arrange
        var loginData = new Dictionary<string, string>
        {
            { "Username", TestUsername },
            { "Password", "" }
        };
        var content = new FormUrlEncodedContent(loginData);

        // Act
        var response = await _client.PostAsync("/Login", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Password is required");
    }

    [Test]
    public async Task LoginPage_PostSuccessful_ShouldSetAuthenticationCookie()
    {
        // Arrange
        var loginData = new Dictionary<string, string>
        {
            { "Username", TestUsername },
            { "Password", TestPassword }
        };
        var content = new FormUrlEncodedContent(loginData);

        // Act
        var response = await _client.PostAsync("/Login", content);

        // Assert
        response.Headers.Should().ContainKey("Set-Cookie");
        var cookies = response.Headers.GetValues("Set-Cookie");
        cookies.Should().Contain(c => c.Contains(".AspNetCore.Cookies"));
    }
}
