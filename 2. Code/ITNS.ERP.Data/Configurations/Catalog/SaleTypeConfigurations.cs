using ITNS.ERP.Model.Catalog;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations.Catalog
{
    public class SaleTypeConfigurations : EntityTypeConfiguration<SaleType>
    {
        public SaleTypeConfigurations()
        {
            this.ToTable("Tb_Cat_SaleType");
            this.HasKey(m => m.Id);

            this.Property(m => m.Code).IsRequired().HasMaxLength(20);
            this.Property(m => m.Name).IsRequired().HasMaxLength(120);
            this.Property(m => m.Description).IsOptional().HasMaxLength(300);
            this.Property(m => m.Active).IsRequired();

            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Modified_Date).IsOptional();
            this.Property(m => m.Modified_User).IsOptional();
        }
    }
}
