
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleProductSpecificationConfigurations : EntityTypeConfiguration<ArticleProductSpecification>
    {
        public ArticleProductSpecificationConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleProductSpecification");
            this.HasKey(m => new
            {
                m.Cat_ArticleId_FK
                ,m.Cat_ProductSpecificationId_FK
            });

            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticleProductSpecification)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.ProductSpecification)
                .WithMany(a => a.ArticleProductSpecification)
                .HasForeignKey(a => a.Cat_ProductSpecificationId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
