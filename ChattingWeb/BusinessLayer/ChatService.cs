
using DataAccessLayer;
using Domain.Chat;

namespace BusinessLayer
{
    public class ChatService : IChatService
    {
        #region Attributes
        #endregion

        #region Properties
        #endregion

        public ChatService() { }

        #region Methods
        public Task<IReadOnlyList<ChatMessageDTO>> GetMessages()
        {
            var messages = ChatMemory.GetAllMessages();

            var dtos = messages.Select(msg =>
            {
                var content = msg.MessageContent;

                if (msg.MessageType is MessageType.Image or MessageType.File)
                {
                    content = "/media/" + content;
                }

                return new ChatMessageDTO
                {
                    MessageID = msg.MessageID,
                    MessageContent = content,
                    TimeStamp = msg.TimeStamp,
                    UserID = msg.UserID,
                    UserName = msg.UserName,
                    MessageType = msg.MessageType
                };
            }).ToList();

            return Task.FromResult<IReadOnlyList<ChatMessageDTO>>(dtos);
        }

        public Task<User> JoinChat(string connectionId, string userName)
        {
            var user = ChatMemory.AddUser(connectionId, userName);

            ChatMemory.AddUserMessage(
                connectionId,
                $"{user.UserName} joined the chat",
                MessageType.Notification
            );

            return Task.FromResult(user);
        }

        public Task<ChatMessageDTO> SendMessage(string connectionId, string message)
        {
            var msg = ChatMemory.AddUserMessage(
                connectionId,
                message,
                MessageType.Message
            );

            var user = ChatMemory.GetUser(connectionId);

            var dto = new ChatMessageDTO
            {
                MessageID = msg.MessageID,
                MessageContent = msg.MessageContent,
                TimeStamp = msg.TimeStamp,
                MessageType = msg.MessageType,
                UserID = msg.UserID,
                UserName = user?.UserName ?? "Unknown"
            };

            return Task.FromResult(dto);
        }

        public Task<ChatMessageDTO> SendImage(
            string connectionId,
            string imagePath)
        {
            var msg = ChatMemory.AddUserMessage(
                connectionId,
                imagePath,
                MessageType.Image
            );

            var user = ChatMemory.GetUser(connectionId);

            return Task.FromResult(new ChatMessageDTO
            {
                MessageID = msg.MessageID,
                MessageContent = "/media/" + imagePath,
                TimeStamp = msg.TimeStamp,
                MessageType = msg.MessageType,
                UserID = msg.UserID,
                UserName = user?.UserName ?? "Unknown"
            });
        }

        public Task<ChatMessageDTO> SendFile(
            string connectionId,
            string filePath)
        {
            var msg = ChatMemory.AddUserMessage(
                connectionId,
                filePath,
                MessageType.File
            );

            var user = ChatMemory.GetUser(connectionId);

            return Task.FromResult(new ChatMessageDTO
            {
                MessageID = msg.MessageID,
                MessageContent = "/media/" + filePath,
                TimeStamp = msg.TimeStamp,
                MessageType = msg.MessageType,
                UserID = msg.UserID,
                UserName = user?.UserName ?? "Unknown"
            });
        }

        public Task<User?> LeaveChat(string connectionId)
        {
            var user = ChatMemory.GetUser(connectionId);

            if (user != null)
            {
                ChatMemory.AddUserMessage(
                    connectionId,
                    $"{user.UserName} left the chat",
                    MessageType.Notification
                );
            }

            ChatMemory.RemoveUser(connectionId);
            return Task.FromResult(user);
        }
        #endregion
    }
}
