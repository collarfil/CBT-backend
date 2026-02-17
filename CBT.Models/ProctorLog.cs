using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBT.Models
{
    public class ProctorLog
    {
        public int Id { get; set; }
        public int ExamSessionId { get; set; }
        public string EventType { get; set; }
        public string? ScreenshotUrl { get; set; }
        public DateTime LoggedAt { get; set; }
        public ExamSession ExamSession { get; set; }
    }
}
