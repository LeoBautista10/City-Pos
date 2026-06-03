
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class DocumentWarehouseItemConfigurations : EntityTypeConfiguration<DocumentWarehouseItem>
    {
        public DocumentWarehouseItemConfigurations()
        {
            this.ToTable("Tb_DcW_DocumentWarehouseItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.DocumentWarehouse)
                .WithMany(a => a.DocumentWarehouseItem)
                .HasForeignKey(a => a.DcW_DocumentWarehouseId_FK);

            this.HasRequired(a => a.Article)
                .WithMany(a => a.DocumentWarehouseItem)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Observations).IsOptional().HasMaxLength(300);
            this.Property(u => u.SupplyObservations).IsOptional().HasMaxLength(300);
            this.Property(u => u.ToleranceA).IsOptional();
            this.Property(u => u.ToleranceB).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}