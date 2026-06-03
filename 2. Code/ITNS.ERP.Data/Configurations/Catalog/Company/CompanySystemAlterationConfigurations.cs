
using ITNS.ERP.Model;
using System.Data.Entity.ModelConfiguration;

namespace ITNS.ERP.Data.Configurations
{
    public class CompanySystemAlterationConfigurations : EntityTypeConfiguration<CompanySystemAlteration>
    {
        public CompanySystemAlterationConfigurations()
        {
            this.ToTable("Tb_Cat_CompanySystemAlteration");
            this.HasKey(m => m.Cat_CompanyId_FK);


            this.HasOptional(a => a.Pol_Diario)
                .WithMany(a => a.CompanySystemAlteration)
                .HasForeignKey(a => a.Pol_diarioId_FK);

            this.Property(c => c.AutogenerateFolio_Customer).IsRequired();
            this.Property(c => c.FolioCustomer).IsOptional();
            this.Property(c => c.AutogenerateFolio_Provider).IsRequired();
            this.Property(c => c.FolioProvider).IsOptional();
            this.Property(c => c.AutogenerateFolio_Banks).IsRequired();
            this.Property(c => c.FolioBank).IsOptional();
            this.Property(a => a.SaleProject).IsRequired();
            this.Property(c => c.ReceptionWithInvoice).IsRequired();
            this.Property(c => c.InventoryWithShelf).IsRequired();
            this.Property(c => c.GeneratePolicies).IsRequired();
            this.Property(c => c.PoliciesDiario).IsRequired();
            this.Property(c => c.FreePrice).IsRequired();
            this.Property(c => c.InternalOrder).IsRequired();
            this.Property(c => c.AutogenerateSeries).IsRequired();
            this.Property(c => c.StartAutogenerateSeries).IsOptional();
            this.Property(c => c.PurchaseOrderExternal).IsRequired();
            this.Property(c => c.CSVPathFile).IsOptional();
            this.Property(c => c.LotQuantity).IsRequired();
            this.Property(c => c.ZeroRate).IsRequired();
            this.Property(c => c.ZeroRateDefault).IsRequired();
            this.Property(c => c.RewritingPaymentMethods).IsRequired();
            this.Property(c => c.SingleUseImportRequest).IsRequired();
            this.Property(c => c.CounterSale).IsRequired();
            this.Property(c => c.Waymatch).IsRequired();
            this.Property(c => c.Waymatch_Percentage).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.SellerOnlySeesTheirOperations).IsRequired();
            this.Property(c => c.ExpensesPurchaseOrder).IsRequired();
            this.Property(c => c.PeriodMonth).IsOptional();

            this.Property(a => a.HistoricGeneral).IsRequired();
            this.Property(c => c.MarineInsurance).IsRequired();
            this.Property(c => c.Percentage_MarineInsurance).IsOptional().HasPrecision(18, 6); 
            this.Property(c => c.CostFinancing).IsRequired();
            this.Property(c => c.Percentage_CostFinancing).IsOptional().HasPrecision(18, 6);  
            this.Property(c => c.CreditInsurance).IsRequired();
            this.Property(c => c.Percentage_CreditInsurance).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.ProfitSplitAdjustment).IsRequired();
            this.Property(c => c.Persentage_ProfitSplitAdjustment).IsOptional().HasPrecision(18, 6);

            this.Property(c => c.CXP_Autorization).IsRequired();
            this.Property(c => c.Logistic).IsRequired();
            this.Property(c => c.ImmediateTaxCancellation).IsRequired();
            this.Property(c => c.ProductionConnectionWithSomeAPI).IsRequired();
            this.Property(c => c.OrderReferencePO).IsRequired();
            this.Property(c => c.ExitNote).IsRequired();
            this.Property(c => c.DoesInvoicingHandleDiscount).IsRequired();
            this.Property(c => c.SummaryInvoice_ItemizedInvoice).IsRequired();
            this.Property(c => c.StartDateCanBeModifiedForCreditDays).IsRequired();
            this.Property(c => c.TransformationMaterialMerma).IsRequired();
            this.Property(c=>c.StampedPaymentComplement).IsRequired();
            this.Property(c => c.StampInvoice).IsRequired();
            this.Property(c => c.UnifiedPickingList).IsRequired();
            this.Property(c => c.SellerCenter).IsRequired();
            this.Property(c => c.CostCenter).IsRequired();

