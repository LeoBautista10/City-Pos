using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{ 
   public class PettyCash_MgrExpenseReportConfigurations: EntityTypeConfiguration<PettyCash_MgrExpenseReport>
    {
        public PettyCash_MgrExpenseReportConfigurations() {
            this.ToTable("Tb_PettyCash_MgrExpenseReport");
            this.HasKey(m => m.Id);
            

            this.HasRequired(s => s.Company)
               .WithMany(c => c.PettyCashRequest_MgrExpenseReport)
               .HasForeignKey(c => c.CompanyId_FK);

            this.HasRequired(s => s.Bank)
               .WithMany(c => c.PettyCashRequest_MgrExpenseReport)
               .HasForeignKey(c => c.PettyCashId_FK);

            this.HasRequired(s => s.UserCreate)
                .WithMany(c => c.PettyCash_MgrExpenseReport_Create)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.UserAuthorization)
                .WithMany(c => c.PettyCash_MgrExpenseReport_Authorization)
                .HasForeignKey(c => c.UserAuthorizationId_Fk);

            this.Property(c => c.Status).IsRequired();
            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.Comments).HasMaxLength(300);
            this.Property(c => c.ReplenishmentMoney).IsRequired();
            this.Property(c => c.ReplenishmentCompleted).IsOptional();
            this.Property(c => c.Amount).IsRequired().HasPrecision(18,4);

            this.Property(c => c.CommentsAuthorization).HasMaxLength(300);
            this.Property(c => c.DateAuthorization).IsOptional();

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }

    }
}
