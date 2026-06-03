using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class PettyCashConfigurations:EntityTypeConfiguration<PettyCash>
    {
        
        public PettyCashConfigurations() {
            this.ToTable("Tb_Bk_PettyCash");
            this.HasKey(m => m.BankId_FK);

            
            this.HasRequired(a => a.User)
                  .WithMany(a => a.PettyCash)
                  .HasForeignKey(a => a.PettyCashManagerId_FK);

            this.Property(a => a.CreditLimit).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
