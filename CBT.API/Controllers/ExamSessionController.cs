using CBT.DataAccess.Repository.IRepository;
using CBT.Models;
using CBT.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CBT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExamSessionController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExamSessionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/examsessions
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var examSessions = _unitOfWork.ExamSessions.GetAll(includeProperties: "Exam")
                    .Select(es => new ExamSessionDto
                    {
                        Id = es.Id,
                        ExamId = es.ExamId,
                        StartTime = es.StartTime,
                        EndTime = es.EndTime,
                        IsCompleted = es.IsCompleted,
                        Exam = es.Exam?.Title
                    });

                return Ok(examSessions);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/examsessions/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var examSession = _unitOfWork.ExamSessions.GetFirstOrDefault(es => es.Id == id, "Exam");

                if (examSession == null)
                    return NotFound($"ExamSession with Id={id} not found");

                var dto = new ExamSessionDto
                {
                    Id = examSession.Id,
                    ExamId = examSession.ExamId,
                    StartTime = examSession.StartTime,
                    EndTime = examSession.EndTime,
                    IsCompleted = examSession.IsCompleted,
                    Exam = examSession.Exam?.Title
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving exam session: {ex.Message}");
            }
        }

        // GET: api/examsessions/exam/5
        [HttpGet("exam/{examId}")]
        public IActionResult GetByExamId(int examId)
        {
            try
            {
                var examSessions = _unitOfWork.ExamSessions
                    .GetAll(es => es.ExamId == examId, includeProperties: "Exam")
                    .Select(es => new ExamSessionDto
                    {
                        Id = es.Id,
                        ExamId = es.ExamId,
                        StartTime = es.StartTime,
                        EndTime = es.EndTime,
                        IsCompleted = es.IsCompleted,
                        Exam = es.Exam?.Title
                    });

                if (!examSessions.Any())
                    return NotFound($"No sessions found for Exam Id={examId}");

                return Ok(examSessions);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving exam sessions: {ex.Message}");
            }
        }

        // GET: api/examsessions/active
        [HttpGet("active")]
        public IActionResult GetActiveSessions()
        {
            try
            {
                var now = DateTime.Now;
                var activeSessions = _unitOfWork.ExamSessions
                    .GetAll(es => es.StartTime <= now && es.EndTime >= now && !es.IsCompleted,
                           includeProperties: "Exam")
                    .Select(es => new ExamSessionDto
                    {
                        Id = es.Id,
                        ExamId = es.ExamId,
                        StartTime = es.StartTime,
                        EndTime = es.EndTime,
                        IsCompleted = es.IsCompleted,
                        Exam = es.Exam?.Title
                    });

                return Ok(activeSessions);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving active sessions: {ex.Message}");
            }
        }

        // UPSERT: api/examsessions
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] ExamSessionDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid exam session data");

            try
            {
                var examSession = _unitOfWork.ExamSessions.GetFirstOrDefault(es => es.Id == dto.Id);

                if (examSession == null)
                {
                    // Create new
                    examSession = new ExamSession
                    {
                        ExamId = dto.ExamId,
                        StartTime = dto.StartTime,
                        EndTime = dto.EndTime,
                        IsCompleted = dto.IsCompleted
                    };
                    _unitOfWork.ExamSessions.Add(examSession);
                }
                else
                {
                    // Update existing
                    examSession.ExamId = dto.ExamId;
                    examSession.StartTime = dto.StartTime;
                    examSession.EndTime = dto.EndTime;
                    examSession.IsCompleted = dto.IsCompleted;
                }

                _unitOfWork.Save();
                return Ok("Exam session upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving exam session: {ex.Message}");
            }
        }

        // PATCH: api/examsessions/5/complete
        [HttpPatch("{id}/complete")]
        public IActionResult MarkAsCompleted(int id)
        {
            try
            {
                var examSession = _unitOfWork.ExamSessions.GetFirstOrDefault(es => es.Id == id);
                if (examSession == null)
                    return NotFound($"ExamSession with Id={id} not found");

                examSession.IsCompleted = true;
                _unitOfWork.Save();

                return Ok("Exam session marked as completed");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error updating exam session: {ex.Message}");
            }
        }

        // DELETE: api/examsessions/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var examSession = _unitOfWork.ExamSessions.GetFirstOrDefault(es => es.Id == id);
                if (examSession == null)
                    return NotFound($"ExamSession with Id={id} not found");

                _unitOfWork.ExamSessions.Remove(examSession);
                _unitOfWork.Save();

                return Ok("Exam session deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting exam session: {ex.Message}");
            }
        }
    }
}