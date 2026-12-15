using System;
using System.Data;
using System.Data.SQLite;
using SmileDesk.Models;

namespace SmileDesk.Data
{
    public class UserRepository
    {
        private readonly string connectionString = Database.ConnectionString;

        // the hash is compared in sql and deactivated users can't sign in
        public User Login(string username, string passwordHash)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Username, FullName, Role, IsActive FROM Users " +
                               "WHERE Username = @username AND PasswordHash = @passwordHash AND IsActive = 1";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username.Trim().ToLower());
                    command.Parameters.AddWithValue("@passwordHash", passwordHash);
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return ReadUser(dataTable);
                    }
                }
            }
        }

        public DataTable Search(string text)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, FullName, Username, Role, IsActive FROM Users " +
                               "WHERE FullName LIKE @text OR Username LIKE @text ORDER BY IsActive DESC, FullName";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@text", "%" + text.Trim() + "%");
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public User GetById(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Username, FullName, Role, IsActive FROM Users WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return ReadUser(dataTable);
                    }
                }
            }
        }

        // excludeId is the user being edited, 0 when adding
        public bool UsernameExists(string username, int excludeId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @username AND Id <> @excludeId";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username.Trim().ToLower());
                    command.Parameters.AddWithValue("@excludeId", excludeId);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        // SmileDesk must always keep one active Admin, or nobody could manage users
        public int CountActiveAdmins()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Role = 'Admin' AND IsActive = 1";
                using (var command = new SQLiteCommand(query, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public void Add(User user, string password)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive) " +
                               "VALUES (@username, @passwordHash, @fullName, @role, 1)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", user.Username.Trim().ToLower());
                    command.Parameters.AddWithValue("@passwordHash", Database.HashPassword(password));
                    command.Parameters.AddWithValue("@fullName", user.FullName.Trim());
                    command.Parameters.AddWithValue("@role", user.Role);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(User user)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Users SET FullName = @fullName, Username = @username, Role = @role WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fullName", user.FullName.Trim());
                    command.Parameters.AddWithValue("@username", user.Username.Trim().ToLower());
                    command.Parameters.AddWithValue("@role", user.Role);
                    command.Parameters.AddWithValue("@id", user.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdatePassword(int id, string password)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Users SET PasswordHash = @passwordHash WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@passwordHash", Database.HashPassword(password));
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        // users are deactivated, never deleted: their appointments still point at them
        public void SetActive(int id, bool isActive)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Users SET IsActive = @isActive WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@isActive", isActive ? 1 : 0);
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        private User ReadUser(DataTable dataTable)
        {
            if (dataTable.Rows.Count == 0)
            {
                return null;
            }
            DataRow row = dataTable.Rows[0];
            User user = new User();
            user.Id = Convert.ToInt32(row["Id"]);
            user.Username = row["Username"].ToString();
            user.FullName = row["FullName"].ToString();
            user.Role = row["Role"].ToString();
            user.IsActive = Convert.ToInt32(row["IsActive"]) == 1;
            return user;
        }
    }
}
