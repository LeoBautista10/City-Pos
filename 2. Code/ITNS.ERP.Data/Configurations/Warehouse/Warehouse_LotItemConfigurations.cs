
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class Warehouse_LotItemConfigurations : EntityTypeConfiguration<Warehouse_LotItem>
    {
        public Warehouse_LotItemConfigurations()
        {
            this.ToTable("Tb_WHS_Warehouse_LotItem");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Folio).IsUnique();

            this.HasRequired(a => a.Warehouse_Lot)
                .WithMany(a => a.Warehouse_LotItem)
                .HasForeignKey(a => a.WHS_WarehouseLotId_FK);

            this.HasOptional(a => a.Warehouse_LotItem_Parent)
                .WithMany(a => a.Warehouse_LotItem_Children)
                .HasForeignKey(a => a.WHS_WarehouseLotItem_ParentId_FK);

            this.HasOptional(m => m.Warehouse_Reserved)
                .WithRequired(m => m.Warehouse_LotItem);


            this.HasOptional(a => a.Warehouse_Ubication)
                .WithMany(a => a.Warehouse_LotItem)
                .HasForeignKey(a => a.Warehouse_UbicationId_FK);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.CurrentQuantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Shelf).IsRequired().HasMaxLength(6);
            this.Property(u => u.Finished).IsRequired();
            this.Property(u => u.Consolidated).IsOptional();

            this.Property(u => u.Serial).IsOptional().HasMaxLength(30);
            this.Property(u => u.NoSerie).IsOptional().HasMaxLength(300);
            this.Property(u => u.ExpireDate).IsOptional();
            this.Property(u => u.PackingDate).IsOptional();
            this.Property(u => u.BoxAverangeWeight).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}