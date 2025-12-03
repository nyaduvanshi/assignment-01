using Microsoft.AspNetCore.Mvc;
using LicenceService.Api.Features.Licences.Commands;
using LicenceService.Api.Features.Licences.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LicenceService.Api.Services;

namespace LicenceService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LicensesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly NotificationClient _notification;

        public LicensesController(IMediator mediator, NotificationClient notification)
        {
            _mediator = mediator;
            _notification = notification;
        }

        [HttpPost]
        [Authorize(Roles = "Applicant")]
        public async Task<IActionResult> Create([FromBody] CreateLicenseCommand command)
        {
            command.TenantId = User.FindFirst("tenantId")?.Value;

            var id = await _mediator.Send(command);
            await _notification.SendAsync(command.TenantId, "applicant@example.com", "License Created", $"Your license has been created with ID {id}");

            return Ok(new { message = "License created", id });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tenantId = User.FindFirst("tenantId")?.Value;
            var query = new GetLicensesQuery { TenantId = tenantId };

            var result = await _mediator.Send(query);
;
            return Ok(result);
        }
    }
}
