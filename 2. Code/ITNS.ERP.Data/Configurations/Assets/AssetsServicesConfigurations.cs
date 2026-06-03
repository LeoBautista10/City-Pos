
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AssetsServicesConfigurations : EntityTypeConfiguration<AssetsServices>
    {
        public AssetsServicesConfigurations()
        {
            this.ToTable("Tb_AssetsServices");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Assets)
                .WithMany(a => a.AssetsServices)
                .HasForeignKey(a => a.AssetsId_FK);

            this.HasRequired(a => a.AssetsStatus)
                .WithMany(a => a.AssetsServices)
                .HasForeignKey(a => a.Sys_AssetsStatusId_FK);

            this.HasRequired(a => a.Manager)
                .WithMany(a => a.AssetsServicesManager)
                .HasForeignKey(a => a.Assets_UserManagerId_FK);

            this.HasRequired(a => a.Notification)
                .WithMany(a => a.AssetsServicesNotification)
                .HasForeignKey(a => a.Assets_UserNotificationId_FK);

            this.Property(u => u.DatePrograming).IsRequired();
            this.Property(u => u.Comment).IsRequired();
            this.Property(u => u.Description).IsRequired(); 

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}