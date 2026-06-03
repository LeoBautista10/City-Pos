using ITNS.ERP.Model;

using System.Data.Entity.ModelConfiguration;


namespace ITNS.ERP.Data.Configurations
{
    public class ProductionDataImagesConfigurations : EntityTypeConfiguration<ProductionDataImages>
    {
        public ProductionDataImagesConfigurations()
        {

            this.ToTable("Tb_Prd_ProductionData_Images");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.ProductionData)
                .WithMany(a => a.ProductionDataImages)
                .HasForeignKey(a => a.ProductionDataId_FK);

            this.Property(u => u.NameFile).IsRequired().HasMaxLength(250);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }

    }
}
