

using ChatApp.Enums;

namespace ChatApp.Models
{
    public class Message
    {
        public Guid Id { get; set; }
        public Guid ConversationId { get; set; }
        public Conversation Conversation { get; set; }

        public Guid SenderId { get; set; }
        public ApplicationUser Sender { get; set; }

        public string Content { get; set; }
        public MessageType MessageType { get; set; }
        public MessageStatus Status { get; set; }

        public DateTime SentAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? SeenAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}