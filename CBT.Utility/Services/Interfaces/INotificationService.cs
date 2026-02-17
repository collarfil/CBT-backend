using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CBT.Models.DTO;

namespace CBT.Utility.Services.Interfaces
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(NotificationDto dto);
    }
}
