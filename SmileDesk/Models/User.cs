namespace SmileDesk.Models
{
    // no password property: the hash stays in the database and is never read back
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }

        public bool IsAdmin
        {
            get { return Role == "Admin"; }
        }
    }
}
