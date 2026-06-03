
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ConsolidatedItemConfigurations : EntityTypeConfiguration<ConsolidatedItem>
    {
        public ConsolidatedItemConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_ConsolidatedItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Consolidated)
                .WithMany(a => a.ConsolidatedItem)
                .HasForeignKey(a => a.WHS_ConsolidatedId_FK);

            this.HasRequired(a => a.Warehouse_LotItem)
                .WithMany(a => a.ConsolidatedItem)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}