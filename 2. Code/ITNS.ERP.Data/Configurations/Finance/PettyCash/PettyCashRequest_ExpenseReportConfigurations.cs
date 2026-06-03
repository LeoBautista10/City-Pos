using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class PettyCashRequest_ExpenseReportConfigurations : EntityTypeConfiguration<PettyCashRequest_ExpenseReport>
    {
        public PettyCashRequest_ExpenseReportConfigurations()
        {
            this.ToTable("Tb_PettyCashRequestsExpenseReport");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PettyCashRequests)
                .WithMany(c => c.PettyCashRequest_ExpenseReport)
                .HasForeignKey(c => c.PettyCashRequestId_FK);

            this.HasRequired(s => s.Company)
                .WithMany(c => c.PettyCashRequest_ExpenseReport)
                .HasForeignKey(c => c.CompanyId_FK);

            this.HasRequired(s => s.User)
                .WithMany(c => c.PettyCashRequest_ExpenseReport)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.UserAuthoization)
                .WithMany(c => c.PettyCashRequest_ExpenseReport_autorization)
                .HasForeignKey(c => c.User_AuthorizerId_FK);


            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.Description).HasMaxLength(256);
            this.Property(c => c.TotalExpenseReport).IsRequired().HasPrecision(18, 4);
            this.Property(c => c.CommentsAuthorization).IsOptional().HasMaxLength(300);
            this.Property(c => c.DateAuthorization).IsOptional();

            this.Property(c => c.ReturnCash).IsRequired();
            this.Property(c => c.AmountToBeReturned).IsOptional().HasPrecision(18, 4);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
