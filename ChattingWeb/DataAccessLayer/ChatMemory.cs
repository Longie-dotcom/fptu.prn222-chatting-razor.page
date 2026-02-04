using Domain.Chat;
using System.Collections.Concurrent;

namespace DataAccessLayer
{
    public static class ChatMemory
    {
        #region Attributes
        private static readonly ConcurrentDictionary<string, User> _users
            = new();
        #endregion

        #region Properties
        #endregion

        #region Methods
        public static User AddUser(string connectionId, string userName)
        {
            var user = new User
            {
                UserID = Guid.NewGuid(),
                UserName = userName
            };

            _users[connectionId] = user;
            return user;
        }

        public static User? GetUser(string connectionId)
        {
            _users.TryGetValue(connectionId, out var user);
            return user;
        }

        public static void RemoveUser(string connectionId)
        {
            _users.TryRemove(connectionId, out _);
        }

        public static Message AddUserMessage(
            string connectionId,
            string content,
            MessageType type)
        {
            var user = GetUser(connectionId)
                ?? throw new InvalidOperationException("User not found");

            var message = new Message
            {
                MessageID = Guid.NewGuid(),
                MessageContent = content,
                TimeStamp = DateTime.UtcNow,
                MessageType = type,
                UserName = user.UserName,
                UserID = user.UserID
            };

            user.Message.Add(message);
            return message;
        }

        public static IReadOnlyList<Message> GetAllMessages()
        {
            return _users.Values
                .SelectMany(u => u.Message)
                .OrderBy(m => m.TimeStamp)
                .ToList();
        }
        #endregion
    }
}
