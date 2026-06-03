using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class RequestQuotationPurchasesItemsConfigurations : EntityTypeConfiguration<RequestQuotationPurchasesItems>
    {
        public RequestQuotationPurchasesItemsConfigurations()
        {
            this.ToTable("Tb_RQ_RequestQuotation_Purchase_Item");
            this.HasKey<int>(m => m.Id);

            this.HasRequired(c => c.Article)
              .WithMany(c => c.RQ_PurchasesItems)
              .HasForeignKey(c => c.RQ_MaterialID_FK);

            this.HasRequired(c => c.Provider)
                .WithMany(c => c.RQ_PurchasesItems)
                .HasForeignKey(c => c.RQ_ProviderID_FK);

            this.HasRequired(c => c.RequestQuotation)
                .WithMany(c => c.RQ_PurchasesItem)
                .HasForeignKey(c => c.RQ_RequestQuotationID_FK);

            this.Property(m => m.RQ_RequestQuotationID_FK).IsRequired();
            this.Property(m => m.RQ_MaterialID_FK).IsRequired();
            this.Property(m => m.RQ_ProviderID_FK).IsRequired();
            this.Property(m => m.CostFreeOnBoard).IsOptional().HasPrecision(18, 6); 
            this.Property(m => m.AmountQuoted).IsOptional().HasPrecision(18, 6); 
            this.Property(m => m.DeliveryTime).IsOptional();
            this.Property(m => m.SampleDeliveryTime).IsOptional();
            this.Property(m => m.CalculationOfMaterial).IsOptional().HasPrecision(18, 6);
            this.Property(m => m.CostFree).IsOptional().HasPrecision(18, 6); 

            this.Property(m => m.Created_User).IsRequired();
            this.Property(m => m.Created_Date).IsRequired();
            this.Property(m => m.Modified_User).IsOptional();
            this.Property(m => m.Modified_Date).IsOptional();
        }
    }
}

