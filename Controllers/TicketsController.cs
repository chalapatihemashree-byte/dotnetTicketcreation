using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportTickets.Api.Data;
using SupportTickets.Api.Dtos;
using SupportTickets.Api.Infrastructure;
using SupportTickets.Api.Models;

namespace SupportTickets.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public TicketsController(AppDbContext db)
        {
            _db = db;
        }

        private static readonly HashSet<string> AllowedPriorities =
            new(StringComparer.OrdinalIgnoreCase) { "Low", "Medium", "High" };

        private static readonly HashSet<string> AllowedStatuses =
            new(StringComparer.OrdinalIgnoreCase) { "Open", "In Progress", "Closed" };

        private static bool IsValidTransition(string from, string to)
        {
            if (from.Equals(to, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Open -> In Progress -> Closed
            if (from.Equals("Open", StringComparison.OrdinalIgnoreCase) &&
                to.Equals("In Progress", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (from.Equals("In Progress", StringComparison.OrdinalIgnoreCase) &&
                to.Equals("Closed", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        // POST /api/tickets  (User creates ticket)
        [HttpPost]
        public async Task<ActionResult<TicketDetailDto>> Create([FromBody] CreateTicketRequest req)
        {
            var me = CurrentUserAccessor.FromHeaders(Request);

            if (string.IsNullOrWhiteSpace(req.Subject))
            {
                return BadRequest(new { message = "Subject is required." });
            }

            if (string.IsNullOrWhiteSpace(req.Description))
            {
                return BadRequest(new { message = "Description is required." });
            }

            if (string.IsNullOrWhiteSpace(req.Priority) || !AllowedPriorities.Contains(req.Priority))
            {
                return BadRequest(new { message = "Priority must be Low, Medium, or High." });
            }

            var creator = await _db.Users.FirstOrDefaultAsync(u => u.Id == me.UserId);
            if (creator == null)
            {
                return BadRequest(new { message = "Invalid user." });
            }

            var ticket = new Ticket
            {
                Subject = req.Subject.Trim(),
                Description = req.Description.Trim(),
                Priority = NormalizePriority(req.Priority),
                Status = "Open",
                CreatedDateUtc = DateTime.UtcNow, // server time
                CreatedByUserId = me.UserId,
                TicketNumber = string.Empty // will set after save
            };

            _db.Tickets.Add(ticket);
            await _db.SaveChangesAsync();

            // Auto-generate ticket number after Id exists
            ticket.TicketNumber = $"TCK-{ticket.Id:D6}";
            await _db.SaveChangesAsync();

            // Log history: created
            _db.TicketStatusHistories.Add(new TicketStatusHistory
            {
                TicketId = ticket.Id,
                FromStatus = "Open",
                ToStatus = "Open",
                ChangedByUserId = me.UserId,
                UpdatedAtUtc = DateTime.UtcNow,
                Note = "Ticket created"
            });
            await _db.SaveChangesAsync();

            return await GetDetailsInternal(ticket.Id, me);
        }

        // GET /api/tickets (role-based list)
        [HttpGet]
        public async Task<ActionResult<List<TicketListItemDto>>> List()
        {
            var me = CurrentUserAccessor.FromHeaders(Request);

            var query = _db.Tickets
                .AsNoTracking()
                .Include(t => t.AssignedToAdmin)
                .OrderByDescending(t => t.CreatedDateUtc)
                .AsQueryable();

            if (!me.IsAdmin)
            {
                query = query.Where(t => t.CreatedByUserId == me.UserId);
            }

            var items = await query
                .Select(t => new TicketListItemDto(
                    t.Id,
                    t.TicketNumber,
                    t.Subject,
                    t.Priority,
                    t.Status,
                    t.CreatedDateUtc,
                    t.AssignedToAdmin != null ? t.AssignedToAdmin.Username : null))
                .ToListAsync();

            return items;
        }

        // GET /api/tickets/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TicketDetailDto>> Details(int id)
        {
            var me = CurrentUserAccessor.FromHeaders(Request);
            return await GetDetailsInternal(id, me);
        }

        // PUT /api/tickets/{id}/assign (Admin only)
        [HttpPut("{id:int}/assign")]
        public async Task<ActionResult> Assign(int id, [FromBody] AssignTicketRequest req)
        {
            var me = CurrentUserAccessor.FromHeaders(Request);
            if (!me.IsAdmin)
            {
                return Forbid();
            }

            var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
            {
                return NotFound(new { message = "Ticket not found." });
            }

            // Only assign to Admin users
            var admin = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.AdminUserId && u.Role == UserRole.Admin);
            if (admin == null)
            {
                return BadRequest(new { message = "Invalid admin user." });
            }

            if (ticket.Status.Equals("Closed", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new { message = "Closed tickets cannot be modified." });
            }

            ticket.AssignedToAdminId = req.AdminUserId;
            await _db.SaveChangesAsync();

            return NoContent();
        }

        // PUT /api/tickets/{id}/status (Admin only)
        [HttpPut("{id:int}/status")]
        public async Task<ActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest req)
        {
            var me = CurrentUserAccessor.FromHeaders(Request);
            if (!me.IsAdmin)
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(req.NewStatus) || !AllowedStatuses.Contains(req.NewStatus))
            {
                return BadRequest(new { message = "Status must be Open, In Progress, or Closed." });
            }

            var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
            {
                return NotFound(new { message = "Ticket not found." });
            }

            if (ticket.Status.Equals("Closed", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new { message = "Closed tickets cannot be modified." });
            }

            var from = ticket.Status;
            var to = NormalizeStatus(req.NewStatus);

            if (!IsValidTransition(from, to))
            {
                return Conflict(new { message = $"Invalid status transition: {from} -> {to}" });
            }

            ticket.Status = to;

            _db.TicketStatusHistories.Add(new TicketStatusHistory
            {
                TicketId = ticket.Id,
                FromStatus = from,
                ToStatus = to,
                ChangedByUserId = me.UserId,
                UpdatedAtUtc = DateTime.UtcNow,
                Note = string.IsNullOrWhiteSpace(req.Note) ? null : req.Note.Trim()
            });

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // POST /api/tickets/{id}/comments (User only on own tickets; Admin on any; internal only admin)
        [HttpPost("{id:int}/comments")]
        public async Task<ActionResult> AddComment(int id, [FromBody] AddCommentRequest req)
        {
            var me = CurrentUserAccessor.FromHeaders(Request);

            if (string.IsNullOrWhiteSpace(req.CommentText))
            {
                return BadRequest(new { message = "CommentText is required." });
            }

            var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
            if (ticket == null)
            {
                return NotFound(new { message = "Ticket not found." });
            }

            if (ticket.Status.Equals("Closed", StringComparison.OrdinalIgnoreCase))
            {
                return Conflict(new { message = "Closed tickets cannot be modified." });
            }

            if (!me.IsAdmin && ticket.CreatedByUserId != me.UserId)
            {
                return Forbid();
            }

            if (req.IsInternal && !me.IsAdmin)
            {
                return Forbid();
            }

            _db.TicketComments.Add(new TicketComment
            {
                TicketId = id,
                CommentedByUserId = me.UserId,
                CommentText = req.CommentText.Trim(),
                IsInternal = req.IsInternal,
                CommentedAtUtc = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // ----------------- internal mapping -----------------

        private async Task<ActionResult<TicketDetailDto>> GetDetailsInternal(int id, CurrentUser me)
        {
            var ticket = await _db.Tickets
                .AsNoTracking()
                .Include(t => t.CreatedByUser)
                .Include(t => t.AssignedToAdmin)
                .Include(t => t.Comments).ThenInclude(c => c.CommentedByUser)
                .Include(t => t.StatusHistory).ThenInclude(h => h.ChangedByUser)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
            {
                return NotFound(new { message = "Ticket not found." });
            }

            if (!me.IsAdmin && ticket.CreatedByUserId != me.UserId)
            {
                return Forbid();
            }

            var comments = ticket.Comments
                .Where(c => me.IsAdmin || !c.IsInternal)
                .OrderBy(c => c.CommentedAtUtc)
                .Select(c => new TicketCommentDto(
                    c.Id,
                    c.CommentText,
                    c.IsInternal,
                    c.CommentedAtUtc,
                    c.CommentedByUser.Username))
                .ToList();

            var history = ticket.StatusHistory
                .OrderBy(h => h.UpdatedAtUtc)
                .Select(h => new TicketStatusHistoryDto(
                    h.Id,
                    h.FromStatus,
                    h.ToStatus,
                    h.UpdatedAtUtc,
                    h.ChangedByUser.Username,
                    h.Note))
                .ToList();

            return new TicketDetailDto(
                ticket.Id,
                ticket.TicketNumber,
                ticket.Subject,
                ticket.Description,
                ticket.Priority,
                ticket.Status,
                ticket.CreatedDateUtc,
                ticket.CreatedByUser.Username,
                ticket.AssignedToAdmin?.Username,
                comments,
                history);
        }

        private static string NormalizePriority(string p)
        {
            if (p.Equals("low", StringComparison.OrdinalIgnoreCase))
            {
                return "Low";
            }

            if (p.Equals("medium", StringComparison.OrdinalIgnoreCase))
            {
                return "Medium";
            }

            return "High";
        }

        private static string NormalizeStatus(string s)
        {
            if (s.Equals("open", StringComparison.OrdinalIgnoreCase))
            {
                return "Open";
            }

            if (s.Equals("in progress", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("inprogress", StringComparison.OrdinalIgnoreCase))
            {
                return "In Progress";
            }

            return "Closed";
        }
    }
}