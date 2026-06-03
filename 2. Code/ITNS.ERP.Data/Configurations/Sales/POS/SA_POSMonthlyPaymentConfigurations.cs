using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class SA_POSMonthlyPaymentConfigurations: EntityTypeConfiguration<SA_POSMonthlyPayment>
    {
        public SA_POSMonthlyPaymentConfigurations()
        {
            this.ToTable("Tb_SA_POSMonthlyPayment");
            this.HasKey(m => m.SA_POSId_FK);


            this.HasOptional(a => a.RetailCustomerTags)
               .WithMany(a => a.SA_POSMonthlyPayment)
               .HasForeignKey(a => a.Cat_RetailCustomerTagId_FK);


            this.HasOptional(a => a.Tag_PaymentRenference)
               .WithMany(a => a.SA_POSMonthlyPayment)
               .HasForeignKey(a => a.Cat_TagPayReferenceId_FK);



            this.Property(c => c.Tag).IsOptional().HasMaxLength(24);
            this.Property(c => c.PhoneNumber).IsOptional().HasMaxLength(10);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
