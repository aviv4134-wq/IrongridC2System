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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AssetLiveStatus>()
                .HasKey(a => a.AssetId);
        }
       
    }


}
