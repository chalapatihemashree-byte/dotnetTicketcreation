namespace SupportTickets.Api.Models
{
    public class TicketComment
    {
        public int Id { get; set; }

        public int TicketId { get; set; }
        public Ticket Ticket { get; set; } = null!;

        public int CommentedByUserId { get; set; }
        public User CommentedByUser { get; set; } = null!;

        public string CommentText { get; set; } = string.Empty;

        // Admin internal comment support
        public bool IsInternal { get; set; }

        // Must be server time
        public DateTime CommentedAtUtc { get; set; }
    }
}
