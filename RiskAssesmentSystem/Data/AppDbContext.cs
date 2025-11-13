using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RiskAssesmentSystem.Models;

namespace RiskAssesmentSystem.Data
{
   public class AppDbContext:DbContext
    {
       public DbSet<Customer> Customers { get; set; }
       public DbSet<Claim> Claims { get; set; }
       public DbSet<RiskRule> RiskRules { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=RiskAssesmentDB;Trusted_Connection=True;MultipleActiveResultSets=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Claims)
                .WithOne(cl => cl.Customer)
                .HasForeignKey(cl => cl.CustomerId);
            modelBuilder.Entity<Claim>()
                .HasMany(cl => cl.RiskRules)
                .WithMany(rr => rr.Claims)
                .UsingEntity(j=> j.ToTable("ClaimRiskRules"));
            modelBuilder.Entity<Claim>()
                .HasCheckConstraint("CK_Claim_Amount_NonNegative", "[Amount] >= 0");
            modelBuilder.Entity<Claim>()
                .HasCheckConstraint("CK_Claim_Date_Valid", "[Date] <= GETDATE()");
            modelBuilder.Entity<Customer>()
                .HasCheckConstraint("CK_Customer_Age", "[Age]>=18");

        }
    }
}
