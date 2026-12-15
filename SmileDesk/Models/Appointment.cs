using System;

namespace SmileDesk.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int TreatmentId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime StartsAt { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        // read from the joined treatment, not stored on the appointment
        public int DurationMinutes { get; set; }

        public DateTime EndsAt
        {
            get { return StartsAt.AddMinutes(DurationMinutes); }
        }
    }
}
