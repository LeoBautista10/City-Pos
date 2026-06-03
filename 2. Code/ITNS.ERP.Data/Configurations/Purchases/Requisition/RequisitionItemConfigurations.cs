
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequisitionItemConfigurations : EntityTypeConfiguration<RequisitionItem>
    {
        public RequisitionItemConfigurations()
        {
            this.ToTable("Tb_Req_RequisitionItem");
            this.HasKey(m => m.Id);

            this.HasRequired(a => a.Requisition)
                .WithMany(a => a.RequisitionItem)
                .HasForeignKey(a => a.Req_RequisitionId_FK);

            this.HasOptional(a => a.Article)
                .WithMany(a => a.RequisitionItem)
                .HasForeignKey(a => a.Cat_ArticleId_FK);

            this.HasOptional(a => a.Requisition_ManualArticle)
                .WithMany(a => a.RequisitionItem)
                .HasForeignKey(a => a.Req_ManualArticleId_FK);

            this.HasOptional(a => a.Quotation)
                .WithMany(a => a.RequisitionItem)
                .HasForeignKey(a => a.Qtn_QuotationId_FK);

            this.HasOptional(a => a.PurchaseOrderItem)
                .WithMany(a => a.RequisitionItem)
                .HasForeignKey(a => a.PO_PurchaseOrderItemId_FK);

            this.HasOptional(a => a.UnitOfMeasureConversion)
                .WithMany(a => a.RequisitionItem)
                .HasForeignKey(a => a.UnitOfMeasureConversionId_FK);

            this.HasOptional(a => a.CostCenter)
                .WithMany(a => a.RequisitionItem)
                .HasForeignKey(a => a.Cat_CostCenterId_FK);

            this.Property(u => u.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.UnitCost).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Observations).IsOptional().HasMaxLength(300);
            this.Property(a => a.SuggestPrice).IsOptional().HasPrecision(18, 6);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}