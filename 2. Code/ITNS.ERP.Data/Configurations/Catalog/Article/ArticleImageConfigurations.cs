
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class ArticleImageConfigurations : EntityTypeConfiguration<ArticleImage>
    {
        public ArticleImageConfigurations()
        {

            this.ToTable("Tb_Cat_Article_Images");
            this.HasKey(m => m.Id);
          
            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticleImage)
                .HasForeignKey(a => a.ArticleId_FK);

            this.Property(u => u.NameFile).IsRequired().HasMaxLength(250);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
