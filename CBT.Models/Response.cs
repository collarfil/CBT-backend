namespace CBT.Models
{
    public class Response
    {
        public int Id { get; set; }
        public int ExamSessionId { get; set; }
        public int QuestionId { get; set; }
        public string? AnswerText { get; set; }
        public int? SelectedOptionId { get; set; }
        public string? WorkingSteps { get; set; }     
        public string? UploadedImagePath { get; set; } 
        public decimal? ScoreAwarded { get; set; }
        public bool IsAutoScored { get; set; }
        public ExamSession ExamSession { get; set; }
        public Question Question { get; set; }
        public Option SelectedOption { get; set; }
    }
}
