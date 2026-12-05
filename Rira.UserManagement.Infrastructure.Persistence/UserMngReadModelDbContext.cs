using Microsoft.EntityFrameworkCore;
using Rira.UserManagement.Infrastructure.Contracts.Projection.ReadModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Rira.UserManagement.Infrastructure.Persistence
{
    public class UserMngReadModelDbContext : DbContext
    {

        public DbSet<UserReadModel> Users { get; set; }

        public DbSet<ProjectionCheckpoint> ProjectionCheckpoints { get; set; }
        public UserMngReadModelDbContext(DbContextOptions<UserMngReadModelDbContext> dbContextOptions)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=UserMngBC;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UserReadModel>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<ProjectionCheckpoint>(entity => {

                entity.HasKey(p => p.Id);

            
            });
        }
    }
}
