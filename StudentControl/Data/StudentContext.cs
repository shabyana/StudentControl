
using Microsoft.EntityFrameworkCore;
using StudentControl.Models;


namespace StudentControl.Data
{
    public class StudentContext : DbContext
    {
        public StudentContext(DbContextOptions<StudentContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}