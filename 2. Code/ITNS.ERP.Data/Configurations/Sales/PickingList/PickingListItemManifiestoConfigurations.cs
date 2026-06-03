using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Configurations
{
    public class PickingListItemManifiestoConfigurations : EntityTypeConfiguration<PickingListItemManifiesto>
    {
        public PickingListItemManifiestoConfigurations()
        {
            this.ToTable("Tb_PiL_PickingListItemManifesto");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Article)
             .WithMany(a => a.PickingListItemManifiesto)
             .HasForeignKey(a => a.CatArticle_ItemId_FK);


            this.HasRequired(s => s.PickingListItem)
               .WithMany(c => c.PickingListItemManifiesto)
               .HasForeignKey(c => c.Pil_PickingListItemId_FK);



            this.Property(a => a.NumberPallet).IsRequired();
            this.Property(a => a.NumberBox).IsRequired();

            this.Property(a => a.GrossWeight).IsRequired().HasPrecision(18, 2);
            this.Property(a => a.NetWeight).IsRequired().HasPrecision(18, 2);
            this.Property(a => a.PalletWeight).IsRequired().HasPrecision(18, 2);
            this.Property(a => a.BoxAverangeWeight).IsRequired().HasPrecision(18, 2);
            this.Property(a => a.NumberTravel).IsRequired();
            this.Property(a => a.LastKGReturned).IsOptional().HasPrecision(18, 2);
            this.Property(a => a.AmountBoxesReturned).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();

        }
    }
}
