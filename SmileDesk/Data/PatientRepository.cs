using System;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using SmileDesk.Models;

namespace SmileDesk.Data
{
    public class PatientRepository
    {
        private readonly string connectionString = Database.ConnectionString;

        // phones are stored without spaces, so the spaces the user typed are removed for the phone match
        public DataTable Search(string text)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, FullName, Phone, BirthDate, Gender, HasAllergy, CreatedAt FROM Patients " +
                               "WHERE FullName LIKE @name OR Phone LIKE @phone ORDER BY FullName";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", "%" + text.Trim() + "%");
                    command.Parameters.AddWithValue("@phone", "%" + text.Trim().Replace(" ", "") + "%");
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable GetNames()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, FullName FROM Patients ORDER BY FullName";
                using (var command = new SQLiteCommand(query, connection))
                {
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public Patient GetById(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, FullName, Phone, BirthDate, Gender, HasAllergy, AllergyNotes, Notes, CreatedAt " +
                               "FROM Patients WHERE Id = @id";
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
                        Patient patient = new Patient();
                        patient.Id = Convert.ToInt32(row["Id"]);
                        patient.FullName = row["FullName"].ToString();
                        patient.Phone = row["Phone"].ToString();
                        patient.BirthDate = row["BirthDate"] == DBNull.Value ? (DateTime?)null : DateTime.ParseExact(row["BirthDate"].ToString(), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                        patient.Gender = row["Gender"] == DBNull.Value ? null : row["Gender"].ToString();
                        patient.HasAllergy = Convert.ToInt32(row["HasAllergy"]) == 1;
                        patient.AllergyNotes = row["AllergyNotes"] == DBNull.Value ? null : row["AllergyNotes"].ToString();
                        patient.Notes = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString();
                        patient.CreatedAt = DateTime.ParseExact(row["CreatedAt"].ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                        return patient;
                    }
                }
            }
        }

        public void Add(Patient patient)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Patients (FullName, Phone, BirthDate, Gender, HasAllergy, AllergyNotes, Notes, CreatedAt) " +
                               "VALUES (@fullName, @phone, @birthDate, @gender, @hasAllergy, @allergyNotes, @notes, @createdAt)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fullName", patient.FullName);
                    command.Parameters.AddWithValue("@phone", patient.Phone);
                    command.Parameters.AddWithValue("@birthDate", patient.BirthDate.HasValue ? (object)patient.BirthDate.Value.ToString("yyyy-MM-dd") : DBNull.Value);
                    command.Parameters.AddWithValue("@gender", (object)patient.Gender ?? DBNull.Value);
                    command.Parameters.AddWithValue("@hasAllergy", patient.HasAllergy ? 1 : 0);
                    command.Parameters.AddWithValue("@allergyNotes", (object)patient.AllergyNotes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@notes", (object)patient.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    command.ExecuteNonQuery();
                }
            }
        }

        // CreatedAt is left out: the date a patient was added never changes
        public void Update(Patient patient)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Patients SET FullName = @fullName, Phone = @phone, BirthDate = @birthDate, Gender = @gender, " +
                               "HasAllergy = @hasAllergy, AllergyNotes = @allergyNotes, Notes = @notes WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fullName", patient.FullName);
                    command.Parameters.AddWithValue("@phone", patient.Phone);
                    command.Parameters.AddWithValue("@birthDate", patient.BirthDate.HasValue ? (object)patient.BirthDate.Value.ToString("yyyy-MM-dd") : DBNull.Value);
                    command.Parameters.AddWithValue("@gender", (object)patient.Gender ?? DBNull.Value);
                    command.Parameters.AddWithValue("@hasAllergy", patient.HasAllergy ? 1 : 0);
                    command.Parameters.AddWithValue("@allergyNotes", (object)patient.AllergyNotes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@notes", (object)patient.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@id", patient.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Patients WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }

        public int Count()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Patients";
                using (var command = new SQLiteCommand(query, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public int CountAddedSince(DateTime date)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Patients WHERE CreatedAt >= @date";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd 00:00"));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // a patient with appointments is never deleted, their visits and payments point at them
        public bool HasAppointments(int patientId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Appointments WHERE PatientId = @patientId";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@patientId", patientId);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}