            this.Property(c => c.ChangePasswordsFromTimeToTime).IsRequired();
            this.Property(c => c.NumberOfDaysToChangePassword).IsOptional();
            this.Property(c => c.LastPasswordUpdateDate).IsOptional();
            this.Property(c => c.DI_Label).IsRequired();

            this.Property(c => c.CurrentCfdiVersion).IsRequired();
            this.Property(c => c.AutomaticInvoice).IsRequired();
            this.Property(c => c.CurrentPAC).IsRequired();


            this.Property(c => c.AutoPick).IsRequired();
            this.Property(c => c.Branch).IsRequired();
            this.Property(c => c.PPReceptionOC).IsRequired();
            this.Property(c => c.ExpirationTime).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.InventoryExitByManualInvoice).IsRequired();
            this.Property(c => c.ManualInvoiceBankId_FK).IsOptional();
            this.Property(c => c.LeyendInformationSuaje).IsRequired();
            this.Property(c => c.Mayoreo).IsRequired();

            this.Property(a => a.BoxWt).IsOptional().HasPrecision(18, 6);
            this.Property(a => a.PalletWt).IsOptional().HasPrecision(18, 6);
            this.Property(c => c.IsManifiesto).IsRequired();
            this.Property(c => c.ConsignmentPurchases).IsRequired();


            this.Property(c => c.AutogenerateFolio_Article).IsRequired();
            this.Property(c => c.FolioArticle).IsOptional();

            this.Property(c => c.EncodedCodeCustomer).IsRequired();
            this.Property(c => c.OV_Authorization).IsRequired();
            this.Property(c => c.OC_Authorization).IsRequired();
            this.Property(c => c.PP_ProviderAccount).IsRequired();
            this.Property(c => c.BK_ProviderOCAdvance).IsRequired();
            this.Property(c => c.BoxCutDepositMax).IsRequired().HasPrecision(18, 6);
            this.Property(c => c.Credit).IsRequired();
            this.Property(c => c.DefaultLanguaje).IsRequired();
            this.Property(c => c.MassTransferSend).IsRequired();
            this.Property(c => c.DateFormatt).IsOptional().HasMaxLength(120);
            this.Property(c => c.POSType).IsRequired();
            this.Property(c => c.TMA_AceptAll_MinQty).IsRequired();
            this.Property(c => c.OVWhitServices).IsRequired();
            this.Property(c => c.HandlesScanningAtReception).IsRequired();
            this.Property(c => c.RequiredBoxesAtRecepcion).IsRequired();
            this.Property(c => c.ReceptionWithSurplusesPercentage).IsRequired();
            this.Property(c => c.HandlesScanningAtPickingList).IsRequired();
            this.Property(c => c.PickingListWithSurplusesPercentage).IsRequired();

            this.Property(c => c.IndexPO_M).IsOptional(); 
            this.Property(c => c.IndexPO_StatusId).IsOptional();

            this.Property(c => c.IndexSA_M).IsOptional();
            this.Property(c => c.IndexSA_StatusId).IsOptional();

            this.Property(c => c.InvRetencionLocal).IsRequired();
            this.Property(c => c.IsSeriesPresentationByList).IsRequired();
            this.Property(c => c.OversellingWarning).IsRequired();
            this.Property(c => c.InvoiceDecimales).IsOptional();
            this.Property(c => c.PPInvoiceGroupClassifier).IsRequired();

            this.Property(c => c.PickingListTakesInventory).IsRequired();
            this.Property(c => c.WarehouseInvoiceService).IsRequired();
            this.Property(c => c.DecimalPrecision).IsOptional();

            this.Property(c => c.SOItemDuplicate).IsRequired();

            this.Property(u => u.Created_User).IsRequired();
            this.Property(u => u.Created_Date).IsRequired();
            this.Property(u => u.Modified_User).IsOptional();
            this.Property(u => u.Modified_Date).IsOptional();
            

        }
    }
}
