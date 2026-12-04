using Microsoft.EntityFrameworkCore;
using Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<AEntity> ATable => Set<AEntity>();
        public DbSet<BEntity> BTable => Set<BEntity>();
        public DbSet<CEntity> CTable => Set<CEntity>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<AEntity>().ToTable("A");
            mb.Entity<BEntity>().ToTable("B");
            mb.Entity<CEntity>().ToTable("C");

            mb.Entity<AEntity>().HasMany(a => a.Bs).WithOne().HasForeignKey(b => b.AId).OnDelete(DeleteBehavior.Cascade);
            mb.Entity<AEntity>().HasMany(a => a.Cs).WithOne().HasForeignKey(c => c.AId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
