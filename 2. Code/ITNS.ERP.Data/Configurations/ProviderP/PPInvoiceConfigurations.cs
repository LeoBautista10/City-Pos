using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class PPInvoiceConfigurations : EntityTypeConfiguration<PPInvoice>
    {
        public PPInvoiceConfigurations()
        {
            this.ToTable("Tb_PP_Invoice");
            this.HasKey<int>(m => m.Id);
             
            this.HasRequired(c => c.PPInvoiceStatus)
                .WithMany(c => c.PPInvoice)
                .HasForeignKey(c => c.PP_InvoiceStatusID_FK);

            this.HasOptional(c => c.PurchaseOrder)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.PO_PurchaseOrderId_FK);
             
            this.HasRequired(c => c.Currency)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_CurrencyId_FK);
              
            this.HasRequired(c => c.Company)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_CompanyId_FK);

            this.HasRequired(c => c.Provider)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_ProviderId_FK);


            this.HasOptional(c => c.UserFinish)
               .WithMany(c => c.PPInvoice_FinishP)
               .HasForeignKey(c => c.UserFinish_FK);

            this.HasOptional(c => c.ValueTaxes)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_ValueTaxesId_FK);

            this.HasOptional(c => c.UnitOfMeasure)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_UnitOfMeasureID_FK);

            this.HasRequired(c => c.UserCreate)
               .WithMany(c => c.PPInvoice_Create)
               .HasForeignKey(c => c.Created_User);

            this.HasOptional(c => c.WCurrency)
               .WithMany(c => c.WPPInvoice)
               .HasForeignKey(c => c.Cat_WCurrencyId_FK);

            this.HasOptional(c => c.TypeInvoiceProvider)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_TypeInvoiceId_FK);

            this.HasOptional(c => c.Warehouse)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.WarehouseId_FK);

            this.HasOptional(c => c.PPAdvanceStatus)
               .WithMany(c => c.PPAdvance)
               .HasForeignKey(c => c.PP_AdvanceStatusID_FK);

            this.HasOptional(c => c.SubGroup)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_SubGroupId_FK);

            this.HasOptional(c => c.AccountExpense)
               .WithMany(c => c.PPInvoice)
               .HasForeignKey(c => c.Cat_AccountExpense_Id_FK);

            this.HasOptional(c => c.OperatingExpenseGroup)
                .WithMany(c => c.PPInvoice)
                .HasForeignKey(c => c.Cat_ExpenseGroupId_FK);

            this.Property(u => u.InvoiceFolio).IsOptional().HasMaxLength(50);
            this.Property(u => u.ClientRFC).IsOptional().HasMaxLength(50);
            this.Property(u => u.ProviderRFC).IsRequired().HasMaxLength(50);
            this.Property(u => u.ProviderName).IsOptional().HasMaxLength(300);
            this.Property(u => u.Voucher).IsOptional().HasMaxLength(50);
            this.Property(u => u.TypeCoin).IsOptional().HasMaxLength(10);
            this.Property(u => u.Rate).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.LastMonthRate).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Amount).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.ToPay).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.AmountMXN).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.InvoiceDate).IsRequired();
            this.Property(u => u.AuthorizedDate).IsOptional();
            this.Property(u => u.PrograminDate).IsOptional();
            this.Property(u => u.Complement).IsOptional();
            this.Property(u => u.Tax).IsOptional();
            this.Property(u => u.CreditNote).IsOptional();
            this.Property(u => u.TipoDeComprobante).IsOptional();
            this.Property(u => u.Retention).IsOptional();
            this.Property(u => u.Cat_ValueTaxesId_FK).IsOptional();
            this.Property(u => u.FromPortalP).IsOptional();
            this.Property(u => u.TotalProduct).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.PP_POSelect).IsOptional();

            this.Property(u => u.IVA).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Tax_Amount).IsOptional().HasPrecision(18, 6);
            this.Property(u => u.Pedimento).IsRequired();
            this.Property(u => u.UsedPediment).IsOptional();
            this.Property(u => u.DateFinish).IsOptional();
            this.Property(u => u.Comment).IsOptional();

            this.Property(u => u.Sol_Paid).IsRequired();
            this.Property(u => u.Third_Parties).IsRequired();
            this.Property(u => u.Advance).IsRequired();
            this.Property(u => u.InvoiceCP).IsRequired();

            this.Property(u => u.Warranty).IsOptional();
            this.Property(u => u.WarrantyERate).IsOptional();
            this.Property(u => u.WarrantyPaid).IsOptional();
            this.Property(u => u.Outbound).IsOptional();
            this.Property(u => u.STARTWarehouseDate).IsOptional();
            this.Property(u => u.ENDWarehouseDate).IsOptional();

            this.Property(u => u.SAT_WayToPay).IsOptional();
            this.Property(u => u.SAT_PaymentMethod).IsOptional();
            this.Property(u => u.SAT_UseCFDI).IsOptional();
            this.Property(u => u.Synchronized).IsOptional();
            this.Property(u => u.NoAdvance).IsRequired();
            this.Property(u => u.CostIndirect).IsRequired();


            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(c => c.Modified_User).IsOptional();
            this.Property(c => c.Modified_Date).IsOptional();
        }
    }
}
