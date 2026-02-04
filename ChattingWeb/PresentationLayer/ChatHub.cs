using Microsoft.AspNetCore.SignalR;
using BusinessLayer;

namespace PresentationLayer
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task JoinChat(string userName)
        {
            var user = await _chatService.JoinChat(Context.ConnectionId, userName);

            var history = await _chatService.GetMessages();

            await Clients.Caller.SendAsync("ReceiveHistory", history);
            await Clients.Others.SendAsync(
                "ReceiveNotification",
                $"{user.UserName} joined the chat"
            );

            await Clients.Caller.SendAsync(
                "ReceiveSelf",
                new
                {
                    user.UserID,
                    user.UserName
                }
            );
        }

        public async Task SendMessage(string message)
        {
            var dto = await _chatService.SendMessage(
                Context.ConnectionId, 
                message);

            await Clients.All.SendAsync("ReceiveMessage", dto);
        }

        public async Task SendImage(string imagePath)
        {
            var dto = await _chatService.SendImage(
                Context.ConnectionId,
                imagePath
            );

            await Clients.All.SendAsync("ReceiveMessage", dto);
        }

        public async Task SendFile(string filePath)
        {
            var dto = await _chatService.SendFile(
                Context.ConnectionId,
                filePath
            );

            await Clients.All.SendAsync("ReceiveMessage", dto);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = await _chatService.LeaveChat(Context.ConnectionId);

            if (user != null)
                await Clients.All.SendAsync(
                    "ReceiveNotification",
                    $"{user.UserName} left the chat"
                );

            await base.OnDisconnectedAsync(exception);
        }
    }
}
