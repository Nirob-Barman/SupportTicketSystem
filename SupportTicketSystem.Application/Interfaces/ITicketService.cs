using SupportTicketSystem.Application.Dtos;

namespace SupportTicketSystem.Application.Interfaces;

public interface ITicketService
{
    TicketDto CreateTicket(Guid userId, CreateTicketDto createTicketDto);
    List<TicketDto> GetMyTickets(Guid userId);
}