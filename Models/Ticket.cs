namespace SupportTickets.Api.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        // Must be auto-generated (e.g., TCK-000001)


        public int? AssignedToAdminId { get; set; }   // ✅ FK
        public User? AssignedToAdmin { get; set; }    // ✅ navigation

        public string TicketNumber { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Keep as string if your UI expects that
        public string Priority { get; set; } = "Low";   // Low/Medium/High
        public string Status { get; set; } = "Open";    // Open/In Progress/Closed

        // Must be server time
        public DateTime CreatedDateUtc { get; set; }

        // Created by (User)
        public int CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;


        // Navigation
        public ICollection<TicketStatusHistory> StatusHistory { get; set; } = new List<TicketStatusHistory>();
        public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    }
}
