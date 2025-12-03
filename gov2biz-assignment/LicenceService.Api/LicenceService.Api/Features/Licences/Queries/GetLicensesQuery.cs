using LicenceService.Api.Models;
using MediatR;
using System.Collections.Generic;

namespace LicenceService.Api.Features.Licences.Queries
{
    public class GetLicensesQuery : IRequest<List<License>>
    {
        public string TenantId { get; set; }
    }
}
