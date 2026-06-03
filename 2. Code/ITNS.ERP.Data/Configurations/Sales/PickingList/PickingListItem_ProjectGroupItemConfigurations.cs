using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PickingListItem_ProjectGroupItemConfigurations : EntityTypeConfiguration<PickingListItem_ProjectGroupItem>
    {
        public PickingListItem_ProjectGroupItemConfigurations()
        {
            this.ToTable("Tb_PiL_PickingListItem_ProjectGroupItem");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PickingList)
                 .WithMany(c => c.PickingListItem_ProjectGroupItem)
                 .HasForeignKey(c => c.Pil_PickingListId_FK);

            this.HasRequired(s => s.Sale_ProjectGroupItem)
                 .WithMany(c => c.PickingListItem_ProjectGroupItem)
                 .HasForeignKey(c => c.SA_ProjectGroupItemId_FK);

            this.Property(c => c.Quantity).IsRequired().HasPrecision(18, 8);
            this.Property(c => c.CumulativeEstimate).IsRequired().HasPrecision(18,8);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
