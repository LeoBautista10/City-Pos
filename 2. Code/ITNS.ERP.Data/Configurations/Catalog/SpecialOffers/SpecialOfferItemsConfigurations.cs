using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
  public  class SpecialOfferItemsConfigurations : EntityTypeConfiguration<SpecialOfferItems>
    {
        public SpecialOfferItemsConfigurations()
        {
            this.ToTable("Tb_Cat_SpecialOfferItems");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.SpecialOffer)
                .WithMany(m => m.SpecialOfferItems)
                .HasForeignKey(m => m.Cat_SpecialOfferId_FK);

            this.HasRequired(m => m.Group_SpecialOffer)
                .WithMany(m => m.SpecialOfferItems)
                .HasForeignKey(m => m.Cat_GroupSpecialOfferId_FK);


            this.Property(u => u.SpecialOffer_Quantity).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }

    }
}
