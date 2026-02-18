using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using FluentAssertions;
using SafeVault.Data;
using SafeVault.Services;
using System.Net;

namespace SafeVault.Tests.Authorization;

[TestFixture]
public class RBACTests
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;
    private HttpClient _authenticatedClient = null!;
    private HttpClient _adminClient = null!;
    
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

        _authenticatedClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        _adminClient = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });

        SeedTestUsersAndAuthenticate().Wait();
    }

    private async Task SeedTestUsersAndAuthenticate()
    {
        using var scope = _factory.Services.CreateScope();
        var authService = scope.ServiceProvider.GetRequiredService<AuthService>();

        await authService.RegisterAsync(TestUsername, "test@example.com", TestPassword, "user");
        await authService.RegisterAsync(AdminUsername, "admin@example.com", AdminPassword, "admin");

        // Authenticate regular user
        var userLoginData = new Dictionary<string, string>
        {
            { "Username", TestUsername },
            { "Password", TestPassword }
        };
        await _authenticatedClient.PostAsync("/Login", new FormUrlEncodedContent(userLoginData));

        // Authenticate admin user
        var adminLoginData = new Dictionary<string, string>
        {
            { "Username", AdminUsername },
            { "Password", AdminPassword }
        };
        await _adminClient.PostAsync("/Login", new FormUrlEncodedContent(adminLoginData));
    }

    [TearDown]
    public void TearDown()
    {
        _client.Dispose();
        _authenticatedClient.Dispose();
        _adminClient.Dispose();
        _factory.Dispose();
    }

    #region Public Endpoints Tests

    [Test]
    [TestCase("/")]
    [TestCase("/Index")]
    [TestCase("/Privacy")]
    [TestCase("/Login")]
    [TestCase("/Register")]
    public async Task PublicEndpoints_WithoutAuthentication_ShouldReturnSuccess(string endpoint)
    {
        // Act
        var response = await _client.GetAsync(endpoint);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region Protected Endpoints Tests

    [Test]
    public async Task WebForm_WithoutAuthentication_ShouldRedirectToLogin()
    {
        // Act
        var response = await _client.GetAsync("/WebForm");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Contain("/Login");
    }

    [Test]
    public async Task WebForm_WithAuthentication_ShouldReturnSuccess()
    {
        // Act
        var response = await _authenticatedClient.GetAsync("/WebForm");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    #endregion

    #region Admin Endpoints - Dashboard Tests

    [Test]
    public async Task AdminDashboard_WithoutAuthentication_ShouldRedirectToLogin()
    {
        // Act
        var response = await _client.GetAsync("/Admin/Dashboard");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Contain("/Login");
    }

    [Test]
    public async Task AdminDashboard_WithRegularUser_ShouldReturnForbidden()
    {
        // Act
        var response = await _authenticatedClient.GetAsync("/Admin/Dashboard");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Test]
    public async Task AdminDashboard_WithAdminUser_ShouldReturnSuccess()
    {
        // Act
        var response = await _adminClient.GetAsync("/Admin/Dashboard");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Dashboard");
    }

    #endregion

    #region Admin Endpoints - Users Tests

    [Test]
    public async Task AdminUsers_WithoutAuthentication_ShouldRedirectToLogin()
    {
        // Act
        var response = await _client.GetAsync("/Admin/Users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Contain("/Login");
    }

    [Test]
    public async Task AdminUsers_WithRegularUser_ShouldReturnForbidden()
    {
        // Act
        var response = await _authenticatedClient.GetAsync("/Admin/Users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Test]
    public async Task AdminUsers_WithAdminUser_ShouldReturnSuccess()
    {
        // Act
        var response = await _adminClient.GetAsync("/Admin/Users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("User Management");
    }

    #endregion

    #region Admin Endpoints - Settings Tests

    [Test]
    public async Task AdminSettings_WithoutAuthentication_ShouldRedirectToLogin()
    {
        // Act
        var response = await _client.GetAsync("/Admin/Settings");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Contain("/Login");
    }

    [Test]
    public async Task AdminSettings_WithRegularUser_ShouldReturnForbidden()
    {
        // Act
        var response = await _authenticatedClient.GetAsync("/Admin/Settings");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Test]
    public async Task AdminSettings_WithAdminUser_ShouldReturnSuccess()
    {
        // Act
        var response = await _adminClient.GetAsync("/Admin/Settings");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Settings");
    }

    #endregion

    #region Role-Based Access Summary Tests

    [Test]
    public async Task AllAdminEndpoints_WithRegularUser_ShouldBeForbidden()
    {
        // Arrange
        var adminEndpoints = new[]
        {
            "/Admin/Dashboard",
            "/Admin/Users",
            "/Admin/Settings"
        };

        // Act & Assert
        foreach (var endpoint in adminEndpoints)
        {
            var response = await _authenticatedClient.GetAsync(endpoint);
            response.StatusCode.Should().Be(HttpStatusCode.Forbidden, 
                $"Endpoint {endpoint} should be forbidden for regular users");
        }
    }

    [Test]
    public async Task AllAdminEndpoints_WithAdminUser_ShouldBeAccessible()
    {
        // Arrange
        var adminEndpoints = new[]
        {
            "/Admin/Dashboard",
            "/Admin/Users",
            "/Admin/Settings"
        };

        // Act & Assert
        foreach (var endpoint in adminEndpoints)
        {
            var response = await _adminClient.GetAsync(endpoint);
            response.StatusCode.Should().Be(HttpStatusCode.OK, 
                $"Endpoint {endpoint} should be accessible for admin users");
        }
    }

    [Test]
    public async Task AllPublicEndpoints_WithAnyRole_ShouldBeAccessible()
    {
        // Arrange
        var publicEndpoints = new[]
        {
            "/",
            "/Index",
            "/Privacy",
            "/Login",
            "/Register"
        };

        var clients = new[] { _client, _authenticatedClient, _adminClient };

        // Act & Assert
        foreach (var client in clients)
        {
            foreach (var endpoint in publicEndpoints)
            {
                var response = await client.GetAsync(endpoint);
                response.StatusCode.Should().Be(HttpStatusCode.OK, 
                    $"Endpoint {endpoint} should be publicly accessible");
            }
        }
    }

    #endregion

    #region Access Denied Page Tests

    [Test]
    public async Task AccessDenied_ShouldBeAccessibleToAuthenticatedUsers()
    {
        // Act
        var response = await _authenticatedClient.GetAsync("/AccessDenied");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Access Denied");
    }

    #endregion

    #region Logout Tests

    [Test]
    public async Task Logout_AuthenticatedUser_ShouldClearCookiesAndRedirectToIndex()
    {
        // Act
        var response = await _authenticatedClient.PostAsync("/Logout", null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Be("/");
    }

    [Test]
    public async Task ProtectedEndpoint_AfterLogout_ShouldRedirectToLogin()
    {
        // Arrange - First logout
        await _authenticatedClient.PostAsync("/Logout", null);

        // Act - Try to access protected endpoint
        var response = await _authenticatedClient.GetAsync("/WebForm");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Redirect);
        response.Headers.Location?.ToString().Should().Contain("/Login");
    }

    #endregion
}
