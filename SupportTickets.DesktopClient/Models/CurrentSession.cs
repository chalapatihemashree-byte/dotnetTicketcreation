namespace SupportTickets.DesktopClient.Models
{
    public sealed class CurrentSession
    {
        public int UserId { get; }
        public string Username { get; }
        public bool IsAdmin { get; }

        public CurrentSession(int userId, string username, bool isAdmin)
        {
            UserId = userId;
            Username = username;
            IsAdmin = isAdmin;
        }
    }
}