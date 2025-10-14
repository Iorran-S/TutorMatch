using Microsoft.AspNetCore.SignalR;

namespace TutorChat.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(string room, string user, string role, string message)
        {
            await Clients.Group(room).SendAsync("ReceiveMessage", user, role, message);
        }

        public async Task JoinRoom(string room)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, room);
            await Clients.Group(room).SendAsync("ReceiveMessage", "Sistema", "Sistema", $"Alguém entrou na sala {room}.");
        }

        public async Task LeaveRoom(string room)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, room);
            await Clients.Group(room).SendAsync("ReceiveMessage", "Sistema", "Sistema", $"Alguém saiu da sala {room}.");
        }
    }
}
