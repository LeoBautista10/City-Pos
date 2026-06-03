using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class EcommerceArticleImageConfigurations : EntityTypeConfiguration<EcommerceArticleImage>
    {
        public EcommerceArticleImageConfigurations()
        {

            this.ToTable("Tb_Ecommerce_Cat_Article_Images");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Ecommerce_Cat_Article)
                .WithMany(a => a.EcommerceArticleImage)
                .HasForeignKey(a => a.Ecommerce_Cat_ArticleId_FK);

            HasRequired(x => x.Article)
               .WithMany()
               .HasForeignKey(x => x.Cat_ArticleOreiginalId_FK)
               .WillCascadeOnDelete(false);

            this.Property(u => u.NameFile).IsRequired().HasMaxLength(250);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
