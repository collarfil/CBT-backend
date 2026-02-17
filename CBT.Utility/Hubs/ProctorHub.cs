using CBT.Models.DTO;
using CBT.Utility.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace CBT.Utility.Hubs
{
    [Authorize] // Ensure only logged-in users can send events
    public class ProctorHub : Hub
    {
        private readonly IProctoringService _service;

        public ProctorHub(IProctoringService service)
        {
            _service = service;
        }

        public async Task JoinExamSession(string examSessionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"EXAM_{examSessionId}");
        }

        public async Task LeaveExamSession(string examSessionId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"EXAM_{examSessionId}");
        }

        public async Task SendProctorEvent(int examSessionId, string eventType, string? screenshotUrl = null)
        {
            // Grab userId from Identity
            var userId = Context.UserIdentifier;

            var dto = new ProctorLogDto
            {
                ExamSessionId = examSessionId,
                EventType = eventType,
                ScreenshotUrl = screenshotUrl,
                // UserId = userId
            };

            // 1. Save to DB
            await _service.LogEventAsync(dto);

            // 2. Broadcast to proctors ONLY
            await Clients.Group($"PROCTOR_{examSessionId}")
                .SendAsync("ReceiveProctorEvent", dto);
        }
    }
}