
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_HistoricalConfigurations : EntityTypeConfiguration<Warehouse_Historical>
    {
        public Warehouse_HistoricalConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_Historical");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.OperationId);
            this.HasIndex(m => m.Folio);

            this.HasOptional(a => a.Warehouse_LotItem)
                .WithMany(a => a.Warehouse_Historical)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);

            this.HasOptional(a => a.WarehouseItem)
                .WithMany(a => a.Warehouse_Historical)
                .HasForeignKey(a => a.WHS_WarehouseItemId_FK);

            this.HasRequired(a => a.HistoricalTypeMovement)
                .WithMany(a => a.Warehouse_Historical)
                .HasForeignKey(a => a.Sys_HistoricalTypeMovementId_FK);

            this.HasRequired(a => a.User_Create)
                .WithMany(a => a.HistoricalCreate)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.User_Modify)
                .WithMany(a => a.HistoricalModify)
                .HasForeignKey(a => a.Modified_User);

            this.Property(u => u.OperationId).IsRequired();
            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Ubication).IsOptional();
            this.Property(u => u.Initial).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Movement).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Balance).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.GeneralInitial).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.GeneralBalance).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.CurrentAverageCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.NewAverageCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ExtraInfo).IsOptional().HasMaxLength(300);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}