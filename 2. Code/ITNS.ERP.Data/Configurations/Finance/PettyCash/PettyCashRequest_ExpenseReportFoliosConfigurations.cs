using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class PettyCashRequest_ExpenseReportFoliosConfigurations: EntityTypeConfiguration<PettyCashRequest_ExpenseReportFolios>
    {
        public PettyCashRequest_ExpenseReportFoliosConfigurations()
        {
            this.ToTable("Tb_PettyCashRequestsExpenseReportFolios");
            this.HasKey(m => m.Id);


            this.HasRequired(s => s.PettyCashRequest_ExpenseReport)
                .WithMany(c => c.PettyCashRequest_ExpenseReportFolios)
                .HasForeignKey(c => c.PettyCashRequest_ExpenseReportId_FK);

            this.HasRequired(s => s.PettyCashRequestsFolios)
                 .WithMany(c => c.PettyCashRequest_ExpenseReportFolios)
                 .HasForeignKey(c => c.PettyCashRequest_FolioId_FK);


           
            this.Property(c => c.Percentage).IsRequired().HasPrecision(18,2);
            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 4);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
