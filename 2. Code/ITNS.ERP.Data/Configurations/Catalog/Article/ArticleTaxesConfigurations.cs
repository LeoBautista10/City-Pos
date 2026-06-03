
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleTaxesConfigurations : EntityTypeConfiguration<ArticleTaxes>
    {
        public ArticleTaxesConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleTaxes");
            this.HasKey(m => new { m.Cat_ArticleId_FK , m.Cat_ValueTaxesId_FK});

            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticleTaxes)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.ValueTaxes)
                .WithMany(a => a.ArticleTaxes)
                .HasForeignKey(a => a.Cat_ValueTaxesId_FK); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
