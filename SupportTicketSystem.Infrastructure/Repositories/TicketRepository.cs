using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Entities;
using SupportTicketSystem.Infrastructure.Persistence;

namespace SupportTicketSystem.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public Ticket CreateTicket(Ticket ticket)
    {
        _context.Tickets.Add(ticket);
        _context.SaveChanges();

        return ticket;
    }

    public Ticket? GetTicketById(Guid id)
    {
        return _context.Tickets
            .SingleOrDefault(t => t.Id == id);
    }

    public List<Ticket> GetTicketsByUserId(Guid userId)
    {
        return _context.Tickets
            .AsNoTracking()
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToList();
    }
}