using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PickingItem_DataLabelConfiguration : EntityTypeConfiguration<PickingItem_DataLabel>
    {
        public PickingItem_DataLabelConfiguration()
        {
            this.ToTable("Tb_PiL_PickingItem_DataLabel");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.PickingListItem)
             .WithMany(a => a.PickingItem_DataLabel)
             .HasForeignKey(a => a.PIl_PickingItemId_FK);

            this.Property(a => a.Weight).HasPrecision(18, 2).IsRequired();
            this.Property(a => a.ValueLabel).HasMaxLength(60).IsRequired();
            this.Property(a => a.ProductionDate).IsRequired();

            this.Property(a => a.Pallet).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
