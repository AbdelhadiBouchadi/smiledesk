namespace SmileDesk.Models
{
    // the only global: set once at sign in, cleared at logout
    public static class Session
    {
        public static User CurrentUser { get; set; }
    }
}
