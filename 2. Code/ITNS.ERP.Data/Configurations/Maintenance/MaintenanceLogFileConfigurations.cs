using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class MaintenanceLogFileConfigurations : EntityTypeConfiguration<MaintenanceLogFile>
    {
        public MaintenanceLogFileConfigurations()
        {
            this.ToTable("Tb_MA_MaintenanceLogFile");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.MaintenanceLog)
              .WithMany(a => a.MaintenanceLogFile)
              .HasForeignKey(a => a.Tb_MA_MaintenanceLogId_Fk);

            this.HasRequired(a => a.MaintenanceFile)
              .WithMany(a => a.MaintenanceLogFile)
              .HasForeignKey(a => a.Tb_MA_MaintenanceFileId_Fk);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
