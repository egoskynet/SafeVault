// using Microsoft.Data.Sqlite;
// using Microsoft.Extensions.Configuration;
// using NUnit.Framework;
// using SafeVault.Data;
// using SafeVault.Models;
// using System.Collections.Generic;
// using System.IO;
// using System.Threading.Tasks;

// namespace SafeVault.Tests.Security
// {
//     [TestFixture]
//     public class SqlInjectionTests
//     {
//         private string _testDbPath = null!;
//         private string _connectionString = null!;
//         private IConfiguration _configuration = null!;

//         [OneTimeSetUp]
//         public async Task OneTimeSetUp()
//         {
//             _testDbPath = Path.Combine(TestContext.CurrentContext.WorkDirectory, "SafeVault_Test.db");

//             if (File.Exists(_testDbPath))
//             {
//                 File.Delete(_testDbPath);
//             }

//             _connectionString = $"Data Source={_testDbPath}";

//             await CreateSchemaAsync();
//         }

//         [SetUp]
//         public async Task SetUp()
//         {
//             await ResetDataAsync();

//             var inMemorySettings = new Dictionary<string, string?>
//             {
//                 { "ConnectionStrings:DefaultConnection", _connectionString }
//             };

//             _configuration = new ConfigurationBuilder()
//                 .AddInMemoryCollection(inMemorySettings!)
//                 .Build();
//         }

//         private async Task CreateSchemaAsync()
//         {
//             using var connection = new SqliteConnection(_connectionString);
//             await connection.OpenAsync();

//             using var command = connection.CreateCommand();
//             command.CommandText = @"
//                 CREATE TABLE Users (
//                     Id INTEGER PRIMARY KEY AUTOINCREMENT,
//                     Username TEXT NOT NULL,
//                     Email TEXT NOT NULL
//                 );
//             ";
//             await command.ExecuteNonQueryAsync();
//         }

//         private async Task ResetDataAsync()
//         {
//             using var connection = new SqliteConnection(_connectionString);
//             await connection.OpenAsync();

//             using var deleteCommand = connection.CreateCommand();
//             deleteCommand.CommandText = "DELETE FROM Users;";
//             await deleteCommand.ExecuteNonQueryAsync();

//             using var insertCommand = connection.CreateCommand();
//             insertCommand.CommandText = @"
//                 INSERT INTO Users (Username, Email)
//                 VALUES ('safeuser', 'safeuser@example.com');
//             ";
//             await insertCommand.ExecuteNonQueryAsync();
//         }



//         [Test]
//         public async Task GetUserByUsernameAndEmail_WithSqlInjectionPayload_DoesNotDropTable()
//         {
//             // Arrange
//             var repo = new UserRepository(_configuration);

//             var maliciousUsername = "admin'; DROP TABLE Users; --";
//             var maliciousEmail = "attacker@example.com";

//             // Act
//             User? result = null;
//             Assert.DoesNotThrowAsync(async () =>
//             {
//                 result = await repo.GetUserByUsernameAndEmailAsync(maliciousUsername, maliciousEmail);
//             });

//             // Assert
//             Assert.That(result, Is.Null, "It should not return any users for unsafe input.");

//             using var connection = new SqliteConnection(_connectionString);
//             await connection.OpenAsync();

//             using var checkCommand = connection.CreateCommand();
//             checkCommand.CommandText = "SELECT COUNT(*) FROM Users;";

//             var count = (long)(await checkCommand.ExecuteScalarAsync()
//                                ?? throw new AssertionException("The result of the query COUNT(*) is null."));

//             Assert.That(count, Is.EqualTo(1), "User's table should exist and still contain 1 user.");
//         }

//         [Test]
//         public async Task GetUserByUsernameAndEmail_WithLegitCredentials_ReturnsUser()
//         {
//             // Arrange
//             var repo = new UserRepository(_configuration);

//             // Credentials in InitializeDatabaseAsync
//             var username = "safeuser";
//             var email = "safeuser@example.com";

//             // Act
//             var result = await repo.GetUserByUsernameAndEmailAsync(username, email);

//             // Assert
//             Assert.That(result, Is.Not.Null);
//             Assert.That(result!.Username, Is.EqualTo(username));
//             Assert.That(result.Email, Is.EqualTo(email));
//         }
//     }
// }
