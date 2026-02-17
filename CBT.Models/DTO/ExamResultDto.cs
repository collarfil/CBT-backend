using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBT.Models.DTO
{
    public class ExamResultDto
    {
        public int Id { get; set; }
        public int ExamSessionId { get; set; }
        public double Score { get; set; }
        public string GradeRemark { get; set; } // e.g., Excellent, Pass, Fail
        public string ExamSession { get; set; }
    }
}
