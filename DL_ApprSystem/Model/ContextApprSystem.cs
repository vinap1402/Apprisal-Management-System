using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DL_ApprSystem.Model
{
    public class ContextApprSystem : DbContext
    {
        #region DBSET
        public DbSet<ErrorLog> errorLogs { get; set; }
        public DbSet<UserDetail> userDetails { get; set; }
        public DbSet<RoleDetail> roleDetails { get; set; }
        public DbSet<AssessmentDetail> assessmentDetails { get; set; }
        public DbSet<CaseStudySolutionDetail> caseStudySolutionDetails { get; set; }
        public DbSet<CompetencyMasterDetail> competencyMasterDetails { get; set; }
        public DbSet<CompetencyAssessmentDetail> competencies { get; set; }

        #endregion


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var config = new ConfigurationBuilder()
                                .SetBasePath(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location))
                               .AddJsonFile("appsettings.json")
                               .Build();

            var connectionString = config.GetConnectionString("DefaultConnection");

            optionsBuilder.UseSqlServer(connectionString);           
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
            //if (!optionsBuilder.IsConfigured)
            //{
            //    optionsBuilder.UseSqlServer("Server=DESKTOP-VCDH0II;Database=ApprSystemDB;Integrated Security=true;TrustServerCertificate=True;");
            //}
            //base.OnConfiguring(optionsBuilder);

            //public ContextApprSystem(DbContextOptions<ContextApprSystem> options)
            //: base(options)
            //{
            //}
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            //CreatedOn = new DateTime(2024, 04, 24, 10, 0, 0) // ✅ to give default date static and repeatable
            //seed Data 
            modelBuilder.Entity<CompetencyMasterDetail>().HasData(
                new CompetencyMasterDetail { CID = 1, CDescription = "Technical skill", CreatedBy = "system",CreatedOn= new DateTime(2025, 05, 09) },
                new CompetencyMasterDetail { CID = 2, CDescription = "Managerial skill", CreatedBy = "system", CreatedOn = new DateTime(2025, 05, 09) },
                new CompetencyMasterDetail { CID = 3, CDescription = "Leading skill", CreatedBy = "system", CreatedOn = new DateTime(2025, 05, 09) },
                new CompetencyMasterDetail { CID = 4, CDescription = "Communication skill", CreatedBy = "system", CreatedOn = new DateTime(2025, 05, 09) },
                new CompetencyMasterDetail { CID = 5, CDescription = "Cust interaction skill", CreatedBy = "system", CreatedOn = new DateTime(2025, 05, 09) }
                );
        }
    }
}
