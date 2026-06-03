
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoicePIKConfigurations : EntityTypeConfiguration<PPInvoicePIK>
    {
        public PPInvoicePIKConfigurations()
        {
            this.ToTable("Tb_PP_InvoicePIK");
            this.HasKey(m => new { m.PP_InvoiceId_FK, m.PIK_PickingListId_FK });

            this.HasRequired(c => c.PickingList)
                .WithMany(c => c.PPInvoicePIK)
                .HasForeignKey(c => c.PIK_PickingListId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPInvoicePIK)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Expense_Amount).IsRequired().HasPrecision(18, 6);

        }
    }
}

