using Microsoft.EntityFrameworkCore;
using LicenceService.Api.Models;

namespace LicenceService.Api.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<License> Licenses { get; set; }
    }
}
