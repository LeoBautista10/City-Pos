using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningClose_MaterialConfigurations : EntityTypeConfiguration<PlanningClose_Material>
    {
        public PlanningClose_MaterialConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningClose_Material");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PlanningClose)
                .WithMany(c => c.PlanningClose_Material)
                .HasForeignKey(c => c.Pln_PlanninCloseId_FK);

            this.HasRequired(s => s.DocumentWarehouseItemLot)
                .WithMany(c => c.PlanningClose_Material)
                .HasForeignKey(c => c.DcW_DocumentWarehouseItemLotId_FK);

            this.Property(c => c.Delivered).IsRequired().HasPrecision(18,2);
            this.Property(c => c.Returned).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Used).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.AverageCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Subtotal).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
