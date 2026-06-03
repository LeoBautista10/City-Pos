using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class InventorySellersConfigurations : EntityTypeConfiguration<InventorySellers>
    {
        public InventorySellersConfigurations()
        {
            this.ToTable("Tb_Inv_InventorySellers");
            this.HasKey(m => new { m.InventoryId_Fk, m.UserId_Fk });


            this.HasRequired(m => m.Inventory)
                .WithMany(m => m.InventorySellers)
                .HasForeignKey(m => m.InventoryId_Fk);

            this.HasRequired(m => m.User)
                .WithMany(m => m.InventorySellers)
                .HasForeignKey(m => m.UserId_Fk);

            this.Property(a => a.Percentage).IsOptional();
            this.Property(a => a.Quantity).IsOptional();
        }
    }
}
