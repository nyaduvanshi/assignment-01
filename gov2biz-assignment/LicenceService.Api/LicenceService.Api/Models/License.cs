namespace LicenceService.Api.Models
{
    public class License
    {
        public int Id { get; set; }
        public string ApplicantName { get; set; }
        public string LicenseNumber { get; set; }
        public string Status { get; set; }
        public string TenantId { get; set; }
        public DateTime AppliedDate { get; set; }
    }
}
