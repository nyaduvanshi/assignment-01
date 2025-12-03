namespace DocumentService.Api.Models
{
    public class Document
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
        public string FilePath { get; set; }
        public string TenantId { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
