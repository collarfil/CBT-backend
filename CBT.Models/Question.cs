

namespace CBT.Models
{
    public class Question
    {    
        public int Id { get; set; }
        public string Text { get; set; }
        public string? DiagramPath { get; set; }  // optional image upload
        public QuestionType Type { get; set; } // MCQ or Essay
        public int ExamId { get; set; }
        public Exam Exam { get; set; }
        public string? ExpectedAnswer { get; set; }     // for theory/numeric
        public string? ScoringRubric { get; set; }       // keywords / logic
        public decimal MaxScore { get; set; } = 1;
        public ICollection<Option> Options { get; set; }
        public ICollection<Response> Responses { get; set; }
    }
    public enum QuestionType
    {
        MultipleChoice,
        Essay,
        ShortAnswer,
        Numeric,
        Mathematical,
        Formula,
        Drawing,
        ImageUpload
    }

}
