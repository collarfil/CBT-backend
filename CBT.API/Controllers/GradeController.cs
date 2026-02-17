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
    public class GradeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public GradeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/grades
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var grades = _unitOfWork.Grades.GetAll()
                    .Select(g => new GradeDto
                    {
                        Id = g.Id,
                        Name = g.Name
                    });

                return Ok(grades);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/grades/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var grade = _unitOfWork.Grades.GetFirstOrDefault(g => g.Id == id, "Subjects");

                if (grade == null)
                    return NotFound($"Grade with Id={id} not found");

                var dto = new GradeDto
                {
                    Id = grade.Id,
                    Name = grade.Name
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving grade: {ex.Message}");
            }
        }

        // GET: api/grades/5/subjects
        [HttpGet("{id}/subjects")]
        public IActionResult GetSubjectsByGradeId(int id)
        {
            try
            {
                var grade = _unitOfWork.Grades.GetFirstOrDefault(g => g.Id == id, "Subjects");
                if (grade == null)
                    return NotFound($"Grade with Id={id} not found");

                var subjects = grade.Subjects?.Select(s => new
                {
                    Id = s.Id,
                    Name = s.Name
                });

                return Ok(subjects);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving subjects: {ex.Message}");
            }
        }

        // GET: api/grades/search?name=grade10
        [HttpGet("search")]
        public IActionResult SearchByName([FromQuery] string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return BadRequest("Search term cannot be empty");

                var grades = _unitOfWork.Grades
                    .GetAll(g => g.Name.Contains(name))
                    .Select(g => new GradeDto
                    {
                        Id = g.Id,
                        Name = g.Name
                    });

                return Ok(grades);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error searching grades: {ex.Message}");
            }
        }

        // UPSERT: api/grades
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] GradeDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid grade data");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Grade name is required");

            try
            {
                var grade = _unitOfWork.Grades.GetFirstOrDefault(g => g.Id == dto.Id);

                if (grade == null)
                {
                    // Check for duplicate name
                    var existing = _unitOfWork.Grades.GetFirstOrDefault(g => g.Name == dto.Name);
                    if (existing != null)
                        return Conflict($"Grade with name '{dto.Name}' already exists");

                    // Create new
                    grade = new Grade
                    {
                        Name = dto.Name
                    };
                    _unitOfWork.Grades.Add(grade);
                }
                else
                {
                    // Check for duplicate name (excluding current record)
                    var existing = _unitOfWork.Grades.GetFirstOrDefault(g => g.Name == dto.Name && g.Id != dto.Id);
                    if (existing != null)
                        return Conflict($"Grade with name '{dto.Name}' already exists");

                    // Update existing
                    grade.Name = dto.Name;
                }

                _unitOfWork.Save();
                return Ok("Grade upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving grade: {ex.Message}");
            }
        }

        // DELETE: api/grades/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var grade = _unitOfWork.Grades.GetFirstOrDefault(g => g.Id == id, "Subjects");
                if (grade == null)
                    return NotFound($"Grade with Id={id} not found");

                // Optional: Check if grade has subjects before deletion
                if (grade.Subjects != null && grade.Subjects.Any())
                    return BadRequest($"Cannot delete grade. It has {grade.Subjects.Count} subject(s) assigned.");

                _unitOfWork.Grades.Remove(grade);
                _unitOfWork.Save();

                return Ok("Grade deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting grade: {ex.Message}");
            }
        }
    }
}