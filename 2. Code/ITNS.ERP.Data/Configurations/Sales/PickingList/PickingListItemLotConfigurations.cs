using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PickingListItemLotConfigurations : EntityTypeConfiguration<PickingListItemLot>
    {
        public PickingListItemLotConfigurations()
        {
            this.ToTable("Tb_PiL_PickingListItemLot");
            this.HasKey(m => m.Id);

            this.HasOptional(s => s.PickingListItem)
                .WithMany(c => c.PickingListItemLot)
                .HasForeignKey(c => c.Pil_PickingListItemId_FK);

            this.HasOptional(s => s.PickingListItemManifiesto)
                .WithMany(c => c.PickingListItemLot)
                .HasForeignKey(c => c.Pil_PickingListManifiestoId_FK);

            this.HasRequired(s => s.Warehouse_LotItem)
                .WithMany(c => c.PickingListItemLot)
                .HasForeignKey(c => c.WHS_WarehouseLotItemId_FK);
     
            this.Property(c => c.Quantity).IsRequired().HasPrecision(18, 6);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
