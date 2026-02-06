namespace SupportTickets.Api.Dtos
{
    public class LoginResponse
    {
        public int UserId { get; set; }

        public string Username { get; set; } = string.Empty;

        public bool IsAdmin { get; set; }
    }
}