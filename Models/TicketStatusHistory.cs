namespace SupportTickets.Api.Models
{
    public class TicketStatusHistory
    {
        public int Id { get; set; }

        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = default!;

        public string FromStatus { get; set; } = string.Empty;
        public string ToStatus { get; set; } = string.Empty;

        public int ChangedByUserId { get; set; }
        public User ChangedByUser { get; set; } = default!;

        // Server time
        public DateTime UpdatedAtUtc { get; set; }

        public string? Note { get; set; } // optional reason
    }
}