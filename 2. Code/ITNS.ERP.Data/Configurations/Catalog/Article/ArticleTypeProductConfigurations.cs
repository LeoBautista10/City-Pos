
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleTypeProductConfigurations : EntityTypeConfiguration<ArticleTypeProduct>
    {
        public ArticleTypeProductConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleTypeProduct");
            this.HasKey(m => new
            {
                m.Cat_ArticleId_FK
                ,m.Sys_TypeProductId_FK
            });

            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticleTypeProduct)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasRequired(a => a.TypeProduct)
                .WithMany(a => a.ArticleTypeProduct)
                .HasForeignKey(a => a.Sys_TypeProductId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
