

using System.Security.Claims;
using ChatApp.Enums;
using ChatApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ChatApp.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly MessageService _messageService;
        private readonly PresenceService _presence;

        public ChatHub(MessageService messageService, PresenceService presence)
        {
            _messageService = messageService;
            _presence = presence;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                _presence.UserConnected(userId, Context.ConnectionId);
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                _presence.UserDisconnected(userId);
            }
            await base.OnDisconnectedAsync(exception);
        }

        // إرسال رسالة
        public async Task SendMessage(Guid conversationId, string content, int messageType)
        {
            var senderId = Guid.Parse(Context.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var type = (MessageType)messageType;

            var message = await _messageService.SendMessageAsync(senderId, conversationId, content, type);

            // يمكن إرسال نسخة للمرسل إذا أردت Live Update
            await Clients.Caller.SendAsync("MessageSent", message);
        }

        // تحديث Seen
        public async Task MarkMessageAsSeen(Guid messageId)
        {
            var userId = Guid.Parse(Context.User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _messageService.MarkAsSeenAsync(messageId, userId);
        }
    }
}