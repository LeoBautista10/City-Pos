using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    class CustomerDiscountConfigurations : EntityTypeConfiguration<CustomerDiscount>
    {
        public CustomerDiscountConfigurations()
        {
            this.ToTable("Tb_Cat_CustomerDiscount");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CustomerId_FK,
                m.ApplyTo,
            }).IsUnique();

           

            this.HasRequired(a => a.Customer)
                .WithMany(a => a.CustomerDiscount)
                .HasForeignKey(a => a.Cat_CustomerId_FK);

            this.Property(u =>u.Name).HasMaxLength(120).IsRequired();
            this.Property(u => u.Active).IsRequired();
            this.Property(u => u.ApplyTo).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }

    }
}
