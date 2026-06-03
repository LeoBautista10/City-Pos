
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleProviderAgreementConfigurations : EntityTypeConfiguration<ArticleProviderAgreement>
    {
        public ArticleProviderAgreementConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleProviderAgreement");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticleProviderAgreement)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.Provider)
                .WithMany(a => a.ArticleProviderAgreement)
                .HasForeignKey(a => a.Cat_ProviderId_FK);

            this.HasRequired(a => a.Currency)
                .WithMany(a => a.ArticleProviderAgreement)
                .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.Property(u => u.Cost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Expire).IsRequired();
            this.Property(u => u.StartDate).IsOptional();
            this.Property(u => u.EndDate).IsOptional();
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
