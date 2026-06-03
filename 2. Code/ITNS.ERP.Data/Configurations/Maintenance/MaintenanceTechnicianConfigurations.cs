using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class MaintenanceTechnicianConfigurations : EntityTypeConfiguration<MaintenanceTechnician>
    {
        public MaintenanceTechnicianConfigurations()
        {
            this.ToTable("Tb_MA_MaintenanceTechnician");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Maintenance)
              .WithMany(a => a.MaintenanceTechnician)
              .HasForeignKey(a => a.MA_MaintenanceId_FK);

            this.HasRequired(a => a.User)
              .WithMany(a => a.MaintenanceTechnician)
              .HasForeignKey(a => a.TechnicianId_FK);

            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.IsPrincipal).IsOptional();
          

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
