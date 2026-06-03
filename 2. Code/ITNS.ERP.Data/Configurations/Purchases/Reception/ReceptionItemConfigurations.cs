
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ReceptionItemConfigurations : EntityTypeConfiguration<ReceptionItem>
    {
        public ReceptionItemConfigurations()
        {
            this.ToTable("Tb_RE_ReceptionItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Reception)
                .WithMany(a => a.ReceptionItem)
                .HasForeignKey(a => a.RE_ReceptionId_FK);

            this.HasRequired(a => a.PurchaseOrderItem)
                .WithMany(a => a.ReceptionItem)
                .HasForeignKey(a => a.PO_PurchaseOrderItemId_FK);

            this.HasOptional(a => a.Warehouse_LotItem)
                .WithMany(a => a.ReceptionItem)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);

            this.HasOptional(a => a.UnitOfMeasureConversion)
                .WithMany(a => a.ReceptionItem)
                .HasForeignKey(a => a.UnitOfMeasureConversionId_FK);

            this.Property(u => u.Delivered).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ToDeliver).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ToReceive).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Observations).IsOptional().HasMaxLength(300);
            this.Property(u => u.NoSerialized).IsOptional().HasMaxLength(300);
            this.Property(u => u.ReceivedInCurrentUnitOfMeasure).IsOptional().HasPrecision(18, 6);

            this.Property(a => a.Return).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.DateReturn).IsOptional();

            this.Property(u => u.Hidden).IsRequired();
            this.Property(a => a.SurplusQuantity).IsOptional().HasPrecision(18, 6);

            this.Property(a => a.ExpirationDate).IsOptional();
            this.Property(a => a.PackingDate).IsOptional();
            this.Property(a => a.QtyCases).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}