
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanyConfigAccountConfigurations : EntityTypeConfiguration<CompanyConfigAccount>
    {
        public CompanyConfigAccountConfigurations()
        {
            this.ToTable("Tb_Cat_CompanyConfigAccount");
            this.HasKey(m => m.Cat_CompanyId_FK);

            this.Property(c => c.Position1).IsRequired();
            this.Property(c => c.Position2).IsRequired();
            this.Property(c => c.Position3).IsRequired();
            this.Property(c => c.Position4).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
