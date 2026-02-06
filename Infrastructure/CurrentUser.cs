namespace SupportTickets.Api.Infrastructure

{
    public class CurrentUser
    {

        public int UserId { get; init; }
        public string Role { get; init; } = "User"; // "User" or "Admin"
        public bool IsAdmin => Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

    }
}
