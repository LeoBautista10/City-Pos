using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PickingListItemConfigurations : EntityTypeConfiguration<PickingListItem>
    {
        public PickingListItemConfigurations()
        {
            this.ToTable("Tb_PiL_PickingListItem");
            this.HasKey(m => m.Id);

     
            this.HasRequired(s => s.PickingList)
                 .WithMany(c => c.PickingListItem)
                 .HasForeignKey(c => c.Pil_PickingListId_FK);

            this.HasRequired(s => s.SaleItem)
                 .WithMany(c => c.PickingListItem)
                 .HasForeignKey(c => c.SA_SaleItemId_FK);

            this.HasOptional(s => s.ArticleItem)
                 .WithMany(c => c.PickingListItem)
                 .HasForeignKey(c => c.Cat_ArticleKitItemId_FK);

            this.Property(c => c.Kit).IsRequired();
            this.Property(c => c.Quantity).IsRequired().HasPrecision(18,4);
            this.Property(c => c.Invoiced).IsOptional();
            this.Property(c => c.AmountInvoiced).IsOptional();
            this.Property(c => c.AssortedQuantity).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.ObservationAarehouse).IsOptional().HasMaxLength(300);
            this.Property(c => c.Accepted).IsRequired();
            this.Property(c => c.DateOfDelivery).IsOptional();
            this.Property(c => c.AlternateInvoiceText).IsRequired();
            this.Property(c => c.InvoiceText).IsOptional().HasMaxLength(1000);
            this.Property(c => c.QuantityCases).IsOptional().HasPrecision(18, 2);


            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
