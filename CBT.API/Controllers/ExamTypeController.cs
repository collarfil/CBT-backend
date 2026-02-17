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
    public class ExamTypeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExamTypeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/examtypes
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var examTypes = _unitOfWork.ExamTypes.GetAll()
                    .Select(et => new ExamTypeDto
                    {
                        Id = et.Id,
                        Name = et.Name
                    });

                return Ok(examTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/examtypes/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var examType = _unitOfWork.ExamTypes.GetFirstOrDefault(et => et.Id == id);

                if (examType == null)
                    return NotFound($"ExamType with Id={id} not found");

                var dto = new ExamTypeDto
                {
                    Id = examType.Id,
                    Name = examType.Name
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving exam type: {ex.Message}");
            }
        }

        // GET: api/examtypes/search?name=midterm
        [HttpGet("search")]
        public IActionResult SearchByName([FromQuery] string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name))
                    return BadRequest("Search term cannot be empty");

                var examTypes = _unitOfWork.ExamTypes
                    .GetAll(et => et.Name.Contains(name))
                    .Select(et => new ExamTypeDto
                    {
                        Id = et.Id,
                        Name = et.Name
                    });

                return Ok(examTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error searching exam types: {ex.Message}");
            }
        }

        // UPSERT: api/examtypes
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] ExamTypeDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid exam type data");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Exam type name is required");

            try
            {
                var examType = _unitOfWork.ExamTypes.GetFirstOrDefault(et => et.Id == dto.Id);

                if (examType == null)
                {
                    // Check for duplicate name
                    var existing = _unitOfWork.ExamTypes.GetFirstOrDefault(et => et.Name == dto.Name);
                    if (existing != null)
                        return Conflict($"Exam type with name '{dto.Name}' already exists");

                    // Create new
                    examType = new ExamType
                    {
                        Name = dto.Name
                    };
                    _unitOfWork.ExamTypes.Add(examType);
                }
                else
                {
                    // Check for duplicate name (excluding current record)
                    var existing = _unitOfWork.ExamTypes.GetFirstOrDefault(et => et.Name == dto.Name && et.Id != dto.Id);
                    if (existing != null)
                        return Conflict($"Exam type with name '{dto.Name}' already exists");

                    // Update existing
                    examType.Name = dto.Name;
                }

                _unitOfWork.Save();
                return Ok(new { message = "Exam type upsert successful" });

            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving exam type: {ex.Message}");
            }
        }

        // DELETE: api/examtypes/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var examType = _unitOfWork.ExamTypes.GetFirstOrDefault(et => et.Id == id);
                if (examType == null)
                    return NotFound($"ExamType with Id={id} not found");

                // Optional: Check if exam type is in use before deletion
                var examsUsingType = _unitOfWork.Exams.GetAll(e => e.ExamTypeId == id);
                if (examsUsingType.Any())
                    return BadRequest($"Cannot delete exam type. It is being used by {examsUsingType.Count()} exam(s).");

                _unitOfWork.ExamTypes.Remove(examType);
                _unitOfWork.Save();

                return Ok(new { message = "Exam deleted successfully" });

            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting exam type: {ex.Message}");
            }
        }
    }
}