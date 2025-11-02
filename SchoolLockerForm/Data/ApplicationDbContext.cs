using Microsoft.EntityFrameworkCore;
using SchoolLockerForm.Models;

namespace SchoolLockerForm.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        { }

        public DbSet<LockerRequest> LockerRequests { get; set; }
    }
}
