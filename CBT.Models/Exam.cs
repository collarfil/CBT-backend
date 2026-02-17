namespace CBT.Models
{
    public class Exam
    {
        public int Id { get; set; }
        public int ExamTypeId { get; set; }
        public ExamType ExamType { get; set; }
        public string Title { get; set; }
        public DateTime StartTime { get; set; }
        public int DurationMinutes { get; set; }
        public int SubjectId { get; set; }
        public Subject Subject { get; set; }
        public ICollection<Question> Questions { get; set; }
        public ICollection<ExamSession> Sessions { get; set; }
    }
}
