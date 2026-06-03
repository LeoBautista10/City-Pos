
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RolesConfigurations : EntityTypeConfiguration<Roles>
    {
        public RolesConfigurations()
        {
            this.ToTable("Tb_Admin_Role");
            this.HasKey(m => m.Id);

            this.HasOptional(c => c.Company)
               .WithMany(c => c.Roles)
               .HasForeignKey(c => c.CompanyId_FK);

            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.System).IsRequired();
            this.Property(c => c.Observation).IsOptional().HasMaxLength(300);
        }
    }
}
