using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CBT.Models;
using CBT.Models.DTO;
using CBT.DataAccess.Repository.IRepository;
using CBT.Utility.Services.Interfaces;

namespace CBT.Utility.Services
{
    public class ProctoringService : IProctoringService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProctoringService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task LogEventAsync(ProctorLogDto dto)
        {
            var log = new ProctorLog
            {
                ExamSessionId = dto.ExamSessionId,
                EventType = dto.EventType,
                ScreenshotUrl = dto.ScreenshotUrl,
                LoggedAt = DateTime.UtcNow,
                //UserId = dto.UserId
            };

            _unitOfWork.ProctorLogs.Add(log);
            await _unitOfWork.SaveAsync();
        }


    }
}


