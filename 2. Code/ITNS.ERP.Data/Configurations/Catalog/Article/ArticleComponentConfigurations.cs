
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleComponentConfigurations : EntityTypeConfiguration<ArticleComponent>
    {
        public ArticleComponentConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleComponent");
            this.HasKey(m => m.Id); 

            this.HasRequired(a => a.ParentArticle)
                .WithMany(a => a.ParentArticleComponent)
                .HasForeignKey(a => a.Parent_ArticleId_FK);

            this.HasRequired(a => a.SoonArticle)
                .WithMany(a => a.SoonArticleComponent)
                .HasForeignKey(a => a.Soon_ArticleId_FK);
             
            this.Property(u => u.Price).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Quantity).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
