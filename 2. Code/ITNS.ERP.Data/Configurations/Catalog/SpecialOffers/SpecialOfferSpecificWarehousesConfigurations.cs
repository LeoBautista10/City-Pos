
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
   public class SpecialOfferSpecificWarehousesConfigurations: EntityTypeConfiguration<SpecialOfferSpecificWarehouses>
    {
        public SpecialOfferSpecificWarehousesConfigurations()
        {
            this.ToTable("Tb_Cat_SpecialOfferWarehouses");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.SpecialOffer)
               .WithMany(m => m.SpecialOfferSpecificWarehouses)
               .HasForeignKey(m => m.Cat_SpecialOfferId_FK);

            this.HasRequired(m => m.Warehouse)
                .WithMany(m => m.SpecialOfferSpecificWarehouses)
                .HasForeignKey(m => m.WHS_WarehouseId_FK);

        }
    }
}
