namespace SupportTicketSystem.Application.Dtos;

public class TicketDto
{
    public required Guid Id { get; set; }
    public required Guid UserId { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public required string Status { get; set; }
    public required string Priority { get; set; }
    public Guid? AssignedAgentId { get; set; }
    public DateTime CreatedAt { get; set; }
}