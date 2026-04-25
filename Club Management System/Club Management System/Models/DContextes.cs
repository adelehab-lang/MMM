using Microsoft.EntityFrameworkCore;

namespace Club_Management_System.Models
{
    public class DContextes : DbContext
    {
        public DContextes(DbContextOptions<DContextes> options) : base(options)
        {
        }
        public DbSet<Member> Members { get; set; }
        public DbSet<CActivity> CActivities { get; set; }
        public DbSet<Registration> Registrations { get; set; }
    }
}
