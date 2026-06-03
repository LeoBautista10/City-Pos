
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PurchaseOrderConfigurations : EntityTypeConfiguration<PurchaseOrder>
    {
        public PurchaseOrderConfigurations()
        {
            this.ToTable("Tb_PO_PurchaseOrder");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,m.Folio
            });

            this.HasIndex(m => m.IncPO);

            this.HasRequired(a => a.Company)
                .WithMany(a => a.PurchaseOrder)
                .HasForeignKey(a => a.Cat_CompanyId_FK);

            this.HasRequired(a => a.PurchaseStatus)
                .WithMany(a => a.PurchaseOrder)
                .HasForeignKey(a => a.Sys_PurchaseStatusId_FK);

            this.HasRequired(a => a.Provider)
                .WithMany(a => a.PurchaseOrder)
                .HasForeignKey(a => a.Cat_ProviderId_FK);

            this.HasRequired(a => a.Quotation)
                .WithMany(a => a.PurchaseOrder)
                .HasForeignKey(a => a.Qtn_QuotationId_FK);

            this.HasRequired(a => a.PaymentTerms)
                .WithMany(a => a.PurchaseOrder)
                .HasForeignKey(a => a.Cat_PaymentTermId_FK);

            this.HasOptional(a => a.Warehouse)
                .WithMany(a => a.PurchaseOrder)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasRequired(a => a.User)
                .WithMany(a => a.PurchaseOrder)
                .HasForeignKey(a => a.Created_User);

            this.HasOptional(a => a.Provider_CB)
                .WithMany(a => a.PurchaseOrders_CB)
                .HasForeignKey(a => a.Cat_Prodvider_CBId_FK);

            this.HasOptional(m => m.ValueTaxes)
                .WithMany(m => m.PurchaseOrder)
                .HasForeignKey(m => m.Cat_ValueTaxesId_FK);


            this.HasOptional(m => m.PurchaseOrderExternal)
                .WithMany(m => m.PurchaseOrders)
                .HasForeignKey(m => m.PurchaseOrderExternalId_FK);

            this.HasOptional(m => m.PO_Parent)
                .WithMany(m => m.PO_Children)
                .HasForeignKey(m => m.PO_ParentId_FK);

            this.HasOptional(m => m.Incoterm)
                .WithMany(m => m.PurchaseOrder)
                .HasForeignKey(m => m.Cat_IncotermId_FK);

            this.HasOptional(m => m.PurchaseOrderExternal_INC)
                .WithMany(m => m.PurchaseOrder)
                .HasForeignKey(m => m.PO_PurchaseOrderExternalINCId_FK);

            this.HasOptional(m => m.City)
                .WithMany(m => m.PurchaseOrder)
                .HasForeignKey(m => m.Cat_CityId_FK);

            this.HasOptional(m => m.TypeInvoiceProvider)
                .WithMany(m => m.PurchaseOrder)
                .HasForeignKey(m => m.Cat_TypeInvoiceId_FK);

            this.HasOptional(m => m.ProviderReciveFrom)
                .WithMany(m => m.PurchaseOrder)
                .HasForeignKey(m => m.Cat_ProviderReciveFromId_FK);


            this.HasOptional(m => m.RegionDestination)
                .WithMany(m => m.PurchaseOrder)
                .HasForeignKey(m => m.Cat_Region_DestinationId);

            this.Property(u => u.Folio).IsRequired();
            this.Property(u => u.RequiredDate).IsRequired();
            this.Property(u => u.OpenPurchaseOrder).IsRequired();
            this.Property(u => u.IVA).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.TotalIVA).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.Total).IsRequired().HasPrecision(18, 6);
            this.Property(u => u.ExchangeRate).IsRequired().HasPrecision(18, 6);

            this.Property(u => u.ImportType).IsOptional();
            this.Property(u => u.IntegratedCost).IsOptional();

            this.Property(u => u.Received).IsOptional();
            this.Property(u => u.DirectPurchase).IsRequired();
            this.Property(u => u.ArticleService).IsRequired();//articulo=true, servicio=false


            this.Property(c => c.Retention).IsRequired();
            this.Property(c => c.RetentionRate).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RetentionAmount).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.PO_External).IsRequired();
            this.Property(c => c.PO_RelatedToAProject).IsRequired();
            this.Property(c => c.EstimatedProfit).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.IncPO).IsOptional().HasMaxLength(10);

            this.Property(c => c.ETD_W).IsRequired();
            this.Property(c => c.ETD_S).IsOptional();
            this.Property(c => c.ETD_E).IsOptional();
            this.Property(c => c.ETA_W).IsRequired();
            this.Property(c => c.ETA_S).IsOptional();
            this.Property(c => c.ETA_E).IsOptional();

            this.Property(c => c.IsManifiesto).IsRequired();
            this.Property(c => c.IsThisPurchaseOnConsignment).IsRequired();

            this.Property(c => c.Reference).IsOptional().HasMaxLength(200);

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
        }
    }
}