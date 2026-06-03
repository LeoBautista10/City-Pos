using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class FoliosStatusConfigurations : EntityTypeConfiguration<FoliosStatus>
    {
        public FoliosStatusConfigurations()
        {
            this.ToTable("Tb_Sys_FoliosStatus");
            this.HasKey(m => m.Id);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}