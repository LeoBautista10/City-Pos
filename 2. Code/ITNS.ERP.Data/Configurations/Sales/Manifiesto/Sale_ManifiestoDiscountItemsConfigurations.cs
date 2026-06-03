using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
   public class Sale_ManifiestoDiscountItemsConfigurations : EntityTypeConfiguration<Sale_ManifiestoDiscountItems>
    {
        public Sale_ManifiestoDiscountItemsConfigurations()
        {

            this.ToTable("Tb_SA_Sale_ManifiestoDiscountItems");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Sale_ManifiestoDiscount)
                      .WithMany(a => a.Sale_ManifiestoDiscountItems)
                      .HasForeignKey(a => a.SA_ManifiestoDiscountId_FK);

            this.HasRequired(a => a.Discounts)
                      .WithMany(a => a.Sale_ManifiestoDiscountItems)
                      .HasForeignKey(a => a.Cat_DiscountId_FK);

            this.Property(c => c.Percentage).IsRequired();
            this.Property(c => c.Value).IsRequired().HasPrecision(18, 2);
            

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
