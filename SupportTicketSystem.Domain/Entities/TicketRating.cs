using SupportTicketSystem.Domain.Common;

namespace SupportTicketSystem.Domain.Entities
{
    public class TicketRating : BaseEntity
    {
        public Guid TicketId { get; private set; }

        public Ticket Ticket { get; private set; } = null!;

        public Guid CustomerId { get; private set; }

        public User Customer { get; private set; } = null!;

        public int Rating { get; private set; }

        public string? Feedback { get; private set; }

        private TicketRating()
        {
        }

        public TicketRating(
            Guid ticketId,
            Guid customerId,
            int rating,
            string? feedback = null)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(
                    nameof(rating),
                    "Rating must be between 1 and 5.");

            TicketId = ticketId;
            CustomerId = customerId;
            Rating = rating;
            Feedback = feedback;
        }

        public void UpdateRating(int rating, string? feedback)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentOutOfRangeException(
                    nameof(rating),
                    "Rating must be between 1 and 5.");

            Rating = rating;
            Feedback = feedback;

            MarkAsUpdated();
        }
    }
}
