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
    public class NotificationController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificationController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Notification
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var notifications = _unitOfWork.Notifications.GetAll()
                    .Select(n => new NotificationDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        Content = n.Content,
                        CreatedAt = n.CreatedAt,
                        IsRead = n.IsRead
                    });

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving data: {ex.Message}");
            }
        }

        // GET: api/Notification/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var notification = _unitOfWork.Notifications.GetFirstOrDefault(n => n.Id == id);

                if (notification == null)
                    return NotFound($"Notification with Id={id} not found");

                var dto = new NotificationDto
                {
                    Id = notification.Id,
                    Title = notification.Title,
                    Content = notification.Content,
                    CreatedAt = notification.CreatedAt,
                    IsRead = notification.IsRead
                };

                return Ok(dto);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving notification: {ex.Message}");
            }
        }

        // GET: api/Notification/unread
        [HttpGet("unread")]
        public IActionResult GetUnread()
        {
            try
            {
                var notifications = _unitOfWork.Notifications
                    .GetAll(n => n.IsRead == false)
                    .Select(n => new NotificationDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        Content = n.Content,
                        CreatedAt = n.CreatedAt,
                        IsRead = n.IsRead
                    });

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving unread notifications: {ex.Message}");
            }
        }

        // UPSERT: api/Notification
        [HttpPost]
        [HttpPut]
        public IActionResult Upsert([FromBody] NotificationDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid notification data");

            if (string.IsNullOrWhiteSpace(dto.Title))
                return BadRequest("Title is required");

            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest("Content is required");

            try
            {
                var notification = _unitOfWork.Notifications.GetFirstOrDefault(n => n.Id == dto.Id);

                if (notification == null)
                {
                    // Create new
                    notification = new Notification
                    {
                        Title = dto.Title,
                        Content = dto.Content,
                        CreatedAt = DateTime.Now, // Set current time for new notifications
                        IsRead = dto.IsRead
                    };
                    _unitOfWork.Notifications.Add(notification);
                }
                else
                {
                    // Update existing - note: CreatedAt is not updated for existing notifications
                    notification.Title = dto.Title;
                    notification.Content = dto.Content;
                    notification.IsRead = dto.IsRead;
                }

                _unitOfWork.Save();
                return Ok("Notification upsert successful");
            }
            catch (DbUpdateException dbEx)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Database error: {dbEx.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error saving notification: {ex.Message}");
            }
        }

        // PATCH: api/Notification/5/mark-read
        [HttpPatch("{id}/mark-read")]
        public IActionResult MarkAsRead(int id)
        {
            try
            {
                var notification = _unitOfWork.Notifications.GetFirstOrDefault(n => n.Id == id);
                if (notification == null)
                    return NotFound($"Notification with Id={id} not found");

                notification.IsRead = true;
                _unitOfWork.Save();

                return Ok("Notification marked as read");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error updating notification: {ex.Message}");
            }
        }

        // PATCH: api/Notification/5/mark-unread
        [HttpPatch("{id}/mark-unread")]
        public IActionResult MarkAsUnread(int id)
        {
            try
            {
                var notification = _unitOfWork.Notifications.GetFirstOrDefault(n => n.Id == id);
                if (notification == null)
                    return NotFound($"Notification with Id={id} not found");

                notification.IsRead = false;
                _unitOfWork.Save();

                return Ok("Notification marked as unread");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error updating notification: {ex.Message}");
            }
        }

        // DELETE: api/Notification/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var notification = _unitOfWork.Notifications.GetFirstOrDefault(n => n.Id == id);
                if (notification == null)
                    return NotFound($"Notification with Id={id} not found");

                _unitOfWork.Notifications.Remove(notification);
                _unitOfWork.Save();

                return Ok("Notification deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error deleting notification: {ex.Message}");
            }
        }
    }
}