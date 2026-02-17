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
    public class SubjectController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubjectController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Subject
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var subjects = _unitOfWork.Subjects.GetAll(includeProperties: "Grade")
                    .Select(s => new SubjectDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        GradeId = s.GradeId,
                        Grade = s.Grade?.Name ?? string.Empty
                    });

                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/Subject/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var subject = _unitOfWork.Subjects.GetFirstOrDefault(s => s.Id == id, "Grade,Exams");

                if (subject == null)
                    return NotFound($"Subject with Id={id} not found");

                var dto = new SubjectDto
                {
                    Id = subject.Id,
                    Name = subject.Name,
                    GradeId = subject.GradeId,
                    Grade = subject.Grade?.Name ?? string.Empty
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving subject: {ex.Message}");
            }
        }

        // GET: api/Subject/grade/5
        [HttpGet("grade/{gradeId}")]
        public IActionResult GetByGradeId(int gradeId)
        {
            try
            {
                var subjects = _unitOfWork.Subjects
                    .GetAll(s => s.GradeId == gradeId, includeProperties: "Grade")
                    .Select(s => new SubjectDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        GradeId = s.GradeId,
                        Grade = s.Grade?.Name ?? string.Empty
                    });

                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving subjects: {ex.Message}");
            }
        }

        // GET: api/Subject/search?name=math
        [HttpGet("search")]
        public IActionResult SearchByName([FromQuery] string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return BadRequest("Search term cannot be empty");

                var subjects = _unitOfWork.Subjects
                    .GetAll(s => s.Name.Contains(name), includeProperties: "Grade")
                    .Select(s => new SubjectDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        GradeId = s.GradeId,
                        Grade = s.Grade?.Name ?? string.Empty
                    });

                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error searching subjects: {ex.Message}");
            }
        }

        // GET: api/Subject/5/exams
        [HttpGet("{id}/exams")]
        public IActionResult GetExamsBySubjectId(int id)
        {
            try
            {
                var subject = _unitOfWork.Subjects.GetFirstOrDefault(s => s.Id == id, "Exams");
                if (subject == null)
                    return NotFound($"Subject with Id={id} not found");

                var exams = subject.Exams?.Select(e => new
                {
                    Id = e.Id,
                    Title = e.Title,
                    StartTime = e.StartTime,
                    DurationMinutes = e.DurationMinutes
                }) ?? Enumerable.Empty<object>();

                return Ok(exams);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving exams: {ex.Message}");
            }
        }

        // UPSERT: api/Subject
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] SubjectDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid subject data");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Subject name is required");

            if (dto.GradeId <= 0)
                return BadRequest("Valid Grade ID is required");

            try
            {
                var subject = _unitOfWork.Subjects.GetFirstOrDefault(s => s.Id == dto.Id);

                if (subject == null)
                {
                    // Create new
                    subject = new Subject
                    {
                        Name = dto.Name,
                        GradeId = dto.GradeId
                    };
                    _unitOfWork.Subjects.Add(subject);
                }
                else
                {
                    // Update existing
                    subject.Name = dto.Name;
                    subject.GradeId = dto.GradeId;
                }

                _unitOfWork.Save();
                return Ok("Subject upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving subject: {ex.Message}");
            }
        }

        // DELETE: api/Subject/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var subject = _unitOfWork.Subjects.GetFirstOrDefault(s => s.Id == id, "Exams");
                if (subject == null)
                    return NotFound($"Subject with Id={id} not found");

                // Check if subject has exams before deletion
                if (subject.Exams != null && subject.Exams.Any())
                    return BadRequest($"Cannot delete subject. It has {subject.Exams.Count} exam(s).");

                _unitOfWork.Subjects.Remove(subject);
                _unitOfWork.Save();

                return Ok("Subject deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting subject: {ex.Message}");
            }
        }
    }
}