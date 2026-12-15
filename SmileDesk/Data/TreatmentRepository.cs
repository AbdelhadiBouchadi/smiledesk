using System;
using System.Data;
using System.Data.SQLite;
using SmileDesk.Models;

namespace SmileDesk.Data
{
    public class TreatmentRepository
    {
        private readonly string connectionString = Database.ConnectionString;

        public DataTable Search(string text)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Name, Price, DurationMinutes FROM Treatments " +
                               "WHERE Name LIKE @text ORDER BY Name";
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

        public Treatment GetById(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Name, Price, DurationMinutes FROM Treatments WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        if (dataTable.Rows.Count == 0)
                        {
                            return null;
                        }
                        DataRow row = dataTable.Rows[0];
                        Treatment treatment = new Treatment();
                        treatment.Id = Convert.ToInt32(row["Id"]);
                        treatment.Name = row["Name"].ToString();
                        treatment.Price = Convert.ToDecimal(row["Price"]);
                        treatment.DurationMinutes = Convert.ToInt32(row["DurationMinutes"]);
                        return treatment;
                    }
                }
            }
        }

        // the UNIQUE constraint is case-sensitive, so "cleaning" is checked here against "Cleaning"
        public bool NameExists(string name, int excludeId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Treatments WHERE lower(Name) = lower(@name) AND Id <> @excludeId";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@excludeId", excludeId);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void Add(Treatment treatment)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Treatments (Name, Price, DurationMinutes) VALUES (@name, @price, @durationMinutes)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", treatment.Name);
                    command.Parameters.AddWithValue("@price", treatment.Price);
                    command.Parameters.AddWithValue("@durationMinutes", treatment.DurationMinutes);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(Treatment treatment)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Treatments SET Name = @name, Price = @price, DurationMinutes = @durationMinutes WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", treatment.Name);
                    command.Parameters.AddWithValue("@price", treatment.Price);
                    command.Parameters.AddWithValue("@durationMinutes", treatment.DurationMinutes);
                    command.Parameters.AddWithValue("@id", treatment.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Treatments WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        // cancelled appointments count too: they still point at the treatment
        public bool IsUsed(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Appointments WHERE TreatmentId = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}
