
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MassTransferItemConfigurations : EntityTypeConfiguration<MassTransferItem>
    {
        public MassTransferItemConfigurations()
        {
            this.ToTable("Tb_Tran_MassTransferItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.MassTransfer)
                .WithMany(a => a.MassTransferItem)
                .HasForeignKey(a => a.Tran_MassTransferId_FK);

            this.HasRequired(a => a.Warehouse_LotItem_Start)
                .WithMany(a => a.MassTransferItem_Start)
                .HasForeignKey(a => a.WHS_Start_WarehouseLotItemId_FK);

            this.HasOptional(a => a.Warehouse_LotItem_End)
                .WithMany(a => a.MassTransferItem_End)
                .HasForeignKey(a => a.WHS_End_WarehouseLotItemId_FK);


            this.HasRequired(a => a.TypeProductMassTransfer)
                .WithMany(a => a.MassTransferItem)
                .HasForeignKey(a => a.Sys_TypeProductMassTransferId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.RealQuantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Difference).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}