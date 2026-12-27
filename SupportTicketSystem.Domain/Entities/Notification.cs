using SupportTicketSystem.Domain.Common;
using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities;

public class Notification(Guid ticketId, Guid userId, string message, NotificationType type) : BaseEntity {	
	public Guid TicketId { get; private set; } = ticketId;
	public Guid UserId { get; private set; } = userId;
	public string Message { get; private set; } = NormalizeRequiredString(message);
	public NotificationType Type { get; private set; } = type;
	public bool IsRead { get; private set; } = false;
	public DateTime? ReadAt { get; private set; }

	public void MarkAsRead() 
	{
		if (IsRead) {
			throw new InvalidOperationException(
			    $"Notification was already read at {ReadAt}.");
		}

		IsRead = true;
		ReadAt = DateTime.UtcNow;
	}
}
