

namespace CBT.Models
{
    public class ExamSession
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ExamId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsCompleted { get; set; }
        public Exam Exam { get; set; }
        public ICollection<Response> Responses { get; set; }
        public ICollection<ExamResult> Results { get; set; }
    }
}
