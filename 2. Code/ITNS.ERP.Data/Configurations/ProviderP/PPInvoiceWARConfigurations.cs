
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceWARConfigurations : EntityTypeConfiguration<PPInvoiceWAR>
    {
        public PPInvoiceWARConfigurations()
        {
            this.ToTable("Tb_PP_InvoiceWAR");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.PurchaseOrder)
                .WithMany(c => c.PPInvoiceWAR)
                .HasForeignKey(c => c.PO_PurchaseOrderId_FK);

            this.HasRequired(c => c.PPInvoice)
                .WithMany(c => c.PPInvoiceWAR)
                .HasForeignKey(c => c.PP_CN_InvoiceId_FK);

            this.HasRequired(c => c.Article)
                .WithMany(c => c.PPInvoiceWAR)
                .HasForeignKey(c => c.CaT_ArticleId_FK);

            this.Property(c => c.KG_Day).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Expense_Amount).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}

