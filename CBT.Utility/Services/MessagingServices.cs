using CBT.DataAccess.Repository.IRepository;
using CBT.Models;
using CBT.Models.DTO;
using CBT.Utility.Hubs;
using CBT.Utility.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace CBT.Utility.Services
{
    public class MessagingService : IMessagingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<MessageHub> _hubContext;

        public MessagingService(
            IUnitOfWork unitOfWork,
            IHubContext<MessageHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
        }

        public async Task SendMessageAsync(MessageDto dto)
        {
            var message = new Message
            {
                SenderId = dto.SenderId,
                ReceiverId = dto.ReceiverId,
                Content = dto.Content,
                SentAt = DateTime.UtcNow
            };

            _unitOfWork.Messages.Add(message);
            _unitOfWork.Save();

            await _hubContext.Clients
                .Group(dto.ReceiverId)
                .SendAsync("ReceiveMessage", dto);
        }
    }
}
