
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PolicyItemTemplateConfigurations : EntityTypeConfiguration<PolicyItemTemplate>
    {
        public PolicyItemTemplateConfigurations()
        {
            this.ToTable("Tb_Pol_PolicyItemTemplate");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Account)
                .WithMany(a => a.PolicyItemTemplate)
                .HasForeignKey(a => a.Cat_AccountId_FK);

            this.HasRequired(a => a.PolicyTemplate)
                .WithMany(a => a.PolicyItemTemplate)
                .HasForeignKey(a => a.Pol_PolicyTemplateId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}