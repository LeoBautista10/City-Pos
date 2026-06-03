using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CFDI_InvoiceConfiguration : EntityTypeConfiguration<CFDI_Invoice>
    {
        public CFDI_InvoiceConfiguration()
        {
            this.ToTable("Tb_CFDI_Invoice");
            this.HasKey(m => m.Id);
            this.HasIndex(m => new
            {
                m.Cat_CompanyId_FK
                ,
                m.Folio
            }).IsUnique();


            this.HasRequired(s => s.InvoiceStatus)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(s => s.InvoiceStatusId_FK);

            this.HasRequired(s => s.Customer)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(s => s.Cat_CustomerId_FK);

            this.HasRequired(s => s.Company)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasOptional(s => s.PaymentTerms)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.Cat_PaymentTermsId_FK);

            this.HasOptional(s => s.CreditNoteConcept)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.CAT_CreditNoteConceptId_FK);

            this.HasRequired(s => s.SAT_TypeRelation)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.Cat_SAT_TypeRelationId_FK);

            this.HasRequired(s => s.SAT_WayToPay)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.Cat_SAT_WayToPayId_FK);

            this.HasRequired(s => s.SAT_PaymentMethod)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.Cat_SAT_PaymentMethodId_FK);

            this.HasRequired(s => s.SAT_UseCFDI)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.Cat_SAT_UseCFDIId_FK);

            this.HasRequired(s => s.SAT_TypeDocument)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(c => c.Cat_SAT_TypeDocumentId_FK);

            this.HasRequired(s => s.User)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(s => s.Created_User);

            this.HasRequired(s => s.Currency)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(s => s.Cat_CurrencyId_FK);

            this.HasOptional(s => s.TypeInvoice)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(s => s.Cat_TypeInvoiceId_FK);


            this.HasOptional(s => s.CustomerShipTo)
                .WithMany(c => c.CFDI_Invoice)
                .HasForeignKey(s => s.Cat_CustomerShipToId_FK);

            this.HasOptional(s => s.LegendInvoice)
               .WithMany(c => c.CFDI_Invoice)
               .HasForeignKey(s => s.Cat_LegentInvoiceId_FK);


            this.HasOptional(m => m.ParentCFDI_Invoice)
                .WithMany(m => m.CFDI_InvoiceChildren)
                .HasForeignKey(m => m.ParentId);

            this.HasOptional(m => m.ValueTaxes)
                .WithMany(m => m.CFDI_Invoice)
                .HasForeignKey(m => m.Cat_ValueTaxesId_FK);


            this.HasOptional(a => a.Sale)
                .WithMany(a => a.CFDI_Invoices)
                .HasForeignKey(a => a.SA_SaleReferenceId_FK);


            this.HasOptional(a => a.Warehouse)
                .WithMany(a => a.CFDI_Invoice)
                .HasForeignKey(a => a.WHS_WarehouseId_FK);

            this.HasOptional(m => m.CFDI_InvoiceTransferInformation)
             .WithRequired(m => m.CFDI_Invoice);



            this.HasOptional(m => m.ValueTaxes_RL)
                .WithMany(m => m.CFDI_Invoice_RL)
                .HasForeignKey(m => m.Cat_ValueTaxes_RL_Id_FK);

            this.HasOptional(a => a.Seller)
                .WithMany(a => a.CFDI_InvoiceSeller)
                .HasForeignKey(a => a.Cat_SellerId_FK);


            this.Property(c => c.Folio).IsRequired(); 
            this.Property(c => c.ExchangeRate).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.LastMonthExchangeRate).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.Total).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.SubTotal).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Paid).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.ToPay).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Observations).IsOptional().HasMaxLength(300);
            this.Property(c => c.PurchaseOrder).IsOptional().HasMaxLength(300);
            this.Property(c => c.IVA).IsRequired();
            this.Property(c => c.UUID).IsOptional().HasMaxLength(120);
            this.Property(c => c.StatusCancelPolicy).IsOptional();
            this.Property(c => c.Retention).IsRequired();
            this.Property(c => c.RetentionRate).IsOptional().HasPrecision(18,6);
            this.Property(c => c.RetentionAmount).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.ZeroRate).IsRequired();
            this.Property(c => c.ImmediateTaxCancellation).IsRequired();
            this.Property(c => c.DiscountRate).IsOptional().HasPrecision(18, 2);
            this.Property(c => c.DiscountAmount).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.InvoiceTaxSummary).IsOptional();
            this.Property(a => a.FromPortalC).IsOptional();
            this.Property(c => c.StartDateForCreditDays).IsOptional();
            this.Property(a => a.ThisInvoiceHasAnyTransferInvoice).IsOptional();

            this.Property(c => c.CurrentCfdiVersion).IsRequired(); 

            this.Property(c => c.Retention_Local).IsRequired();
            this.Property(c => c.RetentionRate_Local).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.RetentionAmount_Local).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.ApplyToProvision).IsOptional();


            this.Property(c => c.Reference).IsOptional().HasMaxLength(200);

            this.Property(c => c.Created_User).IsRequired();
            this.Property(c => c.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
