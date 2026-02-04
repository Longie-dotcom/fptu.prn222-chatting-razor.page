namespace Domain.Chat
{
    public class User
    {
        public Guid UserID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public List<Message> Message { get; set; } = new List<Message>();
    }
}
