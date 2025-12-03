using DocumentService.Api.DTOs;
using DocumentService.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : Controller
    {
        private readonly IDocumentService _service;

        public DocumentController(IDocumentService service)
        {
            _service = service;
        }

        [HttpPost("upload")]
        //[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]

        public async Task<IActionResult> Upload([FromForm] DocumentUploadRequest req)
        {
            if (req.File == null || req.File.Length == 0)
                return BadRequest("No file uploaded");

            string tenantId = User.FindFirst("tenantId")?.Value;

            var filePath = await _service.SaveAsync(req.File, tenantId);

            return Ok(new
            {
                message = "File uploaded",
                filePath
            });
        }
    }
}
