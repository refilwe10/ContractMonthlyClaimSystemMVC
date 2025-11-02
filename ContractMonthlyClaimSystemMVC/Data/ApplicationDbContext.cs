using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaimSystemMVC.Models;

namespace ContractMonthlyClaimSystemMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Claim> Claims { get; set; }

    }
}
       