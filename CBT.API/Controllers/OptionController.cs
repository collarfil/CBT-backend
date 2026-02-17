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
    public class OptionController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public OptionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Option
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var options = _unitOfWork.Options.GetAll(includeProperties: "Question")
                    .Select(o => new OptionDto
                    {
                        Id = o.Id,
                        Text = o.Text,
                        IsCorrect = o.IsCorrect,
                        QuestionId = o.QuestionId,
                        Question = o.Question?.Id.ToString() ?? string.Empty
                    });

                return Ok(options);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/Option/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var option = _unitOfWork.Options.GetFirstOrDefault(o => o.Id == id, "Question");

                if (option == null)
                    return NotFound($"Option with Id={id} not found");

                var dto = new OptionDto
                {
                    Id = option.Id,
                    Text = option.Text,
                    IsCorrect = option.IsCorrect,
                    QuestionId = option.QuestionId,
                    Question = option.Question?.Id.ToString() ?? string.Empty
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving option: {ex.Message}");
            }
        }

        // GET: api/Option/question/5
        [HttpGet("question/{questionId}")]
        public IActionResult GetByQuestionId(int questionId)
        {
            try
            {
                var options = _unitOfWork.Options
                    .GetAll(o => o.QuestionId == questionId, includeProperties: "Question")
                    .Select(o => new OptionDto
                    {
                        Id = o.Id,
                        Text = o.Text,
                        IsCorrect = o.IsCorrect,
                        QuestionId = o.QuestionId,
                        Question = o.Question?.Id.ToString() ?? string.Empty
                    });

                return Ok(options);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving options: {ex.Message}");
            }
        }

        // GET: api/Option/question/5/correct
        [HttpGet("question/{questionId}/correct")]
        public IActionResult GetCorrectOptionsByQuestionId(int questionId)
        {
            try
            {
                var options = _unitOfWork.Options
                    .GetAll(o => o.QuestionId == questionId && o.IsCorrect, includeProperties: "Question")
                    .Select(o => new OptionDto
                    {
                        Id = o.Id,
                        Text = o.Text,
                        IsCorrect = o.IsCorrect,
                        QuestionId = o.QuestionId,
                        Question = o.Question?.Id.ToString() ?? string.Empty
                    });

                return Ok(options);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving correct options: {ex.Message}");
            }
        }

        // UPSERT: api/Option
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] OptionDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid option data");

            if (string.IsNullOrWhiteSpace(dto.Text))
                return BadRequest("Option text is required");

            if (dto.QuestionId <= 0)
                return BadRequest("Valid Question ID is required");

            try
            {
                var option = _unitOfWork.Options.GetFirstOrDefault(o => o.Id == dto.Id);

                if (option == null)
                {
                    // Create new
                    option = new Option
                    {
                        Text = dto.Text,
                        IsCorrect = dto.IsCorrect,
                        QuestionId = dto.QuestionId
                    };
                    _unitOfWork.Options.Add(option);
                }
                else
                {
                    // Update existing
                    option.Text = dto.Text;
                    option.IsCorrect = dto.IsCorrect;
                    option.QuestionId = dto.QuestionId;
                }

                _unitOfWork.Save();
                return Ok("Option upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving option: {ex.Message}");
            }
        }

        // DELETE: api/Option/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var option = _unitOfWork.Options.GetFirstOrDefault(o => o.Id == id);
                if (option == null)
                    return NotFound($"Option with Id={id} not found");

                _unitOfWork.Options.Remove(option);
                _unitOfWork.Save();

                return Ok("Option deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting option: {ex.Message}");
            }
        }
    }
}