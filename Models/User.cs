namespace SupportTickets.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        // Never store plain password
        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; }   // ✅ enum now


        // Navigation
        public ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();

        public ICollection<Ticket> AssignedTickets { get; set; }
                = new List<Ticket>();

    }
}
