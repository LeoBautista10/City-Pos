
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class WarehousePOItem_HistoricalConfigurations : EntityTypeConfiguration<WarehousePOItem_Historical>
    {
        public WarehousePOItem_HistoricalConfigurations()
        {
            this.ToTable("Tb_WHS_WarehousePOItem_Historical");
            this.HasKey(a => a.Id); 

            this.HasOptional(a => a.PurchaseOrder)
                .WithMany(a => a.WarehousePOItem_Historical)
                .HasForeignKey(a => a.PurchaseOrderId_FK);

            this.HasOptional(a => a.Article)
                .WithMany(a => a.WarehousePOItem_Historical)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasOptional(a => a.PurchaseOrderItem)
                .WithMany(a => a.WarehousePOItem_Historical)
                .HasForeignKey(a => a.PurchaseOrderItemId_FK);

            this.HasOptional(a => a.PPInvoice)
                .WithMany(a => a.WarehousePOItem_Historical)
                .HasForeignKey(a => a.PPInvoiceId_FK);

            this.Property(u => u.Year).IsRequired();
            this.Property(u => u.Month).IsRequired();
            this.Property(u => u.Day).IsRequired();
            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.UnitCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ExchangeRate).IsRequired().HasPrecision(18, 6); 
              
            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}