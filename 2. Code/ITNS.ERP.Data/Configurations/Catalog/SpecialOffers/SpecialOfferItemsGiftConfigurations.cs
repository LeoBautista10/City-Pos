using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
   public class SpecialOfferItemsGiftConfigurations: EntityTypeConfiguration<SpecialOfferItemsGift>
    {
        public SpecialOfferItemsGiftConfigurations()
        {
            this.ToTable("Tb_Cat_SpecialOfferItemsGift");
            this.HasKey(m => m.Id);


            this.HasRequired(m => m.SpecialOfferItems)
              .WithMany(m => m.SpecialOfferItemsGift)
              .HasForeignKey(m => m.Cat_SpecialOfferItemsId_FK);

            this.HasRequired(m => m.Group_SpecialOffer_Gift)
                .WithMany(m => m.SpecialOfferItemsGift)
                .HasForeignKey(m => m.Cat_GroupGiftId_Fk);



            this.Property(u => u.Gift_Quantity).IsRequired();
        }
    }
}
