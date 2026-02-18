using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using FluentAssertions;
using SafeVault.Data;
using SafeVault.Models;
using SafeVault.Services;

namespace SafeVault.Tests.Services;

[TestFixture]
public class AuthServiceTests
{
    private ApplicationDbContext _context = null!;
    private AuthService _authService = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _authService = new AuthService(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    #region RegisterAsync Tests

    [Test]
    public async Task RegisterAsync_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";
        var role = "user";

        // Act
        var result = await _authService.RegisterAsync(username, email, password, role);

        // Assert
        result.Should().NotBeNull();
        result!.Email.Should().Be(email);
        result.Role.Should().Be(role);
        result.PasswordHash.Should().NotBeNullOrEmpty();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        user.Should().NotBeNull();
    }

    [Test]
    public async Task RegisterAsync_WithDefaultRole_ShouldCreateUserWithUserRole()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";

        // Act
        var result = await _authService.RegisterAsync(username, email, password);

        // Assert
        result.Should().NotBeNull();
        result!.Role.Should().Be("user");
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        user.Should().NotBeNull();
    }

    [Test]
    public async Task RegisterAsync_WithAdminRole_ShouldCreateAdminUser()
    {
        // Arrange
        var username = "adminuser";
        var email = "admin@example.com";
        var password = "AdminPass123!";
        var role = "admin";

        // Act
        var result = await _authService.RegisterAsync(username, email, password, role);

        // Assert
        result.Should().NotBeNull();
        result!.Role.Should().Be("admin");
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        user.Should().NotBeNull();
    }

    [Test]
    public async Task RegisterAsync_WithInvalidRole_ShouldDefaultToUserRole()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";
        var invalidRole = "superadmin";

        // Act
        var result = await _authService.RegisterAsync(username, email, password, invalidRole);

        // Assert
        result.Should().NotBeNull();
        result!.Role.Should().Be("user"); // Invalid role should default to "user"
    }

    [Test]
    public async Task RegisterAsync_WithDuplicateUsername_ShouldReturnFalse()
    {
        // Arrange
        var username = "testuser";
        var email1 = "test1@example.com";
        var email2 = "test2@example.com";
        var password = "Password123!";

        await _authService.RegisterAsync(username, email1, password);

        // Act
        var result = await _authService.RegisterAsync(username, email2, password);

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task RegisterAsync_WithDuplicateEmail_ShouldReturnFalse()
    {
        // Arrange
        var username1 = "testuser1";
        var username2 = "testuser2";
        var email = "test@example.com";
        var password = "Password123!";

        await _authService.RegisterAsync(username1, email, password);

        // Act
        var result = await _authService.RegisterAsync(username2, email, password);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region LoginAsync Tests

    [Test]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnUser()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";
        await _authService.RegisterAsync(username, email, password);

        // Act
        var user = await _authService.LoginAsync(username, password);

        // Assert
        user.Should().NotBeNull();
        user!.Username.Should().Be(username);
        user.Email.Should().Be(email);
    }

    [Test]
    public async Task LoginAsync_WithInvalidUsername_ShouldReturnNull()
    {
        // Arrange
        var username = "testuser";
        var password = "Password123!";

        // Act
        var user = await _authService.LoginAsync(username, password);

        // Assert
        user.Should().BeNull();
    }

    [Test]
    public async Task LoginAsync_WithInvalidPassword_ShouldReturnNull()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";
        var wrongPassword = "WrongPassword123!";
        await _authService.RegisterAsync(username, email, password);

        // Act
        var user = await _authService.LoginAsync(username, wrongPassword);

        // Assert
        user.Should().BeNull();
    }

    [Test]
    public async Task LoginAsync_ShouldReturnUserWithCorrectRole()
    {
        // Arrange
        var username = "adminuser";
        var email = "admin@example.com";
        var password = "AdminPass123!";
        await _authService.RegisterAsync(username, email, password, "admin");

        // Act
        var user = await _authService.LoginAsync(username, password);

        // Assert
        user.Should().NotBeNull();
        user!.Role.Should().Be("admin");
    }

    #endregion

    #region UserExistsAsync Tests

    [Test]
    public async Task UserExistsAsync_WithExistingUsername_ShouldReturnTrue()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";
        await _authService.RegisterAsync(username, email, password);

        // Act
        var exists = await _authService.UserExistsAsync(username);

        // Assert
        exists.Should().Be(true);
    }

    [Test]
    public async Task UserExistsAsync_WithNonExistingUsername_ShouldReturnFalse()
    {
        // Arrange
        var username = "nonexistentuser";

        // Act
        var exists = await _authService.UserExistsAsync(username);

        // Assert
        exists.Should().Be(false);
    }

    #endregion

    #region EmailExistsAsync Tests

    [Test]
    public async Task EmailExistsAsync_WithExistingEmail_ShouldReturnTrue()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";
        await _authService.RegisterAsync(username, email, password);

        // Act
        var exists = await _authService.EmailExistsAsync(email);

        // Assert
        exists.Should().Be(true);
    }

    [Test]
    public async Task EmailExistsAsync_WithNonExistingEmail_ShouldReturnFalse()
    {
        // Arrange
        var email = "nonexistent@example.com";

        // Act
        var exists = await _authService.EmailExistsAsync(email);

        // Assert
        exists.Should().Be(false);
    }

    #endregion

    #region Password Hashing Tests

    [Test]
    public async Task RegisterAsync_ShouldHashPassword()
    {
        // Arrange
        var username = "testuser";
        var email = "test@example.com";
        var password = "Password123!";

        // Act
        await _authService.RegisterAsync(username, email, password);

        // Assert
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        user.Should().NotBeNull();
        user!.PasswordHash.Should().NotBe(password);
        user.PasswordHash.Should().StartWith("$2");
    }

    [Test]
    public async Task RegisterAsync_ShouldCreateDifferentHashesForSamePassword()
    {
        // Arrange
        var password = "Password123!";
        await _authService.RegisterAsync("user1", "user1@example.com", password);
        await _authService.RegisterAsync("user2", "user2@example.com", password);

        // Act
        var user1 = await _context.Users.FirstOrDefaultAsync(u => u.Username == "user1");
        var user2 = await _context.Users.FirstOrDefaultAsync(u => u.Username == "user2");

        // Assert
        user1.Should().NotBeNull();
        user2.Should().NotBeNull();
        user1!.PasswordHash.Should().NotBe(user2!.PasswordHash);
    }

    #endregion
}
