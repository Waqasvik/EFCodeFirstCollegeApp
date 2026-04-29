using System.Data.Entity;

namespace EFCodeFirstCollegeApp
{
    public class SchoolContext : DbContext
    {
        public SchoolContext() : base("SchoolDBConnectionString")
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Grade> Grades { get; set; }
    }
}
