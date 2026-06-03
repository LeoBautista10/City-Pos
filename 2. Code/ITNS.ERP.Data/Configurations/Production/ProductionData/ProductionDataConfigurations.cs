using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ProductionDataConfigurations : EntityTypeConfiguration<ProductionData>
    {
        public ProductionDataConfigurations()
        {
            this.ToTable("Tb_Prd_ProductionData");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            }).IsUnique();

            this.HasIndex(m => m.Cat_ArticleId_FK).IsUnique();

            this.HasRequired(s => s.Company)
                .WithMany(c => c.ProductionData)
                .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasRequired(s => s.Article)
                .WithMany(c => c.ProductionData)
                .HasForeignKey(c => c.Cat_ArticleId_FK);

            this.HasRequired(s => s.Customer)
                .WithMany(c => c.ProductionData)
                .HasForeignKey(c => c.Cat_CustomerId_FK);

            this.HasRequired(s => s.User_Created)
                .WithMany(c => c.ProductionData_Created)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.User_Modified)
                .WithMany(c => c.ProductionData_Modified)
                .HasForeignKey(c => c.Modified_User);

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.RequestQuotationd_FK).IsOptional();
            this.Property(c => c.SampleApplicationId_FK).IsOptional();
            this.Property(c => c.ANPId_FK).IsOptional();
            this.Property(m => m.Project).IsRequired().HasMaxLength(120);
            this.Property(m => m.MonthlyAmount).IsRequired();
            this.Property(m => m.PartCustomer).IsRequired().HasMaxLength(120);
            this.Property(m => m.Seller).IsRequired().HasMaxLength(300);
            this.Property(m => m.StandardPack).IsRequired();

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
