using CBT.DataAccess.Repository.IRepository;
using CBT.Models;
using CBT.Models.DTO;
using CBT.Utility.Hubs;
using CBT.Utility.Services.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace CBT.Utility.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<MessageHub> _hubContext;

        public NotificationService(
            IUnitOfWork unitOfWork,
            IHubContext<MessageHub> hubContext)
        {
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
        }

        public async Task CreateNotificationAsync(NotificationDto dto)
        {
            var notification = new Notification
            {
                Title = dto.Title,
                Content = dto.Content,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            _unitOfWork.Notifications.Add(notification);
            _unitOfWork.Save();

            await _hubContext.Clients
                .All
                .SendAsync("ReceiveNotification", dto);
        }
    }
}
