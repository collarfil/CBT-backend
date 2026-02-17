using Microsoft.EntityFrameworkCore;
using CBT.Models;
namespace CBTWeb.Data
{
    public class CBTAppDbContext:DbContext
    {
        public CBTAppDbContext(DbContextOptions<CBTAppDbContext>options):base(options)
        {
            
        }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamSession> ExamSessions { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Response> Responses { get; set; }
        public DbSet<ExamType> ExamTypes { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<ProctorLog> ProctorLogs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
    }
}
