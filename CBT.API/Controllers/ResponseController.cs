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
    public class ResponseController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ResponseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Response
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var responses = _unitOfWork.Responses
                    .GetAll(includeProperties: "ExamSession,Question,SelectedOption")
                    .Select(r => new ResponseDto
                    {
                        Id = r.Id,
                        ExamSessionId = r.ExamSessionId,
                        ExamSessionCode = r.ExamSession?.Id.ToString() ?? string.Empty,
                        QuestionId = r.QuestionId,
                        QuestionText = r.Question?.Text ?? string.Empty,
                        SelectedOptionId = r.SelectedOptionId,
                        SelectedOptionText = r.SelectedOption?.Text ?? string.Empty,
                        AnswerText = r.AnswerText
                    });

                return Ok(responses);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/Response/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var response = _unitOfWork.Responses
                    .GetFirstOrDefault(r => r.Id == id, "ExamSession,Question,SelectedOption");

                if (response == null)
                    return NotFound($"Response with Id={id} not found");

                var dto = new ResponseDto
                {
                    Id = response.Id,
                    ExamSessionId = response.ExamSessionId,
                    ExamSessionCode = response.ExamSession?.Id.ToString() ?? string.Empty,
                    QuestionId = response.QuestionId,
                    QuestionText = response.Question?.Text ?? string.Empty,
                    SelectedOptionId = response.SelectedOptionId,
                    SelectedOptionText = response.SelectedOption?.Text ?? string.Empty,
                    AnswerText = response.AnswerText
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving response: {ex.Message}");
            }
        }

        // GET: api/Response/session/5
        [HttpGet("session/{examSessionId}")]
        public IActionResult GetByExamSessionId(int examSessionId)
        {
            try
            {
                var responses = _unitOfWork.Responses
                    .GetAll(r => r.ExamSessionId == examSessionId,
                           includeProperties: "ExamSession,Question,SelectedOption")
                    .Select(r => new ResponseDto
                    {
                        Id = r.Id,
                        ExamSessionId = r.ExamSessionId,
                        ExamSessionCode = r.ExamSession?.Id.ToString() ?? string.Empty,
                        QuestionId = r.QuestionId,
                        QuestionText = r.Question?.Text ?? string.Empty,
                        SelectedOptionId = r.SelectedOptionId,
                        SelectedOptionText = r.SelectedOption?.Text ?? string.Empty,
                        AnswerText = r.AnswerText
                    });

                return Ok(responses);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving responses: {ex.Message}");
            }
        }

        // GET: api/Response/question/5
        [HttpGet("question/{questionId}")]
        public IActionResult GetByQuestionId(int questionId)
        {
            try
            {
                var responses = _unitOfWork.Responses
                    .GetAll(r => r.QuestionId == questionId,
                           includeProperties: "ExamSession,Question,SelectedOption")
                    .Select(r => new ResponseDto
                    {
                        Id = r.Id,
                        ExamSessionId = r.ExamSessionId,
                        ExamSessionCode = r.ExamSession?.Id.ToString() ?? string.Empty,
                        QuestionId = r.QuestionId,
                        QuestionText = r.Question?.Text ?? string.Empty,
                        SelectedOptionId = r.SelectedOptionId,
                        SelectedOptionText = r.SelectedOption?.Text ?? string.Empty,
                        AnswerText = r.AnswerText
                    });

                return Ok(responses);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving responses: {ex.Message}");
            }
        }

        // GET: api/Response/session/5/question/10
        [HttpGet("session/{examSessionId}/question/{questionId}")]
        public IActionResult GetBySessionAndQuestion(int examSessionId, int questionId)
        {
            try
            {
                var response = _unitOfWork.Responses
                    .GetFirstOrDefault(r => r.ExamSessionId == examSessionId && r.QuestionId == questionId,
                           includeProperties: "ExamSession,Question,SelectedOption");

                if (response == null)
                    return NotFound($"Response not found for Session={examSessionId}, Question={questionId}");

                var dto = new ResponseDto
                {
                    Id = response.Id,
                    ExamSessionId = response.ExamSessionId,
                    ExamSessionCode = response.ExamSession?.Id.ToString() ?? string.Empty,
                    QuestionId = response.QuestionId,
                    QuestionText = response.Question?.Text ?? string.Empty,
                    SelectedOptionId = response.SelectedOptionId,
                    SelectedOptionText = response.SelectedOption?.Text ?? string.Empty,
                    AnswerText = response.AnswerText
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving response: {ex.Message}");
            }
        }

        // UPSERT: api/Response
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] ResponseDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid response data");

            if (dto.ExamSessionId <= 0)
                return BadRequest("Valid Exam Session ID is required");

            if (dto.QuestionId <= 0)
                return BadRequest("Valid Question ID is required");

            try
            {
                var response = _unitOfWork.Responses.GetFirstOrDefault(r => r.Id == dto.Id);

                if (response == null)
                {
                    // Create new
                    response = new Response
                    {
                        ExamSessionId = dto.ExamSessionId,
                        QuestionId = dto.QuestionId,
                        SelectedOptionId = dto.SelectedOptionId,
                        AnswerText = dto.AnswerText
                    };
                    _unitOfWork.Responses.Add(response);
                }
                else
                {
                    // Update existing
                    response.ExamSessionId = dto.ExamSessionId;
                    response.QuestionId = dto.QuestionId;
                    response.SelectedOptionId = dto.SelectedOptionId;
                    response.AnswerText = dto.AnswerText;
                }

                _unitOfWork.Save();
                return Ok("Response upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving response: {ex.Message}");
            }
        }

        // POST: api/Response/submit
        [HttpPost("submit")]
        public IActionResult SubmitResponse([FromBody] ResponseDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid response data");

            if (dto.ExamSessionId <= 0)
                return BadRequest("Valid Exam Session ID is required");

            if (dto.QuestionId <= 0)
                return BadRequest("Valid Question ID is required");

            try
            {
                // Check if response already exists for this session and question
                var existingResponse = _unitOfWork.Responses
                    .GetFirstOrDefault(r => r.ExamSessionId == dto.ExamSessionId && r.QuestionId == dto.QuestionId);

                if (existingResponse != null)
                {
                    // Update existing response
                    existingResponse.SelectedOptionId = dto.SelectedOptionId;
                    existingResponse.AnswerText = dto.AnswerText;
                }
                else
                {
                    // Create new response
                    var response = new Response
                    {
                        ExamSessionId = dto.ExamSessionId,
                        QuestionId = dto.QuestionId,
                        SelectedOptionId = dto.SelectedOptionId,
                        AnswerText = dto.AnswerText
                    };
                    _unitOfWork.Responses.Add(response);
                }

                _unitOfWork.Save();
                return Ok("Response submitted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error submitting response: {ex.Message}");
            }
        }

        // DELETE: api/Response/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var response = _unitOfWork.Responses.GetFirstOrDefault(r => r.Id == id);
                if (response == null)
                    return NotFound($"Response with Id={id} not found");

                _unitOfWork.Responses.Remove(response);
                _unitOfWork.Save();

                return Ok("Response deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting response: {ex.Message}");
            }
        }
    }
}