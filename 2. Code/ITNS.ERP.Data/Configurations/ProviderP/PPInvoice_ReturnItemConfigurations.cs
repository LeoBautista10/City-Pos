using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoice_ReturnItemConfigurations : EntityTypeConfiguration<PPInvoice_ReturnItem>
    {
        public PPInvoice_ReturnItemConfigurations()
        {
            this.ToTable("Tb_PP_Invoice_ReturnItem");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.PPInvoice_Return)
                .WithMany(c => c.PPInvoice_ReturnItem)
                .HasForeignKey(c => c.PP_Invoice_ReturnId_FK);

            this.HasRequired(c => c.Article)
                .WithMany(c => c.PPInvoice_ReturnItem)
                .HasForeignKey(c => c.Cat_ArticleId_FK);

            this.Property(u => u.UnitCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Received).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ToReturn).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
