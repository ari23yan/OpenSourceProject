using Microsoft.EntityFrameworkCore;
using OpenSource.Domain.Entities.Account;
using OpenSource.Domain.Entities.Common;
using OpenSource.Domain.Entities.General;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenSource.Data.Context
{
    public class AppDbContext : DbContext
    {
    
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        

        #region Account
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        #endregion

        #region Common
        public DbSet<ApplicationLog> ApplicationLogs { get; set; }
        #endregion

        #region General 
        public DbSet<Project> Projects { get; set; }
        public DbSet<Category> Categories { get; set; }

        #endregion


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
