
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class QuotationProviderConfigurations : EntityTypeConfiguration<QuotationProvider>
    {
        public QuotationProviderConfigurations()
        {
            this.ToTable("Tb_Qtn_QuotationProvider");
            this.HasKey(m => new
            {
                m.Qtn_QuotationId_FK
                ,m.Cat_ProviderId_FK
            });

            this.HasRequired(a => a.Quotation)
                .WithMany(a => a.QuotationProvider)
                .HasForeignKey(a => a.Qtn_QuotationId_FK);

            this.HasRequired(a => a.Provider)
                .WithMany(a => a.QuotationProvider)
                .HasForeignKey(a => a.Cat_ProviderId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}