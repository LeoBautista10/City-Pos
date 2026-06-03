
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ArticleExtraFieldConfigurations : EntityTypeConfiguration<ArticleExtraField>
    {
        public ArticleExtraFieldConfigurations()
        {
            this.ToTable("Tb_Cat_ArticleExtraField");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.ExtraField)
                .WithMany(a => a.ArticleExtraField)
                .HasForeignKey(a => a.Cat_ExtraFieldId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.ArticleExtraField)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.Property(u => u.Value).IsOptional(); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}