using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using SafeVault.Data;
using SafeVault.Models;

namespace SafeVault.Tests.Auth
{
    [TestFixture]
    public class IdentityAuthTests
    {
        private ServiceProvider _serviceProvider = null!;
        private IServiceScope _scope = null!;

        private UserManager<ApplicationUser> UserManager =>
            _scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        private RoleManager<IdentityRole> RoleManager =>
            _scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        private IAuthorizationService AuthorizationService =>
            _scope.ServiceProvider.GetRequiredService<IAuthorizationService>();

        [SetUp]
        public async Task SetUp()
        {
            var services = new ServiceCollection();

            var inMemorySettings = new Dictionary<string, string?>
            {
                { "Jwt:Issuer", "SafeVault" },
                { "Jwt:Audience", "SafeVaultClient" },
                { "Jwt:SigningKey", "test-signing-key-molto-lunga-per-i-test-1234567890" }
            };

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings!)
                .Build();

            services.AddSingleton(configuration);

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("SafeVault_Test_Identity"));

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();

            services.AddAuthorization(options =>
            {
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("Admin"));

                options.AddPolicy("UserOrAdmin", policy =>
                    policy.RequireRole("User", "Admin"));
            });

            services.AddLogging();

            _serviceProvider = services.BuildServiceProvider();
            _scope = _serviceProvider.CreateScope();

            var context = _scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.EnsureDeletedAsync();
            await context.Database.EnsureCreatedAsync();

            foreach (var role in new[] { "Admin", "User", "Guest" })
            {
                if (!await RoleManager.RoleExistsAsync(role))
                {
                    await RoleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _serviceProvider?.Dispose();
        }

        [Test]
        public async Task RegisterUser_CreatesUserWithUserRole()
        {
            // Arrange
            var user = new ApplicationUser
            {
                UserName = "testuser",
                Email = "testuser@example.com",
                EmailConfirmed = true
            };

            var password = "Password123!";

            // Act
            var result = await UserManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await UserManager.AddToRoleAsync(user, "User");
            }

            // Assert
            Assert.That(result.Succeeded, Is.True, "La creazione dell'utente deve andare a buon fine.");

            var createdUser = await UserManager.FindByNameAsync("testuser");
            Assert.That(createdUser, Is.Not.Null);

            var roles = await UserManager.GetRolesAsync(createdUser!);
            Assert.That(roles, Does.Contain("User"));
        }

        [Test]
        public async Task Login_WithCorrectCredentials_Succeeds()
        {
            // Arrange
            var user = new ApplicationUser
            {
                UserName = "loginuser",
                Email = "loginuser@example.com",
                EmailConfirmed = true
            };

            var password = "Password123!";
            await UserManager.CreateAsync(user, password);

            var valid = await UserManager.CheckPasswordAsync(user, password);

            // Assert
            Assert.That(valid, Is.True, "Il login con credenziali corrette deve avere successo.");
        }

        [Test]
        public async Task Login_WithWrongPassword_Fails()
        {
            // Arrange
            var user = new ApplicationUser
            {
                UserName = "wrongpassuser",
                Email = "wrongpassuser@example.com",
                EmailConfirmed = true
            };

            var password = "Password123!";
            await UserManager.CreateAsync(user, password);

            // Act
            var valid = await UserManager.CheckPasswordAsync(user, "WrongPassword!");

            // Assert
            Assert.That(valid, Is.False, "Il login con password errata non deve riuscire.");
        }

        [Test]
        public async Task AdminOnlyPolicy_Allows_AdminUser()
        {
            // Arrange
            var admin = new ApplicationUser
            {
                UserName = "admin",
                Email = "admin@example.com",
                EmailConfirmed = true
            };
            await UserManager.CreateAsync(admin, "Admin123!");
            await UserManager.AddToRoleAsync(admin, "Admin");

            var principal = await CreatePrincipalAsync(admin);

            // Act
            var result = await AuthorizationService.AuthorizeAsync(
                principal,
                resource: null,
                policyName: "AdminOnly");

            // Assert
            Assert.That(result.Succeeded, Is.True,
                "La policy AdminOnly deve consentire l'accesso ad Admin.");
        }

        [Test]
        public async Task AdminOnlyPolicy_Denies_StandardUser()
        {
            // Arrange
            var user = new ApplicationUser
            {
                UserName = "normaluser",
                Email = "normaluser@example.com",
                EmailConfirmed = true
            };
            await UserManager.CreateAsync(user, "Password123!");
            await UserManager.AddToRoleAsync(user, "User");

            var principal = await CreatePrincipalAsync(user);

            // Act
            var result = await AuthorizationService.AuthorizeAsync(
                principal,
                resource: null,
                policyName: "AdminOnly");

            // Assert
            Assert.That(result.Succeeded, Is.False,
                "La policy AdminOnly NON deve consentire l'accesso a User.");
        }

        private async Task<ClaimsPrincipal> CreatePrincipalAsync(ApplicationUser user)
        {
            var roles = await UserManager.GetRolesAsync(user);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName ?? string.Empty)
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var identity = new ClaimsIdentity(claims, "TestAuth");
            return new ClaimsPrincipal(identity);
        }
    }
}
