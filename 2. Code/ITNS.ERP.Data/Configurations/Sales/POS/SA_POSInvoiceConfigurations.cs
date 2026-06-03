using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSInvoiceConfigurations: EntityTypeConfiguration<SA_POSInvoice>
    {
        public SA_POSInvoiceConfigurations()
        {
            this.ToTable("Tb_SA_POSInvoice");
            this.HasKey(m => m.SA_POSId_FK);

            

            this.HasRequired(a => a.CFDI_Invoice)
                 .WithMany(a => a.SA_POSInvoice)
                 .HasForeignKey(a => a.InvoiceId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }


    }
}
