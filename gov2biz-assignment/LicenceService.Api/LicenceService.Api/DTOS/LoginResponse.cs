namespace LicenceService.Api.DTOS
{
    public class LoginResponse
    {
        public string? Token { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string? Role { get; set; }
        public string? TenantId { get; set; }
    }
}
