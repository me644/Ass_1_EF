using Ass_1_EF.DATA.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass_1_EF.DATA
{
    internal class ITI_Context: DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-UM3BBED\\SQLEXPRESS; Database=ITI_2; Trusted_Connection=true;TrustServerCertificate=True") ;


        }

        public DbSet<Student> students { get; set; }
        public DbSet<Instrcutor> instructores { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Department> departments { get; set; }


        public DbSet<Topic1> topics { get; set; }
    }
}
