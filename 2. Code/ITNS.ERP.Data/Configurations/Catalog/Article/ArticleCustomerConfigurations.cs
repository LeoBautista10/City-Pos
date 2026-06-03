
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleCustomerConfigurations : EntityTypeConfiguration<ArticleCustomer>
    {
        public ArticleCustomerConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleCustomer");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_ArticlePriceId_FK
                ,m.Cat_CustomerId_FK
            }).IsUnique();

            this.HasRequired(a => a.ArticlePrice)
                .WithMany(a => a.ArticleCustomer)
                .HasForeignKey(a => a.Cat_ArticlePriceId_FK);

            this.HasRequired(a => a.Customer)
                .WithMany(a => a.ArticleCustomer)
                .HasForeignKey(a => a.Cat_CustomerId_FK);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
