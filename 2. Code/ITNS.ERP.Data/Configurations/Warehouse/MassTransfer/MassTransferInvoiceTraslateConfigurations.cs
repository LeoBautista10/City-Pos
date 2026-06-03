using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class MassTransferInvoiceTraslateConfigurations: EntityTypeConfiguration<MassTransferInvoiceTraslate>
    {
        public MassTransferInvoiceTraslateConfigurations()
        {
            this.ToTable("Tb_Tran_MassTransferInvoice");
            this.HasKey(m => m.MassTransferId_FK);


            this.HasRequired(s => s.CFDI_Invoice)
                .WithMany(c => c.MassTransferInvoiceTraslate)
                .HasForeignKey(s => s.Cfdi_InvoiceId_FK);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
