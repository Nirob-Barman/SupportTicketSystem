using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.Api.Attributes;
using SupportTicketSystem.Api.Extensions;
using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Domain.Constants;

namespace SupportTicketSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        [HttpPost]
        //[HasPermission(PermissionNames.TicketsCreate)]
        public IActionResult CreateTicket([FromBody] CreateTicketDto createTicketDto)
        {
            var userId = User.GetUserId();

            var ticket = _ticketService.CreateTicket(userId, createTicketDto);

            return CreatedAtAction(nameof(CreateTicket), new { id = ticket.Id }, ticket);
        }

        [HttpGet]
        public IActionResult GetMyTickets()
        {
            var userId = User.GetUserId();

            var tickets = _ticketService.GetMyTickets(userId);

            return Ok(tickets);
        }
    }
}
