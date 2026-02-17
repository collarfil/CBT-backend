using CBT.DataAccess.Repository.IRepository;
using CBT.Models;
using CBT.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CBT.API.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class ExamsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExamsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/exams
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var exams = _unitOfWork.Exams.GetAll(includeProperties: "ExamType,Subject")
                    .Select(e => new ExamDto
                    {
                        Id = e.Id,
                        ExamTypeId = e.ExamTypeId,
                        ExamTypeName = e.ExamType?.Name,
                        SubjectId = e.SubjectId,
                        SubjectName = e.Subject?.Name,
                        Title = e.Title,
                        StartTime = e.StartTime,
                        DurationMinutes = e.DurationMinutes
                    });

                return Ok(exams);
            }
            catch (Exception ex)
            {
                // Log error here
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
            finally
            {
                // Optional cleanup logic
            }
        }

        // GET: api/exams/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var exam = _unitOfWork.Exams.GetFirstOrDefault(e => e.Id == id, "ExamType,Subject");

                if (exam == null)
                    return NotFound($"Exam with Id={id} not found");

                var dto = new ExamDto
                {
                    Id = exam.Id,
                    ExamTypeId = exam.ExamTypeId,
                    ExamTypeName = exam.ExamType?.Name,
                    SubjectId = exam.SubjectId,
                    SubjectName = exam.Subject?.Name,
                    Title = exam.Title,
                    StartTime = exam.StartTime,
                    DurationMinutes = exam.DurationMinutes
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving exam: {ex.Message}");
            }
        }

        // UPSERT: api/exams
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] ExamDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid exam data");

            try
            {
                var exam = _unitOfWork.Exams.GetFirstOrDefault(e => e.Id == dto.Id);

                if (exam == null)
                {
                    // Create new
                    exam = new Exam
                    {
                        ExamTypeId = dto.ExamTypeId,
                        SubjectId = dto.SubjectId,
                        Title = dto.Title,
                        StartTime = dto.StartTime,
                        DurationMinutes = dto.DurationMinutes
                    };
                    _unitOfWork.Exams.Add(exam);
                }
                else
                {
                    // Update existing
                    exam.ExamTypeId = dto.ExamTypeId;
                    exam.SubjectId = dto.SubjectId;
                    exam.Title = dto.Title;
                    exam.StartTime = dto.StartTime;
                    exam.DurationMinutes = dto.DurationMinutes;
                }

                _unitOfWork.Save();
                return Ok("Exam upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving exam: {ex.Message}");
            }
        }

        // DELETE: api/exams/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var exam = _unitOfWork.Exams.GetFirstOrDefault(e => e.Id == id);
                if (exam == null)
                    return NotFound($"Exam with Id={id} not found");

                _unitOfWork.Exams.Remove(exam);
                _unitOfWork.Save();

                return Ok("Exam deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting exam: {ex.Message}");
            }
        }
    }
}
