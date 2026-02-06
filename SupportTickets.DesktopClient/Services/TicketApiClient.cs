using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using SupportTickets.DesktopClient.Models;

namespace SupportTickets.DesktopClient.Services
{
    public class TicketApiClient
    {
        private readonly HttpClient _http;
        private CurrentSession? _session;

        public TicketApiClient(string baseAddress)
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(baseAddress)
            };
        }

        public void SetSession(CurrentSession session)
        {
            _session = session;
        }

        private void ApplyUserHeaders(HttpRequestMessage request)
        {
            if (_session == null) return;

            request.Headers.Add("X-UserId", _session.UserId.ToString());
            request.Headers.Add("X-Username", _session.Username);
            request.Headers.Add("X-IsAdmin", _session.IsAdmin ? "true" : "false");
        }

        private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
        {
            ApplyUserHeaders(request);
            return await _http.SendAsync(request);
        }

        // ----- DTOs match your API Dtos -----

        public record LoginRequest(string Username, string Password);
        public record LoginResponse(int UserId, string Username, bool IsAdmin);

        public record TicketListItemDto(
            int Id,
            string TicketNumber,
            string Subject,
            string Priority,
            string Status,
            DateTime CreatedDateUtc,
            string? AssignedTo);

        public record TicketDetailDto(
            int Id,
            string TicketNumber,
            string Subject,
            string Description,
            string Priority,
            string Status,
            DateTime CreatedDateUtc,
            string CreatedBy,
            string? AssignedTo,
            List<TicketCommentDto> Comments,
            List<TicketStatusHistoryDto> History);

        public record TicketCommentDto(
            int Id,
            string CommentText,
            bool IsInternal,
            DateTime CommentedAtUtc,
            string CommentedBy);

        public record TicketStatusHistoryDto(
            int Id,
            string FromStatus,
            string ToStatus,
            DateTime UpdatedAtUtc,
            string ChangedBy,
            string? Note);

        public record CreateTicketRequest(
            string Subject,
            string Description,
            string Priority);

        public record AssignTicketRequest(int AdminUserId);
        public record UpdateStatusRequest(string NewStatus, string? Note);
        public record AddCommentRequest(string CommentText, bool IsInternal);

        // Example login (adjust to your actual endpoint)
        public async Task<CurrentSession?> LoginAsync(string username, string password)
        {
            var req = new LoginRequest(username, password);
            var response = await _http.PostAsJsonAsync("api/auth/login", req);
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (login == null) return null;

            var session = new CurrentSession(login.UserId, login.Username, login.IsAdmin);
            SetSession(session);
            return session;
        }

        public async Task<List<TicketListItemDto>> GetTicketsAsync()
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "api/tickets");
            var response = await SendAsync(request);
            response.EnsureSuccessStatusCode();

            var list = await response.Content.ReadFromJsonAsync<List<TicketListItemDto>>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return list ?? new List<TicketListItemDto>();
        }

        public async Task<TicketDetailDto?> GetTicketDetailsAsync(int id)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/tickets/{id}");
            var response = await SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<TicketDetailDto>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<bool> CreateTicketAsync(CreateTicketRequest req)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/tickets")
            {
                Content = JsonContent.Create(req)
            };
            var response = await SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AssignTicketAsync(int ticketId, int adminUserId)
        {
            var body = new AssignTicketRequest(adminUserId);
            var request = new HttpRequestMessage(HttpMethod.Put, $"api/tickets/{ticketId}/assign")
            {
                Content = JsonContent.Create(body)
            };
            var response = await SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateStatusAsync(int ticketId, string newStatus, string? note)
        {
            var body = new UpdateStatusRequest(newStatus, note);
            var request = new HttpRequestMessage(HttpMethod.Put, $"api/tickets/{ticketId}/status")
            {
                Content = JsonContent.Create(body)
            };
            var response = await SendAsync(request);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> AddCommentAsync(int ticketId, string text, bool isInternal)
        {
            var body = new AddCommentRequest(text, isInternal);
            var request = new HttpRequestMessage(HttpMethod.Post, $"api/tickets/{ticketId}/comments")
            {
                Content = JsonContent.Create(body)
            };
            var response = await SendAsync(request);
            return response.IsSuccessStatusCode;
        }
    }
}