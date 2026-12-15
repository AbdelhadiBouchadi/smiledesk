using System;
using System.Data;
using System.Data.SQLite;
using SmileDesk.Models;

namespace SmileDesk.Data
{
    public class PaymentRepository
    {
        private readonly string connectionString = Database.ConnectionString;

        // the balance is computed here, never stored, so it can't drift from the payments
        // LEFT JOIN keeps appointments with no payment yet; IFNULL turns their NULL sum into 0
        public DataTable GetBalances(string name, bool unpaidOnly)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT a.Id, p.FullName AS PatientName, t.Name AS TreatmentName, a.StartsAt, a.Price, " +
                               "IFNULL(SUM(pay.Amount), 0) AS Paid, " +
                               "a.Price - IFNULL(SUM(pay.Amount), 0) AS Balance " +
                               "FROM Appointments a " +
                               "JOIN Patients p ON p.Id = a.PatientId " +
                               "JOIN Treatments t ON t.Id = a.TreatmentId " +
                               "LEFT JOIN Payments pay ON pay.AppointmentId = a.Id " +
                               "WHERE a.Status <> 'Cancelled' AND p.FullName LIKE @name AND a.StartsAt < @tomorrow " +
                               "GROUP BY a.Id, p.FullName, t.Name, a.StartsAt, a.Price";
                if (unpaidOnly)
                {
                    // fixed SQL text, not a value; HAVING because Balance only exists after GROUP BY
                    query += " HAVING a.Status = 'Done' AND Balance > 0";
                }
                query += " ORDER BY a.StartsAt DESC";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", "%" + name.Trim() + "%");
                    command.Parameters.AddWithValue("@tomorrow", DateTime.Today.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable GetByAppointment(int appointmentId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, Amount, Method, PaidAt FROM Payments WHERE AppointmentId = @appointmentId ORDER BY PaidAt";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@appointmentId", appointmentId);
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public decimal GetBalance(int appointmentId)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT a.Price - IFNULL((SELECT SUM(Amount) FROM Payments WHERE AppointmentId = a.Id), 0) " +
                               "FROM Appointments a WHERE a.Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", appointmentId);
                    // REAL is a double, so 799.9999999 is rounded to 800.00 before anyone compares it
                    return Math.Round(Convert.ToDecimal(command.ExecuteScalar()), 2);
                }
            }
        }

        public void Add(Payment payment)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO Payments (AppointmentId, Amount, Method, PaidAt) " +
                               "VALUES (@appointmentId, @amount, @method, @paidAt)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@appointmentId", payment.AppointmentId);
                    command.Parameters.AddWithValue("@amount", payment.Amount);
                    command.Parameters.AddWithValue("@method", payment.Method);
                    command.Parameters.AddWithValue("@paidAt", payment.PaidAt.ToString("yyyy-MM-dd HH:mm"));
                    command.ExecuteNonQuery();
                }
            }
        }

        // no other table points at a payment, so a real delete is safe here
        public void Delete(int id)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Payments WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
