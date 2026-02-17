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
    public class MessageController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public MessageController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Message
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var messages = _unitOfWork.Messages.GetAll()
                    .Select(m => new MessageDto
                    {
                        Id = m.Id,
                        SenderId = m.SenderId,
                        ReceiverId = m.ReceiverId,
                        Content = m.Content,
                        SentAt = m.SentAt
                    });

                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/Message/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var message = _unitOfWork.Messages.GetFirstOrDefault(m => m.Id == id);

                if (message == null)
                    return NotFound($"Message with Id={id} not found");

                var dto = new MessageDto
                {
                    Id = message.Id,
                    SenderId = message.SenderId,
                    ReceiverId = message.ReceiverId,
                    Content = message.Content,
                    SentAt = message.SentAt
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving message: {ex.Message}");
            }
        }

        // GET: api/Message/sender/{senderId}
        [HttpGet("sender/{senderId}")]
        public IActionResult GetBySenderId(string senderId)
        {
            try
            {
                var messages = _unitOfWork.Messages
                    .GetAll(m => m.SenderId == senderId)
                    .Select(m => new MessageDto
                    {
                        Id = m.Id,
                        SenderId = m.SenderId,
                        ReceiverId = m.ReceiverId,
                        Content = m.Content,
                        SentAt = m.SentAt
                    });

                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving messages: {ex.Message}");
            }
        }

        // GET: api/Message/receiver/{receiverId}
        [HttpGet("receiver/{receiverId}")]
        public IActionResult GetByReceiverId(string receiverId)
        {
            try
            {
                var messages = _unitOfWork.Messages
                    .GetAll(m => m.ReceiverId == receiverId)
                    .Select(m => new MessageDto
                    {
                        Id = m.Id,
                        SenderId = m.SenderId,
                        ReceiverId = m.ReceiverId,
                        Content = m.Content,
                        SentAt = m.SentAt
                    });

                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving messages: {ex.Message}");
            }
        }

        // GET: api/Message/conversation/{userId1}/{userId2}
        [HttpGet("conversation/{userId1}/{userId2}")]
        public IActionResult GetConversation(string userId1, string userId2)
        {
            try
            {
                var messages = _unitOfWork.Messages
                    .GetAll(m => (m.SenderId == userId1 && m.ReceiverId == userId2) ||
                                 (m.SenderId == userId2 && m.ReceiverId == userId1))
                    .OrderBy(m => m.SentAt)
                    .Select(m => new MessageDto
                    {
                        Id = m.Id,
                        SenderId = m.SenderId,
                        ReceiverId = m.ReceiverId,
                        Content = m.Content,
                        SentAt = m.SentAt
                    });

                return Ok(messages);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving conversation: {ex.Message}");
            }
        }

        // UPSERT: api/Message
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] MessageDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid message data");

            if (string.IsNullOrWhiteSpace(dto.SenderId))
                return BadRequest("Sender ID is required");

            if (string.IsNullOrWhiteSpace(dto.ReceiverId))
                return BadRequest("Receiver ID is required");

            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest("Content is required");

            try
            {
                var message = _unitOfWork.Messages.GetFirstOrDefault(m => m.Id == dto.Id);

                if (message == null)
                {
                    // Create new
                    message = new Message
                    {
                        SenderId = dto.SenderId,
                        ReceiverId = dto.ReceiverId,
                        Content = dto.Content,
                        SentAt = DateTime.Now // Override with current time for new messages
                    };
                    _unitOfWork.Messages.Add(message);
                }
                else
                {
                    // Update existing - note: SentAt is not updated for existing messages
                    message.SenderId = dto.SenderId;
                    message.ReceiverId = dto.ReceiverId;
                    message.Content = dto.Content;
                }

                _unitOfWork.Save();
                return Ok("Message upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving message: {ex.Message}");
            }
        }

        // POST: api/Message/send
        [HttpPost("send")]
        public IActionResult SendMessage([FromBody] MessageDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid message data");

            if (string.IsNullOrWhiteSpace(dto.SenderId))
                return BadRequest("Sender ID is required");

            if (string.IsNullOrWhiteSpace(dto.ReceiverId))
                return BadRequest("Receiver ID is required");

            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest("Content is required");

            try
            {
                var message = new Message
                {
                    SenderId = dto.SenderId,
                    ReceiverId = dto.ReceiverId,
                    Content = dto.Content,
                    SentAt = DateTime.Now
                };

                _unitOfWork.Messages.Add(message);
                _unitOfWork.Save();

                return Ok(new { Message = "Message sent successfully", Id = message.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error sending message: {ex.Message}");
            }
        }

        // DELETE: api/Message/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var message = _unitOfWork.Messages.GetFirstOrDefault(m => m.Id == id);
                if (message == null)
                    return NotFound($"Message with Id={id} not found");

                _unitOfWork.Messages.Remove(message);
                _unitOfWork.Save();

                return Ok("Message deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting message: {ex.Message}");
            }
        }
    }
}