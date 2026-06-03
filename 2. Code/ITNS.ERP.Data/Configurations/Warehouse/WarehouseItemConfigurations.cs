
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehouseItemConfigurations : EntityTypeConfiguration<WarehouseItem>
    {
        public WarehouseItemConfigurations()
        {
            this.ToTable("Tb_WHS_WarehouseItem");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.WHS_WarehouseId_FK
                ,m.Cat_ArticleId_FK
            }).IsUnique();

            this.HasRequired(a => a.Warehouse)
                .WithMany(a => a.WarehouseItem)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.WarehouseItem)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.MaxArticle).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Active).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}