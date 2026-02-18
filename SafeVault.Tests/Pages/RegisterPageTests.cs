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
public class RegisterPageTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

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
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Test]
    public async Task RegisterPage_Get_ShouldReturnSuccess()
    {
        // Act
        var response = await _client.GetAsync("/Register");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Register");
        content.Should().Contain("Username");
        content.Should().Contain("Email");
        content.Should().Contain("Password");
    }

    [Test]
    public async Task RegisterPage_PostWithValidData_ShouldRedirectToLogin()
    {
        // Arrange
        var registerData = new Dictionary<string, string>
        {
            { "Username", "newuser" },
            { "Email", "newuser@example.com" },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        var response = await _client.PostAsync("/Register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Be("/Login");
    }

    [Test]
    public async Task RegisterPage_PostWithValidData_ShouldCreateUserInDatabase()
    {
        // Arrange
        var username = "newuser";
        var email = "newuser@example.com";
        var registerData = new Dictionary<string, string>
        {
            { "Username", username },
            { "Email", email },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        await _client.PostAsync("/Register", content);

        // Assert
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
        user.Should().NotBeNull();
        user!.Email.Should().Be(email);
        user.Role.Should().Be("user");
    }

    [Test]
    public async Task RegisterPage_PostWithDuplicateUsername_ShouldReturnError()
    {
        // Arrange
        var username = "existinguser";
        var registerData1 = new Dictionary<string, string>
        {
            { "Username", username },
            { "Email", "user1@example.com" },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        var registerData2 = new Dictionary<string, string>
        {
            { "Username", username },
            { "Email", "user2@example.com" },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        
        await _client.PostAsync("/Register", new FormUrlEncodedContent(registerData1));

        // Act
        var response = await _client.PostAsync("/Register", new FormUrlEncodedContent(registerData2));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Username already exists");
    }

    [Test]
    public async Task RegisterPage_PostWithDuplicateEmail_ShouldReturnError()
    {
        // Arrange
        var email = "duplicate@example.com";
        var registerData1 = new Dictionary<string, string>
        {
            { "Username", "user1" },
            { "Email", email },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        var registerData2 = new Dictionary<string, string>
        {
            { "Username", "user2" },
            { "Email", email },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        
        await _client.PostAsync("/Register", new FormUrlEncodedContent(registerData1));

        // Act
        var response = await _client.PostAsync("/Register", new FormUrlEncodedContent(registerData2));

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Email already exists");
    }

    [Test]
    public async Task RegisterPage_PostWithMismatchedPasswords_ShouldReturnError()
    {
        // Arrange
        var registerData = new Dictionary<string, string>
        {
            { "Username", "newuser" },
            { "Email", "newuser@example.com" },
            { "Password", "Password123!" },
            { "ConfirmPassword", "DifferentPassword123!" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        var response = await _client.PostAsync("/Register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Passwords do not match");
    }

    [Test]
    public async Task RegisterPage_PostWithEmptyUsername_ShouldReturnError()
    {
        // Arrange
        var registerData = new Dictionary<string, string>
        {
            { "Username", "" },
            { "Email", "newuser@example.com" },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        var response = await _client.PostAsync("/Register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Username is required");
    }

    [Test]
    public async Task RegisterPage_PostWithInvalidEmail_ShouldReturnError()
    {
        // Arrange
        var registerData = new Dictionary<string, string>
        {
            { "Username", "newuser" },
            { "Email", "invalidemail" },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        var response = await _client.PostAsync("/Register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("valid email");
    }

    [Test]
    public async Task RegisterPage_PostWithShortPassword_ShouldReturnError()
    {
        // Arrange
        var registerData = new Dictionary<string, string>
        {
            { "Username", "newuser" },
            { "Email", "newuser@example.com" },
            { "Password", "Pass1!" },
            { "ConfirmPassword", "Pass1!" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        var response = await _client.PostAsync("/Register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("at least");
    }

    [Test]
    public async Task RegisterPage_PostWithEmptyEmail_ShouldReturnError()
    {
        // Arrange
        var registerData = new Dictionary<string, string>
        {
            { "Username", "newuser" },
            { "Email", "" },
            { "Password", "Password123!" },
            { "ConfirmPassword", "Password123!" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        var response = await _client.PostAsync("/Register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Email is required");
    }

    [Test]
    public async Task RegisterPage_PostWithEmptyPassword_ShouldReturnError()
    {
        // Arrange
        var registerData = new Dictionary<string, string>
        {
            { "Username", "newuser" },
            { "Email", "newuser@example.com" },
            { "Password", "" },
            { "ConfirmPassword", "" }
        };
        var content = new FormUrlEncodedContent(registerData);

        // Act
        var response = await _client.PostAsync("/Register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Password is required");
    }
}
