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

        // PaidAt counts, not the visit date: a payment taken today for last week's visit is today's revenue
        public decimal SumOnDay(DateTime day)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT IFNULL(SUM(Amount), 0) FROM Payments WHERE PaidAt >= @dayStart AND PaidAt < @nextDayStart";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@dayStart", day.ToString("yyyy-MM-dd 00:00"));
                    command.Parameters.AddWithValue("@nextDayStart", day.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    return Math.Round(Convert.ToDecimal(command.ExecuteScalar()), 2);
                }
            }
        }

        public int CountOnDay(DateTime day)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Payments WHERE PaidAt >= @dayStart AND PaidAt < @nextDayStart";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@dayStart", day.ToString("yyyy-MM-dd 00:00"));
                    command.Parameters.AddWithValue("@nextDayStart", day.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // the balance query from GetBalances as a subquery, so the card counts the same rows as "Unpaid only"
        public decimal GetUnpaidTotal()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT IFNULL(SUM(Balance), 0) FROM (" +
                               "SELECT a.Status, a.Price - IFNULL(SUM(pay.Amount), 0) AS Balance " +
                               "FROM Appointments a " +
                               "LEFT JOIN Payments pay ON pay.AppointmentId = a.Id " +
                               "WHERE a.Status <> 'Cancelled' AND a.StartsAt < @tomorrow " +
                               "GROUP BY a.Id, a.Status, a.Price) " +
                               "WHERE Status = 'Done' AND Balance > 0";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@tomorrow", DateTime.Today.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    return Math.Round(Convert.ToDecimal(command.ExecuteScalar()), 2);
                }
            }
        }

        public int CountUnpaid()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM (" +
                               "SELECT a.Status, a.Price - IFNULL(SUM(pay.Amount), 0) AS Balance " +
                               "FROM Appointments a " +
                               "LEFT JOIN Payments pay ON pay.AppointmentId = a.Id " +
                               "WHERE a.Status <> 'Cancelled' AND a.StartsAt < @tomorrow " +
                               "GROUP BY a.Id, a.Status, a.Price) " +
                               "WHERE Status = 'Done' AND Balance > 0";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@tomorrow", DateTime.Today.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // substr(PaidAt, 1, 7) is "yyyy-MM", so grouping on it gives one row per month that had a payment
        public DataTable GetRevenueByMonth(DateTime from)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT substr(PaidAt, 1, 7) AS Month, SUM(Amount) AS Total FROM Payments " +
                               "WHERE PaidAt >= @from GROUP BY Month ORDER BY Month";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd 00:00"));
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        // "< the day after To" keeps every payment of the last day, whatever its time
        public DataTable GetForExport(DateTime from, DateTime to)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT pay.PaidAt, p.FullName AS PatientName, t.Name AS TreatmentName, pay.Amount, pay.Method " +
                               "FROM Payments pay " +
                               "JOIN Appointments a ON a.Id = pay.AppointmentId " +
                               "JOIN Patients p ON p.Id = a.PatientId " +
                               "JOIN Treatments t ON t.Id = a.TreatmentId " +
                               "WHERE pay.PaidAt >= @from AND pay.PaidAt < @toNextDay " +
                               "ORDER BY pay.PaidAt";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd 00:00"));
                    command.Parameters.AddWithValue("@toNextDay", to.AddDays(1).ToString("yyyy-MM-dd 00:00"));
                    using (var adapter = new SQLiteDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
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
