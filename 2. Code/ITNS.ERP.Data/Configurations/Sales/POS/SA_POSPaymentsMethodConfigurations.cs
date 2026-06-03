using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSPaymentsMethodConfigurations: EntityTypeConfiguration<SA_POSPaymentsMethod>
    {
        public SA_POSPaymentsMethodConfigurations()
        {
            this.ToTable("Tb_SA_POSPaymentsMethod");
            this.HasKey(m => m.Id);


            this.HasRequired(a => a.SA_POS)
                .WithMany(a => a.SA_POSPaymentsMethod)
                .HasForeignKey(a => a.SA_POSId_FK);

            this.HasRequired(a => a.RetailPaymentMethod)
                .WithMany(a => a.SA_POSPaymentsMethod)
                .HasForeignKey(a => a.Cat_RetailPaymentMethodId_FK);


            this.HasOptional(a => a.CompanyDevices)
                  .WithMany(a => a.SA_POSPaymentsMethod)
                  .HasForeignKey(a => a.Cat_TPVId_FK);

            this.HasRequired(a => a.Currency)
                  .WithMany(a => a.SA_POSPaymentsMethod)
                  .HasForeignKey(a => a.Cat_CurrencyId_FK);

            this.HasOptional(a => a.Return_SA_POs)
                 .WithMany(a => a.Return_SA_POSPaymentsMethod)
                 .HasForeignKey(a => a.Return_SA_POSId_FK);

            this.HasOptional(a => a.Coupons)
                .WithMany(a => a.SA_POSPaymentsMethod)
                .HasForeignKey(a => a.SA_CouponId_FK);


            this.HasOptional(m => m.SA_POSPaymentsMethodExtraInfo)
                .WithRequired(m => m.SA_POSPaymentsMethod);


            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);//moneda original
            this.Property(c => c.AmountMXN).IsRequired().HasPrecision(18, 6);//moneda nacional
            this.Property(c => c.Reference).IsOptional().HasMaxLength(120);
            this.Property(c => c.Voucher).IsOptional().HasMaxLength(250);
            this.Property(c => c.FolioINE).IsOptional().HasMaxLength(20);
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 4);
            this.Property(c => c.ItsClubPago).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
