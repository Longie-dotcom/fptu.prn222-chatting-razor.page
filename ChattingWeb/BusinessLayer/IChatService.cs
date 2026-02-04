using Domain.Chat;

namespace BusinessLayer
{
    public interface IChatService
    {
        Task<IReadOnlyList<ChatMessageDTO>> GetMessages();

        Task<User> JoinChat(
            string connectionId,
            string userName);

        Task<ChatMessageDTO> SendMessage(
            string connectionId,
            string message);

        Task<ChatMessageDTO> SendImage(
            string connectionId, 
            string imagePath);

        Task<ChatMessageDTO> SendFile(
            string connectionId,
            string filePath);

        Task<User?> LeaveChat(
            string connectionId);
    }
}
