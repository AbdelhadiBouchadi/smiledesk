using System;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using SmileDesk.Models;

namespace SmileDesk.Data
{
    public class AppointmentRepository
    {
        private readonly string connectionString = Database.ConnectionString;

        // StartsAt is "yyyy-MM-dd HH:mm" text, which sorts like a date, so one day is a text range
        public DataTable GetByDay(DateTime day, bool showCancelled)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT a.Id, a.StartsAt, t.DurationMinutes, p.FullName AS PatientName, t.Name AS TreatmentName, " +
                               "a.Price, a.Status, a.Notes FROM Appointments a " +
                               "JOIN Patients p ON p.Id = a.PatientId " +
                               "JOIN Treatments t ON t.Id = a.TreatmentId " +
                               "WHERE a.StartsAt >= @dayStart AND a.StartsAt < @nextDayStart";
                if (!showCancelled)
                {
                    // fixed SQL text, not a value, so adding it here is not string-built SQL
                    query += " AND a.Status <> 'Cancelled'";
                }
                query += " ORDER BY a.StartsAt";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@dayStart", day.ToString("yyyy-MM-dd 00:00"));
                    command.Parameters.AddWithValue("@nextDayStart", day.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public int CountOnDay(DateTime day, string status)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Appointments " +
                               "WHERE StartsAt >= @dayStart AND StartsAt < @nextDayStart AND Status = @status";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@dayStart", day.ToString("yyyy-MM-dd 00:00"));
                    command.Parameters.AddWithValue("@nextDayStart", day.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    command.Parameters.AddWithValue("@status", status);
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public Appointment GetById(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT a.Id, a.PatientId, a.TreatmentId, a.CreatedBy, a.StartsAt, a.Price, a.Status, a.Notes, t.DurationMinutes " +
                               "FROM Appointments a JOIN Treatments t ON t.Id = a.TreatmentId WHERE a.Id = @id";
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
                        Appointment appointment = new Appointment();
                        appointment.Id = Convert.ToInt32(row["Id"]);
                        appointment.PatientId = Convert.ToInt32(row["PatientId"]);
                        appointment.TreatmentId = Convert.ToInt32(row["TreatmentId"]);
                        appointment.CreatedBy = Convert.ToInt32(row["CreatedBy"]);
                        appointment.StartsAt = DateTime.ParseExact(row["StartsAt"].ToString(), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                        appointment.Price = Convert.ToDecimal(row["Price"]);
                        appointment.Status = row["Status"].ToString();
                        appointment.Notes = row["Notes"] == DBNull.Value ? null : row["Notes"].ToString();
                        appointment.DurationMinutes = Convert.ToInt32(row["DurationMinutes"]);
                        return appointment;
                    }
                }
            }
        }

        public DataTable GetSummary(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT p.FullName AS PatientName, t.Name AS TreatmentName, a.StartsAt, a.Price FROM Appointments a " +
                               "JOIN Patients p ON p.Id = a.PatientId " +
                               "JOIN Treatments t ON t.Id = a.TreatmentId " +
                               "WHERE a.Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        // two ranges overlap when each one starts before the other ends; cancelled visits free their slot
        // strftime, not datetime(): datetime() adds ":ss" and the text comparison with @newStart would break
        public bool HasOverlap(DateTime start, DateTime end, int excludeId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Appointments a " +
                               "JOIN Treatments t ON t.Id = a.TreatmentId " +
                               "WHERE a.Status <> 'Cancelled' " +
                               "AND a.Id <> @excludeId " +
                               "AND @newStart < strftime('%Y-%m-%d %H:%M', a.StartsAt, '+' || t.DurationMinutes || ' minutes') " +
                               "AND a.StartsAt < @newEnd";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@excludeId", excludeId);
                    command.Parameters.AddWithValue("@newStart", start.ToString("yyyy-MM-dd HH:mm"));
                    command.Parameters.AddWithValue("@newEnd", end.ToString("yyyy-MM-dd HH:mm"));
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void Add(Appointment appointment)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Appointments (PatientId, TreatmentId, CreatedBy, StartsAt, Price, Status, Notes) " +
                               "VALUES (@patientId, @treatmentId, @createdBy, @startsAt, @price, @status, @notes)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@patientId", appointment.PatientId);
                    command.Parameters.AddWithValue("@treatmentId", appointment.TreatmentId);
                    command.Parameters.AddWithValue("@createdBy", appointment.CreatedBy);
                    command.Parameters.AddWithValue("@startsAt", appointment.StartsAt.ToString("yyyy-MM-dd HH:mm"));
                    command.Parameters.AddWithValue("@price", appointment.Price);
                    command.Parameters.AddWithValue("@status", appointment.Status);
                    command.Parameters.AddWithValue("@notes", (object)appointment.Notes ?? DBNull.Value);
                    command.ExecuteNonQuery();
                }
            }
        }

        // CreatedBy is left out: who booked the visit never changes
        public void Update(Appointment appointment)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE Appointments SET PatientId = @patientId, TreatmentId = @treatmentId, StartsAt = @startsAt, " +
                               "Price = @price, Status = @status, Notes = @notes WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@patientId", appointment.PatientId);
                    command.Parameters.AddWithValue("@treatmentId", appointment.TreatmentId);
                    command.Parameters.AddWithValue("@startsAt", appointment.StartsAt.ToString("yyyy-MM-dd HH:mm"));
                    command.Parameters.AddWithValue("@price", appointment.Price);
                    command.Parameters.AddWithValue("@status", appointment.Status);
                    command.Parameters.AddWithValue("@notes", (object)appointment.Notes ?? DBNull.Value);
                    command.Parameters.AddWithValue("@id", appointment.Id);
                    command.ExecuteNonQuery();
                }
            }
        }

        // a paid appointment is never deleted, it is cancelled, so the payments keep their row
        public bool HasPayments(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Payments WHERE AppointmentId = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Appointments WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
