using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Test.Models;

namespace Test.Dbcontexts
{
    public class CompanyG00Dbcontext : DbContext
    {
        public CompanyG00Dbcontext():base()
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
                optionsBuilder.UseSqlServer("Server = .; Database = CompanyG06 ; Trusted_Connection = true; TrustServerCertificate=true");
        }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }
        public DbSet<Student> Students { get; set; }
        public DbSet<cours> cours { get; set; }
        public DbSet<InsCours> InsCourss { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instractor> Instractors { get; set; }
        public DbSet<std_crs> StudentCourse { get; set; }
        public DbSet<Topic> Topic { get; set; }
    }
}
