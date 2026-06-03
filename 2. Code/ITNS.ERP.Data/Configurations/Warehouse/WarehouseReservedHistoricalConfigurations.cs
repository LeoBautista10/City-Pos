using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehouseReservedHistoricalConfigurations: EntityTypeConfiguration<Warehouse_Reserved_Historical>
    {
        public WarehouseReservedHistoricalConfigurations()
        {
            this.ToTable("Tb_WHS_WarehouseReserved_Historical");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Warehouse_Reserved)
                .WithMany(a => a.Warehouse_Reserved_Historical)
                .HasForeignKey(a => a.Warehouse_ReservedId_FK);

            this.HasRequired(a => a.HistoricalTypeMovement)
                .WithMany(a => a.Warehouse_Reserved_Historical)
                .HasForeignKey(a => a.Sys_HistoricalTypeMovementId_FK);

            this.Property(u => u.OperationId).IsRequired();
            this.Property(u => u.Folio).IsRequired().HasMaxLength(20);
            this.Property(u => u.Initial).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Movement).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Balance).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}
