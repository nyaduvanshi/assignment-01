namespace DocumentService.Api.Services
{
    public interface IDocumentService
    {
        Task<string> SaveAsync(IFormFile file, string tenantId);
    }
    public class DocumentService : IDocumentService
    {
        private readonly IWebHostEnvironment _env;

        public DocumentService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> SaveAsync(IFormFile file, string tenantId)
        {
            string folder = Path.Combine(_env.ContentRootPath, "UploadedDocuments", tenantId);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string fileName = $"{Guid.NewGuid()}_{file.FileName}";
            string filePath = Path.Combine(folder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return filePath;
        }
    }
}
