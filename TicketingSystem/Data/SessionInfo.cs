namespace TicketingSystem.Data
{
    // Remembers who is logged in, so any form can read it
    public static class SessionInfo
    {
        public static int UserId;
        public static string FullName;
        public static string Role;
    }
}