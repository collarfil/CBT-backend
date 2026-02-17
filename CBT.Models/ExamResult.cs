namespace CBT.Models
{
    public class ExamResult
    {
        public int Id { get; set; }
        public string? Name { get; set; } = null;
        public int ExamSessionId { get; set; }
        public double Score { get; set; }
        public string? GradeRemark { get; set; } // e.g., Excellent, Pass, Fail
        public ExamSession ExamSession { get; set; }
    }
}
