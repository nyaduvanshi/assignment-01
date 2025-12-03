using LicenceService.Api.Data;
using LicenceService.Api.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LicenceService.Api.Features.Licences.Queries
{
    public class GetLicensesHandler : IRequestHandler<GetLicensesQuery, List<License>>
    {
        private readonly AppDbContext _db;

        public GetLicensesHandler(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<License>> Handle(GetLicensesQuery request, CancellationToken cancellationToken)
        {
            return await _db.Licenses
                .Where(x => x.TenantId == request.TenantId)
                .ToListAsync();
        }
    }
}
