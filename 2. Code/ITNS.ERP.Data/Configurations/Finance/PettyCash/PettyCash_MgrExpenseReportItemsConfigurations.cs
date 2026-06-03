using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{ 
   public class PettyCash_MgrExpenseReportItemsConfigurations : EntityTypeConfiguration<PettyCash_MgrExpenseReportItems>
    {
        public PettyCash_MgrExpenseReportItemsConfigurations()
        {
            this.ToTable("Tb_PettyCash_MgrExpenseReportItems");
            this.HasKey(m => m.Id);
            

            this.HasRequired(s => s.PettyCashRequest_MgrExpenseReport)
               .WithMany(c => c.PettyCashRequest_MgrExpenseReportItems)
               .HasForeignKey(c => c.PettyCash_MgrExpenseReportId_FK);

            this.HasRequired(s => s.PettyCashRequests)
               .WithMany(c => c.PettyCashRequest_MgrExpenseReportItems)
               .HasForeignKey(c => c.PettyCashRequestId_FK);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
