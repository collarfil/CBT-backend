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
    public class ExamResultController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ExamResultController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/examresults
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var examResults = _unitOfWork.ExamResults.GetAll(includeProperties: "ExamSession")
                    .Select(er => new ExamResultDto
                    {
                        Id = er.Id,
                        ExamSessionId = er.ExamSessionId,
                        Score = er.Score,
                        GradeRemark = er.GradeRemark,
                        ExamSession = er.ExamSession?.Id.ToString() // Or any other property to identify the session
                    });

                return Ok(examResults);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/examresults/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var examResult = _unitOfWork.ExamResults.GetFirstOrDefault(er => er.Id == id, "ExamSession");

                if (examResult == null)
                    return NotFound($"ExamResult with Id={id} not found");

                var dto = new ExamResultDto
                {
                    Id = examResult.Id,
                    ExamSessionId = examResult.ExamSessionId,
                    Score = examResult.Score,
                    GradeRemark = examResult.GradeRemark,
                    ExamSession = examResult.ExamSession?.Id.ToString()
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving exam result: {ex.Message}");
            }
        }

        // GET: api/examresults/session/5
        [HttpGet("session/{examSessionId}")]
        public IActionResult GetByExamSessionId(int examSessionId)
        {
            try
            {
                var examResults = _unitOfWork.ExamResults
                    .GetAll(er => er.ExamSessionId == examSessionId, includeProperties: "ExamSession")
                    .Select(er => new ExamResultDto
                    {
                        Id = er.Id,
                        ExamSessionId = er.ExamSessionId,
                        Score = er.Score,
                        GradeRemark = er.GradeRemark,
                        ExamSession = er.ExamSession?.Id.ToString()
                    });

                if (!examResults.Any())
                    return NotFound($"No results found for ExamSession Id={examSessionId}");

                return Ok(examResults);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving exam results: {ex.Message}");
            }
        }

        // UPSERT: api/examresults
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] ExamResultDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid exam result data");

            try
            {
                var examResult = _unitOfWork.ExamResults.GetFirstOrDefault(er => er.Id == dto.Id);

                if (examResult == null)
                {
                    // Create new
                    examResult = new ExamResult
                    {
                        ExamSessionId = dto.ExamSessionId,
                        Score = dto.Score,
                        GradeRemark = dto.GradeRemark
                    };
                    _unitOfWork.ExamResults.Add(examResult);
                }
                else
                {
                    // Update existing
                    examResult.ExamSessionId = dto.ExamSessionId;
                    examResult.Score = dto.Score;
                    examResult.GradeRemark = dto.GradeRemark;
                }

                _unitOfWork.Save();
                return Ok("Exam result upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving exam result: {ex.Message}");
            }
        }

        // DELETE: api/examresults/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var examResult = _unitOfWork.ExamResults.GetFirstOrDefault(er => er.Id == id);
                if (examResult == null)
                    return NotFound($"ExamResult with Id={id} not found");

                _unitOfWork.ExamResults.Remove(examResult);
                _unitOfWork.Save();

                return Ok("Exam result deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting exam result: {ex.Message}");
            }
        }
    }
}