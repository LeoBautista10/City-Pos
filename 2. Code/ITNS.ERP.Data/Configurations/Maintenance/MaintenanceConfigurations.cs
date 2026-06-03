
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class MaintenanceConfigurations : EntityTypeConfiguration<Maintenance>
    {
        public MaintenanceConfigurations()
        {
            this.ToTable("Tb_MA_Maintenance");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Maintenance)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.TypeMaintenance)
                .WithMany(a => a.Maintenance)
                .HasForeignKey(a => a.Cat_TypeMaintenanceId_FK);

            this.HasRequired(a => a.ObjectMaintenance)
                .WithMany(a => a.Maintenance)
                .HasForeignKey(a => a.Cat_ObjectMaintenanceId_FK);

            this.HasOptional(a => a.Machine)
                .WithMany(a => a.Maintenance)
                .HasForeignKey(a => a.Cat_MachineId_FK);

            this.HasRequired(a => a.MaintenanceStatus)
                .WithMany(a => a.Maintenance)
                .HasForeignKey(a => a.Sys_MaintenanceStatusId_FK);

            this.HasOptional(a => a.Priority)
               .WithMany(a => a.Maintenance)
               .HasForeignKey(a => a.Cat_PriorityId_Fk);

            this.HasRequired(a => a.User)
              .WithMany(a => a.Maintenance)
              .HasForeignKey(a => a.Created_User);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Object).IsOptional().HasMaxLength(120);
            this.Property(u => u.Name).IsRequired().HasMaxLength(120);
            this.Property(u => u.Description).IsRequired().HasMaxLength(1500);
            this.Property(u => u.LessonLearned).IsOptional().HasMaxLength(1000);
            this.Property(u => u.MaintenanceDate).IsRequired();

            //this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
