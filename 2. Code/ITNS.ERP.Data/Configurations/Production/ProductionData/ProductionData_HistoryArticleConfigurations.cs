using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ProductionData_HistoryArticleConfigurations : EntityTypeConfiguration<ProductionData_HistoryArticle>
    {
        public ProductionData_HistoryArticleConfigurations()
        {
            this.ToTable("Tb_Prd_ProductionData_HistoryArticle");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.ProductionData_History)
                .WithMany(c => c.ProductionData_HistoryArticle)
                .HasForeignKey(c => c.Prd_ProductionData_HistoryId_FK);

            this.HasRequired(s => s.Article)
                .WithMany(c => c.ProductionData_HistoryArticle)
                .HasForeignKey(c => c.Car_ArticleId_FK);

            this.HasRequired(s => s.Provider)
                .WithMany(c => c.ProductionData_HistoryArticle)
                .HasForeignKey(c => c.Cat_ProviderId_FK);

            this.Property(c => c.Quantity).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
