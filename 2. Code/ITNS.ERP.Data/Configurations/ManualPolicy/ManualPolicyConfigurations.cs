
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ManualPolicyConfigurations : EntityTypeConfiguration<ManualPolicy>
    {
        public ManualPolicyConfigurations()
        {
            this.ToTable("Tb_Pol_ManualPolicy");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.ManualPolicy)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.PolicyType)
                .WithMany(a => a.ManualPolicy)
                .HasForeignKey(a => a.Cat_PolicyType_Id_FK);

            this.HasRequired(a => a.PolicyProcessType)
                .WithMany(a => a.ManualPolicy)
                .HasForeignKey(a => a.Sys_PolicyProcessTypeId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}