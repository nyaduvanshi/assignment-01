using LicenceService.Api.Data;
using LicenceService.Api.Models;
using MediatR;

namespace LicenceService.Api.Features.Licences.Commands
{
    public class CreateLicenseHandler : IRequestHandler<CreateLicenseCommand, int>
    {
        private readonly AppDbContext _db;

        public CreateLicenseHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task<int> Handle(CreateLicenseCommand request, CancellationToken cancellationToken)
        {
            var license = new License
            {
                ApplicantName = request.ApplicantName,
                TenantId = request.TenantId,
                AppliedDate = DateTime.UtcNow,
                Status = "Pending",
                LicenseNumber = "LIC-" + Guid.NewGuid().ToString().Substring(0, 8).ToUpper()
            };

            _db.Licenses.Add(license);
            await _db.SaveChangesAsync();

            return license.Id;
        }
    }
}
