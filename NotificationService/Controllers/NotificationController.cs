using Microsoft.AspNetCore.Mvc;
using NotificationService.DTOs;
using NotificationService.Services;

namespace NotificationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationManager _notificationManager;

        public NotificationController(NotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        [HttpPost("send")]
        public IActionResult Send(NotificationDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request");

            var result = _notificationManager.SendNotification(dto.UserId, dto.Message);

            return Ok(result);
        }
    }
}