namespace SupportTickets.Api.Dtos
{
    public record CreateTicketRequest(string Subject, string Description, string Priority);
    public record AssignTicketRequest(int AdminUserId);
    public record UpdateStatusRequest(string NewStatus, string? Note);
    public record AddCommentRequest(string CommentText, bool IsInternal = false);

    public record TicketListItemDto(
        int Id,
        string TicketNumber,
        string Subject,
        string Priority,
        string Status,
        DateTime CreatedDateUtc,
        string? AssignedTo
    );

    public record TicketCommentDto(
        int Id,
        string CommentText,
        bool IsInternal,
        DateTime CreatedAtUtc,
        string CreatedBy
    );

    public record TicketStatusHistoryDto(
        int Id,
        string FromStatus,
        string ToStatus,
        DateTime UpdatedAtUtc,
        string UpdatedBy,
        string? Note
    );

    public record TicketDetailDto(
        int Id,
        string TicketNumber,
        string Subject,
        string Description,
        string Priority,
        string Status,
        DateTime CreatedDateUtc,
        string CreatedBy,
        string? AssignedAdmin,
        IReadOnlyList<TicketCommentDto> Comments,
        IReadOnlyList<TicketStatusHistoryDto> History
    );
}