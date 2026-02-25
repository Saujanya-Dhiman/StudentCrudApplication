using Microsoft.EntityFrameworkCore;
namespace StudCrudWebApplication.Model
{
    public class StudentContext : DbContext
    {
        public StudentContext(DbContextOptions options) : base(options)
        {

        }

         public DbSet<Student> Students { get; set; }
    }
}
