using System;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace SmileDesk.Data
{
    public static class Database
    {
        // sqlite ignores REFERENCES unless foreign keys are switched on per connection
        public static readonly string ConnectionString = "Data Source=smiledesk.db;Version=3;Foreign Keys=True;";

        private static readonly string[] TreatmentNames = { "Check-up", "Cleaning", "Filling", "Root canal", "Extraction", "Whitening", "Crown" };
        private static readonly decimal[] TreatmentPrices = { 750, 1500, 2000, 6500, 2500, 5000, 9000 };
        private static readonly int[] TreatmentDurations = { 30, 45, 45, 90, 45, 60, 90 };

        private static readonly string[] PatientNames =
        {
            "Ayşe Yılmaz", "Mehmet Kaya", "Zeynep Demir", "Mustafa Çelik", "Elif Şahin", "Ahmet Yıldız", "Fatma Aydemir",
            "Emre Öztürk", "Büşra Arslan", "Burak Doğan", "Merve Kılıç", "Hasan Aslan", "Esra Çetin", "Oğuzhan Kara",
            "Selin Koç", "Kerem Aydın", "Derya Polat", "Murat Şimşek", "Ceren Yavuz", "Onur Kurt"
        };
        private static readonly string[] PatientPhones =
        {
            "05324182790", "05412076315", "05059341248", "05336800427", "05441157836", "05367723905", "05072489160",
            "05383095674", "05468612013", "05304926788", "05426530829", "05351274451", "05067803592", "05399146207",
            "05371846052", "05453290718", "05316627494", "05428815363", "05054473921", "05392068145"
        };
        private static readonly string[] PatientBirthDates =
        {
            "1988-03-12", "1975-11-28", "1996-06-07", "1969-01-19", "2001-09-30", "1982-04-04", "1958-12-15",
            "1993-08-22", "1999-02-09", "1985-05-17", "1990-10-26", "1962-07-03", "2004-11-11", "1979-03-29",
            "1997-04-18", "1987-09-05", "1973-01-27", "1955-06-14", "2006-02-21", "1991-12-08"
        };
        private static readonly string[] PatientGenders =
        {
            "Female", "Male", "Female", "Male", "Female", "Male", "Female",
            "Male", "Female", "Male", "Female", "Male", "Female", "Male",
            "Female", "Male", "Female", "Male", "Female", "Male"
        };
        private static readonly string[] PatientAllergyNotes =
        {
            "Penicillin (rash)", null, null, "Latex", null, null, "Lidocaine",
            null, null, null, "Penicillin", null, null, null,
            null, null, "Latex", null, null, null
        };
        // sign-up dates counted back from the first of this month, so only the last two fall in this month
        private static readonly int[] PatientDaysBeforeMonth =
        {
            152, 152, 149, 145, 140, 133, 120, 112, 98, 84, 70, 56, 42, 27, 19, 13, 8, 3, 0, 0
        };

        // fixed start times 90 minutes apart, so seeded appointments can never overlap
        private static readonly TimeSpan[] Slots =
        {
            new TimeSpan(9, 0, 0), new TimeSpan(10, 30, 0), new TimeSpan(12, 0, 0),
            new TimeSpan(14, 0, 0), new TimeSpan(15, 30, 0), new TimeSpan(17, 0, 0)
        };

        public static void Initialize()
        {
            using (var connection = new SQLiteConnection(ConinectionString))
            {
                connection.Open();

                string usersTable = "CREATE TABLE IF NOT EXISTS Users (" +
                                    "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                    "Username TEXT NOT NULL UNIQUE, " +
                                    "PasswordHash TEXT NOT NULL, " +
                                    "FullName TEXT NOT NULL, " +
                                    "Role TEXT NOT NULL CHECK (Role IN ('Admin', 'Receptionist')), " +
                                    "IsActive INTEGER NOT NULL DEFAULT 1)";
                using (var command = new SQLiteCommand(usersTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                string patientsTable = "CREATE TABLE IF NOT EXISTS Patients (" +
                                       "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                       "FullName TEXT NOT NULL, " +
                                       "Phone TEXT NOT NULL, " +
                                       "BirthDate TEXT, " +
                                       "Gender TEXT CHECK (Gender IN ('Male', 'Female')), " +
                                       "HasAllergy INTEGER NOT NULL DEFAULT 0, " +
                                       "AllergyNotes TEXT, " +
                                       "Notes TEXT, " +
                                       "CreatedAt TEXT NOT NULL)";
                using (var command = new SQLiteCommand(patientsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                string treatmentsTable = "CREATE TABLE IF NOT EXISTS Treatments (" +
                                         "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                         "Name TEXT NOT NULL UNIQUE, " +
                                         "Price REAL NOT NULL CHECK (Price > 0), " +
                                         "DurationMinutes INTEGER NOT NULL)";
                using (var command = new SQLiteCommand(treatmentsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                string appointmentsTable = "CREATE TABLE IF NOT EXISTS Appointments (" +
                                           "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                           "PatientId INTEGER NOT NULL REFERENCES Patients(Id), " +
                                           "TreatmentId INTEGER NOT NULL REFERENCES Treatments(Id), " +
                                           "CreatedBy INTEGER NOT NULL REFERENCES Users(Id), " +
                                           "StartsAt TEXT NOT NULL, " +
                                           "Price REAL NOT NULL, " +
                                           "Status TEXT NOT NULL DEFAULT 'Scheduled' CHECK (Status IN ('Scheduled', 'Done', 'Cancelled')), " +
                                           "Notes TEXT)";
                using (var command = new SQLiteCommand(appointmentsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                string paymentsTable = "CREATE TABLE IF NOT EXISTS Payments (" +
                                       "Id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                                       "AppointmentId INTEGER NOT NULL REFERENCES Appointments(Id), " +
                                       "Amount REAL NOT NULL CHECK (Amount > 0), " +
                                       "Method TEXT CHECK (Method IN ('Cash', 'Card')), " +
                                       "PaidAt TEXT NOT NULL)";
                using (var command = new SQLiteCommand(paymentsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                // an empty Users table means a new database file, so fill it with demo data once
                string countQuery = "SELECT COUNT(*) FROM Users";
                int count;
                using (var command = new SQLiteCommand(countQuery, connection))
                {
                    count = Convert.ToInt32(command.ExecuteScalar());
                }
                if (count == 0)
                {
                    SeedData(connection);
                }
            }
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        private static void SeedData(SQLiteConnection connection)
        {
            // one transaction for the whole seed: a single disk write instead of one per insert
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                int adminId = InsertUser(connection, "admin", "admin123", "Dr. Selin Aydın", "Admin", true);
                int receptionId = InsertUser(connection, "reception", "reception123", "Zehra Koç", "Receptionist", true);
                InsertUser(connection, "can.ozturk", "reception123", "Can Öztürk", "Receptionist", false);

                int[] treatmentIds = SeedTreatments(connection);
                int[] patientIds = SeedPatients(connection);
                SeedAppointments(connection, adminId, receptionId, treatmentIds, patientIds);
                SeedPayments(connection);

                transaction.Commit();
            }
        }

        private static int InsertUser(SQLiteConnection connection, string username, string password, string fullName, string role, bool isActive)
        {
            string query = "INSERT INTO Users (Username, PasswordHash, FullName, Role, IsActive) " +
                           "VALUES (@username, @passwordHash, @fullName, @role, @isActive)";
            using (var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@passwordHash", HashPassword(password));
                command.Parameters.AddWithValue("@fullName", fullName);
                command.Parameters.AddWithValue("@role", role);
                command.Parameters.AddWithValue("@isActive", isActive ? 1 : 0);
                command.ExecuteNonQuery();
            }
            return LastInsertId(connection);
        }

        private static int[] SeedTreatments(SQLiteConnection connection)
        {
            int[] ids = new int[TreatmentNames.Length];
            for (int i = 0; i < TreatmentNames.Length; i++)
            {
                string query = "INSERT INTO Treatments (Name, Price, DurationMinutes) VALUES (@name, @price, @durationMinutes)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@name", TreatmentNames[i]);
                    command.Parameters.AddWithValue("@price", TreatmentPrices[i]);
                    command.Parameters.AddWithValue("@durationMinutes", TreatmentDurations[i]);
                    command.ExecuteNonQuery();
                }
                ids[i] = LastInsertId(connection);
            }
            return ids;
        }

        private static DateTime PatientCreatedAt(int index)
        {
            DateTime firstOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            return firstOfMonth.AddDays(-PatientDaysBeforeMonth[index]).AddHours(9 + index % 8);
        }

        private static int[] SeedPatients(SQLiteConnection connection)
        {
            int[] ids = new int[PatientNames.Length];
            for (int i = 0; i < PatientNames.Length; i++)
            {
                string query = "INSERT INTO Patients (FullName, Phone, BirthDate, Gender, HasAllergy, AllergyNotes, Notes, CreatedAt) " +
                               "VALUES (@fullName, @phone, @birthDate, @gender, @hasAllergy, @allergyNotes, @notes, @createdAt)";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fullName", PatientNames[i]);
                    command.Parameters.AddWithValue("@phone", PatientPhones[i]);
                    command.Parameters.AddWithValue("@birthDate", PatientBirthDates[i]);
                    command.Parameters.AddWithValue("@gender", PatientGenders[i]);
                    command.Parameters.AddWithValue("@hasAllergy", PatientAllergyNotes[i] != null ? 1 : 0);
                    command.Parameters.AddWithValue("@allergyNotes", (object)PatientAllergyNotes[i] ?? DBNull.Value);
                    command.Parameters.AddWithValue("@notes", i == 2 ? (object)"Prefers afternoon appointments." : DBNull.Value);
                    command.Parameters.AddWithValue("@createdAt", PatientCreatedAt(i).ToString("yyyy-MM-dd HH:mm"));
                    command.ExecuteNonQuery();
                }
                ids[i] = LastInsertId(connection);
            }
            return ids;
        }

        private static void SeedAppointments(SQLiteConnection connection, int adminId, int receptionId, int[] treatmentIds, int[] patientIds)
        {
            // a fixed seed gives the same demo data on every fresh database
            Random random = new Random(42);
            DateTime today = DateTime.Today;

            // past days: from the first patient's sign-up to yesterday, every sixth working day
            // so each month gets about the same number of visits
            int workingDay = 0;
            for (DateTime day = PatientCreatedAt(0).Date; day < today; day = day.AddDays(1))
            {
                if (day.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }
                workingDay++;
                if (workingDay % 6 != 0)
                {
                    continue;
                }
                int signedUp = CountPatientsSignedUpBy(day);
                int count = random.Next(1, 4);
                int firstSlot = random.Next(0, Slots.Length - count + 1);
                for (int k = 0; k < count; k++)
                {
                    int treatment = random.Next(0, treatmentIds.Length);
                    int patient = random.Next(0, signedUp);
                    int createdBy = random.Next(0, 2) == 0 ? adminId : receptionId;
                    string status = random.Next(0, 10) == 0 ? "Cancelled" : "Done";
                    InsertAppointment(connection, patientIds[patient], treatmentIds[treatment], createdBy,
                                      day.Add(Slots[firstSlot + k]), TreatmentPrices[treatment], status);
                }
            }

            // today: 7 appointments, so 12:00 and an extra 13:00 slot get treatments of 60 minutes or less
            TimeSpan[] todaySlots =
            {
                new TimeSpan(9, 0, 0), new TimeSpan(10, 30, 0), new TimeSpan(12, 0, 0), new TimeSpan(13, 0, 0),
                new TimeSpan(14, 0, 0), new TimeSpan(15, 30, 0), new TimeSpan(17, 0, 0)
            };
            int[] todayTreatments = { 0, 1, 2, 0, 3, 5, 6 };
            for (int k = 0; k < todaySlots.Length; k++)
            {
                int treatment = todayTreatments[k];
                int patient = random.Next(0, patientIds.Length);
                string status = k < 3 ? "Done" : "Scheduled";
                InsertAppointment(connection, patientIds[patient], treatmentIds[treatment], receptionId,
                                  today.Add(todaySlots[k]), TreatmentPrices[treatment], status);
            }

            // the next two weeks: scheduled only
            for (DateTime day = today.AddDays(1); day <= today.AddDays(14); day = day.AddDays(1))
            {
                if (day.DayOfWeek == DayOfWeek.Sunday)
                {
                    continue;
                }
                int count = random.Next(0, 3);
                int firstSlot = random.Next(0, Slots.Length - count + 1);
                for (int k = 0; k < count; k++)
                {
                    int treatment = random.Next(0, treatmentIds.Length);
                    int patient = random.Next(0, patientIds.Length);
                    InsertAppointment(connection, patientIds[patient], treatmentIds[treatment], receptionId,
                                      day.Add(Slots[firstSlot + k]), TreatmentPrices[treatment], "Scheduled");
                }
            }
        }

        private static int CountPatientsSignedUpBy(DateTime day)
        {
            int count = 0;
            for (int i = 0; i < PatientNames.Length; i++)
            {
                if (PatientCreatedAt(i).Date <= day)
                {
                    count++;
                }
            }
            return count;
        }

        private static void InsertAppointment(SQLiteConnection connection, int patientId, int treatmentId, int createdBy,
                                              DateTime startsAt, decimal price, string status)
        {
            string query = "INSERT INTO Appointments (PatientId, TreatmentId, CreatedBy, StartsAt, Price, Status) " +
                           "VALUES (@patientId, @treatmentId, @createdBy, @startsAt, @price, @status)";
            using (var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@patientId", patientId);
                command.Parameters.AddWithValue("@treatmentId", treatmentId);
                command.Parameters.AddWithValue("@createdBy", createdBy);
                command.Parameters.AddWithValue("@startsAt", startsAt.ToString("yyyy-MM-dd HH:mm"));
                command.Parameters.AddWithValue("@price", price);
                command.Parameters.AddWithValue("@status", status);
                command.ExecuteNonQuery();
            }
        }

        private static void SeedPayments(SQLiteConnection connection)
        {
            DataTable doneAppointments = new DataTable();
            string query = "SELECT Id, StartsAt, Price FROM Appointments WHERE Status = 'Done' ORDER BY StartsAt";
            using (var command = new SQLiteCommand(query, connection))
            using (var adapter = new SQLiteDataAdapter(command))
            {
                adapter.Fill(doneAppointments);
            }

            Random random = new Random(42);
            DateTime today = DateTime.Today;
            int pastCount = 0;
            foreach (DataRow row in doneAppointments.Rows)
            {
                if (ParseDateTime(row["StartsAt"].ToString()) < today)
                {
                    pastCount++;
                }
            }
            // the six most recent visits before today are still being paid off
            int firstUnpaid = pastCount - 6;

            for (int i = 0; i < doneAppointments.Rows.Count; i++)
            {
                DataRow row = doneAppointments.Rows[i];
                int appointmentId = Convert.ToInt32(row["Id"]);
                DateTime startsAt = ParseDateTime(row["StartsAt"].ToString());
                decimal price = Convert.ToDecimal(row["Price"]);
                DateTime paidAt = startsAt.AddHours(1);
                // every third payment in cash, the rest by card
                string method = i % 3 == 0 ? "Cash" : "Card";

                bool unpaid = i >= firstUnpaid && startsAt.Date < today;
                if (unpaid)
                {
                    // half of them have no payment yet, the other half paid the first instalment only
                    if ((i - firstUnpaid) % 2 == 1)
                    {
                        InsertPayment(connection, appointmentId, price * 0.6m, method, paidAt);
                    }
                }
                else if (startsAt < today.AddDays(-30) && random.Next(0, 3) == 0)
                {
                    InsertPayment(connection, appointmentId, price * 0.6m, method, paidAt);
                    InsertPayment(connection, appointmentId, price * 0.4m, method, paidAt.AddDays(random.Next(3, 15)));
                }
                else
                {
                    InsertPayment(connection, appointmentId, price, method, paidAt);
                }
            }
        }

        private static void InsertPayment(SQLiteConnection connection, int appointmentId, decimal amount, string method, DateTime paidAt)
        {
            string query = "INSERT INTO Payments (AppointmentId, Amount, Method, PaidAt) VALUES (@appointmentId, @amount, @method, @paidAt)";
            using (var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@appointmentId", appointmentId);
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@method", method);
                command.Parameters.AddWithValue("@paidAt", paidAt.ToString("yyyy-MM-dd HH:mm"));
                command.ExecuteNonQuery();
            }
        }

        private static DateTime ParseDateTime(string text)
        {
            return DateTime.ParseExact(text, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        }

        private static int LastInsertId(SQLiteConnection connection)
        {
            string query = "SELECT last_insert_rowid()";
            using (var command = new SQLiteCommand(query, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }
    }
}
