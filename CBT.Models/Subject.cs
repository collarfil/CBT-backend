using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CBT.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int GradeId { get; set; }
        [ValidateNever]
        public Grade? Grade { get; set; }
        public ICollection<Exam> Exams { get; set; }
    }
}
