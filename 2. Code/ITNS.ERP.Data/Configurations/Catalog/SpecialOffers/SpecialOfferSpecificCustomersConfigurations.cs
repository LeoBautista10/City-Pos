using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
   public class SpecialOfferSpecificCustomersConfigurations : EntityTypeConfiguration<SpecialOfferSpecificCustomers>
    {
        public SpecialOfferSpecificCustomersConfigurations()
        {
            this.ToTable("Tb_Cat_SpecialOfferCustomers");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.SpecialOffer)
               .WithMany(m => m.SpecialOfferSpecificCustomers)
               .HasForeignKey(m => m.Cat_SpecialOfferId_FK);

            this.HasRequired(m => m.Customer)
                .WithMany(m => m.SpecialOfferSpecificCustomers)
                .HasForeignKey(m => m.Cat_CustomerId_FK);

        }
    }
}