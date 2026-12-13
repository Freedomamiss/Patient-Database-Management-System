using Microsoft.EntityFrameworkCore;

namespace homework_2_aballinger1
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=database.db");
        }

        public DbSet<Patient> Patients { get; set; } = null!;
    }
}
