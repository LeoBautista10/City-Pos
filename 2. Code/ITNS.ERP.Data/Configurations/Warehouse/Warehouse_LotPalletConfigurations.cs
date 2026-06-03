using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_LotPalletConfigurations: EntityTypeConfiguration<Warehouse_LotPallet>
    {
        public Warehouse_LotPalletConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_LotPallet");
            this.HasKey(m => m.Warehouse_LotId_FK);

            this.HasRequired(a => a.UnitOfMeasure)
                .WithMany(a => a.Warehouse_LotPallet)
                .HasForeignKey(a => a.Cat_UnitOfMeasureId_FK);

            
            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.InvoiceDate).IsOptional();
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
