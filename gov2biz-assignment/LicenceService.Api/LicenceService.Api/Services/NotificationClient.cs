namespace LicenceService.Api.Services
{
    public class NotificationClient
    {
        private readonly HttpClient _http;

        public NotificationClient(HttpClient http)
        {
            _http = http;
        }

        public async Task SendAsync(string tenantId, string to, string subject, string body)
        {
            var payload = new
            {
                tenantId = tenantId,
                to = to,
                subject = subject,
                body = body
            };

            string url = "https://localhost:7143/api/notification/send";

            await _http.PostAsJsonAsync(url, payload);
        }
    }
}
