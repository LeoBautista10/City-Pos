using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ANPStatusConfigurations : EntityTypeConfiguration<ANPStatus>
    {
        public ANPStatusConfigurations()
        {
            this.ToTable("Tb_Sys_ANPStatus");
            this.HasKey(m => m.Id);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
