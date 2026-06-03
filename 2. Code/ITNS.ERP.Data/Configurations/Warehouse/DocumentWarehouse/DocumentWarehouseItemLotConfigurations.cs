
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class DocumentWarehouseItemLotConfigurations : EntityTypeConfiguration<DocumentWarehouseItemLot>
    {
        public DocumentWarehouseItemLotConfigurations()
        {
            this.ToTable("Tb_DcW_DocumentWarehouseItemLot");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.DocumentWarehouseItem)
                .WithMany(a => a.DocumentWarehouseItemLot)
                .HasForeignKey(a => a.DcW_DocumentWarehouseItemId_FK);

            this.HasRequired(a => a.Warehouse_LotItem)
                .WithMany(a => a.DocumentWarehouseItemLot)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.AverageCost).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}