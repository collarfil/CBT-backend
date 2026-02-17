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
    public class ProctorLogController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProctorLogController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/ProctorLog
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var proctorLogs = _unitOfWork.ProctorLogs.GetAll(includeProperties: "ExamSession")
                    .Select(pl => new ProctorLogDto
                    {
                        Id = pl.Id,
                        ExamSessionId = pl.ExamSessionId,
                        EventType = pl.EventType,
                        ScreenshotUrl = pl.ScreenshotUrl,
                        LoggedAt = pl.LoggedAt,
                        ExamSession = pl.ExamSession?.Id.ToString() ?? string.Empty
                    });

                return Ok(proctorLogs);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/ProctorLog/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var proctorLog = _unitOfWork.ProctorLogs.GetFirstOrDefault(pl => pl.Id == id, "ExamSession");

                if (proctorLog == null)
                    return NotFound($"ProctorLog with Id={id} not found");

                var dto = new ProctorLogDto
                {
                    Id = proctorLog.Id,
                    ExamSessionId = proctorLog.ExamSessionId,
                    EventType = proctorLog.EventType,
                    ScreenshotUrl = proctorLog.ScreenshotUrl,
                    LoggedAt = proctorLog.LoggedAt,
                    ExamSession = proctorLog.ExamSession?.Id.ToString() ?? string.Empty
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving proctor log: {ex.Message}");
            }
        }

        // GET: api/ProctorLog/session/5
        [HttpGet("session/{examSessionId}")]
        public IActionResult GetByExamSessionId(int examSessionId)
        {
            try
            {
                var proctorLogs = _unitOfWork.ProctorLogs
                    .GetAll(pl => pl.ExamSessionId == examSessionId, includeProperties: "ExamSession")
                    .Select(pl => new ProctorLogDto
                    {
                        Id = pl.Id,
                        ExamSessionId = pl.ExamSessionId,
                        EventType = pl.EventType,
                        ScreenshotUrl = pl.ScreenshotUrl,
                        LoggedAt = pl.LoggedAt,
                        ExamSession = pl.ExamSession?.Id.ToString() ?? string.Empty
                    });

                return Ok(proctorLogs);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving proctor logs: {ex.Message}");
            }
        }

        // GET: api/ProctorLog/event-type/{eventType}
        [HttpGet("event-type/{eventType}")]
        public IActionResult GetByEventType(string eventType)
        {
            try
            {
                var proctorLogs = _unitOfWork.ProctorLogs
                    .GetAll(pl => pl.EventType == eventType, includeProperties: "ExamSession")
                    .Select(pl => new ProctorLogDto
                    {
                        Id = pl.Id,
                        ExamSessionId = pl.ExamSessionId,
                        EventType = pl.EventType,
                        ScreenshotUrl = pl.ScreenshotUrl,
                        LoggedAt = pl.LoggedAt,
                        ExamSession = pl.ExamSession?.Id.ToString() ?? string.Empty
                    });

                return Ok(proctorLogs);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving proctor logs: {ex.Message}");
            }
        }

        // UPSERT: api/ProctorLog
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] ProctorLogDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid proctor log data");

            if (dto.ExamSessionId <= 0)
                return BadRequest("Valid Exam Session ID is required");

            if (string.IsNullOrWhiteSpace(dto.EventType))
                return BadRequest("Event Type is required");

            try
            {
                var proctorLog = _unitOfWork.ProctorLogs.GetFirstOrDefault(pl => pl.Id == dto.Id);

                if (proctorLog == null)
                {
                    // Create new
                    proctorLog = new ProctorLog
                    {
                        ExamSessionId = dto.ExamSessionId,
                        EventType = dto.EventType,
                        ScreenshotUrl = dto.ScreenshotUrl,
                        LoggedAt = DateTime.Now // Set current time for new logs
                    };
                    _unitOfWork.ProctorLogs.Add(proctorLog);
                }
                else
                {
                    // Update existing - note: LoggedAt is not updated for existing logs
                    proctorLog.ExamSessionId = dto.ExamSessionId;
                    proctorLog.EventType = dto.EventType;
                    proctorLog.ScreenshotUrl = dto.ScreenshotUrl;
                }

                _unitOfWork.Save();
                return Ok("Proctor log upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving proctor log: {ex.Message}");
            }
        }

        // POST: api/ProctorLog/log
        [HttpPost("log")]
        public IActionResult LogEvent([FromBody] ProctorLogDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid proctor log data");

            if (dto.ExamSessionId <= 0)
                return BadRequest("Valid Exam Session ID is required");

            if (string.IsNullOrWhiteSpace(dto.EventType))
                return BadRequest("Event Type is required");

            try
            {
                var proctorLog = new ProctorLog
                {
                    ExamSessionId = dto.ExamSessionId,
                    EventType = dto.EventType,
                    ScreenshotUrl = dto.ScreenshotUrl,
                    LoggedAt = DateTime.Now
                };

                _unitOfWork.ProctorLogs.Add(proctorLog);
                _unitOfWork.Save();

                return Ok(new { Message = "Event logged successfully", Id = proctorLog.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error logging event: {ex.Message}");
            }
        }

        // DELETE: api/ProctorLog/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var proctorLog = _unitOfWork.ProctorLogs.GetFirstOrDefault(pl => pl.Id == id);
                if (proctorLog == null)
                    return NotFound($"ProctorLog with Id={id} not found");

                _unitOfWork.ProctorLogs.Remove(proctorLog);
                _unitOfWork.Save();

                return Ok("Proctor log deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting proctor log: {ex.Message}");
            }
        }
    }
}