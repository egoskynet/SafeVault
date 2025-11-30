// using Microsoft.Data.Sqlite;
// using SafeVault.Models;

// namespace SafeVault.Data
// {
//     public class UserRepository
//     {
//         private readonly string _connectionString;

//         public UserRepository(IConfiguration configuration)
//         {
//             _connectionString = configuration.GetConnectionString("DefaultConnection") 
//                 ?? "Data Source=SafeVault.db";
//         }

//         public async Task<User?> GetUserByUsernameAndEmailAsync(string username, string email)
//         {
//             await using var connection = new SqliteConnection(_connectionString);
//             await connection.OpenAsync();

//             var command = connection.CreateCommand();
//             command.CommandText =
//             @"
//                 SELECT Id, Username, Email
//                 FROM Users
//                 WHERE Username = $username AND Email = $email
//             ";
//             command.Parameters.AddWithValue("$username", username);
//             command.Parameters.AddWithValue("$email", email);

//             await using var reader = await command.ExecuteReaderAsync();
//             if (await reader.ReadAsync())
//             {
//                 return new User
//                 {
//                     Id = reader.GetInt32(0),
//                     Username = reader.GetString(1),
//                     Email = reader.GetString(2)
//                 };
//             }

//             return null;
//         }
//     }
// }