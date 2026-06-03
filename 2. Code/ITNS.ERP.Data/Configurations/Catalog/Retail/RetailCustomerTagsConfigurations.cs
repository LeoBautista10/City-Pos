using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
  public  class RetailCustomerTagsConfigurations: EntityTypeConfiguration<RetailCustomerTags>
    {
        public RetailCustomerTagsConfigurations()
        {
            this.ToTable("Tb_Cat_RetailCustomerTags");
            this.HasKey(m => m.Id);
            //this.HasIndex(a => a.Tag).IsUnique();

            this.HasIndex(m => new
            {
                m.Tag,
                m.IsTelcel
            }).IsUnique();


            this.HasRequired(m => m.Customer)
                .WithMany(m => m.RetailCustomerTags)
                .HasForeignKey(m => m.Cat_CustomerId_FK);

            this.HasOptional(m => m.SA_POS)
                .WithMany(m => m.RetailCustomerTags)
                .HasForeignKey(m => m.SA_POSId_FK);



            this.Property(c => c.Tag).IsRequired().HasMaxLength(50);
            this.Property(c => c.IsTelcel).IsRequired(); ///PayJoy=False , Telcel=True

        }
    }
}
