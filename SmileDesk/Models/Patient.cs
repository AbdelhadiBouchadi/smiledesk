using System;

namespace SmileDesk.Models
{
    public class Patient
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        // digits only, the spaces are added on screen
        public string Phone { get; set; }
        // nullable because older rows may have no birth date
        public DateTime? BirthDate { get; set; }
        public string Gender { get; set; }
        public bool HasAllergy { get; set; }
        public string AllergyNotes { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
