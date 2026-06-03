
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ErrorLogConfigurations : EntityTypeConfiguration<ErrorLog>
    {
        public ErrorLogConfigurations()
        {
            this.ToTable("Tb_Sys_ErrorLog");
            this.HasKey(m => m.Id);

            this.Property(u => u.CompanyId).IsOptional();
            this.Property(u => u.ProcessId).IsOptional();
            this.Property(u => u.ReferenceId).IsOptional();

            this.Property(u => u.ActionName).IsOptional();
            this.Property(u => u.CompanyId).IsOptional();
            this.Property(u => u.ControllerName).IsOptional();
            this.Property(u => u.ActionName).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}