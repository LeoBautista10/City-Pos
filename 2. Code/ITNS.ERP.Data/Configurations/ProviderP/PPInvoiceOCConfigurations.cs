
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceOCConfigurations : EntityTypeConfiguration<PPInvoiceOC>
    {
        public PPInvoiceOCConfigurations()
        {
            this.ToTable("Tb_PP_InvoiceOC");
            this.HasKey(m => new { m.PP_CN_InvoiceId_FK, m.PO_PurchaseOrderId_FK });

            this.HasRequired(c => c.PurchaseOrder)
                .WithMany(c => c.PPInvoiceOC)
                .HasForeignKey(c => c.PO_PurchaseOrderId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPInvoiceOC)
                .HasForeignKey(c => c.PP_CN_InvoiceId_FK);

            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Expense_Amount).IsRequired().HasPrecision(18, 6);

        }
    }
}

