using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Interfaces;

public interface ITicketRepository
{
    Ticket CreateTicket(Ticket ticket);

    Ticket? GetTicketById(Guid id);
}