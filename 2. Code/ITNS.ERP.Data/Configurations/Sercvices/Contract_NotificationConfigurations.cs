using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Contract_NotificationConfigurations : EntityTypeConfiguration<Contract_Notification>
    {
        public Contract_NotificationConfigurations()
        {
            this.ToTable("Tb_Sv_Contract_Notification");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.Contract)
                 .WithMany(a => a.Contract_Notification)
                 .HasForeignKey(a => a.ContractId_FK); 

            this.Property(u => u.Subject).IsRequired();
            this.Property(u => u.Body).IsRequired();
            this.Property(u => u.Emails).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
