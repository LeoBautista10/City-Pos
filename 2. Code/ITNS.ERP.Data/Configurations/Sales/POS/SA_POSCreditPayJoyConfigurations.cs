using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSCreditPayJoyConfigurations: EntityTypeConfiguration<SA_POSCreditPayJoy>
    {
        public SA_POSCreditPayJoyConfigurations()
        {

            this.ToTable("Tb_SA_POSCreditPayJoy");
            this.HasKey(m => m.SA_POSId_FK);

            this.HasIndex(a => a.IMEI);
            this.HasIndex(a => a.IMEI2);


            this.Property(c => c.Folio).IsRequired().HasMaxLength(120);
            this.Property(c => c.DownPaymentAmount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.WeeklyAmount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.TotalAmount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.WeeksToSettlePayment).IsRequired();

            this.Property(c => c.TAG).IsOptional().HasMaxLength(250);
            this.Property(c => c.IMEI).IsOptional().HasMaxLength(250);
            this.Property(c => c.IMEI2).IsOptional().HasMaxLength(250);
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(10);

            this.Property(c => c.OrdinaryFixedAnnualRate).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.CreaditAmount).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.TotalAmaountToPay).IsOptional().HasPrecision(18, 2);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
