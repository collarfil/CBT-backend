using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CBT.Models.DTO
{
    public class ExamDto
{
    public int Id { get; set; }

    public int ExamTypeId { get; set; }
    public string ExamTypeName { get; set; }

    public int SubjectId { get; set; }
    public string SubjectName { get; set; }

    public string Title { get; set; }
    public DateTime StartTime { get; set; }
    public int DurationMinutes { get; set; }
}

}
