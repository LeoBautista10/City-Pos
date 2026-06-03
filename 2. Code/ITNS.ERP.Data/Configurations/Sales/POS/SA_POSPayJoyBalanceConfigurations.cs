using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSPayJoyBalanceConfigurations: EntityTypeConfiguration<SA_POSPayJoyBalance>
    {
        public SA_POSPayJoyBalanceConfigurations()
        {
            this.ToTable("Tb_SA_POSPayJoyBalance");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK,
                m.Folio,
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.SA_POSPayJoyBalance)
                .HasForeignKey(a => a.Cat_CompanyId_FK);


            this.HasOptional(a => a.CFDI_Invoice)
                .WithMany(a => a.SA_POSPayJoyBalance)
                .HasForeignKey(a => a.CFDI_InvoiceId_FK);

            this.HasOptional(a => a.CFDI_InvoicePOCommision)
               .WithMany(a => a.SA_POSPJB_POCommission)
               .HasForeignKey(a => a.CFDI_InvoicePOCommisionId_FK);

            this.HasOptional(a => a.CFDI_InvoicePACommission)
             .WithMany(a => a.SA_POSPJB_PACommission)
             .HasForeignKey(a => a.CFDI_InvoicePACComissionId_FK);


            this.HasOptional(a => a.CFDI_Invoice)
           .WithMany(a => a.SA_POSPayJoyBalance)
           .HasForeignKey(a => a.CFDI_InvoiceId_FK);


            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.TrasanccionDate).IsRequired();
            this.Property(c => c.Status).IsRequired();

            this.Property(c => c.PurchaseCommission).IsRequired().HasPrecision(18,6);
            this.Property(c => c.PurchaseOutOfPocket).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PaymentAmount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PurchaseAmount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PaymentCommission).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.PurchaseAmountRefund).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PurchaseOutOfPocketRefund).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PurchaseCommissionRefund).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PaymentAmountRefund).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PaymentCommissionRefund).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.QuantityDevices).IsRequired();

            this.Property(c => c.LastSync).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
