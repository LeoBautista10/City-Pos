
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Sale_ProjectConceptItemConfigurations : EntityTypeConfiguration<Sale_ProjectConceptItem>
    {
        public Sale_ProjectConceptItemConfigurations()
        {
            this.ToTable("Tb_SA_Sale_ProjectConceptItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Sale_ProjectGroup)
                .WithMany(a => a.Sale_ProjectConceptItem)
                .HasForeignKey(a => a.SA_ProjectConcepId_FK);

            this.HasRequired(a => a.UnitOfMeasure)
                .WithMany(a => a.Sale_ProjectGroupItem)
                .HasForeignKey(a => a.Cat_UnitOfMeasureId_FK);


            this.HasOptional(a => a.Article)
                .WithMany(a => a.Sale_ProjectGroupItem)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.Property(c => c.Index).IsRequired();
            this.Property(c => c.Name).IsRequired().HasMaxLength(1500);
            this.Property(c => c.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.CurrentQuantity).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.UnitPrice).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.SubTotal).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ArticlefromCatalog).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}