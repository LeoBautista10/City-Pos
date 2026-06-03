using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CountryConfigurations : EntityTypeConfiguration<Country>
    {
        public CountryConfigurations()
        {
            this.ToTable("Tb_Cat_Country");
            this.HasKey(m => m.Id);

            this.HasIndex(m => m.Code).IsUnique();
            this.Property(c => c.Code).IsRequired().HasMaxLength(20);
            this.Property(c => c.Name).IsRequired().HasMaxLength(120);
            this.Property(c => c.Active).IsRequired();

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
