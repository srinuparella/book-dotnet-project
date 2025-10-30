using BookXpert_task.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace BookXpert_task.Data
{
    public class AppDbContext : DbContext
    {
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
