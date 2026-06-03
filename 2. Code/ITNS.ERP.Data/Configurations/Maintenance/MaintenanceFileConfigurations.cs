using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
   public class MaintenanceFileConfigurations : EntityTypeConfiguration<MaintenanceFile>
   {
        public MaintenanceFileConfigurations()
        {
            this.ToTable("Tb_MA_MaintenanceFile");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.Maintenance)
                .WithMany(c => c.MaintenanceFile)
                .HasForeignKey(c => c.MA_MaintenanceId_FK);

            this.Property(m => m.MA_MaintenanceId_FK).IsRequired();
            this.Property(m => m.Name).IsOptional().HasMaxLength(60);

            this.HasRequired(a => a.User)
             .WithMany(a => a.MaintenanceFile)
             .HasForeignKey(a => a.Created_User);

            //this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();

        }
   }
}
