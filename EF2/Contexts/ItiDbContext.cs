using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using EF2.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF2.Contexts
{
    public class ItiDbContext : DbContext
    {
        public ItiDbContext() : base()
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>

            optionsBuilder.UseSqlServer("Server=.;Database=ItiDB;Trusted_Connection=true;TrustServerCertificate=true");

        protected override void OnModelCreating(ModelBuilder modelBuilder) =>

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

   
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> instructors { get; set; }
       

    }
}

