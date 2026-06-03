using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_InvoiceItemConfiguration : EntityTypeConfiguration<CFDI_InvoiceItem>
    {
        public CFDI_InvoiceItemConfiguration()
        {
            this.ToTable("Tb_CFDI_InvoiceItem");
            this.HasKey(m => m.Id);
            this.HasIndex(m => m.Id).IsUnique();

            this.HasOptional(m => m.CFDI_CreditNoteExtraInfo)
                .WithRequired(m => m.CFDI_InvoiceItem);

            this.HasRequired(s => s.Invoice)
                .WithMany(c => c.CFDI_InvoiceItem)
                .HasForeignKey(s => s.InvoiceId_FK);

            this.HasOptional(s => s.SaleItem)
                .WithMany(c => c.CFDI_InvoiceItem)
                .HasForeignKey(s => s.SA_SaleItemId_FK);

            this.HasOptional(s => s.PickingListItem)
                .WithMany(c => c.CFDI_InvoiceItem)
                .HasForeignKey(c => c.Pil_PickingItemId_FK);

            this.HasOptional(s => s.SA_POSItems)
                .WithMany(c => c.CFDI_InvoiceItem)
                .HasForeignKey(c => c.SA_POSItemId_FK);

            this.HasRequired(s => s.Article)
                .WithMany(c => c.CFDI_InvoiceItem)
                .HasForeignKey(c => c.Cat_ArticleId_FK);
              
            this.Property(c => c.Quantity).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.QuantityReturn).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.UnitPrice).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.AverageCost).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Amount).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.IVA).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Observations).IsOptional().HasMaxLength(1000);
            this.Property(c => c.ImportRequest).IsOptional();
            this.Property(c => c.RetentionAmount).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RetentionLocalAmount).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.ZeroRate).IsRequired();
            this.Property(c => c.Discount).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}