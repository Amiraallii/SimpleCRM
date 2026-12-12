# Step 5 – Authentication & Authorization (ASP.NET Core Identity)

You are working on an existing ASP.NET Core 10 MVC CRM application named **SimpleCRM**.

Your task is to implement Step 5: Authentication and Authorization, following the existing project structure and architecture. Do not recreate the solution or unnecessarily modify existing code.

## 1. Existing Architecture

The solution uses a 3-Tier architecture:

- SimpleCRM.Web: ASP.NET Core MVC, Controllers, Razor Views, ViewModels, Program.cs.
- SimpleCRM.Application: DTOs, Interfaces, Services, Business Logic.
- SimpleCRM.Infrastructure: EF Core, SQL Server, Identity, Entities, Repositories.

Target framework: .NET 10.

Entity Framework Core version: 10.0.15.

Database: SQL Server.

Solution file: SimpleCRM.slnx.

The existing database is already created and initial migrations have been successfully applied.

## 2. Existing User Entity

We already have the following entity:

Location:
SimpleCRM.Infrastructure/Persistence/Entities/ApplicationUser.cs

It inherits from:

IdentityUser

Additional properties:

- FullName
- IsActive
- CreatedAt
- CreatedRequests
- Comments

The ApplicationDbContext already inherits from:

IdentityDbContext<ApplicationUser>

Do not create another User entity or another DbContext.

## 3. Authentication Requirements

Implement authentication using ASP.NET Core Identity with cookie-based authentication.

Features:

- Login using Username and Password.
- Logout.
- Secure password hashing using ASP.NET Core Identity.
- Authentication cookie configuration.
- Login validation.
- Redirect authenticated users to the appropriate dashboard.
- Prevent inactive users from logging in.
- Prevent anonymous users from accessing protected pages.

Use SignInManager<ApplicationUser> and UserManager<ApplicationUser>.

Do not implement custom password hashing or store plain-text passwords.

## 4. Authorization and Roles

Implement two roles:

- Admin
- Employee

Use ASP.NET Core Identity role management.

Requirements:

- Admin can access the administrative dashboard.
- Employee can access the employee dashboard.
- Anonymous users must be redirected to Login.
- Employees must not access Admin-only endpoints.
- Use [Authorize] and [Authorize(Roles = "Admin")] appropriately.

## 5. Initial Admin Account Seeding

Implement a safe and idempotent mechanism for creating the initial administrator account.

Requirements:

- Create Admin and Employee roles if they don't exist.
- Create the initial Admin account if it doesn't exist.
- Assign the Admin role to the initial administrator.
- Do not create duplicate roles or accounts.
- Set IsActive = true.

Security requirements:

- Never hardcode administrator passwords in source code.
- Read initial administrator credentials from configuration or environment variables.
- Prefer .NET User Secrets for local development.
- Validate that required credentials exist before creating the administrator.
- Do not print passwords in application logs.

The seeding mechanism should execute during application startup using a proper DI scope.

## 6. Login Implementation

Create the following:

SimpleCRM.Web/
  Controllers/
    AccountController.cs

  ViewModels/
    Account/
      LoginViewModel.cs

  Views/
    Account/
      Login.cshtml

LoginViewModel should contain:

- Username
- Password
- RememberMe

Use DataAnnotations for validation.

AccountController should implement:

GET /Account/Login
POST /Account/Login
POST /Account/Logout

Requirements:

- Use SignInManager for authentication.
- Validate ModelState.
- Use POST for logout.
- Use anti-forgery protection.
- Support ReturnUrl safely using Url.IsLocalUrl to prevent open redirect vulnerabilities.
- Display appropriate validation messages.
- Do not expose whether a particular username exists.
- Reject inactive accounts before signing them in.
- Use TempData or ModelState appropriately for user feedback.

## 7. Dashboard Implementation

Create:

Controllers/
  DashboardController.cs

Views/
  Dashboard/
    Admin.cshtml
    Employee.cshtml

Implement:

GET /Dashboard

This endpoint should redirect users according to their assigned roles.

Admin dashboard:
- Welcome message.
- Logged-in administrator's full name.
- Basic navigation links.

Employee dashboard:
- Welcome message.
- Logged-in employee's full name.
- Basic navigation links.

Protect each dashboard action using role-based authorization.

## 8. Identity Configuration

Configure Identity in Program.cs.

Use:

- AddIdentity<ApplicationUser, IdentityRole>()
- AddEntityFrameworkStores<ApplicationDbContext>()
- AddDefaultTokenProviders()
- Cookie authentication configuration.

Configure:

- LoginPath
- AccessDeniedPath
- Cookie expiration
- SlidingExpiration
- Appropriate password requirements
- Lockout settings

Ensure authentication and authorization middleware are registered in the correct order:

app.UseAuthentication();
app.UseAuthorization();

Do not omit UseAuthentication().

## 9. User Deactivation Considerations

For this stage, inactive users must not be allowed to log in.

Also consider implementing cookie validation so that an already authenticated user whose IsActive property becomes false cannot continue using an existing authentication cookie indefinitely.

Avoid querying the database on every request unnecessarily. If using SecurityStamp validation, explain its limitations regarding immediate deactivation and choose a reasonable validation interval.

Full admin user activation/deactivation management will be implemented in Step 6.

## 10. UI Requirements

Use the existing Bootstrap setup provided by the ASP.NET Core MVC template.

Create a clean, minimal login page.

Requirements:

- Responsive layout.
- Username field.
- Password field.
- Remember Me checkbox.
- Login button.
- Validation summary.
- Bootstrap styling.

Update the existing shared layout to display:

- Application name: SimpleCRM.
- Dashboard navigation.
- Logged-in user's name.
- Logout button.

Do not redesign the entire application yet. Full UI optimization belongs to Step 11.

## 11. Architectural Requirements

Maintain the existing 3-Tier architecture.

- Do not put database queries inside MVC controllers.
- Do not expose EF Core entities directly to Razor Views.
- Use ApplicationUser through ASP.NET Core Identity.
- Keep authentication-specific ViewModels in the Web project.
- Register services through dependency injection.
- Avoid unnecessary abstractions and overengineering.

The existing IUserService interface may be used where appropriate, but do not implement full admin user management in this stage. That belongs to Step 6.

Do not break the existing customer, request, or comment implementations.

## 12. Testing and Verification

After implementation:

1. Restore NuGet packages.
2. Build the entire solution.
3. Fix all compilation errors.
4. Verify Identity configuration.
5. Verify role seeding.
6. Verify administrator login.
7. Verify employee login.
8. Verify inactive-user login rejection.
9. Verify anonymous users cannot access dashboards.
10. Verify employees cannot access Admin dashboards.
11. Verify logout invalidates the authentication session.
12. Verify invalid ReturnUrl values cannot redirect users to external websites.

Use existing migrations and database tables. Do not create unnecessary migrations unless the schema actually changes.

## 13. Final Deliverables

When finished, provide:

1. List of all created files.
2. List of modified files.
3. Complete implementation details.
4. Any required configuration changes.
5. Instructions for configuring User Secrets.
6. Initial Admin account setup instructions.
7. Commands to run the application.
8. Manual testing instructions.
9. Any remaining limitations or TODOs.

Important:

Before modifying anything, inspect the existing solution and understand its current implementation.

Do not blindly overwrite existing files.

Implement this stage completely, carefully, and incrementally.

The final solution must compile successfully using .NET 10 and EF Core 10.0.15.

Only implement Step 5. Do not start Step 6 or later stages.