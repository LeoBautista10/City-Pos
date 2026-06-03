using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class SA_POSPayJoyAuditConfigurations : EntityTypeConfiguration<SA_POSPayJoyAudit>
    {
        public SA_POSPayJoyAuditConfigurations()
        {
            this.ToTable("Tb_SA_POSPayJoyAudit");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.SA_POS)
                  .WithMany(a => a.SA_POSPayJoyAudit)
                  .HasForeignKey(a => a.SA_POSId_FK);

            this.HasRequired(a => a.User)
               .WithMany(a => a.SA_POSPayJoyAudit)
               .HasForeignKey(a => a.Created_User);



            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.Comment).HasMaxLength(250).IsOptional();

            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}