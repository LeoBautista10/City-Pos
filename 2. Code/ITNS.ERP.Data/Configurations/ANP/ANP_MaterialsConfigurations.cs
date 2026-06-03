using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANP_MaterialsConfigurations : EntityTypeConfiguration<ANP_Materials>
    {
        public ANP_MaterialsConfigurations()
        {
            this.ToTable("Tb_ANP_ApprovalNewProducts_Materials");
            this.HasKey(m => new { m.ANP_ApprovalNewProductsId_FK, m.ArticleId_FK });

            this.HasRequired(c => c.Article)
                    .WithMany(c => c.ANP_Materials)
                    .HasForeignKey(c => c.ArticleId_FK);

            this.HasRequired(c => c.ANP)
                    .WithMany(c => c.ANP_Materials)
                    .HasForeignKey(c => c.ANP_ApprovalNewProductsId_FK);



            this.Property(m => m.Code).IsOptional();
            this.Property(m => m.Name).IsOptional();
            this.Property(m => m.ConsumedAmount).IsOptional();

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}
