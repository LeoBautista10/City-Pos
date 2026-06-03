
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ReturnDocumentWarehouseItemConfigurations : EntityTypeConfiguration<ReturnDocumentWarehouseItem>
    {
        public ReturnDocumentWarehouseItemConfigurations()
        {
            this.ToTable("Tb_DcW_ReturnDocumentWarehouseItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.ReturnDocumentWarehouse)
                .WithMany(a => a.ReturnDocumentWarehouseItem)
                .HasForeignKey(a => a.DcW_ReturnDocumentWarehouseId_FK);

            this.HasRequired(a => a.DocumentWarehouseItemLot)
                .WithMany(a => a.ReturnDocumentWarehouseItem)
                .HasForeignKey(a => a.DcW_DocumentWarehouseItemLotId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}