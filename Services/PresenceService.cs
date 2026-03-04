using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace ChatApp.Services

{
    public class PresenceService
    {

        private static readonly ConcurrentDictionary<string, string> _onlineUsers
            = new();

        public void UserConnected(string userId, string connectionId)
        {
            _onlineUsers[userId] = connectionId;
        }

        public void UserDisconnected(string userId)
        {
            _onlineUsers.TryRemove(userId, out _);
        }

        public bool IsOnline(string userId)
        {
            return _onlineUsers.ContainsKey(userId);
        }

        public string? GetConnectionId(string userId)
        {
            _onlineUsers.TryGetValue(userId, out var connectionId);
            return connectionId;
        }
    }
}
