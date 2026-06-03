
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MaintenanceLogConfigurations : EntityTypeConfiguration<MaintenanceLog>
    {
        public MaintenanceLogConfigurations()
        {
            this.ToTable("Tb_MA_MaintenanceLog");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Maintenance)
                .WithMany(a => a.MaintenanceLog)
                .HasForeignKey(a => a.MA_MaintenanceId_FK);

            this.HasRequired(a => a.MaintenanceStatus)
                .WithMany(a => a.MaintenanceLog)
                .HasForeignKey(a => a.Sys_MaintenanceStatusId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.MaintenanceLog)
                .HasForeignKey(a => a.Created_User);
            
            this.Property(u => u.Description).IsRequired().HasMaxLength(1500);
            this.Property(u => u.EventTypeEnum).IsOptional();
            this.Property(u => u.Hours).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
