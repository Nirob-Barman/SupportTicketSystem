using SupportTicketSystem.Domain.Common;

namespace SupportTicketSystem.Domain.Entities
{
    public class Attachment : BaseEntity
    {
        public Guid TicketId { get; private set; }

        public Ticket Ticket { get; private set; } = null!;

        public Guid? TicketReplyId { get; private set; }

        public TicketReply? TicketReply { get; private set; }

        public Guid UploadedById { get; private set; }

        public User UploadedBy { get; private set; } = null!;

        public string FileName { get; private set; } = string.Empty;

        public string FileUrl { get; private set; } = string.Empty;

        public string ContentType { get; private set; } = string.Empty;

        public long FileSize { get; private set; }

        private Attachment()
        {
        }

        public Attachment(
            Guid ticketId,
            Guid uploadedById,
            string fileName,
            string fileUrl,
            string contentType,
            long fileSize,
            Guid? ticketReplyId = null)
        {
            TicketId = ticketId;
            UploadedById = uploadedById;
            FileName = fileName;
            FileUrl = fileUrl;
            ContentType = contentType;
            FileSize = fileSize;
            TicketReplyId = ticketReplyId;
        }
    }

}
