
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class ManualPolicyItemConfigurations : EntityTypeConfiguration<ManualPolicyItem>
    {
        public ManualPolicyItemConfigurations()
        {
            this.ToTable("Tb_Pol_ManualPolicyItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.ManualPolicy)
                .WithMany(a => a.ManualPolicyItem)
                .HasForeignKey(a => a.ManualPolicy_Id_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}