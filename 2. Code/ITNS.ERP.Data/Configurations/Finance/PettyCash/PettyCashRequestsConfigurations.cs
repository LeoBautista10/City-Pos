using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PettyCashRequestsConfigurations : EntityTypeConfiguration<PettyCashRequests>
    {
        public PettyCashRequestsConfigurations()
        {
            this.ToTable("Tb_PettyCashRequests");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.Company)
               .WithMany(c => c.PettyCashRequests)
               .HasForeignKey(c => c.CompanyId_FK);

            this.HasRequired(s => s.PettyCash)
                .WithMany(c => c.PettyCashRequests)
                .HasForeignKey(c => c.PettyCashId_FK);

            this.HasRequired(s => s.User)
                .WithMany(c => c.PettyCashRequests)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.UserAutorization)
                .WithMany(c => c.PettyCashRequestsAutorization)
                .HasForeignKey(c => c.UserAuthorizationId_FK);

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.RequestDescription).HasMaxLength(600);
            this.Property(c=>c.AmountRequest).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.RequestsStatus).IsRequired();

            this.Property(c => c.CommentsAuthorization).IsOptional().HasMaxLength(300);
            this.Property(c => c.VoucherFileName).IsOptional();
            this.Property(c => c.DateAuthorization).IsOptional();
            this.Property(c => c.ManagerExpenseCheck).IsOptional();

            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();

        }
    }
}
