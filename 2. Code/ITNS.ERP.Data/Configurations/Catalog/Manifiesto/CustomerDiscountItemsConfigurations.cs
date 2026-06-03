using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class CustomerDiscountItemsConfigurations : EntityTypeConfiguration<CustomerDiscountItems>
    {
        public CustomerDiscountItemsConfigurations()
        {
            this.ToTable("Tb_Cat_CustomerDiscountItems");
            this.HasKey(m => m.Id);
            this.HasIndex(m =>new { m.Cat_DiscountId_FK, m.Cat_CustomerDiscountId_FK}).IsUnique();

            this.HasRequired(a => a.CustomerDiscount)
                .WithMany(a => a.CustomerDiscountItems)
                .HasForeignKey(a => a.Cat_CustomerDiscountId_FK);

            this.HasRequired(a => a.Discounts)
                .WithMany(a => a.CustomerDiscountItems)
                .HasForeignKey(a => a.Cat_DiscountId_FK);

            this.Property(u => u.Percentage).IsRequired();
            this.Property(u => u.Value).IsRequired().HasPrecision(18, 2);


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }

    }
}
