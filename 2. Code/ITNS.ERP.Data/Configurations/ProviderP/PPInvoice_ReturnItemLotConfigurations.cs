using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoice_ReturnItemLotConfigurations : EntityTypeConfiguration<PPInvoice_ReturnItemLot>
    {
        public PPInvoice_ReturnItemLotConfigurations()
        {
            this.ToTable("Tb_PP_Invoice_ReturnItemLot");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.PPInvoice_ReturnItem)
                .WithMany(c => c.PPInvoice_ReturnItemLot)
                .HasForeignKey(c => c.PP_Invoice_ReturnItemId_FK);

            this.HasRequired(c => c.Warehouse_LotItem)
                .WithMany(c => c.PPInvoice_ReturnItemLot)
                .HasForeignKey(c => c.WHS_WarehouseLotItemId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
