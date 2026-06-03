
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceBranchConfigurations : EntityTypeConfiguration<PPInvoiceBranch>
    {
        public PPInvoiceBranchConfigurations()
        {
            this.ToTable("Tb_PP_InvoiceBranch");
            this.HasKey(m => new { m.PP_InvoiceId_FK, m.War_WarehouseId_FK });

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPInvoiceBranch)
                .HasForeignKey(c => c.PP_InvoiceId_FK);

            this.HasRequired(c => c.Branch)
                .WithMany(c => c.PPInvoiceBranch)
                .HasForeignKey(c => c.War_WarehouseId_FK);
        }
    }
}
