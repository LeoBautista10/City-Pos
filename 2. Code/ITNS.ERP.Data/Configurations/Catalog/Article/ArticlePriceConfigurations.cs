
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticlePriceConfigurations : EntityTypeConfiguration<ArticlePrice>
    {
        public ArticlePriceConfigurations()
        {
            this.ToTable("Tb_Cat_ArticlePrice");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_ArticleId_FK
                ,m.Index
            }).IsUnique();

            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticlePrice)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasOptional(a => a.Currency)
                .WithMany(a => a.ArticlePrice)
                .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.Property(u => u.Index).IsRequired();
            this.Property(u => u.Name).IsOptional().HasMaxLength(120);
            this.Property(u => u.Price).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
