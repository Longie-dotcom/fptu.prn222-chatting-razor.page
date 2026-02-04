using Domain.Chat;

namespace BusinessLayer
{
    public class ChatMessageDTO
    {
        public Guid MessageID { get; set; }
        public string MessageContent { get; set; } = string.Empty;
        public DateTime TimeStamp { get; set; }
        public MessageType MessageType { get; set; }

        public Guid UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
