using API_Student_Management.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace API_Student_Management.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Student>? Students { get; set; } = null;
        public DbSet<User>? Users { get; set; }

    }
}
