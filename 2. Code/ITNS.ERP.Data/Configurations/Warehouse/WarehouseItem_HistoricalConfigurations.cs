
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehouseItem_HistoricalConfigurations : EntityTypeConfiguration<WarehouseItem_Historical>
    {
        public WarehouseItem_HistoricalConfigurations()
        {
            this.ToTable("Tb_WHS_WarehouseItem_Historical");
            this.HasKey(a => a.Id);
            /*this.HasKey(m => new
            {
                m.Id
                ,m.Year
                ,m.Month
                ,m.Day
                ,m.WHS_WarehouseItemId_FK
                //,m.PurchaseOrderId_FK
            });*/

            this.HasRequired(a => a.WarehouseItem)
                .WithMany(a => a.WarehouseItem_Historical)
                .HasForeignKey(a => a.WHS_WarehouseItemId_FK);

            this.HasOptional(a => a.PurchaseOrder)
                .WithMany(a => a.WarehouseItem_Historical)
                .HasForeignKey(a => a.PurchaseOrderId_FK);
             

            this.Property(u => u.Year).IsRequired();
            this.Property(u => u.Month).IsRequired();
            this.Property(u => u.Day).IsRequired();
            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Reserved).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.AverageCost).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.ID_Lot).IsOptional();
            this.Property(u => u.Lot).IsOptional();
            this.Property(u => u.SpecificCost).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Subtotal).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.HistoricGeneral).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}