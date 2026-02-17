using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CBT.Models;

namespace CBT.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        IRepository<Exam> Exams { get; }
        IRepository<ExamResult> ExamResults { get; }
        IRepository<ExamSession> ExamSessions { get; }
        IRepository<ExamType> ExamTypes { get; }
        IRepository<Grade> Grades { get; }
        IRepository<Message> Messages { get; }
        IRepository<Notification> Notifications { get; }
        IRepository<Option> Options { get; }
        IRepository<ProctorLog> ProctorLogs { get; }
        IRepository<Question> Questions { get; }
        IRepository<Response> Responses { get; }
        IRepository<Subject> Subjects { get; }

        int Save();
        Task<int> SaveAsync();
    }
}
