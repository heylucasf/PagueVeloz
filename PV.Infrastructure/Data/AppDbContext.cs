using Microsoft.EntityFrameworkCore;

namespace PV.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

    }
}
