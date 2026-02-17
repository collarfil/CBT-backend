using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBT.Models.DTO
{
    public class ResponseDto
    {
        public int Id { get; set; }

        public int ExamSessionId { get; set; }
        public string ExamSessionCode { get; set; }

        public int QuestionId { get; set; }
        public string QuestionText { get; set; }

        public int? SelectedOptionId { get; set; }
        public string? SelectedOptionText { get; set; }

        public string? AnswerText { get; set; }

        public decimal? ScoreAwarded { get; set; }
        public bool IsAutoGraded { get; set; }
    }

}
