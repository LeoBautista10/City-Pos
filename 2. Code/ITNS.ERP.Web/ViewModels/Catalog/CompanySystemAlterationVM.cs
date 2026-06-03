using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanySystemAlterationVM
    {
        public bool? AutogenerateFolio_Customer { get; set; }
        public int? FolioCustomer { get; set; }
        public bool? AutogenerateFolio_Provider { get; set; }
        public int? FolioProvider { get; set; }
        public bool AutogenerateFolio_Banks { get; set; } 
        public int? FolioBank { get; set; }

        public bool? SaleProject { get; set; }
        public bool? ReceptionWithInvoice { get; set; }
        public bool? InventoryWithShelf { get; set; }
        public bool? MaximumAssortedWarehouseVoucher { get; set; }
        public bool? GeneratePolicies { get; set; }
        public bool? FreePrice { get; set; }
        public bool? InternalOrder { get; set; }
        public bool? AutogenerateSeries { get; set; }
        public int? StartAutogenerateSeries { get; set; }
        public bool? PurchaseOrderExternal { get; set; }
        public string CSVPathFile { get; set; }
        public bool? LotQuantity { get; set; } 

        public bool? ZeroRate { get; set; }
        public bool? ZeroRateDefault { get; set; }
        public bool? RewritingPaymentMethods { get; set; }
        public bool? SingleUseImportRequest { get; set; }
        public bool? CounterSale { get; set; }
        public bool Waymatch { get; set; }
        public decimal Waymatch_Percentage { get; set; }
        public bool? SellerOnlySeesTheirOperations { get; set; }
        public bool? ExpensesPurchaseOrder { get; set; }
        public int? PeriodMonth { get; set; }
        public bool? HistoricGeneral { get; set; }
        public bool? CostFinancing { get; set; }
        public decimal? Percentage_CostFinancing { get; set; }
        public bool? MarineInsurance { get; set; }
        public decimal? Percentage_MarineInsurance { get; set; }
        public bool CreditInsurance { get; set; }
        public decimal? Percentage_CreditInsurance { get; set; }

        public bool ProfitSplitAdjustment { get; set; }
        public decimal? Persentage_ProfitSplitAdjustment { get; set; }

        public bool CXP_Autorization { get; set; }
        public bool Logistic { get; set; }
        public bool ImmediateTaxCancellation { get; set; }
        public bool ProductionConnectionWithSomeAPI { get; set; }
        public bool OrderReferencePO { get; set; }
        public bool ExitNote { get; set; }
        public bool DoesInvoicingHandleDiscount { get; set; }
        public bool SummaryInvoice_ItemizedInvoice { get; set; }
        public bool StartDateCanBeModifiedForCreditDays { get; set; }
        public bool TransformationMaterialMerma { get; set; }
        public bool StampedPaymentComplement { get; set; }
        public bool UnifiedPickingList { get; set; }
        public bool SellerCenter { get; set; }
        public bool CostCenter { get; set; }
        public bool DI_Label { get; set; }

        public bool ChangePasswordsFromTimeToTime { get; set; }
        public int? NumberOfDaysToChangePassword { get; set; }
        public DateTime? LastPasswordUpdateDate { get; set; }
        public Model.System.enums.CfdiVersion CurrentCfdiVersion { get; set; }
        public bool AutomaticInvoice { get; set; }
        public Model.System.enums.PacTimbrado CurrentPAC { get; set; }
        public bool AutoPick { get; set; }
        public bool PPReceptionOC { get; set; }
        public bool Branch { get; set; }
        public decimal? ExpirationTime { get; set; }
        public bool InventoryExitByManualInvoice { get; set; }
        public int? ManualInvoiceBankId { get; set; }
        public bool LeyendInformationSuaje { get; set; }
        public bool Mayoreo { get; set; }
        public decimal? BoxWt { get; set; }
        public decimal? PalletWt { get; set; }
        public bool IsManifiesto { get; set; }
        public bool ConsignmentPurchases { get; set; }

        public bool? AutogenerateFolio_Article { get; set; }
        public int? FolioArticle { get; set; }
        public bool EncodedCodeCustomer { get; set; }
        public bool OV_Authorization { get; set; }
        public bool PP_ProviderAccount { get; set; }
        public bool BK_ProviderOCAdvance { get; set; }
        public decimal BoxCutDepositMax { get; set; }
        public bool Credit { get; set; }
        public bool OC_Authorization { get; set; }
        public Languages DefaultLanguage { get; set; }
        public bool StampInvoice { get; set; }
        public bool MassTransferSend { get; set; }
        public string DateFormatt { get; set; }
        public int POSType { get; set; }
        public int TMA_AceptAll_MinQty { get; set; }
        public bool HandlesScanningAtReception { get; set; }
        public bool RequiredBoxesAtRecepcion { get; set; }
        public bool OVWhitServices { get; set; }
        public int ReceptionWithSurplusesPercentage { get; set; }
        public bool HandlesScanningAtPickingList { get; set; }

        public int? IndexPO_M { get; set; }
        public string IndexPO_StatusId { get; set; }
        public List<int> ListIndexPO_StatusId { get; set; }
        public int? IndexSA_M { get; set; }
        public string IndexSA_StatusId { get; set; }
        public List<int> ListIndexSA_StatusId { get; set; }
        public bool InvRetencionLocal { get; set; }
        public bool IsSeriesPresentationByList { get; set; }
        public int PickingListWithSurplusesPercentage { get; set; }
        public bool OversellingWarning { get; set; }
        public int? InvoiceDecimales { get; set; } 
        public bool PoliciesDiario { get; set; }
        public int? Pol_diarioId { get; set; }
        public bool PPInvoiceGroupClassifier { get; set; }
        public bool WarehouseInvoiceService { get; set; }
        public bool PickingListTakesInventory { get; set; }
        public int? DecimalPrecision { get; set; }
        public bool SOItemDuplicate { get; set; }
        public CompanySystemAlterationVM(CompanySystemAlteration p)
        {
            this.InvRetencionLocal = p.InvRetencionLocal;
            this.IndexPO_M = p.IndexPO_M;
            this.IndexPO_StatusId = p.IndexPO_StatusId;
            this.ListIndexPO_StatusId = new List<int>();
            if (p.IndexPO_StatusId != null && p.IndexPO_StatusId != "")
                this.ListIndexPO_StatusId = JsonConvert.DeserializeObject<List<int>>(p.IndexPO_StatusId);

            this.IndexSA_M = p.IndexSA_M;
            this.IndexSA_StatusId = p.IndexSA_StatusId;
            this.ListIndexPO_StatusId = new List<int>();
            if (p.IndexSA_StatusId != null && p.IndexSA_StatusId != "")
                this.ListIndexSA_StatusId = JsonConvert.DeserializeObject<List<int>>(p.IndexSA_StatusId);

            this.POSType = p.POSType;
            this.MassTransferSend = p.MassTransferSend;
            this.AutoPick = p.AutoPick;
            this.PPReceptionOC = p.PPReceptionOC;
            this.Branch = p.Branch;
            this.ExpirationTime = p.ExpirationTime;
            this.DI_Label = p.DI_Label;
            this.AutogenerateFolio_Customer = p.AutogenerateFolio_Customer;
            this.FolioCustomer = p.FolioCustomer;
            this.AutogenerateFolio_Provider = p.AutogenerateFolio_Provider;
            this.FolioProvider = p.FolioProvider;
            this.AutogenerateFolio_Banks = p.AutogenerateFolio_Banks;
            this.FolioBank = p.FolioBank;
            this.Mayoreo = p.Mayoreo;
            this.SaleProject = p.SaleProject;
            this.ReceptionWithInvoice = p.ReceptionWithInvoice;
            this.InventoryWithShelf = p.InventoryWithShelf;
            this.MaximumAssortedWarehouseVoucher = p.MaximumAssortedWarehouseVoucher;
            this.GeneratePolicies = p.GeneratePolicies;
            this.PoliciesDiario = p.PoliciesDiario;
            this.Pol_diarioId = p.Pol_diarioId_FK;
            this.FreePrice = p.FreePrice;
            this.InternalOrder = p.InternalOrder;
            this.AutogenerateSeries = p.AutogenerateSeries;
            this.StartAutogenerateSeries = p.StartAutogenerateSeries;
            this.PurchaseOrderExternal = p.PurchaseOrderExternal;
            this.LotQuantity = p.LotQuantity;
            this.ZeroRate = p.ZeroRate;
            this.ZeroRateDefault = p.ZeroRateDefault;
            this.RewritingPaymentMethods = p.RewritingPaymentMethods;
            this.CSVPathFile = p.CSVPathFile;
            this.SingleUseImportRequest = p.SingleUseImportRequest;
            this.CounterSale = p.CounterSale;
            this.Waymatch = p.Waymatch;
            this.Waymatch_Percentage = p.Waymatch_Percentage;
            this.SellerOnlySeesTheirOperations = p.SellerOnlySeesTheirOperations;
            this.ExpensesPurchaseOrder = p.ExpensesPurchaseOrder;
            this.PeriodMonth = p.PeriodMonth;
            this.HistoricGeneral = p.HistoricGeneral;
            this.CostFinancing = p.CostFinancing;
            this.Percentage_CostFinancing = p.Percentage_CostFinancing;
            this.MarineInsurance = p.MarineInsurance;
            this.Percentage_MarineInsurance = p.Percentage_MarineInsurance;
            this.CreditInsurance = p.CreditInsurance;
            this.Percentage_CreditInsurance = p.Percentage_CreditInsurance;
            this.ProfitSplitAdjustment = p.ProfitSplitAdjustment;
            this.Persentage_ProfitSplitAdjustment = p.Persentage_ProfitSplitAdjustment;

            this.CXP_Autorization = p.CXP_Autorization;
            this.Logistic = p.Logistic;
            this.ImmediateTaxCancellation = p.ImmediateTaxCancellation;
            this.ProductionConnectionWithSomeAPI = p.ProductionConnectionWithSomeAPI;
            this.OrderReferencePO = p.OrderReferencePO;
            this.ExitNote = p.ExitNote;
            this.DoesInvoicingHandleDiscount = p.DoesInvoicingHandleDiscount;
            this.SummaryInvoice_ItemizedInvoice = p.SummaryInvoice_ItemizedInvoice;
            this.StartDateCanBeModifiedForCreditDays = p.StartDateCanBeModifiedForCreditDays;
            this.TransformationMaterialMerma = p.TransformationMaterialMerma;
            this.StampedPaymentComplement = p.StampedPaymentComplement;
            this.UnifiedPickingList = p.UnifiedPickingList;
            this.SellerCenter = p.SellerCenter;
            this.ChangePasswordsFromTimeToTime = p.ChangePasswordsFromTimeToTime;
            this.NumberOfDaysToChangePassword = p.NumberOfDaysToChangePassword;
            this.LastPasswordUpdateDate = p.LastPasswordUpdateDate;
            this.CostCenter = p.CostCenter;
            this.CurrentCfdiVersion = p.CurrentCfdiVersion;
            this.AutomaticInvoice = p.AutomaticInvoice;
            this.CurrentPAC = p.CurrentPAC;
            this.AutoPick = p.AutoPick;
            this.PPReceptionOC = p.PPReceptionOC;
            this.Branch = p.Branch;
            this.ExpirationTime = p.ExpirationTime;
            this.LeyendInformationSuaje = p.LeyendInformationSuaje;
            this.InventoryExitByManualInvoice = p.InventoryExitByManualInvoice;
            this.ManualInvoiceBankId = p.ManualInvoiceBankId_FK;
            this.BoxWt = p.BoxWt;
            this.PalletWt = p.PalletWt;
            this.IsManifiesto = p.IsManifiesto;
            this.ConsignmentPurchases = p.ConsignmentPurchases;

            this.AutogenerateFolio_Article = p.AutogenerateFolio_Article;
            this.FolioArticle = p.FolioArticle;
            this.EncodedCodeCustomer = p.EncodedCodeCustomer;
            this.OV_Authorization = p.OV_Authorization;
            this.OC_Authorization = p.OC_Authorization;
            this.PP_ProviderAccount = p.PP_ProviderAccount;
            this.BK_ProviderOCAdvance = p.BK_ProviderOCAdvance;
            this.BoxCutDepositMax = p.BoxCutDepositMax;
            this.Credit = p.Credit;
            this.DefaultLanguage = p.DefaultLanguaje;
            this.StampInvoice = p.StampInvoice;
            this.DateFormatt = p.DateFormatt;
            this.TMA_AceptAll_MinQty = p.TMA_AceptAll_MinQty;
            this.HandlesScanningAtReception = p.HandlesScanningAtReception;
            this.RequiredBoxesAtRecepcion = p.RequiredBoxesAtRecepcion;
            this.OVWhitServices = p.OVWhitServices;
            this.HandlesScanningAtPickingList = p.HandlesScanningAtPickingList;
            this.ReceptionWithSurplusesPercentage = p.ReceptionWithSurplusesPercentage;
            this.PickingListWithSurplusesPercentage = p.PickingListWithSurplusesPercentage;
            this.IsSeriesPresentationByList = p.IsSeriesPresentationByList;
            this.OversellingWarning = p.OversellingWarning;
            this.InvoiceDecimales = p.InvoiceDecimales;
            this.PickingListTakesInventory = p.PickingListTakesInventory;
            this.PPInvoiceGroupClassifier = p.PPInvoiceGroupClassifier;
            this.WarehouseInvoiceService = p.WarehouseInvoiceService;
            this.DecimalPrecision = p.DecimalPrecision;
            this.SOItemDuplicate = p.SOItemDuplicate;
        }

        public CompanySystemAlterationVM()
        {
            OVWhitServices = false;
            AutogenerateFolio_Customer = true;
            FolioCustomer = 1000;
            AutogenerateFolio_Provider = true;
            FolioProvider = 1000;
            this.AutogenerateFolio_Banks = true;
            this.FolioBank = 1000;
            SaleProject = false;
            ReceptionWithInvoice = true;
            InventoryWithShelf = false;
            MaximumAssortedWarehouseVoucher = true;
            GeneratePolicies = false;
            PoliciesDiario = false;
            FreePrice = true;
            InternalOrder = false;
            AutogenerateSeries = false;
            PurchaseOrderExternal = false;
            LotQuantity = false;

            ZeroRate = false;
            RewritingPaymentMethods = true;
            SingleUseImportRequest = false;
            CounterSale = false;
            Waymatch = false;
            Waymatch_Percentage = 1;
            SellerOnlySeesTheirOperations = true;
            ExpensesPurchaseOrder = false;
            PeriodMonth = 1;
            HistoricGeneral = false;
            CostFinancing = false;
            MarineInsurance = false;
            CreditInsurance = false;
            CXP_Autorization = false;
            Logistic = false;
            ImmediateTaxCancellation = true;
            ProductionConnectionWithSomeAPI = false;
            OrderReferencePO = false;
            ExitNote = false;
            this.DoesInvoicingHandleDiscount = false;
            this.SummaryInvoice_ItemizedInvoice = false;
            this.StartDateCanBeModifiedForCreditDays = false;
            this.TransformationMaterialMerma = false;
            this.StampedPaymentComplement = true;
            this.UnifiedPickingList = false;
            this.SellerCenter = false;
            this.ChangePasswordsFromTimeToTime = false;
            this.AutomaticInvoice = false;
            ExpirationTime = 0;
            AutoPick = false;
            PPReceptionOC = false;
            Mayoreo = false;
            this.InventoryExitByManualInvoice = false;
            this.ConsignmentPurchases = false;
            POSType = 0;
            AutogenerateFolio_Article = true;
            FolioArticle = 1000;
            this.BoxCutDepositMax = 0;
            this.EncodedCodeCustomer = false;
            this.OV_Authorization = false;
            this.OC_Authorization = false;
            DefaultLanguage = Languages.esp_mx;
            this.StampInvoice = true;
            this.TMA_AceptAll_MinQty = 50;
            this.ReceptionWithSurplusesPercentage = 0;
            this.HandlesScanningAtPickingList = false;
            this.PickingListWithSurplusesPercentage = 0;
            this.OversellingWarning = false;
            this.SOItemDuplicate = false;
        }
    }
}