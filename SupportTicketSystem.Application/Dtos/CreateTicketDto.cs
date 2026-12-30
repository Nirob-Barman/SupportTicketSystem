namespace SupportTicketSystem.Application.Dtos;

public class CreateTicketDto
{
    public required string Title { get; set; }

    public required string Description { get; set; }

    public required string Category { get; set; }
}