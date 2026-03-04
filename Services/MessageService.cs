

using ChatApp.Data;
using ChatApp.Enums;
using ChatApp.Hubs;
using ChatApp.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Services
{
    public class MessageService
    {
        private readonly ApplicationDbContext _context;
        private readonly PresenceService _presence;
        private readonly IHubContext<ChatHub> _hub;

        public MessageService(
            ApplicationDbContext context,
            PresenceService presence,
            IHubContext<ChatHub> hub)
        {
            _context = context;
            _presence = presence;
            _hub = hub;
        }

        // إرسال رسالة واحدة
        public async Task<Message> SendMessageAsync(
            Guid senderId,
            Guid conversationId,
            string content,
            MessageType type = MessageType.Text)
        {

            var message = new Message
            {
                Id = Guid.NewGuid(),
                ConversationId = conversationId,
                SenderId = senderId,
                Content = content,
                MessageType = type,
                Status = MessageStatus.Sent,
                SentAt = DateTime.UtcNow
            };
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // 3️⃣ Broadcast لكل المشاركين
            var participants = await _context.ConversationParticipants
                .Where(cp => cp.ConversationId == conversationId && cp.UserId != senderId)
                .Select(cp => cp.UserId)
                .ToListAsync();

            foreach (var userId in participants)
            {
                var connectionId = _presence.GetConnectionId(userId.ToString());

                if (connectionId != null)
                {
                    // Online → تحديث Status = Delivered
                    message.Status = MessageStatus.Delivered;
                    message.DeliveredAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    // إرسال عبر SignalR
                    await _hub.Clients.Client(connectionId)
                        .SendAsync("ReceiveMessage", message);
                }
                else
                {
                    // Offline → يمكن لاحقًا إرسال Push Notification
                }
            }

            return message;
        }

        // تحديث Status → Seen
        public async Task MarkAsSeenAsync(Guid messageId, Guid userId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null) return;

            message.Status = MessageStatus.Seen;
            message.SeenAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}