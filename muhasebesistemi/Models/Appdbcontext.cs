using Microsoft.EntityFrameworkCore;

namespace muhasebesistemi.Models
{
    public class Appdbcontext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DENIZ;Database=PersonelDatabase;Trusted_Connection=True;");
        }
        public DbSet<Personel> Personels { get; set; }
    }
}
