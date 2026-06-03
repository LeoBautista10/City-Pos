using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSPaymentsMethodExtraInfoConfigurations: EntityTypeConfiguration<SA_POSPaymentsMethodExtraInfo>
    {
        public SA_POSPaymentsMethodExtraInfoConfigurations()
        {
            this.ToTable("Tb_SA_POSPaymentsMethodExtraInfo");
            this.HasKey(m => m.SA_POSPaymentsMethodId_FK);

            this.Property(c => c.Referencia).HasMaxLength(50).IsOptional();
            this.Property(c => c.Folio).HasMaxLength(50).IsOptional();
            this.Property(u => u.UrlBarcode).IsOptional().HasMaxLength(120);
            this.Property(u => u.UrlPdf).IsOptional().HasMaxLength(120);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
