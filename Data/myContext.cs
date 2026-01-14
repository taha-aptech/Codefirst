using Codefirst.Models;
using Microsoft.EntityFrameworkCore;
namespace Codefirst.Data
{
    public class myContext : DbContext
    {
        public myContext(DbContextOptions<myContext> options) : base(options)
        {
                
        }

        public DbSet<Student> tbl_students { get; set; }
    }
}
