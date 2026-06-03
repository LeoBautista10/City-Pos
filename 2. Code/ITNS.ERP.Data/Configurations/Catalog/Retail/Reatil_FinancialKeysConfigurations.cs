using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class Reatil_FinancialKeysConfigurations : EntityTypeConfiguration<Retail_FinancialKeys>
    {
        public Reatil_FinancialKeysConfigurations()
        {
            this.ToTable("Tb_Cat_Retail_FinancialKeys");
            this.HasKey(m => m.Id);

            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Financial,
                m.Credential
            }).IsUnique();


            this.Property(c => c.Financial).IsRequired();
            this.Property(c => c.Credential).IsRequired().HasMaxLength(120);
            this.Property(c => c.CredentialId).IsRequired().HasMaxLength(120);
            this.Property(c => c.Active).IsRequired();
            


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
