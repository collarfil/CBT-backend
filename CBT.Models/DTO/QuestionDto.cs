using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBT.Models.DTO
{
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
    public class QuestionDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public string? DiagramPath { get; set; }

        public QuestionType Type { get; set; }

        public int ExamId { get; set; }
        public string Exam { get; set; }

        public int OptionCount { get; set; }

        public decimal MaxScore { get; set; }
    }
   
}

