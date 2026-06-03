using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PlanningFinishedProductConfigurations : EntityTypeConfiguration<PlanningFinishedProduct>
    {
        public PlanningFinishedProductConfigurations()
        {
            this.ToTable("Tb_Pln_PlanningFinishedProduct");
            this.HasKey(m => m.Id);

            this.HasRequired(s => s.PlanningHead)
                .WithMany(c => c.PlanningFinishedProduct)
                .HasForeignKey(c => c.Pln_PlanningHeadId_FK);

            this.HasRequired(s => s.Warehouse_LotItem)
                .WithMany(c => c.PlanningFinishedProduct)
                .HasForeignKey(c => c.WHS_WarehouseLotItemId_FK);

            this.HasRequired(s => s.User_Created)
                .WithMany(c => c.PlanningFinishedProduct_Created)
                .HasForeignKey(c => c.Created_User);

            this.HasOptional(s => s.User_Authorize)
                .WithMany(c => c.PlanningFinishedProduct_Authorize)
                .HasForeignKey(c => c.Admin_User_AuthorizeId_FK);

            this.Property(c => c.Folio).IsRequired();
            this.Property(c => c.Quantity).IsRequired();
            this.Property(c => c.StandardPack).IsRequired();
            this.Property(c => c.Authorize).IsOptional();
            this.Property(c => c.Observations).IsOptional().HasMaxLength(300);
            this.Property(c => c.AuthorizeObservations).IsOptional().HasMaxLength(300);
            this.Property(c => c.Close).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
