using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PurchaseOrderTaxesConfigurations:EntityTypeConfiguration<PurchaseOrderTaxes>
    {
        public PurchaseOrderTaxesConfigurations()
        {
            this.ToTable("Tb_PO_PurchaseOrderTaxes");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.PO_PurchaseOrderId_FK
                ,
                m.ValueTaxesId_FK
            });

            this.Property(c => c.Percentage).IsRequired();
            this.Property(c => c.ValueTax).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            

            this.HasRequired(a => a.PurchaseOrder)
                .WithMany(a => a.PurchaseOrderTaxes)
                .HasForeignKey(a => a.PO_PurchaseOrderId_FK);

            this.HasRequired(a => a.ValueTaxes)
                .WithMany(a => a.PurchaseOrderTaxes)
                .HasForeignKey(a => a.ValueTaxesId_FK);



            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
