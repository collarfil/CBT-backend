using System.ComponentModel.DataAnnotations;

namespace CBT.Models
{
    public class Grade
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public ICollection<Subject> Subjects { get; set; }
    }
}
