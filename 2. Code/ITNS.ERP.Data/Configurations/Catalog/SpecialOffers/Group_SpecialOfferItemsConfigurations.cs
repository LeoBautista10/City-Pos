using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations.Catalog
{
   public class Group_SpecialOfferItemsConfigurations: EntityTypeConfiguration<Group_SpecialOfferItems>
    {
        public Group_SpecialOfferItemsConfigurations()
        {
            this.ToTable("Tb_Cat_Group_SpecialOfferItems");
            this.HasKey(m => m.Id);

            this.HasRequired(m => m.Group_SpecialOffer)
                .WithMany(m => m.Group_SpecialOfferItems)
                .HasForeignKey(m => m.Cat_Group_SpecialOfferId_FK);

            this.HasRequired(m => m.Article)
                .WithMany(m => m.Group_SpecialOfferItems)
                .HasForeignKey(m => m.Cat_ItemId_FK);

            

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
