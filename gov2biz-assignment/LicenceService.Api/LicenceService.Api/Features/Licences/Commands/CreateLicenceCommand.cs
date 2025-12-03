using MediatR;

namespace LicenceService.Api.Features.Licences.Commands
{
    public class CreateLicenseCommand : IRequest<int>
    {
        public string? ApplicantName { get; set; }
        public string? TenantId { get; set; }
    }
}
