using ITNS.ERP.Model.System.enums;
using System;

namespace ITNS.ERP.Model
{
    public class CompanySystemAlteration : CommonTableTracking
    {
        public CompanySystemAlteration()
        {
        }

        public int Cat_CompanyId_FK { get; set; }
        public bool AutogenerateFolio_Customer { get; set; }
        public int? FolioCustomer { get; set; }
        public bool AutogenerateFolio_Provider { get; set; }
        public int? FolioProvider { get; set; }
        public bool AutogenerateFolio_Banks { get; set; }
        public int? FolioBank { get; set; }

        public bool SaleProject { get; set; }
        public bool ReceptionWithInvoice { get; set; }
        public bool InventoryWithShelf { get; set; }
        public bool MaximumAssortedWarehouseVoucher { get; set; }
        public bool GeneratePolicies { get; set; }
        public bool PoliciesDiario { get; set; }
        public int? Pol_diarioId_FK { get; set; }
        public bool FreePrice { get; set; }
        public bool InternalOrder { get; set; }
        public bool AutogenerateSeries { get; set; }
        public int? StartAutogenerateSeries { get; set; }
        public bool PurchaseOrderExternal { get; set; }
        public string CSVPathFile { get; set; }
        public bool LotQuantity { get; set; }
        public bool ZeroRate { get; set; }
        public bool ZeroRateDefault { get; set; }
        public bool RewritingPaymentMethods { get; set; }
        public bool SingleUseImportRequest { get; set; }
        public bool CounterSale { get; set; }
        public bool Waymatch { get; set; } 
        public decimal Waymatch_Percentage { get; set; }
        public bool SellerOnlySeesTheirOperations { get; set; }
        public bool ExpensesPurchaseOrder {get; set; }
        public int? PeriodMonth { get; set; }
        public bool HistoricGeneral { get; set; }
        public bool CostFinancing { get; set; }
        public decimal? Percentage_CostFinancing { get; set; }
        public bool MarineInsurance { get; set; }                    
        public decimal? Percentage_MarineInsurance { get; set; }
        public bool CreditInsurance { get; set; }
        public decimal? Percentage_CreditInsurance { get; set; }
        public bool ProfitSplitAdjustment { get; set; }
        public decimal? Persentage_ProfitSplitAdjustment { get; set; }
        public bool Logistic { get; set; }
        public bool ImmediateTaxCancellation { get; set; }
        public bool CXP_Autorization { get; set; }
        public bool ProductionConnectionWithSomeAPI { get; set; }
        public bool OrderReferencePO { get; set; }
        public bool ExitNote { get; set; }
        public bool DoesInvoicingHandleDiscount { get; set; }
        public bool SummaryInvoice_ItemizedInvoice { get; set; }
        public bool StartDateCanBeModifiedForCreditDays { get; set; }
        public bool TransformationMaterialMerma { get; set; }
        public bool StampedPaymentComplement { get; set; }
        public bool StampInvoice { get; set; }

        public bool UnifiedPickingList { get; set; }
        public bool SellerCenter { get; set; }
        public bool CostCenter { get; set; }
        public bool DI_Label { get; set; }
        public bool AutoPick { get; set; }
        public bool Branch { get; set; }
        public bool PPReceptionOC { get; set; }
        public decimal? ExpirationTime { get; set; }
        public bool Mayoreo { get; set; }

        public bool ChangePasswordsFromTimeToTime { get; set; }
        public int? NumberOfDaysToChangePassword { get; set; }
        public DateTime? LastPasswordUpdateDate { get; set; } //Next update
        public CfdiVersion CurrentCfdiVersion { get; set; }
        public PacTimbrado CurrentPAC { get; set; }

        public bool AutomaticInvoice { get; set; }
        public bool InventoryExitByManualInvoice { get; set; }
        public int? ManualInvoiceBankId_FK { get; set; }
        public bool LeyendInformationSuaje { get; set; }

        public bool ConsignmentPurchases { get; set; }

        #region LABONITA
        public bool IsManifiesto { get; set; }
        public decimal? BoxWt { get; set; }//parametro
        public decimal? PalletWt { get; set; }//pametro
          
        #endregion

        public bool AutogenerateFolio_Article { get; set; }
        public int? FolioArticle { get; set; }
        public bool EncodedCodeCustomer { get; set; }
        public bool OV_Authorization { get; set; }
        public bool OC_Authorization { get; set; }
        public bool PP_ProviderAccount { get; set; }
        public bool BK_ProviderOCAdvance { get; set; }
        public decimal BoxCutDepositMax { get; set; }
        public bool Credit { get; set; }
        public bool MassTransferSend { get; set; }
        public Languages DefaultLanguaje { get; set; }
        public int POSType { get; set; }
        public int TMA_AceptAll_MinQty { get; set; }

        public bool OVWhitServices { get; set; }
        public bool HandlesScanningAtReception { get; set; }
        public bool RequiredBoxesAtRecepcion { get; set; }
        public int ReceptionWithSurplusesPercentage { get; set; }
        public bool HandlesScanningAtPickingList { get; set; }
        public int PickingListWithSurplusesPercentage { get; set; }
        public string DateFormatt { get; set; }

        public int? IndexPO_M { get; set; }
        public string IndexPO_StatusId { get; set; }
        public int? IndexSA_M { get; set; }
        public string IndexSA_StatusId { get; set; }
        public bool InvRetencionLocal { get; set; }

        public bool IsSeriesPresentationByList { get; set; }
        public bool OversellingWarning { get; set; }
        public int? InvoiceDecimales { get; set; }
        public bool PPInvoiceGroupClassifier { get; set; }
        public bool PickingListTakesInventory { get; set; }
        public bool WarehouseInvoiceService { get; set; }
        public int? DecimalPrecision { get; set; }
        public bool SOItemDuplicate { get; set; }

        public virtual Company Company { get; set; }
        public virtual Bank Bank { get; set; }
        public virtual Pol_Diario Pol_Diario { get; set; }
    }
}
