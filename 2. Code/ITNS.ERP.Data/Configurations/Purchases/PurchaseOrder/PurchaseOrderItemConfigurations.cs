
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PurchaseOrderItemConfigurations : EntityTypeConfiguration<PurchaseOrderItem>
    {
        public PurchaseOrderItemConfigurations()
        {
            this.ToTable("Tb_PO_PurchaseOrderItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.PurchaseOrder)
                .WithMany(a => a.PurchaseOrderItem)
                .HasForeignKey(a => a.PO_PurchaseOrderId_FK);

            this.HasOptional(a => a.Article)
                .WithMany(a => a.PurchaseOrderItem)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasOptional(a => a.Requisition_ManualArticle)
                .WithMany(a => a.PurchaseOrderItem)
                .HasForeignKey(a => a.Req_ManualArticleId_FK);

            this.HasOptional(a => a.UnitOfMeasureConversion)
                .WithMany(a => a.PurchaseOrderItem)
                .HasForeignKey(a => a.UnitOfMeasureConversionId_FK);

            this.HasOptional(a => a.Buyers)
                .WithMany(a => a.PurchaseOrderItem)
                .HasForeignKey(a => a.Cat_BuyerId_FK);

            this.HasOptional(a => a.Brand)
                .WithMany(a => a.PurchaseOrderItem)
                .HasForeignKey(a => a.Cat_BrandId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.UnitCost).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ActualAverageUnitCost).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.LastPurchaseCost).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.SubTotal).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ObservationsProvider).IsOptional().HasMaxLength(300);
            this.Property(u => u.CurrentQuantity).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Completed).IsOptional();
            this.Property(u => u.DescriptionService).IsOptional().HasMaxLength(1200);
            this.Property(u => u.Markup).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Hidden).IsRequired();
            this.Property(u => u.TotalCases).IsOptional();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}