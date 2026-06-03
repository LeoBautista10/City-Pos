using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class ArticleSellerCenterConfigurations : EntityTypeConfiguration<ArticleSellerCenter>
    {
        public ArticleSellerCenterConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleSellerCenter");
            this.HasKey(m => m.Id);
      

            this.HasRequired(a => a.ExternalConnection)
                .WithMany(a => a.ArticleSellerCenter)
                .HasForeignKey(a => a.SellerCenterId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticleSellerCenter)
                .HasForeignKey(a => a.ArticleId_Fk);

            this.HasOptional(a => a.Article_gift)
                .WithMany(a => a.ArticleSellerCenter_Gift)
                .HasForeignKey(a => a.Gift_ArticleId_FK);

            this.Property(a => a.SKU).IsOptional().HasMaxLength(250);
            this.Property(a => a.Description).IsOptional().HasMaxLength(500);
            this.Property(a => a.Price).IsRequired().HasPrecision(18, 6);
            this.Property(a => a.Active).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
