using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class RetailCustomerTag_PRenferenceConfigurations: EntityTypeConfiguration<RetailCustomerTag_PaymentRenference>
    {
        public RetailCustomerTag_PRenferenceConfigurations()
        {
            this.ToTable("Tb_Cat_RetailCustomerTag_PayRenference");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.RetailCustomerTags)
                .WithMany(a => a.RetailCustomerTag_PaymentRenference)
                .HasForeignKey(a => a.RetailCustomerTagsId_FK);

           


            this.Property(u => u.PaymentReference).IsRequired().HasMaxLength(120);
            this.Property(u => u.PaymentExpiration).IsRequired();
            this.Property(u => u.Amount).IsRequired().HasPrecision(18,2);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
