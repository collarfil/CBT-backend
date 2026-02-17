using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CBT.Utility.Hubs
{
    public class MessageHub : Hub
    {
        // Each user joins their own group
        public async Task JoinUser(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }

        public async Task LeaveUser(string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
        }

        // Send message to a user
        public async Task SendMessage(string receiverId, object messageDto)
        {
            await Clients.Group(receiverId)
                .SendAsync("ReceiveMessage", messageDto);
        }
    }
}
