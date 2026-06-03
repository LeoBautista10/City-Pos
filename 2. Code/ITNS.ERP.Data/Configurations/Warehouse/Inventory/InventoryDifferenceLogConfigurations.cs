using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class InventoryDifferenceLogConfigurations : EntityTypeConfiguration<InventoryDifferenceLog>
    {
        public InventoryDifferenceLogConfigurations()
        {
            this.ToTable("Tb_Inv_InventoryDifferenceLog");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.InventoryDifference)
                .WithMany(a => a.InventoryDifferenceLog)
                .HasForeignKey(a => a.InventoryDifferenceId_Fk);

            this.HasRequired(a => a.User)
               .WithMany(a => a.InventoryDifferenceLog)
               .HasForeignKey(a => a.Created_User);


            this.Property(u => u.OldMissing).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.NewMissing).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.OldSpare).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.NewSpare).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Comments).IsRequired().HasMaxLength(350);

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
