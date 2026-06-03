using System;
using System.Collections.Generic;
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Contract_ContactConfigurations : EntityTypeConfiguration<Contract_Contact>
    {
        public Contract_ContactConfigurations()
        {
            this.ToTable("Tb_Sv_Contract_Contact");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(a => a.Contract)
                 .WithMany(a => a.Contract_Contact)
                 .HasForeignKey(a => a.ContractId_FK);

            this.Property(u => u.Phone).IsRequired();
            this.Property(u => u.Name).IsRequired();
            this.Property(u => u.Emails).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
