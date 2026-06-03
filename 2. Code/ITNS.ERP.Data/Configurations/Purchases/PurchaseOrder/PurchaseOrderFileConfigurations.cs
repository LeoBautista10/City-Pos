
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PurchaseOrderFileConfigurations : EntityTypeConfiguration<PurchaseOrderFile>
    {
        public PurchaseOrderFileConfigurations()
        {
            this.ToTable("Tb_PO_PurchaseOrderFile");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.PurchaseOrder)
                .WithMany(a => a.PurchaseOrderFile)
                .HasForeignKey(a => a.PO_PurchaseOrderId_FK);

            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.Comments).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}