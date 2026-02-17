using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CBT.DataAccess.Repository.IRepository;
using CBT.Models;
using CBTWeb.Data;

namespace CBT.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CBTAppDbContext _db;

        public IRepository<Exam> Exams { get; private set; }
        public IRepository<ExamType> ExamTypes { get; private set; }
        public IRepository<ExamResult> ExamResults { get; private set; }
        public IRepository<ExamSession> ExamSessions { get; private set; }
        public IRepository<Grade> Grades { get; private set; }
        public IRepository<Message> Messages { get; private set; }
        public IRepository<Notification> Notifications { get; private set; }
        public IRepository<Option> Options { get; private set; }
        public IRepository<ProctorLog> ProctorLogs { get; private set; }
        public IRepository<Question> Questions { get; private set; }
        public IRepository<Response> Responses { get; private set; }
        public IRepository<Subject> Subjects { get; private set; }

        public UnitOfWork(CBTAppDbContext db)
        {
            _db = db;
            Exams = new Repository<Exam>(_db);
            ExamResults = new Repository<ExamResult>(_db);
            ExamSessions = new Repository<ExamSession>(_db);
            ExamTypes = new Repository<ExamType>(_db);
            Grades = new Repository<Grade>(_db);
            Messages = new Repository<Message>(_db);
            Notifications = new Repository<Notification>(_db);
            Options = new Repository<Option>(_db);
            ProctorLogs = new Repository<ProctorLog>(_db);
            Questions = new Repository<Question>(_db);
            Responses = new Repository<Response>(_db);
            Subjects = new Repository<Subject>(_db);
        }

        public int Save()
        {
            return _db.SaveChanges();
        }

        public void Dispose()
        {
            _db.Dispose();
        }

        public async Task <int> SaveAsync()
        {
            return await _db.SaveChangesAsync();
        }
    }
}
