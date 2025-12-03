namespace DocumentService.Api.DTOs
{
    public class DocumentUploadRequest
    {
        public string LicenseId { get; set; }
        public IFormFile File { get; set; }
    }
}
