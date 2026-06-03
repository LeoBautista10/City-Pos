using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PayJoy_Discount_TabConfigurations : EntityTypeConfiguration<PayJoy_Discount_Tab>
    {
        public PayJoy_Discount_TabConfigurations()
        {
            this.ToTable("Tb_Cat_PayJoy_Discount_Tab");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.PayJoy_Discount_Tab)
                .HasForeignKey(a => a.Cat_CompanyId_FK);



            this.Property(c => c.Min).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Max).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.PercentageDiscount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Coupon).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Active).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
