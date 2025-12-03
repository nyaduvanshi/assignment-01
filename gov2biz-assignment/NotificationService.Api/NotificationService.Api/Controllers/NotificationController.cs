using Microsoft.AspNetCore.Mvc;
using NotificationService.Api.Models;
using NotificationService.Api.Services;

namespace NotificationService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _service;

        public NotificationController(INotificationService service)
        {
            _service = service;
        }

        [HttpPost("send")]
        public IActionResult Send([FromBody] Notification request)
        {
            try
            {
                var result = _service.Send(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
