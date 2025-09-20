using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Crud.Model.Crud;

namespace Crud.Classes
{
    public class EFDbContext : DbContext
    {
        //Enable-Migrations
        //Update-Database
        public EFDbContext() : base("name=constring") 
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo"); // Ensure correct schema
            modelBuilder.Entity<Customer>().ToTable("Customer"); // Use existing table
        }
        public DbSet<Customer> Customer { get; set; }
    }
}
