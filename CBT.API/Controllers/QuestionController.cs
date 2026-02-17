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
    public class QuestionController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public QuestionController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Question
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var questions = _unitOfWork.Questions.GetAll(includeProperties: "Exam,Options")
                    .Select(q => new QuestionDto
                    {
                        Id = q.Id,
                        Text = q.Text,
                        DiagramPath = q.DiagramPath,
                        // Use explicit cast for enum
                        Type = (CBT.Models.DTO.QuestionType)q.Type,
                        ExamId = q.ExamId,
                        Exam = q.Exam?.Title ?? string.Empty,
                        OptionCount = q.Options?.Count ?? 0
                    });

                return Ok(questions);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/Question/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var question = _unitOfWork.Questions.GetFirstOrDefault(q => q.Id == id, "Exam,Options");

                if (question == null)
                    return NotFound($"Question with Id={id} not found");

                var dto = new QuestionDto
                {
                    Id = question.Id,
                    Text = question.Text,
                    DiagramPath = question.DiagramPath,
                    // Use explicit cast for enum
                    Type = (CBT.Models.DTO.QuestionType)question.Type,
                    ExamId = question.ExamId,
                    Exam = question.Exam?.Title ?? string.Empty,
                    OptionCount = question.Options?.Count ?? 0
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving question: {ex.Message}");
            }
        }

        // GET: api/Question/exam/5
        [HttpGet("exam/{examId}")]
        public IActionResult GetByExamId(int examId)
        {
            try
            {
                var questions = _unitOfWork.Questions
                    .GetAll(q => q.ExamId == examId, includeProperties: "Exam,Options")
                    .Select(q => new QuestionDto
                    {
                        Id = q.Id,
                        Text = q.Text,
                        DiagramPath = q.DiagramPath,
                        // Use explicit cast for enum
                        Type = (CBT.Models.DTO.QuestionType)q.Type,
                        ExamId = q.ExamId,
                        Exam = q.Exam?.Title ?? string.Empty,
                        OptionCount = q.Options?.Count ?? 0
                    });

                return Ok(questions);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving questions: {ex.Message}");
            }
        }

        // GET: api/Question/type/{questionType}
        [HttpGet("type/{questionType}")]
        public IActionResult GetByType(CBT.Models.DTO.QuestionType questionType)
        {
            try
            {
                // Cast DTO enum to Model enum
                var modelQuestionType = (CBT.Models.QuestionType)questionType;

                var questions = _unitOfWork.Questions
                    .GetAll(q => q.Type == modelQuestionType, includeProperties: "Exam,Options")
                    .Select(q => new QuestionDto
                    {
                        Id = q.Id,
                        Text = q.Text,
                        DiagramPath = q.DiagramPath,
                        // Use explicit cast for enum
                        Type = (CBT.Models.DTO.QuestionType)q.Type,
                        ExamId = q.ExamId,
                        Exam = q.Exam?.Title ?? string.Empty,
                        OptionCount = q.Options?.Count ?? 0
                    });

                return Ok(questions);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving questions: {ex.Message}");
            }
        }

        // GET: api/Question/5/options
        [HttpGet("{id}/options")]
        public IActionResult GetOptionsByQuestionId(int id)
        {
            try
            {
                var question = _unitOfWork.Questions.GetFirstOrDefault(q => q.Id == id, "Options");
                if (question == null)
                    return NotFound($"Question with Id={id} not found");

                var options = question.Options?.Select(o => new
                {
                    Id = o.Id,
                    Text = o.Text,
                    IsCorrect = o.IsCorrect
                }) ?? Enumerable.Empty<object>();

                return Ok(options);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving options: {ex.Message}");
            }
        }

        // UPSERT: api/Question
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] QuestionDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid question data");

            if (string.IsNullOrWhiteSpace(dto.Text))
                return BadRequest("Question text is required");

            if (dto.ExamId <= 0)
                return BadRequest("Valid Exam ID is required");

            try
            {
                var question = _unitOfWork.Questions.GetFirstOrDefault(q => q.Id == dto.Id);

                if (question == null)
                {
                    // Create new
                    question = new Question
                    {
                        Text = dto.Text,
                        DiagramPath = dto.DiagramPath,
                        // Cast DTO enum to Model enum
                        Type = (CBT.Models.QuestionType)dto.Type,
                        ExamId = dto.ExamId
                    };
                    _unitOfWork.Questions.Add(question);
                }
                else
                {
                    // Update existing
                    question.Text = dto.Text;
                    question.DiagramPath = dto.DiagramPath;
                    // Cast DTO enum to Model enum
                    question.Type = (CBT.Models.QuestionType)dto.Type;
                    question.ExamId = dto.ExamId;
                }

                _unitOfWork.Save();
                return Ok("Question upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving question: {ex.Message}");
            }
        }

        // DELETE: api/Question/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var question = _unitOfWork.Questions.GetFirstOrDefault(q => q.Id == id);
                if (question == null)
                    return NotFound($"Question with Id={id} not found");

                _unitOfWork.Questions.Remove(question);
                _unitOfWork.Save();

                return Ok("Question deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting question: {ex.Message}");
            }
        }
    }
}