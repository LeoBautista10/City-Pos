
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PurchaseOrderHistoricalConfigurations : EntityTypeConfiguration<PurchaseOrderHistorical>
    {
        public PurchaseOrderHistoricalConfigurations()
        {
            this.ToTable("Tb_PO_PurchaseOrderHistorical");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.PurchaseOrder)
                .WithMany(a => a.PurchaseOrderHistorical)
                .HasForeignKey(a => a.PO_PurchaseOrderId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.PurchaseOrderHistorical)
                .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Level).IsRequired();
            this.Property(u => u.Status).IsRequired();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}