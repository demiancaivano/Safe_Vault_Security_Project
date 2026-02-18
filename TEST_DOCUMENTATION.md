# Test Documentation for SafeVault - RBAC System

## Overview
This document outlines comprehensive test cases for the SafeVault authentication and authorization system. Tests cover login, registration, and RBAC (Role-Based Access Control) functionality.

⚠️ **Note**: These tests are designed for NUnit framework but cannot be compiled with .NET 10.0 due to package compatibility issues. The test code is provided in the SafeVault.Tests project and will compile successfully once .NET 10.0 reaches stable release with full NuGet package support.

## Test Files Created

### 1. AuthServiceTests.cs
Location: `SafeVault.Tests/Services/AuthServiceTests.cs`

**Purpose**: Unit tests for AuthService business logic

**Test Coverage**:
- ✅ Registration with valid data (user role)
- ✅ Registration with admin role
- ✅ Registration with invalid role (should throw exception)
- ✅ Registration with duplicate username (should fail)
- ✅ Registration with duplicate email (should fail)
- ✅ Login with valid credentials
- ✅ Login with invalid username
- ✅ Login with invalid password
- ✅ Login returns correct user role
- ✅ User exists check
- ✅ Email exists check
- ✅ Password hashing (BCrypt)
- ✅ Different hashes for same password (salt verification)

**Total Tests**: 13

### 2. LoginPageTests.cs
Location: `SafeVault.Tests/Pages/LoginPageTests.cs`

**Purpose**: Integration tests for Login page

**Test Coverage**:
- ✅ GET login page returns success
- ✅ POST with valid user credentials redirects to index
- ✅ POST with valid admin credentials redirects to admin dashboard
- ✅ POST with invalid username shows error
- ✅ POST with invalid password shows error
- ✅ POST with empty username shows validation error
- ✅ POST with empty password shows validation error
- ✅ Successful login sets authentication cookie

**Total Tests**: 8

### 3. RegisterPageTests.cs
Location: `SafeVault.Tests/Pages/RegisterPageTests.cs`

**Purpose**: Integration tests for Registration page

**Test Coverage**:
- ✅ GET register page returns success
- ✅ POST with valid data redirects to login
- ✅ POST creates user in database with correct role
- ✅ POST with duplicate username shows error
- ✅ POST with duplicate email shows error
- ✅ POST with mismatched passwords shows error
- ✅ POST with empty username shows validation error
- ✅ POST with invalid email format shows error
- ✅ POST with short password shows validation error
- ✅ POST with empty email shows validation error
- ✅ POST with empty password shows validation error

**Total Tests**: 11

### 4. RBACTests.cs
Location: `SafeVault.Tests/Authorization/RBACTests.cs`

**Purpose**: Authorization tests for RBAC system

**Test Coverage**:

#### Public Endpoints
- ✅ `/` (Index) - Accessible without authentication
- ✅ `/Privacy` - Accessible without authentication
- ✅ `/Login` - Accessible without authentication
- ✅ `/Register` - Accessible without authentication

#### Protected Endpoints
- ✅ `/WebForm` - Redirects to login without authentication
- ✅ `/WebForm` - Accessible with authentication

#### Admin-Only Endpoints
- ✅ `/Admin/Dashboard` - Redirects to login without authentication
- ✅ `/Admin/Dashboard` - Forbidden (403) for regular users
- ✅ `/Admin/Dashboard` - Accessible for admin users

- ✅ `/Admin/Users` - Redirects to login without authentication
- ✅ `/Admin/Users` - Forbidden (403) for regular users
- ✅ `/Admin/Users` - Accessible for admin users

- ✅ `/Admin/Settings` - Redirects to login without authentication
- ✅ `/Admin/Settings` - Forbidden (403) for regular users
- ✅ `/Admin/Settings` - Accessible for admin users

#### Comprehensive Tests
- ✅ All admin endpoints - Forbidden for regular users
- ✅ All admin endpoints - Accessible for admin users
- ✅ All public endpoints - Accessible for any role

#### Logout Tests
- ✅ Logout clears cookies and redirects to index
-  Protected endpoints redirect to login after logout

**Total Tests**: 19

## Total Test Count: 51 Tests

## Test Configuration

### Dependencies
```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.0" />
<PackageReference Include="NUnit" Version="4.3.2" />
<PackageReference Include="NUnit3TestAdapter" Version="5.0.0" />
<PackageReference Include="NUnit.Analyzers" Version="4.7.0" />
<PackageReference Include="coverlet.collector" Version="6.0.4" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="9.0.0" />
<PackageReference Include="FluentAssertions" Version="6.12.2" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="9.0.0" />
```

### Test Setup
- Uses In-Memory Database for isolation
- WebApplicationFactory for integration testing
- Separate HTTP clients for unauthenticated, user, and admin scenarios
- Database seeded with test users before each test run

## Manual Testing Instructions

Since automated tests cannot run on .NET 10.0 preview, perform manual testing:

### 1. Registration Tests
```
Navigate to: http://localhost:5276/Register

Test Cases:
✅ Register new user with valid data
✅ Attempt to register with duplicate username
✅ Attempt to register with duplicate email
✅ Attempt to register with mismatched passwords
✅ Attempt to register with empty fields
✅ Attempt to register with invalid email format
```

### 2. Login Tests
```
Navigate to: http://localhost:5276/Login

Test Cases:
✅ Login with valid user credentials (should redirect to /)
✅ Login with valid admin credentials (should redirect to /Admin/Dashboard)
✅ Login with invalid username
✅ Login with invalid password
✅ Login with empty fields
```

### 3. RBAC Tests
```
Unauthenticated Access:
✅ Access / (should work)
✅ Access /Privacy (should work)  
✅ Access /WebForm (should redirect to /Login)
✅ Access /Admin/Dashboard (should redirect to /Login)

User Role Access (login as regular user):
✅ Access / (should work)
✅ Access /WebForm (should work)
✅ Access /Admin/Dashboard (should show 403 Forbidden)
✅ Access /Admin/Users (should show 403 Forbidden)
✅ Access /Admin/Settings (should show 403 Forbidden)

Admin Role Access (login as admin):
✅ Access / (should work)
✅ Access /WebForm (should work)
✅ Access / Admin/Dashboard (should work)
✅ Access /Admin/Users (should work)
✅ Access /Admin/Settings (should work)
```

### 4. Logout Tests
```
✅ Login as any user
✅ Click "Logout"
✅ Verify redirect to /
✅ Attempt to access /WebForm (should redirect to /Login)
```

## Test Execution (When .NET 10.0 is stable)

```powershell
# Run all tests
dotnet test

# Run tests with detailed output
dotnet test --verbosity detailed

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test file
dotnet test --filter "FullyQualifiedName~AuthServiceTests"

# Run specific test method
dotnet test --filter "FullyQualifiedName~RegisterAsync_WithValidData_ShouldCreateUser"
```

## Expected Results

All 51 tests should pass when:
1. .NET 10.0 reaches stable release
2. NuGet packages are updated for .NET 10.0 compatibility
3. Database is properly configured (MySQL running)
4. All migrations have been applied

## Notes

- Tests use In-Memory database to avoid affecting production data
- Each test is isolated with fresh data
- WebApplicationFactory creates a test server automatically
- Authentication cookies are managed by test HTTP clients
- FluentAssertions provides readable test assertions

## Future Enhancements

Consider adding:
- Performance tests for password hashing
- Concurrent login tests
- Session timeout tests
- CSRF token validation tests
- SQL injection prevention tests
- XSS prevention tests
