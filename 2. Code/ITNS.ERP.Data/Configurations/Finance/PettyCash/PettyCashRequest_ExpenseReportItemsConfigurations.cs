using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{ 
   public class PettyCashRequest_ExpenseReportItemsConfigurations : EntityTypeConfiguration<PettyCashRequest_ExpenseReportItems>
    {
        public PettyCashRequest_ExpenseReportItemsConfigurations()
        {
            this.ToTable("Tb_PettyCashRequestsExpenseReportItems");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PettyCashRequest_ExpenseReport)
                 .WithMany(c => c.PettyCashRequest_ExpenseReportItems)
                 .HasForeignKey(c => c.PettyCashRequest_ExpenseReportId_FK);

            this.HasRequired(s => s.ExpenseType)
              .WithMany(c => c.PettyCashRequest_ExpenseReportItems)
              .HasForeignKey(c => c.Cat_ExpenseTypeId_FK);

            this.Property(c => c.VoucherDate).IsOptional();
            this.Property(c => c.VoucherFile).IsOptional();
            this.Property(c => c.Description).HasMaxLength(256);
            this.Property(c => c.Amount).IsRequired().HasPrecision(18,4);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
