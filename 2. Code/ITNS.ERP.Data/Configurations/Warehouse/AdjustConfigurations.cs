
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class AdjustConfigurations : EntityTypeConfiguration<Adjust>
    {
        public AdjustConfigurations()
        {
            this.ToTable("Tb_Adj_Adjust");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            }).IsUnique();

            this.HasRequired(a => a.Company)
                .WithMany(a => a.Adjust)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.Warehouse_LotItem)
                .WithMany(a => a.Adjust)
                .HasForeignKey(a => a.WHS_WarehouseLotItemId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.Adjust)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.InventoryCount)
               .WithMany(a => a.Adjust)
               .HasForeignKey(a => a.Inv_InventoryCountId_Fk);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.National).IsRequired();
            this.Property(u => u.CurrentQuantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.NewQuantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.AverageCost).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}