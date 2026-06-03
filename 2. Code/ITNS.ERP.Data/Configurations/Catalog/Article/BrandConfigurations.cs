using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;
namespace ITNS.ERP.Data.Configurations
{
    public class BrandConfigurations : EntityTypeConfiguration<Brand>
    {
        public BrandConfigurations()
        {
            this.ToTable("Tb_Cat_Brand");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                  m.Cat_CompanyId_FK
                , m.Name
                , m.Code
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Brands)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasOptional(a => a.Buyers)
                .WithMany(a => a.Brand)
                .HasForeignKey(a => a.BuyerId_FK);
            this.Property(a => a.Code).IsRequired().HasMaxLength(20);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsOptional().HasMaxLength(300);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
