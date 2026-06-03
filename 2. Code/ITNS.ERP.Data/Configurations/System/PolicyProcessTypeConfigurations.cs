
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PolicyProcessTypeConfigurations : EntityTypeConfiguration<PolicyProcessType>
    {
        public PolicyProcessTypeConfigurations()
        {
            this.ToTable("Tb_Sys_PolicyProcessType");
            this.HasKey(m => m.Id);
            this.Property(m => m.Id).HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.None);

            this.Property(u => u.Description).IsRequired().HasMaxLength(255);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
        }
    }
}