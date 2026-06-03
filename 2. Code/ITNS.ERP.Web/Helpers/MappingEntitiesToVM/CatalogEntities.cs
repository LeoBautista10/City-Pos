using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Model.Catalog.Credit;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.CartaPorte;
using ITNS.ERP.Web.ViewModels.Catalog.Credit;
using ITNS.ERP.Web.ViewModels.Catalog.Customer;
using ITNS.ERP.Web.ViewModels.Catalog.Insaurce;
using ITNS.ERP.Web.ViewModels.Catalog.POS;
using ITNS.ERP.Web.ViewModels.Catalog.PriceLists;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using ITNS.ERP.Web.ViewModels.Catalog.Services;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using ITNS.ERP.Web.ViewModels.Service;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class CatalogEntities
    {

        public static void SetData(this PolicyTemplate m, PolicyTemplateVM vm, int CompanyId, int UserID, bool Create)
        {

            m.Id = vm.Id;
            m.Code = vm.Code;
            m.Name = vm.Name;
            m.Cat_CompanyId_FK = CompanyId;
            m.Ammount = 0;
            m.IsRecurrent = vm.IsRecurrent;
            m.PaymentApplicationDay = 0;

            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }

            ICollection<PolicyItemTemplate> items = new List<PolicyItemTemplate>();
            if (vm.PolicyItems.Any())
            {
                foreach (var item in vm.PolicyItems)
                {
                    PolicyItemTemplate PolicyItemTemplate = new PolicyItemTemplate();
                    PolicyItemTemplate.Cat_AccountId_FK = item.Cat_AccountId_FK;
                    PolicyItemTemplate.Percent = item.Percent;
                    PolicyItemTemplate.Pol_PolicyTemplateId_FK = m.Id;
                    PolicyItemTemplate.Type = item.Type;
                    PolicyItemTemplate.Created_Date = DateTime.Now;
                    PolicyItemTemplate.Created_User = UserID;
                    items.Add(PolicyItemTemplate);
                }
            }
            m.PolicyItemTemplate = items;
        }

        public static void SetData(this Machine m, MachineVM vm, int Company, int UserID, bool Create)
        {
            m.Active = vm.Active;
            m.Code = vm.Code;
            m.Description = vm.Description;
            m.Name = vm.Name;
            m.HourDefault = vm.HourDefault;
            m.Cat_CompanyId_FK = Company;
            m.Cat_LocationId_FK = vm.Cat_LocationId_FK;
            m.Cat_ProcessId_FK = vm.Cat_ProcessId_FK;

            if (Create)
            {

                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this Process m, ProcessVM vm, int Company, int UserID, bool Create)
        {
            m.Active = vm.Active;
            m.Code = vm.Code;
            m.Description = vm.Description;
            m.Name = vm.Name;
            m.Cat_CompanyId_FK = Company;

            if (Create)
            {

                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this PolicyType m, PolicyTypeVM vm, int UserID, bool Create)
        {
            m.Active = vm.Active;
            m.Code = vm.Code;
            m.Description = vm.Description;
            m.Name = vm.Name;

            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCurrency(this Currency c, CurrencyVM cVM, int UserID, bool Create)
        {
            c.Code = cVM.Code;
            c.Name = cVM.Name;
            c.Active = cVM.Active;
            c.ExchangeRate = cVM.ExchangeRate.Value;

            if (Create)
            {

                c.Created_User = UserID;
                c.Created_Date = DateTime.Now;
            }
            else
            {
                c.Modified_User = UserID;
                c.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCompany(this Company c, CompanyVM vm, int UserId, bool New)
        {
            c.Code = vm.Code;
            c.Prefix = vm.Prefix;
            c.Name = vm.Name;
            c.Description = vm.Description;
            //c.Direction = vm.Direction;
            c.RFC = vm.RFC;
            c.LegalName = vm.LegalName;
            //c.Contact_Name = vm.Contact_Name;
            c.PhoneNumber = vm.Phone;
            c.FolioImmex = vm.FolioImmex;
            c.Active = vm.Active;
            c.PasswordSAT = vm.PasswordSAT;
            c.UserNamePac = vm.UserNamePac;
            c.UserPasswordPac = vm.UserPasswordPac;
            c.Ticket_Key = vm.Ticket_KEY;
            c.Compaqi_Key = vm.Company_KEY;
            c.SAT_TaxRegimeId_FK = vm.SAT_TaxRegimeId;
            #region Address

            c.Cat_CityId_FK = vm.CityId.Value;
            c.Street = vm.Street;
            c.OutdoorNumber = vm.OutdoorNumber;
            c.InteriorNumber = vm.InteriorNumber;
            c.ReferenceStreet = vm.ReferenceStreet;
            c.Colony = vm.Colony;
            c.PostalCode = vm.PostalCode;
            c.PhoneNumber = vm.PhoneNumber;

            #endregion

            #region StartFolio
            CompanyStartFolio StartFolio = new CompanyStartFolio();

            if (c.CompanyStartFolio != null)
                StartFolio = c.CompanyStartFolio;

            if (New)
            {
                StartFolio.Created_User = UserId;
                StartFolio.Created_Date = DateTime.Now;
            }
            else
            {
                StartFolio.Modified_User = UserId;
                StartFolio.Modified_Date = DateTime.Now;
            }

            StartFolio.Requisition = vm.StartFolio.Requisition.Value;
            StartFolio.PrefixRequisition = vm.StartFolio.PrefixRequisition;
            StartFolio.Quotation = vm.StartFolio.Quotation.Value;
            StartFolio.PrefixQuotation = vm.StartFolio.PrefixQuotation;
            StartFolio.DirectQuotation = vm.StartFolio.DirectQuotation.Value;
            StartFolio.PrefixDirectQuotation = vm.StartFolio.PrefixDirectQuotation;
            StartFolio.PurchaseOrder = vm.StartFolio.PurchaseOrder.Value;
            StartFolio.PrefixPurchaseOrder = vm.StartFolio.PrefixPurchaseOrder;
            StartFolio.Sale = vm.StartFolio.Sale.Value;
            StartFolio.PrefixSale = vm.StartFolio.PrefixSale;
            StartFolio.PickingList = vm.StartFolio.PickingList.Value;
            StartFolio.PrefixPickingList = vm.StartFolio.PrefixPickingList;
            StartFolio.Reception = vm.StartFolio.Reception.Value;
            StartFolio.PrefixReception = vm.StartFolio.PrefixReception;
            StartFolio.Invoice = vm.StartFolio.Invoice.Value;
            StartFolio.PrefixInvoice = vm.StartFolio.PrefixInvoice;
            StartFolio.Adjust = vm.StartFolio.Adjust.Value;
            StartFolio.PrefixAdjust = vm.StartFolio.PrefixAdjust;
            StartFolio.BankTran = vm.StartFolio.BankTran.Value;
            StartFolio.PrefixBankTran = vm.StartFolio.PrefixBankTran;
            StartFolio.TransferWarehouse = vm.StartFolio.TransferWarehouse.Value;
            StartFolio.PrefixTransferWarehouse = vm.StartFolio.PrefixTransferWarehouse;
            StartFolio.Planning = vm.StartFolio.Planning.Value;
            StartFolio.PrefixPlanning = vm.StartFolio.PrefixPlanning;
            StartFolio.DocumentWarehouse = vm.StartFolio.DocumentWarehouse.Value;
            StartFolio.PrefixDocumentWarehouse = vm.StartFolio.PrefixDocumentWarehouse;
            StartFolio.CreditNote = vm.StartFolio.CreditNote.Value;
            StartFolio.PrefixCreditNote = vm.StartFolio.PrefixCreditNote;
            StartFolio.ReturnDocumentWarehouse = vm.StartFolio.ReturnDocumentWarehouse.Value;
            StartFolio.PrefixReturnDocumentWarehouse = vm.StartFolio.PrefixReturnDocumentWarehouse;
            StartFolio.FinishedProduct = vm.StartFolio.FinishedProduct.Value;
            StartFolio.PrefixFinishedProduct = vm.StartFolio.PrefixFinishedProduct;
            StartFolio.ConvertMP = vm.StartFolio.ConvertMP.Value;
            StartFolio.PrefixConvertMP = vm.StartFolio.PrefixConvertMP;
            StartFolio.Maintenance = vm.StartFolio.Maintenance.Value;
            StartFolio.PrefixMaintenance = vm.StartFolio.PrefixMaintenance;
            StartFolio.ReturnCreditNote = vm.StartFolio.ReturnCreditNote.Value;
            StartFolio.PrefixReturnCreditNote = vm.StartFolio.PrefixReturnCreditNote;
            StartFolio.MassTransfer = vm.StartFolio.MassTransfer.Value;
            StartFolio.PrefixMassTransfer = vm.StartFolio.PrefixMassTransfer;
            StartFolio.PrefixINCPO = vm.StartFolio.PrefixINCPO;
            StartFolio.Contract = vm.StartFolio.Contract;
            StartFolio.PrefixContract = vm.StartFolio.PrefixContract;
            StartFolio.HelpDesk = vm.StartFolio.HelpDesk;
            StartFolio.PrefixHelpDesk = vm.StartFolio.PrefixHelpDesk;
            StartFolio.HelpDeskAppoiment = vm.StartFolio.HelpDeskAppoiment;
            StartFolio.PrefixHelpDeskAppoiment = vm.StartFolio.PrefixHelpDeskAppoiment;
            StartFolio.PrefixInvoiceTraslate = vm.StartFolio.PrefixInvoiceTraslate;
            StartFolio.PettyCashRequests = vm.StartFolio.PettyCashRequests.Value;
            StartFolio.PrefixPettyCashRequests = vm.StartFolio.PrefixPettyCashRequests;
            StartFolio.PerDiemFormat = vm.StartFolio.PerDiemFormat;
            StartFolio.PrefixPerDiemFormat = vm.StartFolio.PrefixPerDiemFormat;
            StartFolio.Voucher = vm.StartFolio.Voucher;
            StartFolio.PrefixVoucher = vm.StartFolio.PrefixVoucher;
            c.CompanyStartFolio = StartFolio;


            #endregion

            #region System Alteration

            CompanySystemAlteration SystemAlteration = new CompanySystemAlteration();
            if (c.CompanySystemAlteration != null)
                SystemAlteration = c.CompanySystemAlteration;

            if (New)
            {
                SystemAlteration.AutogenerateFolio_Customer = vm.SystemAlteration.AutogenerateFolio_Customer.Value;
                SystemAlteration.FolioCustomer = vm.SystemAlteration.FolioCustomer;
                SystemAlteration.AutogenerateFolio_Provider = vm.SystemAlteration.AutogenerateFolio_Provider.Value;
                SystemAlteration.FolioProvider = vm.SystemAlteration.FolioProvider;
                SystemAlteration.AutogenerateSeries = vm.SystemAlteration.AutogenerateSeries.Value;
               


                if (vm.SystemAlteration.AutogenerateSeries == true)
                    SystemAlteration.StartAutogenerateSeries = vm.SystemAlteration.StartAutogenerateSeries.Value;

                SystemAlteration.Created_User = UserId;
                SystemAlteration.Created_Date = DateTime.Now;
            }
            else
            {
                SystemAlteration.Modified_User = UserId;
                SystemAlteration.Modified_Date = DateTime.Now;
            }
            SystemAlteration.AutogenerateFolio_Article = vm.SystemAlteration.AutogenerateFolio_Article.Value;
            SystemAlteration.FolioArticle = vm.SystemAlteration.FolioArticle;
            SystemAlteration.SaleProject = vm.SystemAlteration.SaleProject.Value;
            SystemAlteration.ReceptionWithInvoice = vm.SystemAlteration.ReceptionWithInvoice.Value;
            SystemAlteration.InventoryWithShelf = vm.SystemAlteration.InventoryWithShelf.Value;
            SystemAlteration.MaximumAssortedWarehouseVoucher = vm.SystemAlteration.MaximumAssortedWarehouseVoucher.Value;
            SystemAlteration.GeneratePolicies = vm.SystemAlteration.GeneratePolicies.Value;
            SystemAlteration.PoliciesDiario = vm.SystemAlteration.PoliciesDiario;
            SystemAlteration.Pol_diarioId_FK = vm.SystemAlteration.Pol_diarioId;
            SystemAlteration.FreePrice = vm.SystemAlteration.FreePrice.Value;
            SystemAlteration.InternalOrder = vm.SystemAlteration.InternalOrder.Value;
            SystemAlteration.PurchaseOrderExternal = vm.SystemAlteration.PurchaseOrderExternal.Value;
            SystemAlteration.CSVPathFile = vm.SystemAlteration.CSVPathFile;
            SystemAlteration.SingleUseImportRequest = vm.SystemAlteration.SingleUseImportRequest.Value;
            SystemAlteration.LotQuantity = vm.SystemAlteration.LotQuantity.Value;
            SystemAlteration.ZeroRate = vm.SystemAlteration.ZeroRate.Value;
            SystemAlteration.ZeroRateDefault = vm.SystemAlteration.ZeroRateDefault==null?false: vm.SystemAlteration.ZeroRateDefault.Value;
            SystemAlteration.RewritingPaymentMethods = vm.SystemAlteration.RewritingPaymentMethods.Value;
            SystemAlteration.CounterSale = vm.SystemAlteration.CounterSale.Value;
            SystemAlteration.Waymatch = vm.SystemAlteration.Waymatch;
            SystemAlteration.Waymatch_Percentage = vm.SystemAlteration.Waymatch_Percentage;
            SystemAlteration.SellerOnlySeesTheirOperations = vm.SystemAlteration.SellerOnlySeesTheirOperations.Value;
            SystemAlteration.ExpensesPurchaseOrder = vm.SystemAlteration.ExpensesPurchaseOrder.Value;
            SystemAlteration.PeriodMonth = vm.SystemAlteration.PeriodMonth == null ? 1 : vm.SystemAlteration.PeriodMonth.Value;
            SystemAlteration.HistoricGeneral = vm.SystemAlteration.HistoricGeneral.Value;
            SystemAlteration.CostFinancing = vm.SystemAlteration.CostFinancing.Value;//nuevos
            SystemAlteration.Percentage_CostFinancing = vm.SystemAlteration.Percentage_CostFinancing;
            SystemAlteration.MarineInsurance = vm.SystemAlteration.MarineInsurance.Value;
            SystemAlteration.Percentage_MarineInsurance = vm.SystemAlteration.Percentage_MarineInsurance;
            SystemAlteration.CreditInsurance = vm.SystemAlteration.CreditInsurance;
            SystemAlteration.Logistic = vm.SystemAlteration.Logistic;
            SystemAlteration.Percentage_CreditInsurance = vm.SystemAlteration.Percentage_CreditInsurance;
            SystemAlteration.Mayoreo = vm.SystemAlteration.Mayoreo;

            SystemAlteration.ProfitSplitAdjustment = vm.SystemAlteration.ProfitSplitAdjustment;
            SystemAlteration.Persentage_ProfitSplitAdjustment = vm.SystemAlteration.Persentage_ProfitSplitAdjustment;

            SystemAlteration.CXP_Autorization = vm.SystemAlteration.CXP_Autorization;
            SystemAlteration.ImmediateTaxCancellation = vm.SystemAlteration.ImmediateTaxCancellation;
            SystemAlteration.ProductionConnectionWithSomeAPI = vm.SystemAlteration.ProductionConnectionWithSomeAPI;
            SystemAlteration.OrderReferencePO = vm.SystemAlteration.OrderReferencePO;
            SystemAlteration.ExitNote = vm.SystemAlteration.ExitNote;
            SystemAlteration.DoesInvoicingHandleDiscount = vm.SystemAlteration.DoesInvoicingHandleDiscount;
            SystemAlteration.SummaryInvoice_ItemizedInvoice = vm.SystemAlteration.SummaryInvoice_ItemizedInvoice;
            SystemAlteration.StartDateCanBeModifiedForCreditDays = vm.SystemAlteration.StartDateCanBeModifiedForCreditDays;
            SystemAlteration.TransformationMaterialMerma = vm.SystemAlteration.TransformationMaterialMerma;
            SystemAlteration.StampedPaymentComplement = vm.SystemAlteration.StampedPaymentComplement;
            SystemAlteration.UnifiedPickingList = vm.SystemAlteration.UnifiedPickingList;
            SystemAlteration.SellerCenter = vm.SystemAlteration.SellerCenter;
            SystemAlteration.ChangePasswordsFromTimeToTime = vm.SystemAlteration.ChangePasswordsFromTimeToTime;
            SystemAlteration.NumberOfDaysToChangePassword = vm.SystemAlteration.NumberOfDaysToChangePassword;
            SystemAlteration.CostCenter = vm.SystemAlteration.CostCenter;
            SystemAlteration.CurrentCfdiVersion = vm.SystemAlteration.CurrentCfdiVersion;
            SystemAlteration.DI_Label = vm.SystemAlteration.DI_Label;
            SystemAlteration.AutomaticInvoice = vm.SystemAlteration.AutomaticInvoice;
            SystemAlteration.CurrentPAC = vm.SystemAlteration.CurrentPAC;
            SystemAlteration.AutoPick = vm.SystemAlteration.AutoPick;
            SystemAlteration.PPReceptionOC = vm.SystemAlteration.PPReceptionOC;
            SystemAlteration.Branch = vm.SystemAlteration.Branch;
            SystemAlteration.ExpirationTime = vm.SystemAlteration.ExpirationTime;
            SystemAlteration.AutogenerateFolio_Banks = vm.SystemAlteration.AutogenerateFolio_Banks;
            SystemAlteration.FolioBank = vm.SystemAlteration.FolioBank;
            SystemAlteration.InventoryExitByManualInvoice = vm.SystemAlteration.InventoryExitByManualInvoice;
            SystemAlteration.ManualInvoiceBankId_FK = vm.SystemAlteration.ManualInvoiceBankId;
            SystemAlteration.LeyendInformationSuaje = vm.SystemAlteration.LeyendInformationSuaje;
            SystemAlteration.BoxWt = vm.SystemAlteration.BoxWt;
            SystemAlteration.PalletWt = vm.SystemAlteration.PalletWt;
            SystemAlteration.IsManifiesto = vm.SystemAlteration.IsManifiesto;
            SystemAlteration.EncodedCodeCustomer = vm.SystemAlteration.EncodedCodeCustomer;
            if (vm.SystemAlteration.InventoryExitByManualInvoice)
                SystemAlteration.ManualInvoiceBankId_FK = vm.SystemAlteration.ManualInvoiceBankId;
            SystemAlteration.ConsignmentPurchases = vm.SystemAlteration.ConsignmentPurchases;
            SystemAlteration.OV_Authorization = vm.SystemAlteration.OV_Authorization;
            SystemAlteration.PP_ProviderAccount = vm.SystemAlteration.PP_ProviderAccount;
            SystemAlteration.BK_ProviderOCAdvance = vm.SystemAlteration.BK_ProviderOCAdvance;
            SystemAlteration.BoxCutDepositMax = vm.SystemAlteration.BoxCutDepositMax;
            SystemAlteration.Credit = vm.SystemAlteration.Credit;
            SystemAlteration.OC_Authorization = vm.SystemAlteration.OC_Authorization;
            SystemAlteration.DefaultLanguaje = vm.SystemAlteration.DefaultLanguage;
            SystemAlteration.StampInvoice = vm.SystemAlteration.StampInvoice;
            SystemAlteration.MassTransferSend = vm.SystemAlteration.MassTransferSend;
            
            SystemAlteration.DateFormatt = vm.SystemAlteration.DateFormatt;
            SystemAlteration.POSType = vm.SystemAlteration.POSType;
            SystemAlteration.TMA_AceptAll_MinQty = vm.SystemAlteration.TMA_AceptAll_MinQty;
            SystemAlteration.HandlesScanningAtReception = vm.SystemAlteration.HandlesScanningAtReception;
            SystemAlteration.RequiredBoxesAtRecepcion = vm.SystemAlteration.RequiredBoxesAtRecepcion;
            SystemAlteration.HandlesScanningAtPickingList = vm.SystemAlteration.HandlesScanningAtPickingList;
            SystemAlteration.ReceptionWithSurplusesPercentage = vm.SystemAlteration.ReceptionWithSurplusesPercentage;
            SystemAlteration.OVWhitServices = vm.SystemAlteration.OVWhitServices;
            SystemAlteration.IndexPO_M = vm.SystemAlteration.IndexPO_M;
            SystemAlteration.IndexPO_StatusId = JsonConvert.SerializeObject(vm.SystemAlteration.ListIndexPO_StatusId);
            SystemAlteration.IndexSA_M = vm.SystemAlteration.IndexSA_M;
            SystemAlteration.IndexSA_StatusId = JsonConvert.SerializeObject(vm.SystemAlteration.ListIndexSA_StatusId);
            SystemAlteration.InvRetencionLocal = vm.SystemAlteration.InvRetencionLocal;
            SystemAlteration.IsSeriesPresentationByList = vm.SystemAlteration.IsSeriesPresentationByList;
            SystemAlteration.PickingListWithSurplusesPercentage = vm.SystemAlteration.PickingListWithSurplusesPercentage;
            SystemAlteration.OversellingWarning = vm.SystemAlteration.OversellingWarning;
            SystemAlteration.InvoiceDecimales = vm.SystemAlteration.InvoiceDecimales;
            SystemAlteration.PPInvoiceGroupClassifier = vm.SystemAlteration.PPInvoiceGroupClassifier;
            SystemAlteration.PickingListTakesInventory = vm.SystemAlteration.PickingListTakesInventory;
            SystemAlteration.WarehouseInvoiceService = vm.SystemAlteration.WarehouseInvoiceService;
            SystemAlteration.DecimalPrecision = vm.SystemAlteration.DecimalPrecision;
            SystemAlteration.SOItemDuplicate = vm.SystemAlteration.SOItemDuplicate;
            c.CompanySystemAlteration = SystemAlteration;
            #endregion

            #region Labels
            if (c.CompanyLabel.Count() != 0)
            {
                c.CompanyLabel.FirstOrDefault().ArticleLabel1ES = vm.CompanyLabel.ArticleLabel1ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel2ES = vm.CompanyLabel.ArticleLabel2ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel3ES = vm.CompanyLabel.ArticleLabel3ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel4ES = vm.CompanyLabel.ArticleLabel4ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel5ES = vm.CompanyLabel.ArticleLabel5ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel6ES = vm.CompanyLabel.ArticleLabel6ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel7ES = vm.CompanyLabel.ArticleLabel7ES;


                c.CompanyLabel.FirstOrDefault().ArticleLabel1EN = vm.CompanyLabel.ArticleLabel1EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel2EN = vm.CompanyLabel.ArticleLabel2EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel3EN = vm.CompanyLabel.ArticleLabel3EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel4EN = vm.CompanyLabel.ArticleLabel4EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel5EN = vm.CompanyLabel.ArticleLabel5EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel6EN = vm.CompanyLabel.ArticleLabel6EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel7EN = vm.CompanyLabel.ArticleLabel7EN;

                c.CompanyLabel.FirstOrDefault().ArticleLabel8EN = vm.CompanyLabel.ArticleLabel8EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel9EN = vm.CompanyLabel.ArticleLabel9EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel10EN = vm.CompanyLabel.ArticleLabel10EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel11EN = vm.CompanyLabel.ArticleLabel11EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel12EN = vm.CompanyLabel.ArticleLabel12EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel13EN = vm.CompanyLabel.ArticleLabel13EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel14EN = vm.CompanyLabel.ArticleLabel14EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel15EN = vm.CompanyLabel.ArticleLabel15EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel16EN = vm.CompanyLabel.ArticleLabel16EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel17EN = vm.CompanyLabel.ArticleLabel17EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel18EN = vm.CompanyLabel.ArticleLabel18EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel19EN = vm.CompanyLabel.ArticleLabel19EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel20EN = vm.CompanyLabel.ArticleLabel20EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel21EN = vm.CompanyLabel.ArticleLabel21EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel22EN = vm.CompanyLabel.ArticleLabel22EN;
                c.CompanyLabel.FirstOrDefault().ArticleLabel23EN = vm.CompanyLabel.ArticleLabel23EN;

                c.CompanyLabel.FirstOrDefault().ArticleLabel8ES = vm.CompanyLabel.ArticleLabel8ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel9ES = vm.CompanyLabel.ArticleLabel9ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel10ES = vm.CompanyLabel.ArticleLabel10ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel11ES = vm.CompanyLabel.ArticleLabel11ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel12ES = vm.CompanyLabel.ArticleLabel12ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel13ES = vm.CompanyLabel.ArticleLabel13ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel14ES = vm.CompanyLabel.ArticleLabel14ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel15ES = vm.CompanyLabel.ArticleLabel15ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel16ES = vm.CompanyLabel.ArticleLabel16ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel17ES = vm.CompanyLabel.ArticleLabel17ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel18ES = vm.CompanyLabel.ArticleLabel18ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel19ES = vm.CompanyLabel.ArticleLabel19ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel20ES = vm.CompanyLabel.ArticleLabel20ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel21ES = vm.CompanyLabel.ArticleLabel21ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel22ES = vm.CompanyLabel.ArticleLabel22ES;
                c.CompanyLabel.FirstOrDefault().ArticleLabel23ES = vm.CompanyLabel.ArticleLabel23ES;


                c.CompanyLabel.FirstOrDefault().Modified_Date = DateTime.Now;
                c.CompanyLabel.FirstOrDefault().Modified_User = UserId;
            }
            else
            {
                CompanyLabel cl = new CompanyLabel();

                cl.ArticleLabel1ES = vm.CompanyLabel.ArticleLabel1ES;
                cl.ArticleLabel2ES = vm.CompanyLabel.ArticleLabel2ES;
                cl.ArticleLabel3ES = vm.CompanyLabel.ArticleLabel3ES;
                cl.ArticleLabel4ES = vm.CompanyLabel.ArticleLabel4ES;
                cl.ArticleLabel5ES = vm.CompanyLabel.ArticleLabel5ES;
                cl.ArticleLabel6ES = vm.CompanyLabel.ArticleLabel6ES;
                cl.ArticleLabel7ES = vm.CompanyLabel.ArticleLabel7ES;


                cl.ArticleLabel1EN = vm.CompanyLabel.ArticleLabel1EN;
                cl.ArticleLabel2EN = vm.CompanyLabel.ArticleLabel2EN;
                cl.ArticleLabel3EN = vm.CompanyLabel.ArticleLabel3EN;
                cl.ArticleLabel4EN = vm.CompanyLabel.ArticleLabel4EN;
                cl.ArticleLabel5EN = vm.CompanyLabel.ArticleLabel5EN;
                cl.ArticleLabel6EN = vm.CompanyLabel.ArticleLabel6EN;
                cl.ArticleLabel7EN = vm.CompanyLabel.ArticleLabel7EN;
                cl.Created_Date = DateTime.Now;
                cl.Created_User = UserId;

                c.CompanyLabel.Add(cl);
            }
            #endregion

            #region COnfig POS
            if (vm.SystemAlteration.Branch)
            {
                if (c.CompanyConfigPOS == null)
                    c.CompanyConfigPOS = new CompanyConfigPOS();
                c.CompanyConfigPOS.Arq_Postponed = vm.POS.Arq_Postponed ?? 0;
                c.CompanyConfigPOS.Arq_Time1 = vm.POS.Arq_Time1 ?? "";
                c.CompanyConfigPOS.Arq_Time2 = vm.POS.Arq_Time2 ?? "";
                c.CompanyConfigPOS.Arq_Time3 = vm.POS.Arq_Time3 ?? "";
                c.CompanyConfigPOS.BC_Time1 = vm.POS.BC_Time1 ?? "";
                c.CompanyConfigPOS.BC_Time2 = vm.POS.BC_Time2 ?? "";
                c.CompanyConfigPOS.MaximumDaysSwapPayJoy = vm.POS.MaximumDaysSwapPayJoy ?? 0;
                c.CompanyConfigPOS.DownPaymentPercentage = vm.POS.DownPaymentPercentage ?? 0;
                c.CompanyConfigPOS.DaysToPayOffTheDebt = vm.POS.DaysToPayOffTheDebt ?? 0;
                c.CompanyConfigPOS.MassTransferDay = vm.POS.MassTransferDay ?? 0;
                c.CompanyConfigPOS.Created_Date = DateTime.Now;
                c.CompanyConfigPOS.Created_User = UserId;
                c.CompanyConfigPOS.TimePreInventory = vm.POS.TimePreInventory ?? "";
                c.CompanyConfigPOS.InventoryDesviationPercentage = vm.POS.InventoryDesviationPercentage ?? 0;
                c.CompanyConfigPOS.MassTransferSaleDay = vm.POS.MassTransferSaleDay ?? 0;
                c.CompanyConfigPOS.MassTransferRepositionDay = vm.POS.MassTransferRepositionDay ?? 0;
                c.CompanyConfigPOS.MassTransferJsonGroupId = JsonConvert.SerializeObject(vm.POS.MTGroupId);
                c.CompanyConfigPOS.MaximumPaymentAmount_PayJoy = vm.POS.MaximumPaymentAmount_PayJoy ?? 0;
                c.CompanyConfigPOS.MaximumDaysCancel = vm.POS.MaximumDaysCancel ?? 0;
                c.CompanyConfigPOS.MaximumDaysReturn = vm.POS.MaximumDaysReturn ?? 0;
                c.CompanyConfigPOS.MaximumDaysCancelPayjoy = vm.POS.MaximumDaysCancelPayjoy ?? 0;
                c.CompanyConfigPOS.MaximumItemAutoSave = vm.POS.MaximumItemAutoSave ?? 10;
                c.CompanyConfigPOS.IsBranchBlocked = vm.POS.IsBranchBlocked;
                c.CompanyConfigPOS.DayBlocked = vm.POS.DayBlocked;
                c.CompanyConfigPOS.MaximumAdjust_Audit = vm.POS.MaximumAdjust_Audit ?? 0;
                c.CompanyConfigPOS.Label_Sale = vm.POS.Label_Sale;
                c.CompanyConfigPOS.IsPrice_Fijo = vm.POS.IsPrice_Fijo;
                c.CompanyConfigPOS.Label_LeyendTicket = vm.POS.Label_LeyendTicket;
                c.CompanyConfigPOS.MaximumBoxCutVal = vm.POS.MaximumBoxCutVal;
                c.CompanyConfigPOS.MinimBoxCutVal = vm.POS.MinimBoxCutVal;
                c.CompanyConfigPOS.SendCupon_WhatsApp = vm.POS.SendCupon_WhatsApp;
                c.CompanyConfigPOS.SendTicket_WhatsApp = vm.POS.SendTicket_WhatsApp;
                c.CompanyConfigPOS.MaxCouponAmount = vm.POS.MaxCouponAmount;
                c.CompanyConfigPOS.MaxCouponPercentage = vm.POS.MaxCouponPercentage;
                c.CompanyConfigPOS.WHS_WarehouseIdOnline_FK = vm.POS.WHS_WarehouseIdOnline;
                c.CompanyConfigPOS.OnlineOrderOverdueWarningDays = vm.POS.OnlineOrderOverdueWarningDays;
                c.CompanyConfigPOS.ClosingPreinventory = vm.POS.ClosingPreinventory;
                c.CompanyConfigPOS.PercentagePreinventory = vm.POS.PercentagePreinventory;
                c.CompanyConfigPOS.PercentagePreinventory2 = vm.POS.PercentagePreinventory2;
            } 
            #endregion

            #region Colors
            c.HeaderBackGroundColor = vm.HeaderBackGroundColor;
            c.BodyBackgroundColor = vm.BodyBackgroundColor;
            c.OptionsBackGroundColor = vm.OptionsBackGroundColor;
            c.HomeIconForeColor = vm.HomeIconBackColor;
            c.HomeIconSectionBackGroundColor = vm.HomeIconSectionBackGroundColor;
            #endregion

            if (New)
            {
                #region Account

                CompanyConfigAccount NewCompanyConfigAccount = new CompanyConfigAccount()
                {
                    Cat_CompanyId_FK = c.Id
                    ,Position1 = vm.Default.Account_Size_Position_1.Value
                    ,Position2 = vm.Default.Account_Size_Position_2.Value
                    ,Position3 = vm.Default.Account_Size_Position_3.Value
                    ,Position4 = vm.Default.Account_Size_Position_4.Value
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                };
                c.CompanyConfigAccount = NewCompanyConfigAccount;

                #endregion

                #region Company Authorization Range

                CompanyAuthorizationRange NewCompanyAuthorizationRange = new CompanyAuthorizationRange
                {
                    Cat_CompanyId_FK = c.Id
                    ,Start1 = 0
                    ,End1 = 1
                    ,Admin_UserId1_FK = UserId
                    ,Start2 = 2
                    ,End2 = 3
                    ,Admin_UserId2_FK = UserId
                    ,Start3 = 4
                    ,End3 = 5
                    ,Admin_UserId3_FK = UserId
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                };

                c.CompanyAuthorizationRange = NewCompanyAuthorizationRange;

                #endregion

                c.PolicyClass = 1;
                c.InvoicePDF = 1;

                c.Created_User = UserId;
                c.Created_Date = DateTime.Now;
            }
            else
            {
                #region Company Structure

                foreach (var item in c.CompanyStructure)
                {
                    var Item = vm.Item.FirstOrDefault(a => a.CompanyStructureId == item.Id);
                    if (Item != null)
                    {
                        item.Admin_UserId_FK = Item.UserId;
                        item.Active = Item.Active;
                        item.Modified_User = UserId;
                        item.Modified_Date = DateTime.Now;
                    }
                }

                foreach (var item in vm.Item.Where(a => a.CompanyStructureId == 0))
                {
                    c.CompanyStructure.Add(new CompanyStructure()
                    {
                        Cat_CompanyId_FK = c.Id
                        ,Cat_LocationId_FK = item.LocationId
                        ,Cat_DepartmentId_FK = item.DepartmentId
                        ,Admin_UserId_FK = item.UserId
                        ,Active = item.Active
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                }

                #endregion

                #region AuthorizationRange

                CompanyAuthorizationRange AuthorizationRange = new CompanyAuthorizationRange();
                if (c.CompanyAuthorizationRange != null)
                    AuthorizationRange = c.CompanyAuthorizationRange;

                AuthorizationRange.Start1 = vm.AuthorizationRange.Start1.Value;
                AuthorizationRange.End1 = vm.AuthorizationRange.End1.Value;
                AuthorizationRange.Admin_UserId1_FK = vm.AuthorizationRange.UserId1.Value;

                AuthorizationRange.Start2 = vm.AuthorizationRange.Start2.Value;
                AuthorizationRange.End2 = vm.AuthorizationRange.End2.Value;
                AuthorizationRange.Admin_UserId2_FK = vm.AuthorizationRange.UserId2.Value;

                AuthorizationRange.Start3 = vm.AuthorizationRange.Start3.Value;
                AuthorizationRange.End3 = vm.AuthorizationRange.End3.Value;
                AuthorizationRange.Admin_UserId3_FK = vm.AuthorizationRange.UserId3.Value;

                AuthorizationRange.Modified_User = UserId;
                AuthorizationRange.Modified_Date = DateTime.Now;

                c.CompanyAuthorizationRange = AuthorizationRange;

                #endregion

                #region ExtraField

                foreach (var item in c.ExtraField)
                {
                    var Item = vm.ExtraField.FirstOrDefault(a => a.Id == item.Id);
                    if (Item != null)
                    { 
                        item.Code = Item.Code;
                        item.Name_MX = Item.Name_MX;
                        item.Name_US = Item.Name_US;
                        item.Catalog_Code = Item.Catalog_Code;
                        item.Requerid = Item.Requerid;
                        item.Filter = Item.Filter;
                        item.Sys_TypeFieldId_FK = Item.TypeFieldId; 
                        item.Active = Item.Active;
                        item.DefaultValue = Item.DefaultValue;
                        item.Modified_User = UserId;
                        item.Modified_Date = DateTime.Now;
                    }
                } 

                #endregion

                c.Modified_User = UserId;
                c.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateArticle(this Article a, ArticleVM vm, int CompanyId, int UserId, bool New)
        {
            a.Cat_CompanyId_FK = CompanyId;
            a.Name = vm.Name;
            a.NameUS = vm.NameUS;
            a.Description = vm.Description;
            a.DescriptionUS = vm.DescriptionUS;
            a.SAT_ProdServ_Key = vm.SAT_ProdServ_Key;
            a.SAT_ProdServ_KeyDescription = vm.SAT_ProdServ_KeyDescription;
            a.Active = vm.Active;
            a.NumberDays = vm.NumberDays;
            a.Inventory = vm.Inventory.Value;
            a.TariffFraction = vm.TariffFraction;
            //a.Brand = vm.Brand;
            a.Cat_BrandId_FK = vm.BrandId;
            a.SAT_CustomsUnitOfMeasureId_FK = vm.SAT_CustomsUnitOfMeasureId;
            a.StandardMeasurement = vm.StandardMeasurement;
            a.Gift = vm.Gift;
            a.UPC = vm.UPC?.Trim();
            a.LotProvider = vm.LotProvider;
            a.Packaging = vm.Packaging;
            a.Cat_ThirdGroupId_FK = vm.ThirdgroupId;
            a.Cat_CreArticuloId_Fk = vm.Cat_CreArticuloId;
            a.ExpirationDays = vm.ExpirationDays;
            a.Cat_AccountId_FK = vm.AccountId;
            a.StandarLabels = vm.StandarLabelsREQ;
            if (!vm.Inventory.Value || vm.TypeProduct == 4)
            {
                a.Lot = false;
                a.Serialized = false;
                a.Expire = false;
                a.IsAsset = false;
                a.Inventory = false;
            }
            else
            {
                a.Lot = vm.Lot.Value;
                a.Serialized = vm.Serialized.Value;
                a.IsAsset = vm.IsAsset==null? false: vm.IsAsset.Value;

                if (!a.Lot && !a.Serialized)
                    a.Expire = false;
                else
                    a.Expire = vm.Expire.Value;
            }

            a.Cat_UnitOfMeasureId_FK = vm.UnitOfMeasureId.Value;
            a.Cat_TypeId_FK = vm.TypeId.Value;
            a.Cat_ClassId_FK = vm.ClassId.Value;
            a.Cat_SubgroupId_FK = vm.SubgroupId.Value;

            #region TypeProduct
            ICollection<ArticleTypeProduct> NewTypeProducs = new List<ArticleTypeProduct>();
            switch (vm.TypeProduct)
            {
                case -5:
                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,
                        Sys_TypeProductId_FK = 1
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });
                     
                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,
                        Sys_TypeProductId_FK = 2
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });
                    break;
                case -6:
                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,Sys_TypeProductId_FK = 2
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });

                    int TypeProductId = 1;
                    if (vm.TypeProduct == -6)
                        TypeProductId = 5;

                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,Sys_TypeProductId_FK = TypeProductId
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });

                    break;
                default:
                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,Sys_TypeProductId_FK = vm.TypeProduct.Value
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                    break;
            }
            a.ArticleTypeProduct = NewTypeProducs;
            #endregion

            #region Agreements
            if (vm.AgreementItem != null)
            {
                ICollection<ArticleProviderAgreement> NewAgreements = new List<ArticleProviderAgreement>();
                foreach (var item in vm.AgreementItem)
                {
                    ArticleProviderAgreement NewAgreement = new ArticleProviderAgreement()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,Cat_ProviderId_FK = item.ProviderId.Value
                        ,Cat_CurrencyId_FK = item.CurrencyId.Value
                        ,Cost = item.Cost.Value
                        ,Expire = item.Expire
                        ,Active = item.Active
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    };

                    if (item.Expire)
                    {
                        NewAgreement.StartDate = item.StartDate.Value;
                        NewAgreement.EndDate = item.EndDate.Value;
                    }

                    NewAgreements.Add(NewAgreement);
                }

                a.ArticleProviderAgreement = NewAgreements;
            }
            #endregion

            #region Prices

            if (vm.PriceItem != null)
            {
                ICollection<ArticlePrice> Prices = new List<ArticlePrice>();
                foreach (var item in vm.PriceItem)
                {
                    if (item.Id != -1)
                    {
                        var Price = a.ArticlePrice.FirstOrDefault(b => b.Id == item.Id);
                        if (Price != null)
                        {
                            Price.Name = item.Name;
                            Price.Cat_CurrencyId_FK = item.CurrencyId;
                            Price.Price =  item.Price;
                            Price.Active = item.Active;
                            Price.Modified_User = UserId;
                            Price.Modified_Date = DateTime.Now;
                        }
                    }
                    else
                    {
                        Prices.Add(new ArticlePrice()
                        {
                            Index = item.Index
                            ,Name =   item.Name
                            ,Cat_CurrencyId_FK =  item.CurrencyId
                            ,Price =   item.Price
                            ,Active = item.Active
                            ,Created_User = UserId
                            ,Created_Date = DateTime.Now
                        });
                    }

                    if (a.ArticlePrice == null || a.ArticlePrice.Count == 0)
                        a.ArticlePrice = Prices;
                }
            }

            #endregion

            #region ProductSpecification
            if (vm.ProductSpecificationIds != null)
            {
                ICollection<ArticleProductSpecification> NewProductSpecifications = new List<ArticleProductSpecification>();
                foreach (var item in vm.ProductSpecificationIds)
                    NewProductSpecifications.Add(new ArticleProductSpecification()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,Cat_ProductSpecificationId_FK = item
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                a.ArticleProductSpecification = NewProductSpecifications;
            }
            #endregion

            #region SellerCenter

            if (vm.ItemSellerCenter != null)
            {
                foreach(var item in vm.ItemSellerCenter)
                {
                    if (item.Id == null)
                    {
                        a.ArticleSellerCenter.Add(new ArticleSellerCenter()
                        {
                            SKU = item.SKU,
                            ArticleId_Fk = a.Id,
                            SellerCenterId_FK = item.SellerCenterId.Value,
                            Description = item.Description,
                            Price = item.Price.Value,
                            Active = item.Active.Value,
                            Gift_ArticleId_FK=item.Gift_ArticleId,
                             Created_Date=DateTime.Now,
                             Created_User=UserId

                        });
                    }
                    else
                    {
                        var itemSeller = a.ArticleSellerCenter.FirstOrDefault(b => b.Id == item.Id);

                        if (itemSeller != null)
                        {
                            itemSeller.SKU = item.SKU;
                            itemSeller.SellerCenterId_FK = item.SellerCenterId.Value;
                            itemSeller.Description = item.Description;
                            itemSeller.Price = item.Price.Value;
                            itemSeller.Active = item.Active.Value;
                            itemSeller.Modified_Date = DateTime.Now;
                            itemSeller.Modified_User = UserId;
                            itemSeller.Gift_ArticleId_FK= item.Gift_ArticleId;
                        }
                    }
                }

                

                    
            }
            #endregion
            a.SafetyStock = vm.SafetyStock;
            if (vm.SafetyStock)
                a.SafetyStock_Value = vm.SafetyStock_Value;
            else
                a.SafetyStock_Value = null;
            a.Sys_TypeTaxeId_FK = vm.Sys_TypeTaxeId;


            if (New)
            {
                a.AverageCost = vm.AverageCost.Value;
                a.Code = vm.Code;

                #region WarehouseItem
                if (vm.WarehouseIds != null)
                {
                    ICollection<WarehouseItem> WarehouseItem = new List<WarehouseItem>();
                    foreach (var item in vm.WarehouseIds)
                    {
                        WarehouseItem.Add(new WarehouseItem()
                        {
                            WHS_WarehouseId_FK = item
                            ,Cat_ArticleId_FK = a.Id
                            ,Quantity = 0
                            ,Active = true
                            ,Created_User = UserId
                            ,Created_Date = DateTime.Now
                        });
                    }
                    a.WarehouseItem = WarehouseItem;
                }
                #endregion


                #region Taxes
                if (vm.ValueTaxesIds != null)
                {
                    ICollection<ArticleTaxes> taxesItem = new List<ArticleTaxes>();
                    foreach (var item in vm.ValueTaxesIds)
                    {
                        taxesItem.Add(new ArticleTaxes()
                        {
                            Cat_ValueTaxesId_FK = item
                            ,
                            Cat_ArticleId_FK = a.Id
                            , 
                            Created_User = UserId
                            ,
                            Created_Date = DateTime.Now
                        });
                    }
                    a.ArticleTaxes = taxesItem;
                }
                #endregion

                a.Created_User = UserId;
                a.Created_Date = DateTime.Now;
            }
            else
            {
                if (vm.CodeAutogenerate == false)
                    a.Code = vm.Code;
                
                a.Modified_User = UserId;
                a.Modified_Date = DateTime.Now;
            }


            a.ArtForBox = vm.ArtForBox;
            a.Volume = vm.Volume;
            a.Weight = vm.Weight;
            a.ConditionWarehouse = vm.ConditionWarehouse;
            a.Cat_Classification_1Id_FK = vm.Classification_1;
            a.Cat_Classification_2Id_FK = vm.Classification_2;
            a.Cat_Classification_3Id_FK = vm.Classification_3;
            a.Cat_Classification_4Id_FK = vm.Classification_4;
            a.Cat_Classification_5Id_FK = vm.Classification_5;
            a.Cat_Classification_6Id_FK = vm.Classification_6;
            a.Cat_Classification_7Id_FK = vm.Classification_7;
            a.Cat_Classification_8Id_FK = vm.Classification_8;
            a.Cat_Classification_9Id_FK = vm.Classification_9;
            a.Cat_Classification_10Id_FK = vm.Classification_10;
            a.Cat_Classification_11Id_FK = vm.Classification_11;
            a.Cat_Classification_12Id_FK = vm.Classification_12;
            a.Cat_Classification_13Id_FK = vm.Classification_13;
            a.Cat_Classification_14Id_FK = vm.Classification_14;
            a.Cat_Classification_15Id_FK = vm.Classification_15;
            a.Sys_TypeCount_Id_FK = vm.TypeCount;
            //            a.HazardousMaterial = vm.HazardousMaterial == 1 ? true : (vm.HazardousMaterial != 2 ? null : false);

            switch(vm.HazardousMaterial)
            {
                case 0:
                    a.HazardousMaterial = false;
                    break;
                case 1:
                    a.HazardousMaterial = true;
                    break;
                case 2:
                default:
                    a.HazardousMaterial = null;
                    break;
            }    
            
            

            

            if (vm.HazardousMaterial==1)
            {
                a.Sys_SAT_CPorte_HazardousMaterialId_FK = vm.Sys_SAT_CPorte_HazardousMaterialId;
                a.Sys_SAT_CPorte_PackagingTypeId_FK = vm.Sys_SAT_CPorte_PackagingTypeId;
            }
            if (vm.ProviderBarCodesId != null)
            {
                ICollection<ItemBarcodes> barCodesId = vm.ProviderBarCodesId.Select(b => new ItemBarcodes()
                {
                    Cat_ItemId_FK = a.Id,
                    Cat_BarcodeFromProviderId = b,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                }).ToList();
                a.ItemBarcodes = barCodesId;
            }
        }

        public static void AddProjectArticle(this Article a, ArticleVM vm, int CompanyId, int WarehouseId, int Folio, int UserId)
        {
            a.Cat_CompanyId_FK = CompanyId;
            a.Code = vm.Code;
            a.Name = vm.Name;
            a.NameUS = vm.NameUS;
            a.Description = vm.Description;
            a.DescriptionUS = vm.DescriptionUS;
            a.SAT_ProdServ_Key = "72121103";
            a.SAT_ProdServ_KeyDescription = "Servicios de renovación y reparación de edificios comerciales y oficinas";
            a.Active = vm.Active;

            a.AverageCost = 0;

            a.Lot = false;
            a.Serialized = false;
            a.Expire = false;
            a.IsAsset = false;
            a.LotProvider = false;
            a.Packaging = false;

            a.Cat_UnitOfMeasureId_FK = vm.UnitOfMeasureId.Value;
            a.Cat_TypeId_FK = vm.TypeId.Value;
            a.Cat_ClassId_FK = vm.ClassId.Value;
            a.Cat_SubgroupId_FK = vm.SubgroupId.Value;

            a.Created_User = UserId;
            a.Created_Date = DateTime.Now;

            #region TypeProduct
            ICollection<ArticleTypeProduct> NewTypeProducs = new List<ArticleTypeProduct>()
            {
                new ArticleTypeProduct()
                {
                    Cat_ArticleId_FK = a.Id
                    ,Sys_TypeProductId_FK = 6
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                }
            };

            a.ArticleTypeProduct = NewTypeProducs;
            #endregion

            #region Add To WarehouseItem, Lot, LotItem

            //WarehouseItem
            ICollection<WarehouseItem> WarehouseItem = new List<WarehouseItem>();
            var _WarehouseItem = new WarehouseItem()
            {
                WHS_WarehouseId_FK = WarehouseId
                ,Cat_ArticleId_FK = a.Id
                ,Quantity = 0
                ,Active = false
                ,Created_User = UserId
                ,Created_Date = DateTime.Now
            };

            //Lot
            ICollection<Warehouse_Lot> Lot = new List<Warehouse_Lot>();
            var _Lot = new Warehouse_Lot()
            {
                WHS_WarehouseItemId_FK = _WarehouseItem.Id
                ,Lot = -1
                ,TemporaryImport = false
                ,UnitCost = 0
                ,IntegratedCost = true
                ,Created_User = UserId
                ,Created_Date = DateTime.Now
            };

            //Add LotItem
            ICollection<Warehouse_LotItem> LotItem = new List<Warehouse_LotItem>
            {
                new Warehouse_LotItem()
                {
                    WHS_WarehouseLotId_FK = _Lot.Id
                    ,Folio = Folio
                    ,Quantity = 0
                    ,CurrentQuantity = 0
                    ,Shelf = "A1"
                    ,Finished = true
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                }
            };

            _Lot.Warehouse_LotItem = LotItem;
            Lot.Add(_Lot);
            _WarehouseItem.Warehouse_Lot = Lot;
            WarehouseItem.Add(_WarehouseItem);
            a.WarehouseItem = WarehouseItem;

            #endregion
        }

        public static void UpdateArticleCustumer(this ArticleCustomer ac, int CustomerId, int ArticlePriceId, int UserId, bool New)
        {
            ac.Cat_ArticlePriceId_FK = ArticlePriceId;
            ac.Cat_CustomerId_FK = CustomerId;

            if (New)
            {
                ac.Created_User = UserId;
                ac.Created_Date = DateTime.Now;
            }
            else
            {
                ac.Modified_User = UserId;
                ac.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdatePaymentTerm(this PaymentTerms mi, PaymentTermsVM ptVM, int userID, bool New)
        {
            mi.Code = ptVM.Code;
            mi.Name = ptVM.Name;
            mi.Days = ptVM.Days.Value;
            mi.Active = ptVM.Active;
            mi.Description = ptVM.Description;

            if (New)
            {
                mi.Created_User = userID;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = ptVM.Cat_CompanyId_FK;
            }
            else
            {
                mi.Modified_User = userID;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateIncoterm(this Incoterm mi, IncotermVM VM, int UserID, bool New, int CompanyId)
        {
            mi.Code = VM.Code;
            mi.Name = VM.Name;
            mi.Active = VM.Active;
            mi.ShipTo = VM.ShipTo;
            mi.Description = VM.Description;

            if (New)
            { 
                mi.Created_User = UserID;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserID;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateLegentInvoice(this LegendInvoice mi, LegendInvoiceVM vm, int UserId, bool New, int CompanyId)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.TaxProvision = vm.TaxProvision;
            mi.Rule = vm.Rule;

            if (New)
            {
                mi.Cat_CompanyId_FK = CompanyId;
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCustomer(this Customer c, CustomerVM VM, int UserID, bool Create)
        {
            c.Mayoreo = VM.Mayoreo;
            c.Cat_PriceListId_FK = VM.PricesListId;
            c.Name = VM.Name;
            c.RFC = VM.RFC;
            c.Cat_PaymentTermsId_FK = VM.Cat_PaymentTermsId.Value;
            c.Cat_CurrencyId_FK = VM.Cat_CurrencyId.Value;
            c.Cat_CityId_FK = VM.Cat_CityId.Value;
            c.Street = VM.Street;
            c.OutdoorNumber = VM.OutdoorNumber;
            c.InteriorNumber = VM.InteriorNumber;
            c.ReferenceStreet = VM.ReferenceStreet;
            c.Colony = VM.Colony;
            c.PostalCode = VM.PostalCode;
            c.PhoneNumber = VM.PhoneNumber;
            c.Active = VM.Active;
            c.Contact_Name = VM.Contact_Name;
            c.Email = VM.Email;
            c.Foreign = VM.Foreign;
            c.Cat_SAT_PaymentMethodId_FK = VM.Cat_SAT_PaymentMethodId;
            c.Cat_SAT_WayToPayId_FK = VM.Cat_SAT_WayToPayId.Value;
            c.Cat_SAT_UseCFDIId_FK = VM.Cat_SAT_UseCFDIId.Value;
            c.Admin_UserManagerId_FK = VM.Admin_UserManagerId;
            c.Cat_IncotermId_FK = VM.Cat_IncotermId.Value;
            c.ReportES_IN = VM.ReportES_IN;
           // c.Suspended = VM.Suspended;
            c.CXC_Expired = VM.CXC_Expired;
            c.Cat_AccountId_FK = VM.AccountId;
            c.Factoring = VM.Factoring;
            c.Cat_CustomerTypeId_FK = VM.CustomerTypeId;
            c.Cat_AccountUSD_Id_FK = VM.AccountUSD_Id;
            c.ExternalEmailSend = VM.ExternalEmailSend;
            c.PDFInvoiceTaxDetail = VM.PDFInvoiceTaxDetail;
            c.SAT_TaxRegime_FK = VM.SAT_TaxRegimeId.Value;
            c.Cat_RegionId_FK = VM.Cat_RegionId;
            c.AutomaticInvoice = VM.AutomaticInvoice;
            c.HideInPOS = VM.HideInPOS;
            c.ProviderCode = string.IsNullOrEmpty(VM.ProviderCode) ? string.Empty : VM.ProviderCode;
            c.Comments = VM.Comments;
            c.PhoneNumberAccounting = VM.PhoneNumberAccounting;
            c.Contact_NameAccounting = VM.Contact_NameAccounting;
            c.EmailAccounting = VM.EmailAccounting;
            c.PhoneNumberLogistics = VM.PhoneNumberLogistics;
            c.Contact_NameLogistics = VM.Contact_NameLogistics;
            c.EmailLogistics = VM.EmailLogistics;
            c.IsGeneric = VM.IsGeneric;

            if (Create)
            {
                c.Suspended = false;
                c.SuspendedOVRequerid = false;
                c.SuspendedBilling = false;

                c.Code = VM.Code;
                c.Created_User = UserID;
                c.Created_Date = DateTime.Now;
                c.UserInSystem = true;
                c.Cat_CompanyId_FK = VM.Cat_CompanyId.Value;

                List<CustomerShipTo> listShip = new List<CustomerShipTo>();
                VM.CustomerShipTo?.ForEach(cs => listShip.Add(new CustomerShipTo()
                {
                   Name=cs.Name,
                   Cat_CityId_FK=cs.Cat_CityId,
                   Street=cs.Street,
                   OutdoorNumber =cs.OutdoorNumber,
                   InteriorNumber =cs.InteriorNumber,
                   ReferenceStreet =cs.ReferenceStreet,
                   Colony =cs.Colony,
                   PhoneNumber =cs.Phones,
                   Active=true,
                   PlaceShipto=cs.PlaceShipto,
                   PostalCode=cs.PostalCode,
                   TAxId=cs.RFC,
                   CodeImmex=cs.IMMEX,
                   TypeOperationId=cs.TypeOperationId,
                   Created_User = UserID,
                   Created_Date = DateTime.Now

            }));

                c.CustomerShipTo = listShip;

            }
            else
            {
                c.Modified_User = UserID;
                c.Modified_Date = DateTime.Now;
            }



        }

        public static void UpdateProspect(this Customer c, ProspectVM VM, int UserId, bool Create,int CompanyId, bool isProspect )
        {

            c.Name = VM.Name.ToUpper() ;
            c.RFC = VM.RFC ?? (VM.CustomerBillTo?.RFC == null ? "XEXX010101000" : VM.CustomerBillTo.RFC);
            c.RFC= c.RFC.Trim();
            
            c.Cat_PaymentTermsId_FK = VM.Cat_PaymentTermsId;
            c.Cat_CurrencyId_FK = VM.Cat_CurrencyId;
            c.Cat_CityId_FK = VM.Cat_CityId;
            c.Street = VM.Street;
            c.OutdoorNumber = VM.OutdoorNumber;
            c.InteriorNumber = VM.InteriorNumber;
            c.ReferenceStreet = VM.ReferenceStreet;
            c.Colony = VM.Colony;
            c.PostalCode = VM.PostalCode?.Trim();
            c.PhoneNumber = VM.PhoneNumber?.Trim();
            c.Active = VM.Active==false;
            c.Contact_Name = VM.Name?.ToUpper() ;
            c.Email = VM.Email?.Trim();
            c.Foreign = VM.Foreign??false;
            c.Cat_SAT_PaymentMethodId_FK = VM.Cat_SAT_PaymentMethodId;
            c.Cat_SAT_WayToPayId_FK = VM.Cat_SAT_WayToPayId;
            c.Cat_SAT_UseCFDIId_FK = VM.Cat_SAT_UseCFDIId;
            c.Admin_UserManagerId_FK = VM.Admin_UserManagerId;
            c.Cat_IncotermId_FK = VM.Cat_IncotermId;
            c.ReportES_IN = VM.ReportES_IN??false;
            // c.Suspended = VM.Suspended;
            c.CXC_Expired = VM.CXC_Expired??false;
            c.Cat_AccountId_FK = VM.AccountId;
            c.Factoring = VM.Factoring??false;
            c.Cat_CustomerTypeId_FK = VM.CustomerTypeId;
            c.Cat_AccountUSD_Id_FK = VM.AccountUSD_Id;
            c.ExternalEmailSend = VM.ExternalEmailSend??false;
            c.PDFInvoiceTaxDetail = VM.PDFInvoiceTaxDetail;
            c.SAT_TaxRegime_FK = VM.SAT_TaxRegimeId;
            c.Cat_RegionId_FK = VM.Cat_RegionId;
            c.AutomaticInvoice = VM.AutomaticInvoice;
            c.HideInPOS = VM.HideInPOS;
            c.ProviderCode = string.IsNullOrEmpty(VM.ProviderCode) ? string.Empty : VM.ProviderCode;
            c.TypeCustomer = isProspect ? TypeCustomer.Prospect : TypeCustomer.Contact;
            c.Mayoreo = VM.ProspectToCustomer;

            if (VM.ProspectToCustomer)
            {
                c.Suspended = false;
        
            }

            if (Create)
            {
                c.Suspended = true;
                c.SuspendedOVRequerid = false;
                c.SuspendedBilling = false;
              
                c.Code = VM.Code;
                c.Created_User = UserId;
                c.Created_Date = DateTime.Now;
                c.UserInSystem = true;
                c.Cat_CompanyId_FK = CompanyId;
                c.ProspectBelongsBranchId_FK = VM.BranchId;
            }
            else
            {
                c.Modified_User = UserId;
                c.Modified_Date = DateTime.Now;
            }

            if (VM.CustomerBillTo!=null)
            {
                if (c.CustomerBillTo == null)
                {
                    c.CustomerBillTo = new CustomerBillTo
                    {
                        Created_Date = DateTime.Now,
                        Created_User = UserId
                    };
                }
                        
                    






                c.CustomerBillTo.LegalName = VM.CustomerBillTo?.LegalName?.ToUpper();
                c.CustomerBillTo.LegalName = c.CustomerBillTo.LegalName?.TrimEnd();
                c.CustomerBillTo.LegalName = c.CustomerBillTo.LegalName?.TrimStart();

                c.CustomerBillTo.Cat_CityId_FK = VM.CustomerBillTo?.Cat_CityId;
                c.CustomerBillTo.Street = VM.CustomerBillTo?.Street;
                c.CustomerBillTo.OutdoorNumber = VM.CustomerBillTo?.OutdoorNumber;
                c.CustomerBillTo.InteriorNumber = VM.CustomerBillTo?.InteriorNumber;
                c.CustomerBillTo.ReferenceStreet = VM.CustomerBillTo?.ReferenceStreet;
                c.CustomerBillTo.Colony = VM.CustomerBillTo?.Colony;
                c.CustomerBillTo.PostalCode = VM.CustomerBillTo?.PostalCode;
                //c.CustomerBillTo.PostalCode = c.CustomerBillTo.PostalCode.Trim();





                    c.CustomerBillTo.Modified_User = UserId;
                    c.CustomerBillTo.Modified_Date = DateTime.Now;
                

            }

        }

    
        public static void AddInternalCustomer(this Customer c, Company com, int UserId)
        {
            c.Cat_CompanyId_FK = com.Id;
            c.Code = "-100";
            c.Name = com.Name;
            c.RFC = com.RFC;
            c.Cat_CityId_FK = com.Cat_CityId_FK;
            c.Street = com.Street;
            c.OutdoorNumber = com.OutdoorNumber;
            c.InteriorNumber = com.InteriorNumber;
            c.ReferenceStreet = com.ReferenceStreet;
            c.Colony = com.Colony;
            c.PostalCode = com.PostalCode.ToString();
            c.PhoneNumber = com.PhoneNumber;
            c.Active = false;
            c.Contact_Name = com.Name;
            c.Email = "xxx@xxx.xxx";
            c.Foreign = false;
            c.ReportES_IN = false;
            c.Suspended = false;
            c.SuspendedOVRequerid = false;
            c.Factoring = false;

            c.InternalCustomerCompany = com.Id;


            ICollection<CustomerShipTo> NewShipTo = new List<CustomerShipTo>();
            NewShipTo.Add(new CustomerShipTo()
            {
                Cat_CustomerId_FK = c.Id
                ,Name = "Default"
                ,Cat_CityId_FK = com.Cat_CityId_FK
                ,Street = com.Street
                ,OutdoorNumber = com.OutdoorNumber
                ,InteriorNumber = com.InteriorNumber
                ,ReferenceStreet = com.ReferenceStreet
                ,Colony = com.Colony
                ,PostalCode = com.PostalCode.ToString()
                ,PhoneNumber = com.PhoneNumber
                ,Active = com.Active
                ,CodeImmex = ""
                ,TAxId = ""
                ,Created_User = UserId
                ,Created_Date = DateTime.Now
            });

            c.CustomerShipTo = NewShipTo;


            c.Created_User = UserId;
            c.Created_Date = DateTime.Now;
        }

        public static void UpdateCustomerBillTo(this CustomerBillTo cbt, CustomerBillToVM vM, int UserID, int CustomerId, bool Create)
        {

            cbt.LegalName = vM.LegalName;
            cbt.Cat_CityId_FK = vM.Cat_CityId.Value;
            cbt.Street = vM.Street;
            cbt.OutdoorNumber = vM.OutdoorNumber;
            cbt.InteriorNumber = vM.InteriorNumber;
            cbt.ReferenceStreet = vM.ReferenceStreet;
            cbt.Colony = vM.Colony;
            cbt.PostalCode = vM.PostalCode;

            if (Create)
            {
                cbt.Cat_CustomerId_FK = CustomerId;
                cbt.Created_User = UserID;
                cbt.Created_Date = DateTime.Now;
            }
            else
            {
                cbt.Modified_User = UserID;
                cbt.Modified_Date = DateTime.Now;
            }
        }

        public static void NewCustomerShipTo(this CustomerShipTo cst, CustomerVM vM, int CustomerId, int UserID)
        {
            cst.Cat_CustomerId_FK = CustomerId;
            cst.Name = vM.Name;
            cst.Cat_CityId_FK = vM.Cat_CityId.Value;
            cst.Street = vM.Street;
            cst.OutdoorNumber = vM.OutdoorNumber;
            cst.InteriorNumber = vM.InteriorNumber;
            cst.ReferenceStreet = vM.ReferenceStreet;
            cst.Colony = vM.Colony;
            cst.PostalCode = vM.PostalCode;
            cst.PhoneNumber = vM.PhoneNumber;
            cst.Created_User = UserID;
            cst.Created_Date = DateTime.Now;
            cst.Active = true;
        }

        public static void UpdateCustomerShipTo(this CustomerShipTo cst, CustomerShipToVM cstVM, int UserID, bool Create)
        {
            cst.Name = cstVM.Name;
            cst.Cat_CityId_FK = cstVM.Cat_CityId.Value;
            cst.Street = cstVM.Street;
            cst.OutdoorNumber = cstVM.OutdoorNumber;
            cst.InteriorNumber = cstVM.InteriorNumber;
            cst.ReferenceStreet = cstVM.ReferenceStreet;
            cst.Colony = cstVM.Colony;
            cst.PostalCode = cstVM.PostalCode;
            cst.PhoneNumber = cstVM.Phones;
            cst.Active = cstVM.Active;
            cst.TypeOperationId = cstVM.TypeOperationId;
            cst.CodeImmex = cstVM.IMMEX;
            cst.TAxId = cstVM.RFC;
            cst.Cat_LegentInvoiceId_FK = cstVM.LegendInvoiceId;
            cst.PlaceShipto = cstVM.PlaceShipto;

            if (Create)
            {
                cst.Cat_CustomerId_FK =cstVM.Cat_CustomerId.Value;
                cst.Created_User = UserID;
                cst.Created_Date = DateTime.Now;
            }
            else
            {
                cst.Modified_User = UserID;
                cst.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCountry(this Country mi, GenericCatalogVM VM, int UserID, bool New)
        {
            mi.Code = VM.Code;
            mi.Name = VM.Name;
            mi.Active = VM.Active;
            if (New)
            {
                mi.Created_User = UserID;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserID;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateState(this State s, StateVM sVM, int UserID, bool Create)
        {
            s.Cat_CountryId_FK = sVM.CountryID.Value;
            s.Code = sVM.Code;
            s.Name = sVM.Name;
            s.Abbreviated = sVM.Abbreviated;
            s.Active = sVM.Active;
            s.CustomCode = sVM.CustomsCode;

            if (Create)
            {
                s.Created_User = UserID;
                s.Created_Date = DateTime.Now;
            }
            else
            {
                s.Modified_User = UserID;
                s.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCity(this City c, CityVM cVM, int UserID, bool Create)
        {
            c.Cat_StateId_FK = cVM.StateId.Value;
            c.Code = cVM.Code;
            c.Name = cVM.Name;
            c.Head = cVM.Head;
            c.Active = cVM.Active;
            c.SAT_Code = cVM.SAT_Code;

            if (Create)
            {
                c.Created_User = UserID;
                c.Created_Date = DateTime.Now;
            }
            else
            {
                c.Modified_User = UserID;
                c.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateProvider(this Provider c, ProviderVM vm, int UserId, bool Create, bool Admin)
        {

            c.SAT_TaxRegime_FK = vm.SAT_TaxRegimeId;
            c.EmailNotification = vm.EmailNotification;
            c.Name = vm.Name;
            c.RFC = vm.RFC;
            c.LegalName = vm.LegalName;
            c.Cat_PaymentTermId_FK = vm.PaymentTermId.Value;
            c.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            c.Cat_AccountId_FK = vm.AccountId.Value;
            c.Cat_AccountUSDId_FK = vm.AccountUSDId;
            c.Cat_CityId_FK = vm.CityId.Value;
            c.Street = vm.Street;
            c.OutdoorNumber = vm.OutdoorNumber;
            c.InteriorNumber = vm.InteriorNumber;
            c.ReferenceStreet = vm.ReferenceStreet;
            c.Colony = vm.Colony;
            c.PostalCode = vm.PostalCode;
            c.PhoneNumber = vm.PhoneNumber;
            c.Contact_Name = vm.Contact;
            c.Email = vm.Email;
            c.Active = vm.Active;
            c.Admin_UserManagerId_FK = vm.UserInChargeId.Value;
            c.Foreign = vm.Foreign;
            c.ProviderForInvoice = vm.ProviderForInvoice;
            c.ProviderIssuesInvoices = vm.ProviderIssuesInvoices;
            c.Indirect = vm.Indirect;
            c.Retention = vm.Retention;
            c.Cat_Account_AA_Id_FK = vm.AccountAAId;
            c.Cat_Account_Ped_Id_FK = vm.AccountPedId;
            c.Cat_Account_Expense_Id_FK = vm.Account_ExpenseId;
            c.Factoring = vm.Factoring;
            c.CustomsBroker = vm.CustomsBroker;
            c.Cat_Account_EURId_FK = vm.AccountEURId;
            c.ExternalEmailSend = vm.ExternalEmailSend;
            c.Cat_AccountANTEURId_FK = vm.AccountANTEURId;
            c.Cat_AccountANTUSAId_FK = vm.AccountANTUSDId;

            c.RelationToSpecificItems = vm.RelationToSpecificItems;
            c.Carrier = vm.Carrier;
            c.InterCarrier = vm.InterCarrier;
            c.BlackList = vm.BlackList;
            c.NoLimitCXP = vm.NoLimitCXP;


            c.PhoneNumberAccounting = vm.PhoneNumberAccounting;
            c.Contact_NameAccounting = vm.Contact_NameAccounting;
            c.EmailAccounting = vm.EmailAccounting;
            c.PhoneNumberLogistics = vm.PhoneNumberLogistics;
            c.Contact_NameLogistics = vm.Contact_NameLogistics;
            c.EmailLogistics = vm.EmailLogistics;

            c.ReciveFrom = vm.ReciveFrom;

            if (Admin)
            {
                c.AccountToPaid_EUR = vm.AccountToPaid_EUR;
                c.AccountToPaid_MXN = vm.AccountToPaid_MXN;
                c.AccountToPaid_USD = vm.AccountToPaid_USD;
            }
             
                c.Shipto_Name_Address = vm.Shipto_Name_Address;
                c.Shipto_Cat_CityId_FK = vm.Shipto_Cat_CityId;
                c.Shipto_Street = vm.Shipto_Street;
                c.Shipto_OutdoorNumber = vm.Shipto_OutdoorNumber;
                c.Shipto_InteriorNumber = vm.Shipto_InteriorNumber;
                c.Shipto_Colony = vm.Shipto_Colony;
                c.Shipto_PostalCode = vm.Shipto_PostalCode;
                c.Shipto_ReferenceStreet = vm.Shipto_ReferenceStreet;
                c.Shipto_PhoneNumber = vm.Shipto_PhoneNumber;
            

            ICollection<ProviderGroup> Groups = new List<ProviderGroup>();
            if (vm.GroupIds != null && vm.GroupIds.Count() > 0)
            {
                foreach (var item in vm.GroupIds)
                {
                    Groups.Add(new ProviderGroup()
                    {
                        Cat_ProviderId_FK = c.Id
                        ,Cat_GroupId_FK = item
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                }
            }
            c.ProviderGroup = Groups;

            ICollection<ProviderLogistic> Logistic = new List<ProviderLogistic>();
            if (vm.LogisticIds != null && vm.LogisticIds.Count() > 0)
            {
                foreach (var item in vm.LogisticIds)
                {
                    Logistic.Add(new ProviderLogistic()
                    {
                        Cat_ProviderId_FK = c.Id
                        ,
                        Cat_TypeLogisticId_FK = item
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });
                }
            }
            c.ProviderLogistic = Logistic;
            c.Cat_AccountANTId_FK = vm.AccountANTId;
            c.Cat_AccountANTEURId_FK = vm.AccountANTEURId;
            c.Cat_AccountWARId_FK = vm.AccountWARId;
            c.Cat_AccountWAREURId_FK = vm.AccountWAREURId;
            c.Cat_AccountWARUSAId_FK = vm.AccountWARUSDId;

            c.IsAnInvoiceProvider = vm.IsAnInvoiceProvider;
            c.IssueInvoices = vm.IssueInvoices;

            if (c.RelationToSpecificItems)
            {
                ICollection<ProviderItems> PItems = new List<ProviderItems>();

                if (vm.Lst_items != null)
                {
                    foreach (var item in vm.Lst_items.Where(a => a.Selected))
                    {
                        PItems.Add(new ProviderItems()
                        {
                            Cat_ItemId_FK = item.ItemId,
                            Cat_ProviderId_FK = c.Id,
                            Created_Date = DateTime.Now,
                            Created_User = UserId
                        });
                    }
                }

                c.ProviderItems = PItems;
            }

            if (Create)
            {

                if (vm.ReciveFrom)
                {
                    ProviderReciveFrom pReciveFrom = new ProviderReciveFrom()
                    {
                        Cat_ProviderId_FK = c.Id,
                        Cat_CityId_FK = c.Cat_CityId_FK,
                        Street = c.Street,
                        OutdoorNumber = c.OutdoorNumber,
                        InteriorNumber = c.InteriorNumber,
                        ReferenceStreet = c.ReferenceStreet,
                        Colony = c.Colony,
                        PostalCode = c.PostalCode,
                        Active = true,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    };

                    c.ProviderReciveFrom.Add(pReciveFrom); 
                }

                c.Code = vm.Code;
                c.Cat_CompanyId_FK = vm.CompanyId.Value;
                c.Created_User = UserId;
                c.Created_Date = DateTime.Now;
            }
            else
            {
                c.Modified_User = UserId;
                c.Modified_Date = DateTime.Now;
            }
        }

        public static void AddProviderGroup(this ProviderGroup pg, int ProviderId, int GroupId, int UserID)
        {
            pg.Cat_ProviderId_FK = ProviderId;
            pg.Cat_GroupId_FK = GroupId;

            pg.Created_User = UserID;
            pg.Created_Date = DateTime.Now;
        }

        public static void UpdateMeasureUNit(this UnitOfMeasure mi, UnitOfMeasureVM muVM, int userID, bool create)
        {
            mi.Code = muVM.Code.Trim();
            mi.Name = muVM.Name.Trim();
            mi.CodeSat = muVM.CodeSAT.Trim();
            mi.DescriptionSAT = muVM.CodeDesacriptionSAT.Trim();
            mi.Created_User = userID;
            mi.Active = muVM.Active;
            if (create)
            {
                mi.Created_User = userID;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = userID;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateConversionWeightUnits(this UnitOfMeasureConversion mi, UnitOfMeasureConversionVM muVM, int userID, bool create)
        {
            mi.UM_Base_UnitOfMeasureId_FK = muVM.UnitOfMeasureIdBase.Value;
            mi.UM_Convert_UnitOfMeasureId_FK = muVM.ConvertaUnitOfMeasureId.Value;
            mi.Equivalent = muVM.Equivalent.Value;
            mi.Active = muVM.Active;

            if (create)
            {
                mi.Created_User = userID;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = userID;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateBank(this Bank c, BankVM vm, int UserId, bool New)
        {
            c.Code = vm.Code;
            c.AccountNumber = vm.AccountNumber;
            c.Name = vm.Name;
            c.ClientCode = vm.ClientCode;
            c.Bank_Key = vm.Bank_Key;
            c.Bank_Name = vm.Bank_Name;
            c.BankBranch_Number = vm.BankBranch_Number;
            c.BankBranch_Name = vm.BankBranch_Name;
            c.Balance = vm.Balance.Value;
            c.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            c.Cat_AccountId_FK = vm.AccountId.Value;
            c.Active = vm.Active;
            c.Bank_RFC = vm.Bank_RFC;
            c.Is_layout = vm.Is_layout;
            c.Is_bridge = vm.Is_bridge;
            c.Is_PettyCash = vm.Is_PettyCash;
            c.Orderby = vm.Orderby;
            c.IB_Date = vm.IB_Date;
            c.InitialBalance = vm.InitialBalance;


            if (c.Is_PettyCash == false) {

                #region Address
                c.Cat_CityId_FK = vm.CityId.Value;
                c.Street = vm.Street;
                c.OutdoorNumber = vm.OutdoorNumber;
                c.InteriorNumber = vm.InteriorNumber;
                c.ReferenceStreet = vm.ReferenceStreet;
                c.Colony = vm.Colony;
                c.PostalCode = vm.PostalCode;
                c.PhoneNumber = vm.PhoneNumber;

                #endregion
            }
            else
            {
                c.Name = c.Bank_Name;

                PettyCash _PettyCash = new PettyCash();
                if (c.PettyCash != null)
                    _PettyCash = c.PettyCash;

                _PettyCash.PettyCashManagerId_FK = vm.PettyCashVM.PettyCashManagerId.Value;
                _PettyCash.CreditLimit = vm.PettyCashVM.CreditLimit.Value;

                if (New)
                {
                    _PettyCash.Created_Date = DateTime.Now;
                    _PettyCash.Created_User = UserId;
                }
                else
                {
                    _PettyCash.Modified_User = UserId;
                    _PettyCash.Modified_Date = DateTime.Now;
                }

                c.PettyCash = _PettyCash;
            }


            
            if (New)
            {
                c.Created_User = UserId;
                c.Created_Date = DateTime.Now;

               
            }
            else
            {
                c.Modified_User = UserId;
                c.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateBankTransaction(this BankTransaction c, BankTransactionVM vm, int UserId, bool New, bool Branch= false)
        {
            c.Concept = vm.Concept;
            c.PO_PurchaseOrderId_FK = vm.PurchaseOrderId;
            c.BankReferent = vm.BankReferent==null?DateTime.Now.ToShortDateString():vm.BankReferent;
            c.Deposit = vm.Deposit == null ? 0 : vm.Deposit.Value;
            c.Withdraw = vm.Withdraw == null ? 0 : vm.Withdraw.Value;
            c.Balance = vm.Balance == null ? 0 : vm.Balance.Value;
            c.Cat_BankId_FK = vm.BankId.Value;
            c.Cat_TypeTransactionId_FK = vm.TypeTransactionId.Value;
            c.Concilation = false;
            c.OperationNumber = vm.OperationNumber;
            c.Date_Bank = vm.DateBank;
            c.ExchangeRate = vm.ExchangeRate;
            c.Ch_Cancel = false;
            c.Cat_ProviderId_FK = vm.ProviderId;
            c.Sys_SAT_WayToPayId_FK = vm.WayToPayId;
            c.Cat_RetailPaymentMethodId_FK = vm.PaymethodsId;
            c.Observation = vm.Observation;
            c.Val_ValeId_FK = vm.ValeId;
            c.Pol_DiarioId_FK = vm.Pol_diarioId;
            if (New)
            {
                c.Status = Model.System.enums.Bank.StatusTransaction.Created;
               

                if (vm.bankIsAPettyCash && Branch == false)
                {
                    c.Status = Model.System.enums.Bank.StatusTransaction.Created;
                }
                else
                    c.Status = Model.System.enums.Bank.StatusTransaction.Authorized; 
                c.Created_User = UserId;
                c.Created_Date = DateTime.Now; 
            }
            else
            {
                c.Modified_User = UserId;
                c.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCompanyGeneralAccount(this CompanyGeneralAccount cga, GeneralAccountVM vm, int CompanyId, int UserId)
        {
            cga.Cat_CompanyId_FK = CompanyId;
            cga.Sys_GeneralAccountId_FK = vm.GeneralAccountId;
            cga.Cat_AccountId_FK = vm.AccountId.Value;

            cga.Created_User = UserId;
            cga.Created_Date = DateTime.Now;
        }

        public static void SetAccount(this Account m, AccountVM vm, int CompanyId, int UserId, bool New)
        {
            m.Active = vm.Active;
            m.CenterCost = vm.CenterCost;
            m.Cat_Account_ParentId_FK = vm.Cat_Account_ParentId_FK;
            m.Cat_CompanyId_FK = CompanyId;
            m.Description = vm.Description;
            m.Position1 = vm.Position1 == null ? "" : vm.Position1.Trim();
            m.Position2 = vm.Position2 == null ? "" : vm.Position2.Trim();
            m.Position3 = vm.Position3==null? "": vm.Position3.Trim();
            m.Position4 = vm.Position4 == null ? "" : vm.Position4.Trim();
            m.Affectable = vm.Affectable;
            m.AgrSat = vm.AgrSat != null ? vm.AgrSat.Trim() : "";
            m.Nature = vm.Nature;
            m.CtaMayor = 3;
            m.InitialBalance = vm.InitialBalance;
            m.ResponsibleUserId = vm.ResponsibleUserId;
            m.Cat_AccountGroupId_FK = vm.AccountGroupId;
            if (New)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_Date = DateTime.Now;
                m.Modified_User = UserId;
            }
        }

        public static void SetAccountType(this AccountType m, AccountTypeVM vm, int CompanyId, int UserId, bool New)
        {
            m.Active = vm.Active;
            m.Cat_CompanyId_FK = CompanyId;
            m.Code = vm.Code;
            m.Description = vm.Description;
            m.Name = vm.Name;
            m.Cat_AccountItemTypeId_FK = Convert.ToInt32(vm.AccountItemTypeId);
            if (New)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_Date = DateTime.Now;
                m.Modified_User = UserId;
            }
        }

        public static void SetAccountItemType(this AccountItemType m, AccountItemTypeVM vm, int CompanyId, int UserId, bool New)
        {
            m.Active = vm.Active;
            m.Cat_CompanyId_FK = CompanyId;
            m.Code = vm.Code;
            m.Description = vm.Description;
            m.Name = vm.Name;
            if (New)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_Date = DateTime.Now;
                m.Modified_User = UserId;
            }
        }

        public static void SetData(this PolicyProcessType m, PolicyProcessTypeVM vm, int UserId, bool New)
        {
            m.Id = vm.Code;
            m.Code = vm.Code;
            m.Description = vm.Description;
            m.ChargeAccount = Convert.ToInt32(vm.ChargeAccount);
            m.SubscriptionAccount = Convert.ToInt32(vm.SubscriptionAccount);

            if (New)
            {
                m.Created_User = UserId;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_Date = DateTime.Now;
                m.Modified_User = UserId;
            }
        }

        public static void UpdateCustomsRegime(this CustomsRegime mi, GenericCatalogVM VM, int UserID, bool New, int CompanyId)
        {
            mi.Code = VM.Code;
            mi.Name = VM.Name;
            mi.Active = VM.Active;
            mi.Description = VM.Description;

            if (New)
            {
                mi.Created_User = UserID;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserID;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this GeneralAccount m, GeneralAccountVM vm, int UserId, bool New)
        {
            m.Id = vm.GeneralAccountId;
            m.Name = vm.Name.Trim();
            m.Group = vm.Group.Trim();
            m.Active = true;
            if (New)
            {
                m.Created_Date = DateTime.Now;
                m.Created_User = UserId;
            }
            else
            {
                m.Modified_Date = DateTime.Now;
                m.Modified_User = UserId;
            }
        }

        public static void UpdateArticleType(this Model.Type mi, GenericCatalogVM vm, int userID, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (New)
            {
                mi.Created_User = userID;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = userID;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateArticleClass(this Model.Class mi, GenericCatalogVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateArticleGroup(this Group mi, ArticleGroupVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.SuggestPriceOnRequest = vm.SuggestPriceOnRequest;
            mi.Auditoria = vm.Auditoria;

            mi.PreInventory = vm.PreInventory;
            mi.Cat_SysGroupDaysId_FK =vm.PreInventory==false?null: vm.Cat_SysGroupDaysId;
            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateArticleGroup(this Group mi, GenericCatalogVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.SuggestPriceOnRequest = false;

            mi.Auditoria = false;
            mi.Result = false;
            mi.PreInventory = false;
            mi.Cat_SysGroupDaysId_FK = null;
            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateArticleSubGroup(this SubGroup mi, SubGroupVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Cat_GroupId_FK = vm.GroupId.Value;
            mi.Cat_AccountId_FK = vm.AccountId;
            mi.Cat_AccountExId_FK = vm.AccountExId;
            mi.Auditoria = vm.Auditoria;
            mi.Result = vm.Result;
            mi.PreInventory = vm.PreInventory;
            mi.Cat_SysGroupDaysId_FK = vm.PreInventory == false ? null : vm.Cat_SysGroupDaysId;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateArticleThirdGroup(this ThirdGroup mi, ThirdGroupVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Cat_SubGroupId_FK = vm.SubGroupId.Value;
            mi.Auditoria = vm.Auditoria;
            mi.Result = vm.Result;
            mi.PreInventory = vm.PreInventory;
            mi.Cat_SysGroupDaysId_FK = vm.PreInventory == false ? null : vm.Cat_SysGroupDaysId;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateSATPaymentMethod(this SAT_PaymentMethod mi, GenericCatalogVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateSAT_TypeDocument(this SAT_TypeDocument mi, GenericCatalogVM vm, int UserId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateSAT_TypeRelation(this SAT_TypeRelation mi, GenericCatalogVM vm, int UserId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateSAT_UseCFDI(this SAT_UseCFDI mi, SAT_UseCFDI_VM vm, int UserId, bool New)
        {
            mi.Code = vm.Code;
            mi.Description = vm.Description;
            mi.Fisica = vm.Fisica;
            mi.Moral = vm.Moral;
            mi.Active = vm.Active;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateSAT_WayToPay(this SAT_WayToPay mi, GenericCatalogVM vm, int UserId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateLocation(this Model.Location mi, LocationVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.WHS_Warehouse_MPId_FK = vm.Warehouse_MP_Id.Value;
            mi.WHS_Warehouse_PTId_FK = vm.Warehouse_PT_Id.Value;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateDepartment(this Model.Department mi, GenericCatalogVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateReason(this Reason mi, ReasonVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Group = vm.Group.Value;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateAssetClassification(this AssetClassification mi, AssetClassificationVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Month = vm.Month;
            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateTaxClass(this TaxClass tc, TaxClassVM vm, int UserId, bool New)
        {
            tc.Code = vm.Code;
            tc.Name = vm.Name;
            tc.Description = vm.Description;
            tc.Active = vm.Active;

            if (New)
            {
                tc.Created_User = UserId;
                tc.Created_Date = DateTime.Now;                
            }
            else
            {
                tc.Modified_User = UserId;
                tc.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateTaxes(this Taxes mi, TaxesVM vm, int UserId,  bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateValueTaxes(this ValueTaxes vt, ValueTaxesVM vm, int UserId, bool New)
        {
            vt.Active = vm.Active;
            vt.Percentage = vm.Percentage;
            vt.Iva = vm.Iva;
            vt.IvaValue = (vm.IvaValue==null?0:vm.IvaValue.Value);
            vt.Value = vm.Value.Value;
            vt.TaxesId_FK = vm.TaxId;
            vt.TaxClassId_FK = vm.TaxClassId;
            vt.Label = vm.Label;

            if (New)
            {
                vt.Created_User = UserId;
                vt.Created_Date = DateTime.Now;
            }
            else
            {
                vt.Modified_User = UserId;
                vt.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateTypeRequest(this TypeRequest tr, TypeRequestVM vm, int UserId, bool New)
        {
            tr.Active = vm.Active;
            tr.Code = vm.Code;
            tr.Name = vm.Name;
            tr.Order = vm.Order;

            if (New)
            {
                tr.Created_User = UserId;
                tr.Created_Date = DateTime.Now;
            }
            else
            {
                tr.Modified_User = UserId;
                tr.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateIndicators(this Indicators i, IndicatorsVM vm, int UserId, bool New,int CompanyId)
        {
            i.Code = vm.Code;
            i.Name = vm.Name;
            i.Description = vm.Description;
            i.Active = vm.Active;
            i.UnitMeasurement = vm.UnitMeasurement;
            i.GreenValue = vm.GreenValue.Value;
            i.YellowValue = vm.YellowValue.Value;
            i.AscendingCalculation = vm.AscendingCalculation;
            i.KPIS_AreasId_FK = vm.AreaId.Value;

            if (New)
            {
                i.Cat_CompanyId_FK = CompanyId;
                i.Created_User = UserId;
                i.Created_Date = DateTime.Now;
            }
            else
            {
                i.Modified_User = UserId;
                i.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateSaleType(this SaleType st, GenericCatalogVM vm, int CompanyId, int UserId, bool Create)
        {
            st.Code = vm.Code;
            st.Name = vm.Name;
            st.Description = vm.Description;
            st.Active = vm.Active;

            if (Create)
            {
                st.Cat_CompanyId_FK = CompanyId;
                st.Created_Date = DateTime.Now;
                st.Created_User = UserId;
            }
            else
            {
                st.Modified_Date = DateTime.Now;
                st.Modified_User = UserId;
            }
        }

        public static void UpdateObjectMaintenance(this ObjectMaintenance om, GenericCatalogVM vm, int UserId, bool Create)
        {
            om.Code = vm.Code;
            om.Name = vm.Name;
            om.Description = vm.Description;
            om.Active = vm.Active;
           
            if (Create)
            {
                om.Created_Date = DateTime.Now;
                om.Created_User = UserId;
            }
            else
            {
                om.Modified_Date = DateTime.Now;
                om.Modified_User = UserId;
            }
        }

        public static void UpdateTypeMaintenance(this TypeMaintenance om, GenericCatalogVM vm, int UserId, bool Create)
        {
            om.Code = vm.Code;
            om.Name = vm.Name;
            om.Description = vm.Description;
            om.Active = vm.Active;

            if (Create)
            {
                om.Created_Date = DateTime.Now;
                om.Created_User = UserId;
            }
            else
            {
                om.Modified_Date = DateTime.Now;
                om.Modified_User = UserId;
            }
        }

        public static void UpdateCustomerType(this CustomerType ct, GenericCatalogVM vm, int CompanyId, int UserId, bool Create)
        {
            ct.Code = vm.Code;
            ct.Name = vm.Name;
            ct.Description = vm.Description;
            ct.Active = vm.Active;

            if (Create)
            {
                ct.Created_Date = DateTime.Now;
                ct.Created_User = UserId;
                ct.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                ct.Modified_Date = DateTime.Now;
                ct.Modified_User = UserId;
            }
        }

        public static void UpdateBrand(this Brand mi, BrandVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.BuyerId_FK = vm.BuyerId;
            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateNaviera(this Naviera mi, NavieraVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description; 
            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateBuyer(this Buyers b, BuyersVM vm, int UserId, int CompanyId, bool Create)
        {
            b.Name = vm.Name;
            b.Code = vm.Code;
            b.Description = vm.Description;
            b.Active = vm.Active;
            b.Foreign = vm.Foreign;
            if (Create)
            {
                b.Created_Date = DateTime.Now;
                b.Created_User = UserId;
                b.Cat_CompanyId_FK = CompanyId; 

            }
            else
            {
                b.Modified_User = UserId;
                b.Modified_Date = DateTime.Now;
            }
        }


        public static void UpdateTypeFile(this TypeFile b, TypeFileVM vm, int UserId, bool Create)
        {
            b.Code = vm.Code;
            b.Name = vm.Name;
            b.SendEmail = vm.SendEmail;
            b.Emails = vm.Emails;
            b.Description = vm.Description;
            b.Active = vm.Active;

            if (Create)
            {
                b.Created_Date = DateTime.Now;
                b.Created_User = UserId;
                
            }
            else
            {
                b.Modified_User = UserId;
                b.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCargoShip(this CargoShip Cs, CargoShipVM vm, int UserId, int CompanyId, bool Create)
        {
            Cs.Code = vm.Code;
            Cs.Name = vm.Name;
            Cs.TypeTransport = vm.TypeTransport;
            Cs.Description = vm.Description;
            Cs.Active = vm.Active;
            if (Create)
            {
                Cs.Created_Date = DateTime.Now;
                Cs.Created_User = UserId;
                Cs.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                Cs.Modified_User = UserId;
                Cs.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateDevices(this CompanyDevices Cs,CompanyDevicesVM vm, int UserId, int COmpanyId, bool Create)
        {
            Cs.Code = vm.Code;
            Cs.Name = vm.Name;
            Cs.IsItInputOrOutput = vm.IsItInputOrOutput;
            Cs.Description = vm.Description;
            Cs.Active = vm.Active;
            Cs.Serial = vm.Serial;
            Cs.Bk_BankId_FK = vm.BankId;
            Cs.TypeDevicesId_FK = vm.TypeDevicesId;

            if (Create)
            {
                Cs.Created_Date = DateTime.Now;
                Cs.Created_User = UserId;
                Cs.CompanyId_FK = COmpanyId;

            }
            else
            {
                Cs.Modified_User = UserId;
                Cs.Modified_Date = DateTime.Now;
            }

        }

        public static void UpdatePAcs(this ConfigPACS Config, ConfigPACsVM vm, int UserId, int CompanyId,bool Create)
        {
            Config.Active = vm.Active;
            Config.PACId = vm.PACId.Value;
            Config.UserName = EncryptionService.Encrypt( vm.UserName);
            Config.Password = EncryptionService.Encrypt( vm.Password);
            Config.Description = vm.Description;
            if (Create)
            {
                Config.Created_Date = DateTime.Now;
                Config.Created_User = UserId;
                Config.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                Config.Modified_User = UserId;
                Config.Modified_Date = DateTime.Now;
            }
        }

        #region CartaPorte
        public static void UpdateAutoTransporte(this AutoTransporte aut, AutoTransporteVM vm, int UserId, int CompanyId, bool Create)
        {

            aut.Sys_SAT_CPorte_TipoPermisoId_FK = vm.Sys_SAT_CPorte_TipoPermisoId.Value;
            aut.NumPermiso = vm.NumPermiso;
            aut.Description = vm.Description;
            aut.Active = vm.Active;

            if (Create)
            {
                aut.Created_Date = DateTime.Now;
                aut.Created_User = UserId;
                aut.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                aut.Modified_User = UserId;
                aut.Modified_Date = DateTime.Now;
            }

        }

        public static void UpdateIdentificacionVehicular(this IdentificacionVehicular iv, IdentificacionVehicularVM vm, int UserId, int CompanyId, bool Create)
        {

            iv.Sys_ConfiguracionVehicularId_FK = vm.Sys_ConfiguracionVehicularId.Value;
            iv.Cat_SegurosId_FK = vm.Cat_SegurosId.Value;
            iv.Placa = vm.Placa;
            iv.AnioModelo = vm.AnioModelo;
            iv.Description = vm.Description;
            iv.Active = vm.Active;
            iv.Code = vm.Code;
            iv.Name = vm.Name;
            iv.Cat_RegionId_FK = vm.Cat_RegionId;
            iv.Max_Load = vm.Max_Load;
            iv.TiposFiguraId_FK = vm.TiposFiguraTransporteId;

            if (Create)
            {
                iv.Created_Date = DateTime.Now;
                iv.Created_User = UserId;
                iv.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                iv.Modified_User = UserId;
                iv.Modified_Date = DateTime.Now;
            }

        }


        public static void UpdateTiposFigura(this TiposFigura tf, TiposFiguraVM vm, int UserId, int CompanyId, bool Create)
        {

            tf.Sys_TipoFiguraId_FK = vm.Sys_TipoFiguraId.Value;
            tf.RFCFigura = vm.RFCFigura;
            tf.NumeroLiciencia = vm.NumeroLiciencia;
            tf.NombreFigura = vm.NombreFigura;
            tf.Cat_CityId_FK = vm.CityId.Value;
            tf.Street = vm.Street;
            tf.OutdoorNumber = vm.OutdoorNumber;
            tf.InteriorNumber = vm.InteriorNumber;
            tf.ReferenceStreet = vm.ReferenceStreet;
            tf.Colony = vm.Colony;
            tf.PostalCode = vm.PostalCode;
            tf.Active = vm.Active;

            if (Create)
            {
                tf.Created_Date = DateTime.Now;
                tf.Created_User = UserId;
                tf.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                tf.Modified_User = UserId;
                tf.Modified_Date = DateTime.Now;
            }

        }

        public static void UpdateSeguros(this Seguros s, InsuranceVM vm, int UserId, int CompanyId, bool Create)
        {




        s. AseguraCarga =vm.AseguraCarga;
        s. PolizaCarga =vm.PolizaCarga;
        s. AseguraRespCivil =vm.AseguraRespCivil;
        s. PolizaRespCivil =vm.PolizaRespCivil;
        s. AseguraMedAmbiente =vm.AseguraMedAmbiente;
        s. PolizaMedAmbiente =vm.PolizaMedAmbiente;

        s. PrimaSeguro =vm.PrimaSeguro;

        s.Active = vm.Active;

            if (Create)
            {
                s.Created_Date = DateTime.Now;
                s.Created_User = UserId;
                s.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                s.Modified_User = UserId;
                s.Modified_Date = DateTime.Now;
            }

        }
        
        public static void UpdateProductSpecifications(this ProductSpecification p, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            p.Code = vm.Code;
            p.Name = vm.Name;
            p.Description = vm.Description;
            p.Active = vm.Active;

            if (Create)
            {
                p.Created_Date = DateTime.Now;
                p.Created_User = UserId;
                p.Cat_CompanyId_FK = CompanyId;
                
            }
            else
            {
                p.Modified_Date = DateTime.Now;
                p.Modified_User = UserId;

            }
        }

        public static void UpdateSellerCenter(this ExternalConnection s, SellerCenterVM vm, int UserId, int CompanyId, bool Create)
        {

            s.Url = vm.Url;
            s.PrivateKey = vm.PrivateKey;
            s.PublicKey = vm.PublicKey;
            s.Name = vm.Name;
            s.Description = vm.Description;
            s.Code = vm.Code;
            s.CustomerId_FK = vm.CustomerId;
            s.Active = vm.Active;
            s.ApiCode = vm.ApiCode;
            s.Operator = vm.Operator;

            if (Create)
            {
                s.Created_Date = DateTime.Now;
                s.Created_User = UserId;
                s.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                s.Modified_User = UserId;
                s.Modified_Date = DateTime.Now;
            }

        }
        #endregion
        public static void UpdateRemolques(this Remolques r, RemolquesVM vm, int UserId, int CompanyId, bool Create)
        {

            r.Sys_SubTipoRemolqueId_Fk = vm.Sys_SubTipoRemolqueId.Value;
            r.Placa = vm.Placa;
            r.Description = vm.Description;
            r.Active = vm.Active;

            if (Create)
            {
                r.Created_Date = DateTime.Now;
                r.Created_User = UserId;
                r.Cat_CompanyId_FK = CompanyId;

            }
            else
            {
                r.Modified_Date = DateTime.Now;
                r.Modified_User = UserId;

            }
        }
        public static void UpdateRegion(this Region mi, RegionVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateCostCenter(this CostCenter mi, CostCenterVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Cat_DepartamentId_FK = vm.Cat_DepartamentId.Value;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification1(this Classification_1 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description; 

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification2(this Classification_2 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification3(this Classification_3 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification4(this Classification_4 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification5(this Classification_5 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateTypeContract(this TypeContract mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateInvoicePComment(this InvoicePComment mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateTypeServices(this TypeServices mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateChannel(this Channel mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateServiceOffice(this ServiceOffice mi, ServiceOfficeVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.ItsABreathalyzererty = vm.ItsABreathalyzererty;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateAssetsManagers(this AssetsManagers mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateQuestions(this Questions mi, QuestionsVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.TypeAnswer = vm.TyepAnswer.Value;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateLabel(this Label_Desing mi, LabelVM vm, int UserId, bool Create)
        {

            mi.TemplateName = vm.Template;
            mi.Description = vm.Description;
            mi.Active = vm.Active;
            mi.Body = vm.Body;
            mi.Description = vm.Description;

            mi.Heigth = vm.Heigth;
            mi.Width = vm.Width;
            mi.MarginX = vm.MarginX;
            mi.MarginY = vm.MarginY;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now; 
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateExpenseType(this ExpenseType expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateExpenseType(this TypeOfTransport expense, TypeOfTransportVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;
            expense.ReservationRequired = vm.ReservationRequired;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateExpenseType(this ContractExceptionService expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateExpenseType(this TypeDocumentApproval expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }

        #region Retail
        public static void UpdateBranchClassification(this BranchClassification expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateBranchType(this BranchType expense, BranchTypeVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;
            expense.NeedPriceList = vm.NeedPriceList;
            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }


        public static void UpdateTypeDevices(this TypeDevices expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateFinancial(this Financial expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateRetailTypeSale(this RetailTypeSale RTypeSale, RetailTypeSaleVM vm, int UserId, int CompanyId, bool Create)
        {
            RTypeSale.Code = vm.Code;
            RTypeSale.Name = vm.Name;
            RTypeSale.Active = vm.Active;
            RTypeSale.Description = vm.Description;
            RTypeSale.SpecificCustomer = vm.SpecificCustomer??false;
            RTypeSale.Cat_CustomerId_Fk = vm.Cat_CustomerId;
            RTypeSale.ItsAPayment = vm.ItsAPayment??false;

            RTypeSale.ItsACancel = vm.ItsACancel ?? false;
            RTypeSale.ItsALayaway = vm.ItsALayaway ?? false;
            RTypeSale.ItsAReturn = vm.ItsAReturn ?? false;

            RTypeSale.MaximumAmountPerPayment = vm.MaximumAmountPerPayment;//monto maximo por transaccion
            RTypeSale.IsChips= vm.IsChip ?? false;
            RTypeSale.IsTag = vm.IsTag ?? false;
            RTypeSale.Invoice = vm.Invoice ?? false;
            RTypeSale.Insurance = vm.Insurance ?? false;
            RTypeSale.Withdrawal = vm.Withdrawal ?? false;
            RTypeSale.Cat_ArticleId_Insurance = vm.RetailTypeSaleInsurance;
            RTypeSale.Order = vm.Order??0;
            RTypeSale.ShowPOS = vm.ShowPOS;
            RTypeSale.IsItSellingTelephoneRecharges = vm.IsItSellingTelephoneRecharges??false;
            RTypeSale.IsTheSaleInSoriana = vm.IsTheSaleInSoriana;
            RTypeSale.ItsASwap = vm.ItsASwap;
            RTypeSale.Cat_ExternalConnection_Id_FK = vm.Cat_ExternalConeccionId;

            RTypeSale.TransaccionFee = vm.TransaccionFee;
            RTypeSale.AmountTransaccionFee = vm.AmountTransaccionFee;
            RTypeSale.Cat_ArticleFeeId_FK = vm.Cat_ArticleFeeId;

            RTypeSale.ChipGiftOptional = vm.ChipGiftOptional;
            RTypeSale.IsMaxPaymentPerDay = vm.IsMaxPaymentPerDay;
            RTypeSale.MaxPaymentPerDay = vm.MaxPaymentPerDay;
            var SaleTypeItems = new List<RetailTypeSaleTypeItems>();

            SaleTypeItems = vm.TypeItems?.Select(TItem => new RetailTypeSaleTypeItems()
            {

                RetailTypeSaleId_FK = RTypeSale.Id,
                RetailTypeItems = TItem,
                Created_Date = DateTime.Now,
                Created_User = UserId
            }).ToList();
            
            RTypeSale.RetailTypeSaleTypeItems = SaleTypeItems;
            RTypeSale.FinancialCompanyData = vm.RequireFinancialCompnyData;
            var PaymentMethods = new List<RetailTypeSalePaymentMethods>();

            PaymentMethods = vm.PayMethods?.Select(PaymentMethod => new RetailTypeSalePaymentMethods()
            {
                RetailTypeSaleId_FK = RTypeSale.Id,
                RetailPaymentMethodId_FK = PaymentMethod,
                Created_Date = DateTime.Now,
                Created_User = UserId,
            }).ToList();

            RTypeSale.RetailTypeSalePaymentMethods = PaymentMethods;

            var _RetailTypeSaleSpecificItems = new List<RetailTypeSaleSpecificItems>();
            _RetailTypeSaleSpecificItems= vm.SpecificItemsSale?.Select(item => new Model.RetailTypeSaleSpecificItems()
            {
                RetailTypeSaleId_FK = RTypeSale.Id,
                Cat_ItemId_FK = item,
                Created_Date = DateTime.Now,
                Created_User = UserId,
            }).ToList();
            RTypeSale.RetailTypeSaleSpecificItems = _RetailTypeSaleSpecificItems;

            var _RetailTypeSaleFiles = new List<RetailTypeSaleFiles>();

            _RetailTypeSaleFiles = vm.TypeFiles?.Select(typeFile => new RetailTypeSaleFiles()
            {
                RetailTypeFilesId_Fk = typeFile,
                RetailTypeSaleId_FK = RTypeSale.Id,
                Created_Date = DateTime.Now,
                Created_User = UserId
            }).ToList();

            RTypeSale.RetailTypeSaleFiles = _RetailTypeSaleFiles;


            if (vm.Group!= null)
            {
               var _GroupOne = vm.Group?.Select(GroupOne => new RetailTypeSaleGroupOne()
                {
                    RetailTypeSaleId_FK = RTypeSale.Id,
                    Cat_GroupId_FK = GroupOne,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                });
                RTypeSale.RetailTypeSaleGroupOne = _GroupOne.ToList();
            }

            if (vm.SubgroupId != null)
            {
              var _SubGroup=  vm.SubgroupId?.Select(SubGroup => new RetailTypeSaleSubGroup()
                {
                    RetailTypeSaleId_FK = RTypeSale.Id,
                    Cat_SubGroupId_FK = SubGroup,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                });
                RTypeSale.RetailTypeSaleSubGroup = _SubGroup.ToList();
            }

            if (vm.ThirdGroupId!=null)
            {
              var  _SubGroupTwo = vm.ThirdGroupId?.Select(SubGroupTwo => new RetailTypeSaleSubGroupTwo()
                {
                    RetailTypeSaleId_FK = RTypeSale.Id,
                    Cat_ThirdGroupId_FK = SubGroupTwo,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                });
                RTypeSale.RetailTypeSaleSubGroupTwo = _SubGroupTwo.ToList();
            }

            ///GRUPO DE BAJA
            ///

            if (vm.Group2 != null)
            {
                List<RetailTypeSaleGroupOneDown> LstGroup = new List<RetailTypeSaleGroupOneDown>();
                RetailTypeSaleGroupOneDown G1 = new RetailTypeSaleGroupOneDown
                {
                    RetailTypeSaleId_FK = RTypeSale.Id,
                    Cat_GroupId_FK = vm.Group2.Value,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                };

                LstGroup.Add(G1);
                RTypeSale.RetailTypeSaleGroupOneDown = LstGroup;
            }

            if (vm.Subgroup2Id != null)
            {

                List<RetailTypeSaleSubGroupDown> LstGroup2 = new List<RetailTypeSaleSubGroupDown>();
                RetailTypeSaleSubGroupDown G2 = new RetailTypeSaleSubGroupDown
                {
                    RetailTypeSaleId_FK = RTypeSale.Id,
                    Cat_SubGroupId_FK = vm.Subgroup2Id.Value,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                };

                LstGroup2.Add(G2);
                RTypeSale.RetailTypeSaleSubGroupDown = LstGroup2;
            }

            if (vm.ThirdGroup2Id != null)
            {
                List<RetailTypeSaleSubGroupTwoDown> LstGroup3 = new List<RetailTypeSaleSubGroupTwoDown>();
                RetailTypeSaleSubGroupTwoDown G3 = new RetailTypeSaleSubGroupTwoDown
                {
                    RetailTypeSaleId_FK = RTypeSale.Id,
                    Cat_ThirdGroupId_FK = vm.ThirdGroup2Id.Value,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                };

                LstGroup3.Add(G3);
                RTypeSale.RetailTypeSaleSubGroupTwoDown = LstGroup3;
            }

            if (Create)
            {
                RTypeSale.Created_User = UserId;
                RTypeSale.Created_Date = DateTime.Now;
                RTypeSale.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                RTypeSale.Modified_User = UserId;
                RTypeSale.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateRetailPaymentMethod(this RetailPaymentMethod RTypeSale, RetailPaymentMethodVM vm, int UserId, int CompanyId, bool Create)
        {
            RTypeSale.Code = vm.Code;
            RTypeSale.Name = vm.Name;
            RTypeSale.Active = vm.Active;
            RTypeSale.Description = vm.Description;

            RTypeSale.RequireReference = vm.RequireReference;
            RTypeSale.RequireVoucher = vm.RequireVoucher;
            RTypeSale.TpbRequired = vm.TpbRequired;
            RTypeSale.FolioIneRequired = vm.FolioIneRequired;
            RTypeSale.Cat_CurrencyId_FK = vm.Cat_CurrencyId.Value;
            RTypeSale.ReturnFolioRequired = vm.ReturnFolioRequired;
            RTypeSale.PaymentIsElectronic = vm.PaymentIsElectronic;
            RTypeSale.IsStringReference = vm.IsStringReference;
            RTypeSale.ItsCoupon = vm.ItsCoupon;
            RTypeSale.LimitPerPayment = vm.LimitPerPayment;
            RTypeSale.ItsClubPago = vm.ItsClubPago;
            RTypeSale.ConcilationBC = vm.ConcilationBC;
            if (Create)
            {
                RTypeSale.Created_User = UserId;
                RTypeSale.Created_Date = DateTime.Now;
                RTypeSale.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                RTypeSale.Modified_User = UserId;
                RTypeSale.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateRetailTypeFiles(this RetailTypeFiles typeFiles, RetailTypeFiles newRetailTypeFiles, RetailTypeFilesVM vm, int UserId, int CompanyId, bool Create)
        {
            typeFiles.Code = vm.Code;
            typeFiles.Name = vm.Name;
            typeFiles.Active = vm.Active;
            typeFiles.Description = vm.Description;

            if (Create)
            {
                typeFiles.Created_User = UserId;
                typeFiles.Created_Date = DateTime.Now;
                typeFiles.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                typeFiles.Modified_User = UserId;
                typeFiles.Modified_Date = DateTime.Now;
            }


         
            ICollection<RetailTypeFilesExtensions> lstExtensions = new List<RetailTypeFilesExtensions>();


            vm.ListExtnsions?.ForEach(ex => lstExtensions.Add(new RetailTypeFilesExtensions()
            {
                RetailTypeFilesId_FK = typeFiles.Id,
                FileExtensionsId_FK = ex,
                Created_Date = DateTime.Now,
                Created_User = UserId,
            }));

            typeFiles.RetailTypeFilesExtensions = lstExtensions;

        }


        public static void UpdatePriceList(this PriceList priceList,int Folio, PriceListVM vm, int UserId, int CompanyId, bool Create)
        {
       
            priceList.Name = vm.Name;
            priceList.Active = vm.Active;
            priceList.Description = vm.Description;
            priceList.DateStart = vm.DateStart.Value;
            priceList.DateEnd = vm.DateEnd.Value;
            priceList.IsThisAPriceList = vm.IsThisAPriceList;
            priceList.POSMayoreo = vm.POSMayoreo;

            if (vm.Clone == false) {
                priceList.Version = vm.Version ?? 0;
                priceList.ParentPriceListId_FK = vm.ParentPriceListId;
            }
            

            if (vm.PriceListItems != null)
            {
                ICollection<PriceListItems> lstItems = new List<PriceListItems>();
                vm.PriceListItems.ToList()
                                        .ForEach(item => lstItems.Add(new PriceListItems()
                                        {
                                            Cat_PriceListId_FK = priceList.Id,
                                            Cat_ItemId_FK = item.Cat_ItemId.Value,
                                            Price = item.Price.Value,
                                            Created_Date=DateTime.Now,
                                            Created_User=UserId,
                                        }));
                priceList.PriceListItems = lstItems;
            } 

            if (Create)
            {
                priceList.Folio = Folio;
                priceList.Created_User = UserId;
                priceList.Created_Date = DateTime.Now;
                priceList.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                priceList.Modified_User = UserId;
                priceList.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateGroup_SpecialOffer(this Group_SpecialOffer Offer, Group_SpecialOfferVM vm, int UserId, int COmpanyId, bool Create)
        {
            Offer.Code = vm.Code;
            Offer.Name = vm.Name;
            Offer.Description = vm.Description;
            Offer.Active = vm.Active;
            Offer.IsItAGiftGroup = vm.IsItAGiftGroup??false;
            
            if (vm.Items != null)
            {
                List<Group_SpecialOfferItems> Items = new List<Group_SpecialOfferItems>();
                vm.Items.Where(a => a.Selected).Distinct().ToList()?.ForEach(item => Items.Add(new Group_SpecialOfferItems()
                {
                    Cat_Group_SpecialOfferId_FK = Offer.Id,
                    Cat_ItemId_FK = item.ItemId.Value,
                    Created_Date=DateTime.Now,
                    Created_User=UserId
                }));

                Offer.Group_SpecialOfferItems = Items;
            }

            if (Create)
            {
                Offer.Cat_CompanyId_FK = COmpanyId;
                Offer.Created_Date = DateTime.Now;
                Offer.Created_User = UserId;

            }
            else
            {
                Offer.Modified_Date = DateTime.Now;
                Offer.Modified_User = UserId;
            }
        }

        public static void UpdateSpecialOffer(this SpecialOffer Offer, SpecialOfferVM vm, int UserId, int CompanyId, bool Create)
        {
            
            Offer.Name = vm.Name;
            Offer.DateStart = vm.DateStart.Value;
            Offer.DateEnd = vm.DateEnd.Value;
            Offer.Active = vm.Active;
            Offer.Description = vm.Description;


            List<SpecialOfferDays> SO_SpecialOfferDays = new List<SpecialOfferDays>();

            if (vm.Days != null)
            {
                foreach (var item in vm.Days.Where(a => a.Enable == true).ToList())
                {
                    SO_SpecialOfferDays.Add(new SpecialOfferDays()
                    {
                        Day = item.Day,
                        Created_Date = DateTime.Now,
                        Created_User = UserId

                    });
                }
            }

            Offer.SpecialOfferDays = SO_SpecialOfferDays;

            List<SpecialOfferItems> _SpecialOfferItems = new List<SpecialOfferItems>();

            foreach (var item in vm.Items)
            {
                var SpecialOfferItem = new SpecialOfferItems()
                {
                    Cat_GroupSpecialOfferId_FK = item.Cat_GroupSpecialOfferId.Value,
                    SpecialOffer_Quantity = item.SpecialOffer_Quantity.Value,
                    Created_Date = DateTime.Now,
                    Created_User = UserId,
                };

                List<SpecialOfferItemsGift> gifts = new List<SpecialOfferItemsGift>();
                foreach (var gift in item.SpecialOfferItemGifts)
                {
                    gifts.Add(new SpecialOfferItemsGift()
                    {
                        Cat_GroupGiftId_Fk = gift.Cat_GroupGiftId.Value,
                        Gift_Quantity = gift.Gift_Quantity.Value
                    });
                }
                SpecialOfferItem.SpecialOfferItemsGift = gifts;

                _SpecialOfferItems.Add(SpecialOfferItem);
            }

            Offer.SpecialOfferItems = _SpecialOfferItems;

            if (vm.SpecificCustomers != null)
            {
                List<SpecialOfferSpecificCustomers> Providers = new List<SpecialOfferSpecificCustomers>();

                foreach(var provider in vm.SpecificCustomers.Where(a=>a.Enable))
                {
                    Providers.Add(new SpecialOfferSpecificCustomers() { 
                    Cat_CustomerId_FK=provider.CustomerId.Value
                    });
                }
                Offer.SpecialOfferSpecificCustomers = Providers;
            }

            if (vm.SpecificWarehouses != null)
            {
                List<SpecialOfferSpecificWarehouses> Warehouses = new List<SpecialOfferSpecificWarehouses>();

                foreach (var warehouse in vm.SpecificWarehouses.Where(a => a.Enable))
                {
                    Warehouses.Add(new SpecialOfferSpecificWarehouses()
                    {
                        WHS_WarehouseId_FK = warehouse.WarehouseId.Value
                    });
                }
                Offer.SpecialOfferSpecificWarehouses = Warehouses;
            }

            if (Create)
            {
                Offer.Cat_CompanyId_FK = CompanyId;
                Offer.Created_Date = DateTime.Now;
                Offer.Created_User = UserId;

            }
            else
            {
                Offer.Modified_Date = DateTime.Now;
                Offer.Modified_User = UserId;
            }
        }

        public static void UpdateRetailReasonForCancellation(this RetailReasonForCancellation retailReason, RetailReasonForCancellationVM vm, int UserId, int CompanyId, bool Create)
        {
            retailReason.Code = vm.Code;
            retailReason.Name = vm.Name;
            retailReason.Active = vm.Active;
            retailReason.Description = vm.Description;
            retailReason.TypeOperation_CancelReason =(TypeOperation_CancelReason) vm.TypeOperation_CancelReason.Value;


            if (Create)
            {
                retailReason.Created_User = UserId;
                retailReason.Created_Date = DateTime.Now;
                retailReason.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                retailReason.Modified_User = UserId;
                retailReason.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateRetail_DownPaymentRanges(this Retail_DownPaymentRanges DownPayment, Retail_DownPaymentRangesVM vm, int UserId, int CompanyId, bool Create)
        {
          
            DownPayment.Active = vm.Active;
            DownPayment.Description = vm.Description;
            DownPayment.Min = vm.Min;
            DownPayment.Max = vm.Max;


            if (Create)
            {
                DownPayment.Created_User = UserId;
                DownPayment.Created_Date = DateTime.Now;
                DownPayment.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                DownPayment.Modified_User = UserId;
                DownPayment.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateRetail_DownPRangeFinancial(this Retail_DownPRangeFinancial retailReason, Retail_DownPRangeFinancialVM vm, int UserId, int CompanyId, bool Create)
        {

            retailReason.Retail_DownPaymentRangesId_FK = vm.Retail_DownPaymentRangesId.Value;
            retailReason.Financial = vm.Financial.Value;
            retailReason.PercentageDiscount = vm.PercentageDiscount;
            retailReason.Coupon = vm.Coupon;
            retailReason.Active = vm.Active;
            retailReason.Description = vm.Description;
            retailReason.DiscountPercentage_Amount = vm.DiscountPercentage_Amount;

            if(vm.NoExpirationDate)
            {
                retailReason.DateStart = null;
                retailReason.DateEnd = null;
            }
            else
            {
                retailReason.DateStart = vm.DateStart;
                retailReason.DateEnd = vm.DateEnd;
            }

            if (Create)
            {
                retailReason.Created_User = UserId;
                retailReason.Created_Date = DateTime.Now;
                retailReason.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                retailReason.Modified_User = UserId;
                retailReason.Modified_Date = DateTime.Now;
            }
        }


        public static List<Retail_DownPRangeFinancialWhs> AddReatil_DownPRangeFWHS(IEnumerable<int> WarehousesId,int Retail_downPId, int CompanyId, int UserId)
        {

            var DownP_warehouses = new List<Retail_DownPRangeFinancialWhs>();
           


            if (WarehousesId != null && WarehousesId.Count() > 0)
            {

                DownP_warehouses = WarehousesId.Select(a => new Retail_DownPRangeFinancialWhs
                {
                    Cat_Retail_DownPRangeFinancialId_FK = Retail_downPId,
                    WHS_WarehouseId_FK = a,
                    Created_Date = DateTime.Now,
                    Created_User = UserId
                }).ToList();
            }

            return DownP_warehouses;
        }

        public static void UpdatePayjoyModel(this Retail_PayjoyModel expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }
        #endregion

        #region Credit


        public static void UpdateCre_Inversionista(this Cre_Inversionista Inversionista, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            Inversionista.Code = vm.Code;
            Inversionista.Name = vm.Name;
            Inversionista.Active = vm.Active;
            Inversionista.Description = vm.Description;

            if (Create)
            {
                Inversionista.Created_User = UserId;
                Inversionista.Created_Date = DateTime.Now;
                Inversionista.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                Inversionista.Modified_User = UserId;
                Inversionista.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateSocioCredit(this Cre_Socio mi, SocioCreditVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Email = vm.Email;
            //mi.Cre_ConvenioIdFk = vm.Cre_ConvenioId.Value;
            if (vm.ConveniosId.Count > 0)
            {
                if (mi.Cre_SocioConvenios == null)
                    mi.Cre_SocioConvenios = new List<Cre_SocioConvenios>();
                foreach (var item in vm.ConveniosId)
                {
                    mi.Cre_SocioConvenios.Add(new Cre_SocioConvenios()
                    {
                        Cat_Cre_ConvenioId_FK = item,
                        Cat_Cre_SocioId_FK = mi.Id,
                        Created_Date = DateTime.Now,
                        Created_User = UserId
                    });
                }
            }

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateConvenioCredit(this Cre_Convenio mi, ConvenioCreditVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.CapitalConvenioEnCreditos = 0;
            mi.CapitalConvenioFraude = 0;
            mi.CapitalDisponibleConvenio = 0;
            mi.CapitalTotalConvenio = 0;
            //mi.Cre_InversionistaId_Fk = vm.Cre_InversionistaId.Value;

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        #endregion
        public static void UpdateZone(this Zone mi, ZoneVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateDivision(this Division mi, DivisionVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdatePlaza(this Plaza mi, PlazaVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Legend = vm.Legend; 

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }


        public static void UpdatePPAP(this RQ_PPAP mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateMissing(this Missing mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateWeekly(this RetailPayWeekly mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateRetailDownPaymentPercentages(this RetailDownPaymentPercentages mi, DownPaymentPercentagesVM vm, int UserId, int CompanyId, bool Create)
        {
            mi.Cat_GroupId_FK = vm.GroupId.Value;
            mi.Description = vm.Description;
            mi.Percentage = vm.Percentage.Value;
            mi.Days = vm.Days.Value;
            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
             
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateRetailExternalSKU(this CellPhoneMinutes mi, CellPhoneMinutesVM vm, int UserId, int CompanyId, bool Create)
        {
            mi.Operator = vm.Operator;
            mi.Category = vm.Category;
            mi.Description = vm.Description;
            mi.TRXTYPE = vm.TRXTYPE;
            mi.TRXSUBTYPE = vm.TRXSUBTYPE;

            mi.Value = vm.Value;
            mi.Amount = vm.Amount;
            mi.ValidityInDays = vm.ValidityInDays;
            
            mi.Description = vm.Description;
            mi.Active = vm.Active;
            mi.TAE = vm.TAE;
            mi.Sku = vm.Sku;

            if (Create)
            {
                mi.Cat_CompanyId_FK = CompanyId;
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;

            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }


        public static void UpdateInsaurceVM(this Model.Insaurce mi, InsaurceVM vm, int UserId, int CompanyId, bool Create)
        {
          
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.RangePrice1 = vm.RangePrice1;
            mi.RangePrice2 = vm.RangePrice2;
            mi.PayYear = vm.PayYear;
            mi.PayMonth = vm.PayMonth;
            mi.PayWeek = vm.PayWeek;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateFileExtensions(this FileExtensions mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateClassification6(this Classification_6 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification7(this Classification_7 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification8(this Classification_8 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification9(this Classification_9 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification10(this Classification_10 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification11(this Classification_11 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification12(this Classification_12 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification13(this Classification_13 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification14(this Classification_14 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassification15(this Classification_15 mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }


        public static void UpdateHitchVM(this Model.PayJoy_Discount_Tab  mi, PayJoy_Discount_TabVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Active = vm.Active;
            mi.Min = vm.Min;
            mi.Max = vm.Max;
            mi.PercentageDiscount = vm.PercentageDiscount;
            mi.Coupon = vm.Coupon;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateDiscounts(this Discounts expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                expense.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateTypeOfAssetDisposal(this TypeOfAssetDisposal expense, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {
            expense.Code = vm.Code;
            expense.Name = vm.Name;
            expense.Active = vm.Active;
            expense.Description = vm.Description;

            if (Create)
            {
                expense.Created_User = UserId;
                expense.Created_Date = DateTime.Now;
                
            }
            else
            {
                expense.Modified_User = UserId;
                expense.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateClassificationVale(this ClassificationVale mi, ClassificationValeVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            mi.Cat_GroupValeId_FK = vm.GroupValeId_FK;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateFiscalAddress(this FiscalAddress mi, FiscalAddressVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.RFC = vm.RFC;
            mi.LegalName = vm.LegalName;
            mi.Cat_CityId_FK = vm.Cat_CityId;
            mi.Street = vm.Street;
            mi.OutdoorNumber = vm.OutdoorNumber;
            mi.InteriorNumber = vm.InteriorNumber;
            mi.ReferenceStreet = vm.ReferenceStreet;
            mi.Colony = vm.Colony;
            mi.PostalCode = vm.PostalCode;
            mi.Active = vm.Active;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }


        public static void UpdateGroupVale(this GroupVale mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateRegionDestination(this RegionDestination mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateReciveFrom(this ProviderReciveFrom cst, ProviderReciveFromVM cstVM, int UserID, bool Create)
        {
          
            cst.Cat_CityId_FK = cstVM.Cat_CityId.Value;
            cst.Street = cstVM.Street;
            cst.OutdoorNumber = cstVM.OutdoorNumber;
            cst.InteriorNumber = cstVM.InteriorNumber;
            cst.ReferenceStreet = cstVM.ReferenceStreet;
            cst.Colony = cstVM.Colony;
            cst.PostalCode = cstVM.PostalCode;
            cst.Active = cstVM.Active;

            if (Create)
            {
                cst.Cat_ProviderId_FK = cstVM.Cat_ProviderId.Value;
                cst.Created_User = UserID;
                cst.Created_Date = DateTime.Now;
            }
            else
            {
                cst.Modified_User = UserID;
                cst.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateWorkFlowType(this Cre_WorkFlow_Type workFlowType, WorkFlowTypeVM vm, int UserId, int CompanyId, bool New)
        {
            workFlowType.Code = vm.Code;
            workFlowType.Name = vm.Name;
            workFlowType.Active = vm.Active;
            workFlowType.Description = vm.Description;

            if (New)
            {
                workFlowType.Created_User = UserId;
                workFlowType.Created_Date = DateTime.Now;
                workFlowType.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                workFlowType.Modified_User = UserId;
                workFlowType.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateWorkFlowTypeEvent(this Cre_WorkFlow_TypeEvent workFlowTypeEvent, WorkFlowTypeEventVM vm, int UserId, int CompanyId, bool New)
        {
            workFlowTypeEvent.Code = vm.Code;
            workFlowTypeEvent.Name = vm.Name;
            workFlowTypeEvent.Active = vm.Active;
            workFlowTypeEvent.Description = vm.Description;
            workFlowTypeEvent.Cre_CreWorkFlowTypeId_FK = vm.WorkFlowTypeId.Value;

            if (New)
            {
                workFlowTypeEvent.Created_User = UserId;
                workFlowTypeEvent.Created_Date = DateTime.Now;
                workFlowTypeEvent.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                workFlowTypeEvent.Modified_User = UserId;
                workFlowTypeEvent.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdatePol_Diario(this Pol_Diario pd, GenericCatalogVM vm, int UserId, int CompanyId, bool New)
        {
            pd.Code = vm.Code;
            pd.Name = vm.Name;
            pd.Active = vm.Active;
            pd.Description = vm.Description;

            if (New)
            {
                pd.Created_User = UserId;
                pd.Created_Date = DateTime.Now;
                pd.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                pd.Modified_User = UserId;
                pd.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateOperatingExpenseGroup(this OperatingExpenseGroup mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateArticleGroupEcommerce(this Ecommerce_Cat_Group mi, GenericCatalogVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
  

        public static void UpdateArticleGroup2Ecommerce(this Ecommerce_Cat_SubGroup mi, EcommerceCatSubGroupVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateArticleGroup3Ecommerce(this Ecommerce_Cat_ThirdGroup mi, Ecommerce_Cat_ThirdGroupVM vm, int UserId, int CompanyId, bool New)
        {
            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;
          

            if (New)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification1(this Ecommerce_Classification_1 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification2(this Ecommerce_Classification_2 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification3(this Ecommerce_Classification_3 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification4(this Ecommerce_Classification_4 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification5(this Ecommerce_Classification_5 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification6(this Ecommerce_Classification_6 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification7(this Ecommerce_Classification_7 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification8(this Ecommerce_Classification_8 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification9(this Ecommerce_Classification_9 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification10(this Ecommerce_Classification_10 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification11(this Ecommerce_Classification_11 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification12(this Ecommerce_Classification_12 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification13(this Ecommerce_Classification_13 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification14(this Ecommerce_Classification_14 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
        public static void UpdateEcommerceClassification15(this Ecommerce_Classification_15 mi, EcommerceClassficationVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdatePriority(this Priority mi, PriorityVM vm, int UserId, int CompanyId, bool Create)
        {

        
            mi.Name = vm.Name;
            mi.Level = vm.Level;
            mi.Active = vm.Active;
          

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateBarCodesFromProviders(this BarCodesFromProviders mi, GenericCatalogVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Name;
            mi.Name = vm.Name;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

        public static void CreateApiKey(this ApiKey mi, ApiKeyVM vm, int UserId, int CompanyId, bool Create)
        {

           
            mi.Key = vm.Key;
            mi.Active = vm.Active;
            mi.Description = vm.Description;

            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
                mi.Cat_CompanyId_FK = CompanyId;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }

    }
}