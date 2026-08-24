using Consumer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer
{
    public class IronGridApplication : DbContext
    {
        public IronGridApplication(DbContextOptions<IronGridApplication> options)
            : base(options)
        {
        }

        public DbSet<AssetLiveStatus> Assetlivestatuses { get; set; }

        public DbSet<Asset> Assets { get; set; }

        public DbSet<Unit> Units { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Asset>()
                .HasOne(a => a.unit)
                .WithMany(u => u.Assets)
                .HasForeignKey(a => a.UnitId);


            modelBuilder.Entity<AssetLiveStatus>()
                .HasOne(l => l.asset)
                .WithOne(a => a.AssetLiveStatus)
                .HasForeignKey<AssetLiveStatus>(l => l.AssetId);
        }
       
    }


}
