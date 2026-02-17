using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBT.Models.DTO
{
    public class ProctorLogDto
    {
        public int Id { get; set; }
        public int ExamSessionId { get; set; }
        public string ExamSession { get; set; } = string.Empty;
        public string EventType { get; set; }
        public string? ScreenshotUrl { get; set; }
     //   public string? UserId { get; set; } // Identity user ID
        public DateTime? LoggedAt { get; set; }
    }

}
