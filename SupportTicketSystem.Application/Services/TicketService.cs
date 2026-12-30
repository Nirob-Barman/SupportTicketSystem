using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Mappings;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    public TicketDto CreateTicket(
        Guid userId,
        CreateTicketDto createTicketDto)
    {
        var ticket = new Ticket(
            userId: userId,
            title: createTicketDto.Title,
            description: createTicketDto.Description,
            category: createTicketDto.Category,
            status: TicketStatus.Open,
            priority: TicketPriority.Medium
        );

        var createdTicket = _ticketRepository.CreateTicket(ticket);

        return createdTicket.ToDto();
    }

    public List<TicketDto> GetMyTickets(Guid userId)
    {
        var tickets = _ticketRepository.GetTicketsByUserId(userId);

        return tickets.Select(t => t.ToDto()).ToList();
    }
}