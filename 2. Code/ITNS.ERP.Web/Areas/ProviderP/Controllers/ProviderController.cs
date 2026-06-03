using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Serialization;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.IO;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Services;
using System.Data.Entity;
using ITNS.ERP.Web.ViewModels.PickingList;
using ITNS.ERP.Data.Extensions.PickingList;
using ExcelDataReader;
using System.Data;
using ITNS.ERP.Web.ConsultaCFDI;
using System.Xml;
using System.Xml.Linq;
using System.Web.Script.Serialization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.ProviderP.Controllers
{
    public class ProviderController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<PPInvoiceFile> _PPInvoiceFileRepository;
        private readonly IEntityBaseRepository<PPInvoiceOC> _PPInvoiceOCRepository;
        private readonly IEntityBaseRepository<PPInvoiceCP> _PPInvoiceCPRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<PPInvoicePIK> _PPInvoicePIKRepository;
        private readonly IEntityBaseRepository<PPInvoiceCN> _PPInvoiceCNRepository;
        private readonly IEntityBaseRepository<Warehouse> _Warehouse;
        private readonly IEntityBaseRepository<TypeInvoiceProvider> _TypeInvoiceProvider;
        private readonly IEntityBaseRepository<ProviderAccountExpense> _ProviderAccountExpense;
        private readonly IEntityBaseRepository<SAT_TaxRegime> _SAT_TaxRegime;
        private readonly IEntityBaseRepository<Kpi_CenterCostExp> _Kpi_CenterCostExp;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<OperatingExpenseGroup> _ExpenseGroupRepository;


        #endregion

        #region Constructor 
        public ProviderController(
            IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<PPInvoiceFile> PPInvoiceFileRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            , IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<PPInvoicePIK> PPInvoicePIKRepository
            , IEntityBaseRepository<PPInvoiceCN> PPInvoiceCNRepository
            , IEntityBaseRepository<PPInvoiceCP> PPInvoiceCPRepository
            , IEntityBaseRepository<Warehouse> Warehouse
            , IEntityBaseRepository<ProviderAccountExpense> ProviderAccountExpense
            , IEntityBaseRepository<TypeInvoiceProvider> TypeInvoiceProvider
            , IEntityBaseRepository<SAT_TaxRegime> SAT_TaxRegime
            , IEntityBaseRepository<Kpi_CenterCostExp> Kpi_CenterCostExp
            , IComboBox IComboBox
            , INotificationServices NotificationServices
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork
            , IEntityBaseRepository<PPInvoiceOC> PPInvoiceOCRepository
            , IEntityBaseRepository<OperatingExpenseGroup> ExpenseGroupRepository
            ) : base(unitOfWork)
        {
            _Kpi_CenterCostExp = Kpi_CenterCostExp;
            _ProviderAccountExpense = ProviderAccountExpense;
            _TypeInvoiceProvider = TypeInvoiceProvider;
            _Warehouse = Warehouse;
            _PPInvoiceCNRepository = PPInvoiceCNRepository;
            _PPInvoicePIKRepository = PPInvoicePIKRepository;
            _PickingListRepository = PickingListRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _CompanyRepository = CompanyRepository;
            _ProviderRepository = ProviderRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _PPInvoiceFileRepository = PPInvoiceFileRepository;
            _UserRepository = UserRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
            _CurrencyRepository = CurrencyRepository;
            _IPolicyService = IPolicyService;
            _PPInvoiceOCRepository = PPInvoiceOCRepository;
            _ParameterRepository = ParameterRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _PPInvoiceCPRepository = PPInvoiceCPRepository;
            _SAT_TaxRegime = SAT_TaxRegime;
            _ExpenseGroupRepository = ExpenseGroupRepository;
        }
        #endregion

        #region Action          
        public ActionResult PurchaseOrders()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/PurchaseOrders";

            ICollection<ProviderPVM> Result = new List<ProviderPVM>();
            ViewBag.National = false;
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            try
            {
                DateTime StartDate = DateTime.Now.AddMonths(-3);
                DateTime EndDate = DateTime.Now.AddDays(1);
                if (User.IsInRole("Proveedor"))
                {
                    User us = _UserRepository.GetSingle(s => s.Id == CurrentUserId);
                    Provider pro = _ProviderRepository.GetSingle(s => s.RFC == us.UserName);
                    foreach (var item in _PurchaseOrderRepository.GetAll()
                        .Where(w => w.Sys_PurchaseStatusId_FK == 24
                        && w.Cat_CompanyId_FK == CurrentCompanyId
                        && w.Provider.RFC == us.UserName
                        && (w.RequiredDate >= StartDate && w.RequiredDate <= EndDate)))
                        Result.Add(new ProviderPVM(item, prefixPO));
                    if (pro != null)
                        ViewBag.National = pro.Foreign;
                }
                else
                {
                    foreach (var item in _PurchaseOrderRepository.GetAll()
                        .Where(w => w.Sys_PurchaseStatusId_FK == 24
                        && w.Cat_CompanyId_FK == CurrentCompanyId
                        && (w.RequiredDate >= StartDate && w.RequiredDate <= EndDate)))
                        Result.Add(new ProviderPVM(item, prefixPO));

                }
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PurchaseOrders(DateTime DateStart, DateTime DateEnd)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/PurchaseOrders";

            ICollection<ProviderPVM> Result = new List<ProviderPVM>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.National = false;

            try
            {
                if (User.IsInRole("Proveedor"))
                {
                    User us = _UserRepository.GetSingle(s => s.Id == CurrentUserId);
                    Provider pro = _ProviderRepository.GetSingle(s => s.RFC == us.UserName);
                    foreach (var item in _PurchaseOrderRepository.GetAll()
                        .Where(w => w.Sys_PurchaseStatusId_FK == 24
                        && w.Cat_CompanyId_FK == CurrentCompanyId
                        && w.Provider.RFC == us.UserName
                        && (w.RequiredDate >= DateStart && w.RequiredDate <= DateEnd)
                        ))
                        Result.Add(new ProviderPVM(item, prefixPO));
                    if (pro != null)
                        ViewBag.National = pro.Foreign;
                }
                else
                {
                    foreach (var item in _PurchaseOrderRepository.GetAll().Where(w => w.Sys_PurchaseStatusId_FK == 24
                        && w.Cat_CompanyId_FK == CurrentCompanyId
                        && (w.RequiredDate >= DateStart && w.RequiredDate <= DateEnd)))
                        Result.Add(new ProviderPVM(item, prefixPO));

                }
            }
            catch { }

            return View(Result); ;
        }

        public ActionResult Invoice()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            DateTime EndDate = DateTime.Now.AddMonths(1).AddDays(-1);
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            int PolicyClass = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).PolicyClass;

            var CompanyConfig = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                  .Include(a=>a.CompanySystemAlteration)
                                                  .AsNoTracking()
                                                  .FirstOrDefault()
                                                  .CompanySystemAlteration;

            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.TypeinvoiceNC = _IComboBox.GetTypeinvoiceProviderNC(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.ExpensesPurchaseOrder = CompanyConfig.ExpensesPurchaseOrder;
            ViewBag.Branch = CompanyConfig.Branch;
            ViewBag.PP_ProviderAccount = CompanyConfig.PP_ProviderAccount;
            ViewBag.DefaultLanguaje = CompanyConfig.DefaultLanguaje;


            ViewBag.Aut_Flete = User.IsInRole("Aut_Flete");
            ViewBag.Aut_Almacenaje = User.IsInRole("Aut_Almacenaje");
            ViewBag.Aut_Importacion = User.IsInRole("Aut_Importacion");
            ViewBag.WayToPay = _IComboBox.GetWayToPayByCode(true);
            ViewBag.PaymentMethod = _IComboBox.GetPaymentMethodByCode(true);
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            if (PolicyClass == 1)
                ViewBag.TypeinvoiceProvider = _IComboBox.GetSubGroupPP(CurrentCompanyId, true).ToList();
            else

                ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
                   w.Value != Const_TypeInvoceProvider.Anticipo + ""
                   && w.Value != Const_TypeInvoceProvider.producto + ""
                   && w.Value != 27 + "");
            ViewBag.EnableGroupExpense = CompanyConfig.PPInvoiceGroupClassifier;


            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Invoice(DateTime DateStart, DateTime DateEnd, int? Status, int? Currency, int? Provider, List<int> GroupId,
            int Received, int Policy, int PurchaseOrder, int? TypeInvoice, string WayToPay, string PaymentMethod, int Invoce, int? PurchaseOrderId, int? CreatedById)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";

            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            int PolicyClass = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).PolicyClass;

            var CompanyConfig = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                .Include(a => a.CompanySystemAlteration)
                                                .AsNoTracking()
                                                .FirstOrDefault()
                                                .CompanySystemAlteration;


            ViewBag.Status = _IComboBox.GetStatusPPInvoice();
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Typeinvoice = _IComboBox.GetTypeinvoiceProvider(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.ExpensesPurchaseOrder = CompanyConfig.ExpensesPurchaseOrder;
            ViewBag.Branch = CompanyConfig.Branch;
            ViewBag.PP_ProviderAccount = CompanyConfig.PP_ProviderAccount;
            ViewBag.DefaultLanguaje = CompanyConfig.DefaultLanguaje;
            ViewBag.Aut_Flete = User.IsInRole("Aut_Flete");
            ViewBag.Aut_Almacenaje = User.IsInRole("Aut_Almacenaje");
            ViewBag.Aut_Importacion = User.IsInRole("Aut_Importacion");
            ViewBag.WayToPay = _IComboBox.GetWayToPayByCode(true);
            ViewBag.PaymentMethod = _IComboBox.GetPaymentMethodByCode(true);
            ViewBag.User = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.EnableGroupExpense = CompanyConfig.PPInvoiceGroupClassifier;


            DateEnd = new DateTime(DateEnd.Year, DateEnd.Month, DateEnd.Day, 23, 29, 00);

            if (PolicyClass == 1)
                ViewBag.TypeinvoiceProvider = _IComboBox.GetSubGroupPP(CurrentCompanyId, true).ToList();
            else

                ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
                   w.Value != Const_TypeInvoceProvider.Anticipo + ""
                   && w.Value != Const_TypeInvoceProvider.producto + ""
                   && w.Value != 27 + "");

            if (GroupId == null)
                GroupId = new List<int>();
            try
            {
                List<SelectListItem> Prov = new List<SelectListItem>();
                int? UserId = null;
                if (User.IsInRole("Facturas_Propias") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    UserId = CurrentUserId;
                if (!User.IsInRole("Aut_Flete") && !User.IsInRole("Aut_Almacenaje") && !User.IsInRole("Aut_Importacion"))
                {
                    var InvoicesData = _PPInvoiceRepository.FindBy(w => w.Cat_CompanyId_FK == CurrentCompanyId
                              && (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd)
                              && w.Advance == false

                              && (w.PP_InvoiceStatusID_FK == Status || Status == null)
                              && (w.Cat_CurrencyId_FK == Currency || Currency == null)
                              && (w.Cat_ProviderId_FK == Provider || Provider == null)
                              && (w.SAT_WayToPay == WayToPay || WayToPay == null || WayToPay == "")
                              && (w.SAT_PaymentMethod == PaymentMethod || PaymentMethod == null || PaymentMethod == "")
                              && (w.Cat_TypeInvoiceId_FK == TypeInvoice || TypeInvoice == null)
                              && (w.Created_User == CreatedById || CreatedById == null)
                              && w.Provider.ProviderGroup.Any(s => (GroupId.Contains(s.Cat_GroupId_FK)) || GroupId.Count() == 0)
                              && (PurchaseOrderId == null || w.PPInvoiceOC.Any(a => a.PO_PurchaseOrderId_FK == PurchaseOrderId))
                              && ((PurchaseOrder == 1 && w.PPInvoiceOC.Count == 0 && w.PPInvoicePIK.Count == 0 && w.PPInvoiceWAR.Count == 0 && w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 13 && w.TipoDeComprobante != "P") ||
                              (PurchaseOrder == 2 && (w.PPInvoiceOC.Count != 0 || w.PPInvoicePIK.Count != 0 || w.PPInvoiceWAR.Count != 0) && w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 13 && w.TipoDeComprobante != "P") ||
                              PurchaseOrder == 0)
                              && (Invoce == 0 || (Invoce == 1 && w.CreditNote == false && w.InvoiceCP == false) || (Invoce == 2 && w.CreditNote == true) || (Invoce == 3 && w.InvoiceCP == true))
                              && ((w.FromPortalP && (UserId == null || w.Provider.Id == UserId)) || (!w.FromPortalP && (UserId == null || w.Created_User == UserId))))
                        .ToList();

                    foreach (var item in InvoicesData.AsParallel())
                    {
                        var ppInv = new PPInvoiceVM(item, prefixPO, CurrentPortalPURL, false);
                        if (ppInv.FromPortalP || ppInv.Third_Parties)
                            ppInv.Policy = _SyncPOLRepository.GetAll().Any(s => s.ReferenceId == ppInv.ID && (s.Sys_PolicyProcessTypeId_FK == 220
                            || s.Sys_PolicyProcessTypeId_FK == 221
                            || s.Sys_PolicyProcessTypeId_FK == 222
                            || s.Sys_PolicyProcessTypeId_FK == 224
                            || s.Sys_PolicyProcessTypeId_FK == 223));
                        Result.Add(ppInv);
                    }
                }
                else
                {
                    var InvoiceData2 = _PPInvoiceRepository.FindBy(w => w.Cat_CompanyId_FK == CurrentCompanyId
                              && (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd)
                              && w.Advance == false
                              && (w.PP_InvoiceStatusID_FK == Status || Status == null)
                              && (w.Cat_CurrencyId_FK == Currency || Currency == null)
                              && (w.Cat_ProviderId_FK == Provider || Provider == null)
                              && (w.SAT_WayToPay == WayToPay || WayToPay == null || WayToPay == "")
                              && (w.SAT_PaymentMethod == PaymentMethod || PaymentMethod == null || PaymentMethod == "")
                              && (w.Cat_TypeInvoiceId_FK == TypeInvoice || TypeInvoice == null)
                              && (w.Created_User == CreatedById || CreatedById == null)
                              && (w.Provider.ProviderGroup.Any(s => GroupId.Contains(s.Cat_GroupId_FK)) || GroupId.Count() == 0)
                              && (PurchaseOrderId == null || w.PPInvoiceOC.Any(a => a.PO_PurchaseOrderId_FK == PurchaseOrderId))
                              && ((PurchaseOrder == 1 && w.PPInvoiceOC.Count == 0 && w.PPInvoicePIK.Count == 0 && w.PPInvoiceWAR.Count == 0 && w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 13 && w.TipoDeComprobante != "P") ||
                              (PurchaseOrder == 2 && (w.PPInvoiceOC.Count != 0 || w.PPInvoicePIK.Count != 0 || w.PPInvoiceWAR.Count != 0) && w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 13 && w.TipoDeComprobante != "P") ||
                              PurchaseOrder == 0)
                              && (Invoce == 0 || (Invoce == 1 && w.CreditNote == false && w.InvoiceCP == false) || (Invoce == 2 && w.CreditNote == true) || (Invoce == 3 && w.InvoiceCP == true))
                              && ((w.FromPortalP && (UserId == null || w.Provider.Id == UserId)) || (!w.FromPortalP && (UserId == null || w.Created_User == UserId)))
                            ).ToList();

                    foreach (var item in InvoiceData2.AsParallel())
                    {
                        var ppInv = new PPInvoiceVM(item, prefixPO, CurrentPortalPURL, true);
                        if (ppInv.FromPortalP || ppInv.Third_Parties)
                            ppInv.Policy = _SyncPOLRepository.GetAll().Any(s => s.ReferenceId == ppInv.ID && (s.Sys_PolicyProcessTypeId_FK == 220
                            || s.Sys_PolicyProcessTypeId_FK == 221
                            || s.Sys_PolicyProcessTypeId_FK == 222
                            || s.Sys_PolicyProcessTypeId_FK == 224
                            || s.Sys_PolicyProcessTypeId_FK == 223));
                        Result.Add(ppInv);
                    }
                }

                if (Received == 1)
                    Result = Result.Where(w => w.ReceptionDate.Count() == 0 && (w.Complement == false && w.CreditNote == false && w.Tax == false)).ToList();
                if (Received == 2)
                    Result = Result.Where(w => w.ReceptionDate.Count() != 0 && (w.Complement == false && w.CreditNote == false && w.Tax == false)).ToList();

                if (Policy == 1)
                    Result = Result.Where(w => w.Policy == false && w.StatusID != 9 && w.StatusID != 13).ToList();
                if (Policy == 2)
                    Result = Result.Where(w => w.Policy == true).ToList();

            }
            catch (Exception E)
            { }

            return View(Result);
        }

        public ActionResult NewComplementInv()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PaymentMethod = _IComboBox.GetPaymentMethodByCode(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPayByCode(true);
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Factura_Productos_Alta = User.IsInRole("Factura_Productos_Alta");

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PP_ProviderAccount;
            ViewBag.PolicyClass = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).PolicyClass;
            if (ViewBag.PolicyClass != 1)
            {
                ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
                Result.Complement = 1;
            }
            else
            {
                ViewBag.TypeinvoiceProvider = null;
                Result.Complement = 0;
            }

            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewComplementInv(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PaymentMethod = _IComboBox.GetPaymentMethodByCode(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPayByCode(true);
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Factura_Productos_Alta = User.IsInRole("Factura_Productos_Alta");

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PP_ProviderAccount;
            ViewBag.PolicyClass = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).PolicyClass;
            if (ViewBag.PolicyClass != 1)
                ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
            else
                ViewBag.TypeinvoiceProvider = null;

            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
            try
            {

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Third_Parties && (vm.Provider == "" || vm.Provider == null))
                    ModelState.AddModelError("Provider", Resource.Required);

                if (vm.Tax)
                {
                    if (vm.Amount != (vm.IVA + vm.Tax_Amount))
                    {
                        ModelState.AddModelError("IVA", Resource.PP_IVAError);
                        ModelState.AddModelError("Tax_Amount", Resource.PP_IVAError);
                    }
                    if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                    {
                        if (_PPInvoiceRepository.GetAll().Any(a => a.Tax == true && a.InvoiceFolio == vm.FolioInvoice && a.Cat_ProviderId_FK == vm.ProviderId && a.PP_InvoiceStatusID_FK != 9))
                        {
                            ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("FolioInvoice", Resource.Required);
                    }
                }

                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                    if (vm.pdf == null)
                    {
                        ModelState.AddModelError("pdf", Resource.Required);
                        ModelState.AddModelError("", "PDF: " + Resource.Required);
                    }
                }
                else
                {

                    if (vm.Amount == 0)
                        ModelState.AddModelError("Amount", Resource.Required);
                    if (vm.CurrencyId == null)
                        ModelState.AddModelError("CurrencyId", Resource.Required);

                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                }
                if (ViewBag.Branch)
                {
                    if ((vm.JsonBranchExpense == "" || vm.JsonBranchExpense == null) && vm.Complement == 1)
                        ModelState.AddModelError("", Resource.BranchOffice + " " + Resource.Required);
                }

                if (!_ProviderRepository.GetAll().Any(a => a.Id == vm.ProviderId && a.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    ModelState.AddModelError("", "La factura no corresponde a la compañia seleccionada.");
                }

                //se validarna nombres de archivos sean unicos, se estan sobre escribiendo
                if (ModelState.IsValid)
                {

                    if (vm.xml != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.xml.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.xml.FileName));

                    }

                    if (vm.pdf != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }

                    if (vm.Other != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }
                }

                if (ModelState.IsValid)
                {
                    PPInvoice NewInvoice = new PPInvoice();
                    if (ViewBag.Branch)
                    {
                        if (vm.JsonBranchExpense != "" && vm.JsonBranchExpense != null && vm.Complement == 1)
                        {
                            var ListItem = new JavaScriptSerializer().
                              Deserialize<List<PPInvoiceBranchVM>>(vm.JsonBranchExpense);

                            decimal Aextra = 0;
                            if (vm.AmountExtra != 0)
                            {
                                Aextra = vm.AmountExtra / ListItem.Count();
                            }
                            foreach (var i in ListItem)
                            {
                                PPInvoiceBranch WD = new PPInvoiceBranch();
                                WD.War_WarehouseId_FK = i.BranchOfficeId;
                                WD.Expense_Amount = i.Expenses+ Aextra;
                                NewInvoice.PPInvoiceBranch.Add(WD);

                            }
                        } 
                    }

                    NewInvoice.Cat_AccountExpense_Id_FK = vm.ExpenseAccountId;
                    NewInvoice.Advance = false;
                    NewInvoice.Warranty = 0;
                    NewInvoice.Third_Parties = vm.Third_Parties;
                    NewInvoice.Sol_Paid = vm.Sol_Paid;
                    if (prov.Indirect)
                        NewInvoice.Complement = true;
                    if (vm.Third_Parties)
                        NewInvoice.Complement = true;
                    if (vm.Tax)
                    {
                        NewInvoice.Complement = true;
                        NewInvoice.Pedimento = true;
                    }

                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    NewInvoice.UsedPediment = false;

                    if (vm.xml != null)
                    {
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;

                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            Comprobante40 ds = new Comprobante40();
                            XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                            ds = (Comprobante40)serial.Deserialize(vm.xml.InputStream);
                            Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);

                            if (!_CompanyRepository.GetAll().Any(a => a.RFC == ds.Receptor.Rfc && a.Id == CurrentCompanyId))
                            {
                                ModelState.AddModelError("", "La factura no corresponde a la compañia seleccionada.");
                                return View(vm);
                            }

                            NewInvoice.AddInvoice(ds, CurrentUserId, true);
                            NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;
                            NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;

                            if (prov.SAT_TaxRegime == null)
                            {
                                var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds.Emisor.RegimenFiscal);
                                if(taxR!=null)
                                prov.SAT_TaxRegime_FK = taxR.Id;
                            }

                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            }

                            foreach (var concept in ds.Conceptos)
                            {
                                if (concept.Impuestos != null)
                                {
                                    if (concept.Impuestos.Traslados != null)
                                        if (concept.Impuestos.Traslados != null)
                                            foreach (var iva in concept.Impuestos.Traslados)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = true;
                                                PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                PPT.TaxCodeSAT = iva.Impuesto;
                                                PPT.Retention = false;
                                                PPT.Total = Convert.ToDecimal(iva.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }

                                    if (concept.Impuestos.Retenciones != null)
                                        foreach (var iva in concept.Impuestos.Retenciones)
                                        {
                                            PPTaxs PPT = new PPTaxs();
                                            PPT.IVA = false;
                                            PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                            PPT.TaxCodeSAT = iva.Impuesto;
                                            PPT.Retention = true;
                                            PPT.Total = Convert.ToDecimal(iva.Importe);
                                            PPT.Created_Date = DateTime.Now;
                                            PPT.Created_User = 1;
                                            NewInvoice.Retention += PPT.Total;

                                            NewInvoice.PPTaxs.Add(PPT);
                                        }
                                }
                            }

                            if (ds.Complemento.ImpuestosLocales != null)
                            {
                                if (ds.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                {
                                    PPTaxs PPT = new PPTaxs();
                                    PPT.IVA = false;
                                    PPT.Tasa = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                    PPT.TaxCodeSAT = ds.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                    PPT.Retention = true;
                                    PPT.Total = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                    PPT.Created_Date = DateTime.Now;
                                    PPT.Created_User = 1;
                                    NewInvoice.PPTaxs.Add(PPT);
                                }
                            }
                            NewInvoice.Complement = vm.Complement == 1 ? true : false;
                            NewInvoice.CreditNote = vm.Complement == 2 ? true : false;

                        }

                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.National == false)
                    {
                        if (vm.Third_Parties)
                            NewInvoice.ProviderName = vm.Provider;
                        else
                            NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = vm.Complement == 1 ? true : false;
                        NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                    }

                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (ViewBag.Branch)
                    {
                        NewInvoice.PP_InvoiceStatusID_FK = 2;
                    }

                    if (Com.PolicyClass != 1)
                    {
                        if (NewInvoice.CreditNote == false && NewInvoice.Advance == false)
                        {
                            NewInvoice.Cat_TypeInvoiceId_FK = vm.Complement == 0 && prov.Indirect == false ? 1 : vm.TypeInvoiceId;
                        }
                    }
                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    NewInvoice.Amount += vm.AmountExtra;
                    NewInvoice.ToPay += vm.AmountExtra; 
                    NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                    if (vm.Complement == 3)
                    {
                        NewInvoice.Complement = true;
                        NewInvoice.CostIndirect = true;
                    }
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    if (NewInvoice.CreditNote)
                        _IPolicyService.CreatePolicy(224, NewInvoice.Id, CurrentCompanyId);
                    else if (!prov.Indirect || Com.PolicyClass != 1)
                        _IPolicyService.CreatePolicy(Convert.ToInt32(AccountingPolicyProcessType.FacturaProveedor), NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View(vm);
        }

        public ActionResult NewInvoice()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";

           var CompanyConfig= _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            CXPVM Result = new CXPVM
            {
                InvoiceDateTime = DateTime.Now,
                GroupExpenseEnabled=CompanyConfig.PPInvoiceGroupClassifier
            };

            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
                w.Value != Const_TypeInvoceProvider.Anticipo + ""
            && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
            && w.Value != Const_TypeInvoceProvider.producto + ""
            && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
            && w.Value != Const_TypeInvoceProvider.Pedimento + ""
            && w.Value != 27 + ""
            );
            ViewBag.TypeinvoiceProviderNC = _IComboBox.GetTypeinvoiceProviderNC(true);
            ViewBag.InvoiceANT = _IComboBox.GetAdvanceInvoicePP(CurrentCompanyId);
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ExpenseGroups = _IComboBox.GetExpenseGroups(CurrentCompanyId, true);


            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInvoice(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
              w.Value != Const_TypeInvoceProvider.Anticipo + ""
              && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
              && w.Value != Const_TypeInvoceProvider.producto + ""
              && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
              && w.Value != Const_TypeInvoceProvider.Pedimento + ""
              && w.Value != 27 + ""
              );
            ViewBag.TypeinvoiceProviderNC = _IComboBox.GetTypeinvoiceProviderNC(true);
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.InvoiceANT = _IComboBox.GetAdvanceInvoicePP(CurrentCompanyId);
            ViewBag.ExpenseGroups = _IComboBox.GetExpenseGroups(CurrentCompanyId, true);

            var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);

            var CompanyConfig = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;

            try
            {
                if(CompanyConfig.PPInvoiceGroupClassifier && vm.Cat_ExpenseGroupId == null)
                    ModelState.AddModelError("Cat_ExpenseGroupId", Resource.Required);
                
                
                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Third_Parties && vm.Provider == "")
                    ModelState.AddModelError("Provider", Resource.Required);

                if (vm.Tax)
                {
                    if (vm.Amount != (vm.IVA + vm.Tax_Amount))
                    {
                        ModelState.AddModelError("IVA", Resource.PP_IVAError);
                        ModelState.AddModelError("Tax_Amount", Resource.PP_IVAError);
                    }
                    if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                    {
                        if (_PPInvoiceRepository.GetAll().Any(a => a.Tax == true && a.InvoiceFolio == vm.FolioInvoice && a.Cat_ProviderId_FK == vm.ProviderId && a.PP_InvoiceStatusID_FK != 9))
                        {
                            ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("FolioInvoice", Resource.Required);
                    }
                }
                
                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                    if (vm.pdf == null)
                    {
                        ModelState.AddModelError("pdf", Resource.Required);
                        ModelState.AddModelError("", "PDF: " + Resource.Required);
                    }
                }
                else
                {
                    if (vm.CurrencyId == null)
                        ModelState.AddModelError("CurrencyId", Resource.Required);

                    if (vm.Amount == 0 && vm.xml == null)
                        ModelState.AddModelError("Amount", Resource.Required);

                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);

                    if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                    {
                        if (_PPInvoiceRepository.GetAll().Any(a => a.InvoiceFolio == vm.FolioInvoice && a.Cat_ProviderId_FK == vm.ProviderId && a.PP_InvoiceStatusID_FK != 9))
                        {
                            ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("FolioInvoice", Resource.Required);
                    }

                    if (Period == 0)
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (Convert.ToDateTime(vm.InvoiceDateTime) < StartDate && !vm.Third_Parties)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                        if (Convert.ToDateTime(vm.InvoiceDateTime).Year < StartDate.Year && vm.Third_Parties)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                    }
                    else
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        if (Convert.ToDateTime(vm.InvoiceDateTime) < StartDate && !vm.Third_Parties)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                        if (Convert.ToDateTime(vm.InvoiceDateTime).Year < StartDate.Year && vm.Third_Parties)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                    }
                }
                //se validarna nombres de archivos sean unicos, se estan sobre escribiendo
                if (ModelState.IsValid)
                {

                    if (vm.xml != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.xml.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.xml.FileName));

                    }

                    if (vm.pdf != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }

                    if (vm.Other != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }
                }

                if (ModelState.IsValid)
                {
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    NewInvoice.UsedPediment = false;
                    NewInvoice.Advance = false;
                    NewInvoice.Warranty = 0;
                    NewInvoice.Third_Parties = vm.Third_Parties;
                    NewInvoice.Sol_Paid = vm.Sol_Paid; 
                    NewInvoice.Cat_TypeInvoiceId_FK = vm.TypeInvoiceId;
                    if (vm.Third_Parties)
                        NewInvoice.Complement = true;

                    if (CompanyConfig.PPInvoiceGroupClassifier && vm.Complement==1)//factura complementaria
                          NewInvoice.Cat_ExpenseGroupId_FK = vm.Cat_ExpenseGroupId;
                    

                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;

                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            if (vm.Vsr)
                            {
                                Comprobante33 ds = new Comprobante33();
                                System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                                XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                                ds = (Comprobante33)serial.Deserialize(fileContent);
                                Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                                NewInvoice.TotalProduct = vm.TotalProduct;
                                NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                                NewInvoice.Tax = vm.Tax;
                                NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                                NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                                NewInvoice.Comment = vm.Comment;

                                if (vm.Third_Parties)
                                {
                                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-Period.Value);
                                    if (NewInvoice.InvoiceDate < StartDate)
                                    {
                                        NewInvoice.InvoiceDate = StartDate;
                                    }
                                }

                                DateTime InvoDate = Convert.ToDateTime(NewInvoice.InvoiceDate).Date;
                                if (Curr.Id != 1)
                                {
                                    if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                                    {
                                        NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                                    }
                                }

                                if (vm.Tax)
                                {
                                    NewInvoice.Tax_Amount = vm.Tax_Amount;
                                    NewInvoice.IVA = vm.IVA;
                                }
                                else
                                {
                                    NewInvoice.Tax_Amount = 0;
                                    NewInvoice.IVA = 0;
                                }

                                foreach (var concept in ds.Conceptos)
                                {
                                    if (concept.Impuestos != null)
                                    {
                                        if (concept.Impuestos.Traslados != null)
                                            if (concept.Impuestos.Traslados != null)
                                                foreach (var iva in concept.Impuestos.Traslados)
                                                {
                                                    PPTaxs PPT = new PPTaxs();
                                                    PPT.IVA = true;
                                                    PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                    PPT.TaxCodeSAT = iva.Impuesto;
                                                    PPT.Retention = false;
                                                    PPT.Total = Convert.ToDecimal(iva.Importe);
                                                    PPT.Created_Date = DateTime.Now;
                                                    PPT.Created_User = 1;
                                                    NewInvoice.PPTaxs.Add(PPT);
                                                }

                                        if (concept.Impuestos.Retenciones != null)
                                            foreach (var iva in concept.Impuestos.Retenciones)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                PPT.TaxCodeSAT = iva.Impuesto;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(iva.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                    }
                                }

                                NewInvoice.Complement = vm.Complement == 1 ? true : false;
                                NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                            }
                            else
                            {
                                Comprobante40 ds = new Comprobante40();
                                System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                                XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                                ds = (Comprobante40)serial.Deserialize(fileContent);
                                Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                                NewInvoice.TotalProduct = vm.TotalProduct;
                                NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                                NewInvoice.Tax = vm.Tax;
                                NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                                NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                                NewInvoice.Comment = vm.Comment;
                                if (prov.SAT_TaxRegime == null)
                                {
                                    var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds.Emisor.RegimenFiscal);
                                    if (taxR != null)
                                        prov.SAT_TaxRegime_FK = taxR.Id;
                                }

                                if (vm.Third_Parties)
                                {
                                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-Period.Value);
                                    if (NewInvoice.InvoiceDate < StartDate)
                                    {
                                        NewInvoice.InvoiceDate = StartDate;
                                    }
                                }

                                DateTime InvoDate = Convert.ToDateTime(NewInvoice.InvoiceDate).Date;
                                if (Curr.Id != 1)
                                {
                                    if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                                    {
                                        NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                                    }
                                }

                                if (vm.Tax)
                                {
                                    NewInvoice.Tax_Amount = vm.Tax_Amount;
                                    NewInvoice.IVA = vm.IVA;
                                }
                                else
                                {
                                    NewInvoice.Tax_Amount = 0;
                                    NewInvoice.IVA = 0;
                                }

                                foreach (var concept in ds.Conceptos)
                                {
                                    if (concept.Impuestos != null)
                                    {
                                        if (concept.Impuestos.Traslados != null)
                                            if (concept.Impuestos.Traslados != null)
                                                foreach (var iva in concept.Impuestos.Traslados)
                                                {
                                                    PPTaxs PPT = new PPTaxs();
                                                    PPT.IVA = true;
                                                    PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                    PPT.TaxCodeSAT = iva.Impuesto;
                                                    PPT.Retention = false;
                                                    PPT.Total = Convert.ToDecimal(iva.Importe);
                                                    PPT.Created_Date = DateTime.Now;
                                                    PPT.Created_User = 1;
                                                    NewInvoice.PPTaxs.Add(PPT);
                                                }

                                        if (concept.Impuestos.Retenciones != null)
                                            foreach (var iva in concept.Impuestos.Retenciones)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                PPT.TaxCodeSAT = iva.Impuesto;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(iva.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                    }
                                }

                                if (ds.Complemento.ImpuestosLocales != null)
                                {
                                    if (ds.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                    {
                                        PPTaxs PPT = new PPTaxs();
                                        PPT.IVA = false;
                                        PPT.Tasa = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                        PPT.TaxCodeSAT = ds.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                        PPT.Retention = true;
                                        PPT.Total = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                        PPT.Created_Date = DateTime.Now;
                                        PPT.Created_User = 1;
                                        NewInvoice.PPTaxs.Add(PPT);
                                    }
                                }
                                NewInvoice.Complement = vm.Complement == 1 ? true : false;
                                NewInvoice.CreditNote = vm.Complement == 2 ? true : false;

                            }
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }
                    else
                    {
                        NewInvoice.Comment = vm.Comment;
                    }

                    if (vm.National == false)
                    {
                        if (vm.Third_Parties)
                            NewInvoice.ProviderName = vm.Provider;
                        else
                            NewInvoice.ProviderName = prov.Name;

                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                        NewInvoice.TotalProduct = vm.TotalProduct;

                        DateTime InvoDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                        {
                            NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                        }
                        else
                        {
                            NewInvoice.Rate = Curr.ExchangeRate;
                        }
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = vm.Complement == 1 ? true : false;
                        NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                        NewInvoice.Comment = vm.Comment;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                        if (vm.Third_Parties)
                        {
                            DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-Period.Value);
                            if (NewInvoice.InvoiceDate < StartDate)
                            {
                                NewInvoice.InvoiceDate = StartDate;
                            }
                            NewInvoice.Complement = true;
                        }
                    }

                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;

                    if (NewInvoice.Complement == false)
                        NewInvoice.Cat_TypeInvoiceId_FK = Const_TypeInvoceProvider.producto;
                    if (NewInvoice.CreditNote == true)
                    {
                        NewInvoice.Cat_TypeInvoiceId_FK = vm.TypeInvoiceNCId;
                        if (vm.TypeInvoiceNCId == 27)
                        {
                            PPInvoiceCN CNA = new PPInvoiceCN();
                            CNA.PP_InvoiceId_FK = vm.InvoiceANTId;
                            CNA.Amount = 0;
                            NewInvoice.CN_PPInvoice.Add(CNA);

                            foreach (var po in _PPInvoiceOCRepository.GetAll().Where(w => w.PP_CN_InvoiceId_FK == vm.InvoiceANTId))
                            {
                                if (po.PO_PurchaseOrderId_FK != 0)
                                {
                                    PPInvoiceOC POID = new PPInvoiceOC();
                                    POID.PO_PurchaseOrderId_FK = po.PO_PurchaseOrderId_FK;
                                    NewInvoice.PPInvoiceOC.Add(POID);
                                }
                            }
                        }
                    }

                    if (vm.poId.Count > 0 && NewInvoice.PPInvoiceOC.Count() == 0)
                    {
                        foreach (var po in vm.poId)
                        {
                            if (po != 0)
                            {

                                if (prov.Company.CompanySystemAlteration.Waymatch && NewInvoice.Complement == false)
                                {
                                    decimal amountP = NewInvoice.Amount * ((decimal)prov.Company.CompanySystemAlteration.Waymatch_Percentage / 100);

                                    decimal amountS = NewInvoice.Amount - amountP;
                                    decimal amountE = NewInvoice.Amount + amountP;

                                    var pos = _PurchaseOrderRepository.GetAll()
                                         .Where(w => w.Id == po
                                         && (w.Total >= amountS && w.Total <= amountE)
                                         && w.Quotation.Cat_CurrencyId_FK == NewInvoice.Cat_CurrencyId_FK).ToList();

                                    if (pos.Count() == 0)
                                    {
                                        ModelState.AddModelError("poId", Resource.Waymatch);
                                        return View(vm);
                                    }
                                }

                                PPInvoiceOC POID = new PPInvoiceOC();
                                POID.PO_PurchaseOrderId_FK = po;
                                NewInvoice.PPInvoiceOC.Add(POID);
                            }
                        }
                    }
                    _PPInvoiceRepository.Add(NewInvoice);
                    _unitOfWork.Commit();

                    if (NewInvoice.CreditNote)
                        _IPolicyService.CreatePolicy(224, NewInvoice.Id, CurrentCompanyId);
                    else if (NewInvoice.Complement == false)
                        _IPolicyService.CreatePolicy(Convert.ToInt32(AccountingPolicyProcessType.FacturaProveedor), NewInvoice.Id, CurrentCompanyId);
                    else
                    {
                        if (NewInvoice.Cat_TypeInvoiceId_FK != null)
                            if (NewInvoice.Cat_TypeInvoiceId_FK != 26 && NewInvoice.Cat_TypeInvoiceId_FK != 30)
                                _IPolicyService.CreatePolicy(220, NewInvoice.Id, CurrentCompanyId, NewInvoice.Cat_TypeInvoiceId_FK.Value);
                    }

                    if (NewInvoice.PPInvoiceOC.Count() != 0)
                    {
                        var Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == NewInvoice.Id, i => i.PPInvoiceOC.Select(s2 => s2.PurchaseOrder.PurchaseOrderItem));
                        var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate)/* / (Invoice.PPInvoiceOC.Count() == 0 ? 1 : Invoice.PPInvoiceOC.Count())*/;
                        var KG = Invoice.PPInvoiceOC.Sum(s => s.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent));
                        var Amount_KG = Amount / KG;
                        foreach (var po in Invoice.PPInvoiceOC)
                        {
                            po.Amount = Amount;
                            var KGPO = po.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent);
                            if (Invoice.Complement)
                                po.Expense_Amount = Amount_KG;
                            _PPInvoiceOCRepository.Edit(po);
                        }
                        _unitOfWork.Commit();
                    }

                    return RedirectToAction("Invoice");

                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View(vm);
        }

        #region Ingles 
        public ActionResult NewComplementInvEn()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            CXPVM Result = new CXPVM();
            Result.InvoiceDateTime = DateTime.Now;
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PaymentMethod = _IComboBox.GetPaymentMethodByCode(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPayByCode(true);
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Factura_Productos_Alta = User.IsInRole("Factura_Productos_Alta");

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PP_ProviderAccount;
            ViewBag.PolicyClass = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).PolicyClass;

            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
           
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewComplementInvEn(CXPVM vm)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.PaymentMethod = _IComboBox.GetPaymentMethodByCode(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPayByCode(true);
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Factura_Productos_Alta = User.IsInRole("Factura_Productos_Alta");

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PP_ProviderAccount;
            ViewBag.PolicyClass = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).PolicyClass;
          
                ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList(); 

            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
            try
            {

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

             

                //if (vm.Tax)
                //{
                //    if (vm.Amount != (vm.IVA + vm.Tax_Amount))
                //    {
                //        ModelState.AddModelError("IVA", Resource.PP_IVAError);
                //        ModelState.AddModelError("Tax_Amount", Resource.PP_IVAError);
                //    }
                //    if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                //    {
                //        if (_PPInvoiceRepository.GetAll().Any(a => a.Tax == true && a.InvoiceFolio == vm.FolioInvoice && a.Cat_ProviderId_FK == vm.ProviderId && a.PP_InvoiceStatusID_FK != 9))
                //        {
                //            ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                //        }
                //    }
                //    else
                //    {
                //        ModelState.AddModelError("FolioInvoice", Resource.Required);
                //    }
                //}

             

                    if (vm.Amount == 0)
                        ModelState.AddModelError("Amount", Resource.Required);
                    if (vm.CurrencyId == null)
                        ModelState.AddModelError("CurrencyId", Resource.Required);

                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                

                if (!_ProviderRepository.GetAll().Any(a => a.Id == vm.ProviderId && a.Cat_CompanyId_FK == CurrentCompanyId))
                {
                    ModelState.AddModelError("", "La factura no corresponde a la compañia seleccionada.");
                }
                 
                if (ModelState.IsValid)
                {
                     

                    if (vm.pdf != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }

                    if (vm.Other != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }
                }

                if (ModelState.IsValid)
                {
                    PPInvoice NewInvoice = new PPInvoice();

                    NewInvoice.Cat_AccountExpense_Id_FK = vm.ExpenseAccountId;
                    NewInvoice.Advance = false;
                    NewInvoice.Warranty = 0;
                    NewInvoice.Third_Parties = vm.Third_Parties;
                    NewInvoice.Sol_Paid = vm.Sol_Paid;
                    if (prov.Indirect)
                        NewInvoice.Complement = true;
                    if (vm.Third_Parties)
                        NewInvoice.Complement = true;
                    if (vm.Tax)
                    {
                        NewInvoice.Complement = true;
                        NewInvoice.Pedimento = true;
                    }
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    NewInvoice.UsedPediment = false;

                    NewInvoice.ProviderName = prov.Name;
                    NewInvoice.ProviderRFC = prov.RFC;
                    NewInvoice.Cat_ProviderId_FK = prov.Id;
                    NewInvoice.Cat_CompanyId_FK = Com.Id;
                    NewInvoice.ClientRFC = Com.RFC;
                    NewInvoice.TypeCoin = Curr.Code;
                    NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                    NewInvoice.Amount = vm.Amount;
                    NewInvoice.ToPay = vm.Amount;
                    NewInvoice.Rate = Curr.ExchangeRate;
                    NewInvoice.LastMonthRate = NewInvoice.Rate;
                    NewInvoice.Tax = false;
                    NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                    NewInvoice.PP_InvoiceStatusID_FK = 1;
                    NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                    NewInvoice.Complement = vm.Complement == 1 ? true : false;
                    NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                    NewInvoice.Tax = vm.Tax;
                    NewInvoice.InvoiceFolio = vm.FolioInvoice;
                    NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                    NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                    if (vm.Tax)
                    {
                        NewInvoice.Tax_Amount = vm.Tax_Amount;
                        NewInvoice.IVA = vm.IVA;
                    }
                    else
                    {
                        NewInvoice.Tax_Amount = 0;
                        NewInvoice.IVA = 0;
                    }
                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (ViewBag.Branch)
                    {
                        NewInvoice.PP_InvoiceStatusID_FK = 2;
                    }

                    if (NewInvoice.CreditNote == false && NewInvoice.Advance == false)
                    {
                        NewInvoice.Cat_TypeInvoiceId_FK = vm.Complement == 0 && prov.Indirect == false ? 1 : vm.TypeInvoiceId;
                    } 

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    NewInvoice.Amount += vm.AmountExtra;
                    NewInvoice.ToPay += vm.AmountExtra;
                    NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    if (NewInvoice.CreditNote)
                        _IPolicyService.CreatePolicy(224, NewInvoice.Id, CurrentCompanyId);
                    else if (!prov.Indirect || Com.PolicyClass != 1)
                        _IPolicyService.CreatePolicy(Convert.ToInt32(AccountingPolicyProcessType.FacturaProveedor), NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View(vm);
        }
        #endregion

        #region Terceros mas de 15 facturas 
        public ActionResult NewInvoices()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";

            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
                w.Value != Const_TypeInvoceProvider.Anticipo + ""
            && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
            && w.Value != Const_TypeInvoceProvider.producto + ""
            && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
            && w.Value != Const_TypeInvoceProvider.Pedimento + ""
            );
            ViewBag.ActionMenuOperation = "Write";
            try
            {
            }
            catch { }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInvoices(NewPPInvoicesVM item)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProvider(true).ToList().Where(w =>
              w.Value != Const_TypeInvoceProvider.Anticipo + ""
              && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
              && w.Value != Const_TypeInvoceProvider.producto + ""
              && w.Value != Const_TypeInvoceProvider.Nota_Credito + ""
              && w.Value != Const_TypeInvoceProvider.Pedimento + ""
              );
            ViewBag.ActionMenuOperation = "Write";

            var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
            Provider prov = _ProviderRepository.GetSingle(s => s.Id == item.ProviderId);
            try
            {
                foreach (var vm in item.Invoices)
                {
                    if (item.ProviderId == 0)
                        ModelState.AddModelError("ProviderId", Resource.Required);

                    if (vm.Tax)
                    {
                        if (vm.Amount_T != (vm.IVA + vm.Tax_Amount))
                        {
                            ModelState.AddModelError("IVA", Resource.PP_IVAError);
                            ModelState.AddModelError("Tax_Amount", Resource.PP_IVAError);
                        }
                        if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                        {
                            if (_PPInvoiceRepository.GetAll().Any(a => a.Tax == true && a.InvoiceFolio == vm.FolioInvoice && a.Cat_ProviderId_FK == vm.ProviderId && a.PP_InvoiceStatusID_FK != 9))
                            {
                                ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("FolioInvoice", Resource.Required);
                        }
                    }

                    if (vm.National == true)
                    {
                        if (vm.xml == null)
                            ModelState.AddModelError("xml", Resource.Required);
                        if (vm.pdf == null)
                        {
                            ModelState.AddModelError("pdf", Resource.Required);
                            ModelState.AddModelError("", "PDF: " + Resource.Required);
                        }
                    }
                    else
                    {
                        if (vm.Provider == "")
                            ModelState.AddModelError("Provider", Resource.Required);

                        if (vm.CurrencyId == null)
                            ModelState.AddModelError("CurrencyId", Resource.Required);

                        if (vm.Amount_T == 0 && vm.xml == null)
                            ModelState.AddModelError("Amount", Resource.Required);

                        if (vm.pdf == null)
                            ModelState.AddModelError("pdf", Resource.Required);

                        if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                        {
                            if (_PPInvoiceRepository.GetAll().Any(a => a.InvoiceFolio == vm.FolioInvoice && a.Cat_ProviderId_FK == vm.ProviderId && a.PP_InvoiceStatusID_FK != 9))
                            {
                                ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("FolioInvoice", Resource.Required);
                        }

                        if (Period == 0)
                        {
                            DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                            if (Convert.ToDateTime(vm.InvoiceDateTime_T) < StartDate && !item.Third_Parties)
                                ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                            if (Convert.ToDateTime(vm.InvoiceDateTime).Year < StartDate.Year && vm.Third_Parties)
                                ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                        }
                        else
                        {
                            DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                            if (Convert.ToDateTime(vm.InvoiceDateTime_T) < StartDate && !item.Third_Parties)
                                ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                            if (Convert.ToDateTime(vm.InvoiceDateTime).Year < StartDate.Year && vm.Third_Parties)
                                ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                        }
                    }

                    if (ModelState.IsValid)
                    {
                        PPInvoice NewInvoice = new PPInvoice();
                        Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                        Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                        NewInvoice.UsedPediment = false;
                        NewInvoice.Advance = false;
                        NewInvoice.Warranty = 0;
                        NewInvoice.Third_Parties = true;
                        NewInvoice.Sol_Paid = false;
                        NewInvoice.Cat_TypeInvoiceId_FK = vm.TypeInvoiceId;
                        NewInvoice.Comment = item.Comment;

                        if (item.poId.Count > 0)
                        {
                            foreach (var po in item.poId)
                            {
                                if (po != 0)
                                {
                                    PPInvoiceOC POID = new PPInvoiceOC();
                                    POID.PO_PurchaseOrderId_FK = po;
                                    NewInvoice.PPInvoiceOC.Add(POID);
                                }
                            }
                        }

                        if (vm.xml != null)
                        {
                            int fileSize = vm.xml.ContentLength;
                            string fileName = vm.xml.FileName;
                            string mimeType = vm.xml.ContentType;
                            bool vsr33 = false;
                            List<string> csvData = new List<string>();
                            byte[] m_Bytes = ReadToEnd(vm.xml.InputStream);
                            Stream stream = new MemoryStream(m_Bytes);
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(stream);
                            using (System.IO.StreamReader reader = fileContent)
                            {
                                while (!reader.EndOfStream)
                                {
                                    string Red = reader.ReadLine();
                                    if (Red.Contains("\"3.3\""))
                                    {
                                        vsr33 = true;
                                        reader.Close();
                                        break;
                                    }
                                }
                            }

                            if (mimeType == "application/xml" || mimeType == "text/xml")
                            {
                                if (vsr33)
                                {
                                    Comprobante33 ds = new Comprobante33();
                                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                                    ds = (Comprobante33)serial.Deserialize(vm.xml.InputStream);
                                    Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                    NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                    NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                    NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                                    NewInvoice.TotalProduct = vm.TotalProduct;
                                    NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                    NewInvoice.Cat_ProviderId_FK = item.ProviderId;
                                    NewInvoice.Tax = vm.Tax;
                                    NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                                    NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                                    NewInvoice.Comment = item.Comment;

                                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-Period.Value);
                                    if (NewInvoice.InvoiceDate.Value.Year < 2022)
                                    {
                                        NewInvoice.Cat_TypeInvoiceId_FK = 29;
                                    }
                                    if (NewInvoice.InvoiceDate < StartDate)
                                    {
                                        NewInvoice.InvoiceDate = StartDate;
                                    }

                                    DateTime InvoDate = Convert.ToDateTime(NewInvoice.InvoiceDate).Date;
                                    if (Curr.Id != 1)
                                    {
                                        if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                                        {
                                            NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                                        }
                                    }

                                    if (vm.Tax)
                                    {
                                        NewInvoice.Tax_Amount = vm.Tax_Amount;
                                        NewInvoice.IVA = vm.IVA;
                                    }
                                    else
                                    {
                                        NewInvoice.Tax_Amount = 0;
                                        NewInvoice.IVA = 0;
                                    }

                                    foreach (var concept in ds.Conceptos)
                                    {
                                        if (concept.Impuestos != null)
                                        {
                                            if (concept.Impuestos.Traslados != null)
                                                if (concept.Impuestos.Traslados != null)
                                                    foreach (var iva in concept.Impuestos.Traslados)
                                                    {
                                                        PPTaxs PPT = new PPTaxs();
                                                        PPT.IVA = true;
                                                        PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                        PPT.TaxCodeSAT = iva.Impuesto;
                                                        PPT.Retention = false;
                                                        PPT.Total = Convert.ToDecimal(iva.Importe);
                                                        PPT.Created_Date = DateTime.Now;
                                                        PPT.Created_User = 1;
                                                        NewInvoice.PPTaxs.Add(PPT);
                                                    }

                                            if (concept.Impuestos.Retenciones != null)
                                                foreach (var iva in concept.Impuestos.Retenciones)
                                                {
                                                    PPTaxs PPT = new PPTaxs();
                                                    PPT.IVA = false;
                                                    PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                    PPT.TaxCodeSAT = iva.Impuesto;
                                                    PPT.Retention = true;
                                                    PPT.Total = Convert.ToDecimal(iva.Importe);
                                                    PPT.Created_Date = DateTime.Now;
                                                    PPT.Created_User = 1;
                                                    NewInvoice.PPTaxs.Add(PPT);
                                                }
                                        }
                                    }

                                    NewInvoice.CreditNote = false;
                                }
                                else
                                {
                                    Comprobante40 ds = new Comprobante40();
                                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                                    ds = (Comprobante40)serial.Deserialize(vm.xml.InputStream);
                                    Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                    NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                    NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                    NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                                    NewInvoice.TotalProduct = vm.TotalProduct;
                                    NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                    NewInvoice.Cat_ProviderId_FK = item.ProviderId;
                                    NewInvoice.Tax = vm.Tax;
                                    NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                                    NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                                    NewInvoice.Comment = item.Comment;
                                    if (prov.SAT_TaxRegime == null)
                                    {
                                        var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds.Emisor.RegimenFiscal);
                                        if (taxR != null)
                                            prov.SAT_TaxRegime_FK = taxR.Id;
                                    }
                                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-Period.Value);
                                    if (NewInvoice.InvoiceDate.Value.Year < 2022)
                                    {
                                        NewInvoice.Cat_TypeInvoiceId_FK = 29;
                                    }
                                    if (DateTime.Now.AddMonths(-Period.Value).Year == DateTime.Now.Year)
                                    {
                                        if (NewInvoice.InvoiceDate < StartDate)
                                        {
                                            NewInvoice.InvoiceDate = StartDate;
                                        }
                                    }

                                    DateTime InvoDate = Convert.ToDateTime(NewInvoice.InvoiceDate).Date;
                                    if (Curr.Id != 1)
                                    {
                                        if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                                        {
                                            NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                                        }
                                    }

                                    if (vm.Tax)
                                    {
                                        NewInvoice.Tax_Amount = vm.Tax_Amount;
                                        NewInvoice.IVA = vm.IVA;
                                    }
                                    else
                                    {
                                        NewInvoice.Tax_Amount = 0;
                                        NewInvoice.IVA = 0;
                                    }

                                    foreach (var concept in ds.Conceptos)
                                    {
                                        if (concept.Impuestos != null)
                                        {
                                            if (concept.Impuestos.Traslados != null)
                                                if (concept.Impuestos.Traslados != null)
                                                    foreach (var iva in concept.Impuestos.Traslados)
                                                    {
                                                        PPTaxs PPT = new PPTaxs();
                                                        PPT.IVA = true;
                                                        PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                        PPT.TaxCodeSAT = iva.Impuesto;
                                                        PPT.Retention = false;
                                                        PPT.Total = Convert.ToDecimal(iva.Importe);
                                                        PPT.Created_Date = DateTime.Now;
                                                        PPT.Created_User = 1;
                                                        NewInvoice.PPTaxs.Add(PPT);
                                                    }

                                            if (concept.Impuestos.Retenciones != null)
                                                foreach (var iva in concept.Impuestos.Retenciones)
                                                {
                                                    PPTaxs PPT = new PPTaxs();
                                                    PPT.IVA = false;
                                                    PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                    PPT.TaxCodeSAT = iva.Impuesto;
                                                    PPT.Retention = true;
                                                    PPT.Total = Convert.ToDecimal(iva.Importe);
                                                    PPT.Created_Date = DateTime.Now;
                                                    PPT.Created_User = 1;
                                                    NewInvoice.PPTaxs.Add(PPT);
                                                }
                                        }
                                    }


                                    if (ds.Complemento.ImpuestosLocales != null)
                                    {
                                        if (ds.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                        {
                                            PPTaxs PPT = new PPTaxs();
                                            PPT.IVA = false;
                                            PPT.Tasa = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                            PPT.TaxCodeSAT = ds.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                            PPT.Retention = true;
                                            PPT.Total = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                            PPT.Created_Date = DateTime.Now;
                                            PPT.Created_User = 1;
                                            NewInvoice.PPTaxs.Add(PPT);
                                        }
                                    }
                                }

                            }
                            System.IO.Stream fileStream = vm.xml.InputStream;

                            string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                            if (!Directory.Exists(FileDirect))
                            {
                                Directory.CreateDirectory(FileDirect);
                            }

                            vm.xml.SaveAs(FileDirect + fileName);

                            PPInvoiceFile NewFiles = new PPInvoiceFile();
                            NewFiles.Created_User = CurrentUserId;
                            NewFiles.Created_Date = DateTime.Now;
                            NewFiles.Name = fileName;
                            NewInvoice.PPInvoiceFile.Add(NewFiles);
                        }
                        //else
                        //{
                        //    NewInvoice.Comment = vm.Comment;
                        //}

                        if (vm.National == false)
                        {
                            NewInvoice.ProviderName = vm.Provider;
                            NewInvoice.ProviderRFC = prov.RFC;
                            NewInvoice.Cat_ProviderId_FK = prov.Id;
                            NewInvoice.Cat_CompanyId_FK = Com.Id;
                            NewInvoice.ClientRFC = Com.RFC;
                            NewInvoice.TypeCoin = Curr.Code;
                            NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                            NewInvoice.Amount = vm.Amount_T.Value;
                            NewInvoice.ToPay = vm.Amount_T.Value;
                            NewInvoice.Cat_UnitOfMeasureID_FK = vm.UnitOfMeasureID;
                            NewInvoice.TotalProduct = vm.TotalProduct;

                            DateTime InvoDate = Convert.ToDateTime(vm.InvoiceDateTime_T);

                            if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                            {
                                NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                            }
                            else
                            {
                                NewInvoice.Rate = Curr.ExchangeRate;
                            }

                            NewInvoice.LastMonthRate = NewInvoice.Rate;
                            NewInvoice.Tax = false;
                            NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                            NewInvoice.PP_InvoiceStatusID_FK = 1;
                            NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime_T);

                            if (NewInvoice.InvoiceDate.Value.Year < 2022)
                            {
                                NewInvoice.Cat_TypeInvoiceId_FK = 29;
                            }

                            NewInvoice.Complement = item.Complement == 1 ? true : false;
                            NewInvoice.CreditNote = item.Complement == 2 ? true : false;
                            NewInvoice.Tax = vm.Tax;
                            NewInvoice.InvoiceFolio = vm.FolioInvoice;
                            NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                            NewInvoice.Cat_ValueTaxesId_FK = vm.TaxId;
                            //NewInvoice.Comment = vm.Comment;
                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            }
                            if (item.Third_Parties)
                                NewInvoice.Complement = true;
                        }

                        if (vm.pdf != null)
                        {

                            int fileSize = vm.pdf.ContentLength;
                            string fileName = vm.pdf.FileName;
                            string mimeType = vm.pdf.ContentType;
                            System.IO.Stream fileStream = vm.pdf.InputStream;


                            string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                            if (!Directory.Exists(FileDirect))
                            {
                                Directory.CreateDirectory(FileDirect);
                            }

                            vm.pdf.SaveAs(FileDirect + fileName);

                            PPInvoiceFile NewFiles = new PPInvoiceFile();
                            NewFiles.Created_User = CurrentUserId;
                            NewFiles.Created_Date = DateTime.Now;
                            NewFiles.Name = fileName;
                            NewInvoice.PPInvoiceFile.Add(NewFiles);
                        }

                        if (vm.Other != null)
                        {

                            int fileSize = vm.Other.ContentLength;
                            string fileName = vm.Other.FileName;
                            string mimeType = vm.Other.ContentType;
                            System.IO.Stream fileStream = vm.Other.InputStream;

                            string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                            if (!Directory.Exists(FileDirect))
                            {
                                Directory.CreateDirectory(FileDirect);
                            }

                            vm.Other.SaveAs(FileDirect + fileName);

                            PPInvoiceFile NewFiles = new PPInvoiceFile();
                            NewFiles.Created_User = CurrentUserId;
                            NewFiles.Created_Date = DateTime.Now;
                            NewFiles.Name = fileName;
                            NewInvoice.PPInvoiceFile.Add(NewFiles);
                        }

                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                        NewInvoice.PPInvoiceHistorical.Add(Newlog);
                        NewInvoice.Created_User = CurrentUserId;
                        NewInvoice.Created_Date = DateTime.Now;

                        NewInvoice.Complement = true;
                        NewInvoice.CreditNote = false;

                        if (vm.xml != null && _PPInvoiceRepository.GetAll().Any(a => a.UUID == NewInvoice.UUID && a.PP_InvoiceStatusID_FK != 9 && a.PP_InvoiceStatusID_FK != 5 && a.Cat_ProviderId_FK != NewInvoice.Cat_ProviderId_FK))
                        {

                            PPInvoice NewInvoiceRe = _PPInvoiceRepository.GetSingle(a => a.UUID == NewInvoice.UUID && a.PP_InvoiceStatusID_FK != 9 && a.PP_InvoiceStatusID_FK != 5 && a.Cat_ProviderId_FK != NewInvoice.Cat_ProviderId_FK);
                            NewInvoiceRe.Cat_ProviderId_FK = prov.Id;
                            NewInvoiceRe.Third_Parties = true;

                            if (vm.pdf != null)
                            {

                                int fileSize = vm.pdf.ContentLength;
                                string fileName = vm.pdf.FileName;
                                string mimeType = vm.pdf.ContentType;
                                System.IO.Stream fileStream = vm.pdf.InputStream;

                                string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                if (!Directory.Exists(FileDirect))
                                {
                                    Directory.CreateDirectory(FileDirect);
                                }

                                vm.pdf.SaveAs(FileDirect + fileName);

                                PPInvoiceFile NewFiles = new PPInvoiceFile();
                                NewFiles.Created_User = CurrentUserId;
                                NewFiles.Created_Date = DateTime.Now;
                                NewFiles.Name = fileName;
                                NewInvoiceRe.PPInvoiceFile.Add(NewFiles);
                            }

                            if (NewInvoiceRe.PPInvoiceOC.Count() == 0)
                            {
                                if (item.poId.Count > 0)
                                {
                                    foreach (var po in item.poId)
                                    {
                                        if (po != 0)
                                        {
                                            PPInvoiceOC POID = new PPInvoiceOC();
                                            POID.PO_PurchaseOrderId_FK = po;
                                            NewInvoiceRe.PPInvoiceOC.Add(POID);
                                        }
                                    }
                                }
                            }
                            PPInvoiceHistorical NewlogRE = new PPInvoiceHistorical();
                            NewlogRE.Created_Date = DateTime.Now;
                            NewlogRE.Created_User = CurrentUserId;
                            NewlogRE.Comments = Resource.Reclassify + " " + Resource.Invoice;
                            NewlogRE.PP_InvoiceStatusID_FK = NewInvoiceRe.PP_InvoiceStatusID_FK;
                            NewInvoiceRe.PPInvoiceHistorical.Add(NewlogRE);

                            NewInvoiceRe.Modified_User = CurrentUserId;
                            NewInvoiceRe.Modified_Date = DateTime.Now;

                            _PPInvoiceRepository.Edit(NewInvoiceRe);
                            _unitOfWork.Commit();

                            if (NewInvoiceRe.PPInvoiceOC.Count() != 0)
                            {
                                var Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == NewInvoiceRe.Id, i => i.PPInvoiceOC.Select(s2 => s2.PurchaseOrder.PurchaseOrderItem));
                                var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate)/* / (Invoice.PPInvoiceOC.Count() == 0 ? 1 : Invoice.PPInvoiceOC.Count())*/;
                                var KG = Invoice.PPInvoiceOC.Sum(s => s.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent));
                                var Amount_KG = Amount / KG;
                                foreach (var po in Invoice.PPInvoiceOC)
                                {
                                    po.Amount = Amount;
                                    var KGPO = po.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent);
                                    if (Invoice.Complement)
                                        po.Expense_Amount = Amount_KG;
                                    _PPInvoiceOCRepository.Edit(po);
                                }
                                _unitOfWork.Commit();
                            }

                            _IPolicyService.CreatePolicy(227, NewInvoiceRe.Id, CurrentCompanyId);
                        }
                        else
                        {
                            _PPInvoiceRepository.Add(NewInvoice);
                            _unitOfWork.Commit();
                            if (NewInvoice.CreditNote)
                                _IPolicyService.CreatePolicy(224, NewInvoice.Id, CurrentCompanyId);
                            else if (NewInvoice.Complement == false)
                                _IPolicyService.CreatePolicy(Convert.ToInt32(AccountingPolicyProcessType.FacturaProveedor), NewInvoice.Id, CurrentCompanyId);
                            else
                            {
                                if (NewInvoice.Cat_TypeInvoiceId_FK != null)
                                    if (NewInvoice.Cat_TypeInvoiceId_FK != 26 && NewInvoice.Cat_TypeInvoiceId_FK != 30)
                                        _IPolicyService.CreatePolicy(220, NewInvoice.Id, CurrentCompanyId, NewInvoice.Cat_TypeInvoiceId_FK.Value);
                            }

                            if (NewInvoice.PPInvoiceOC.Count() != 0)
                            {
                                var Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == NewInvoice.Id, i => i.PPInvoiceOC.Select(s2 => s2.PurchaseOrder.PurchaseOrderItem));
                                var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate)/* / (Invoice.PPInvoiceOC.Count() == 0 ? 1 : Invoice.PPInvoiceOC.Count())*/;
                                var KG = Invoice.PPInvoiceOC.Sum(s => s.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent));
                                var Amount_KG = Amount / KG;
                                foreach (var po in Invoice.PPInvoiceOC)
                                {
                                    po.Amount = Amount;
                                    var KGPO = po.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent);
                                    if (Invoice.Complement)
                                        po.Expense_Amount = Amount_KG;
                                    _PPInvoiceOCRepository.Edit(po);
                                }
                                _unitOfWork.Commit();
                            }
                        }

                    }

                }
                if (ModelState.IsValid)
                {
                    return RedirectToAction("Invoice");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View(item);
        }

        public ActionResult ReclassInvoices()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.ActionMenuOperation = "Write";
            try
            {
            }
            catch { }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReclassInvoices(NewPPInvoicesVM item)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.ActionMenuOperation = "Write";

            var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
            Provider prov = _ProviderRepository.GetSingle(s => s.Id == item.ProviderId);
            try
            {
                foreach (var vm in item.Invoices)
                {
                    PPInvoice NewInvoice = _PPInvoiceRepository.GetSingle(s => s.Id == vm.InvoiceId);
                    NewInvoice.Cat_ProviderId_FK = prov.Id;
                    NewInvoice.Third_Parties = true;

                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (item.poId.Count > 0)
                    {
                        foreach (var po in item.poId)
                        {
                            if (po != 0)
                            {
                                PPInvoiceOC POID = new PPInvoiceOC();
                                POID.PO_PurchaseOrderId_FK = po;
                                NewInvoice.PPInvoiceOC.Add(POID);
                            }
                        }
                    }
                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    Newlog.Comments = Resource.Reclassify + " " + Resource.Invoice;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Modified_User = CurrentUserId;
                    NewInvoice.Modified_Date = DateTime.Now;

                    _PPInvoiceRepository.Edit(NewInvoice);
                    _unitOfWork.Commit();

                    if (NewInvoice.PPInvoiceOC.Count() != 0)
                    {
                        var Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == NewInvoice.Id, i => i.PPInvoiceOC.Select(s2 => s2.PurchaseOrder.PurchaseOrderItem));
                        var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate)/* / (Invoice.PPInvoiceOC.Count() == 0 ? 1 : Invoice.PPInvoiceOC.Count())*/;
                        var KG = Invoice.PPInvoiceOC.Sum(s => s.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent));
                        var Amount_KG = Amount / KG;
                        foreach (var po in Invoice.PPInvoiceOC)
                        {
                            po.Amount = Amount;
                            var KGPO = po.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent);
                            if (Invoice.Complement)
                                po.Expense_Amount = Amount_KG;
                            _PPInvoiceOCRepository.Edit(po);
                        }
                        _unitOfWork.Commit();
                    }

                    _IPolicyService.CreatePolicy(227, NewInvoice.Id, CurrentCompanyId);
                }
                if (ModelState.IsValid)
                {
                    return RedirectToAction("Invoice");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LoadExcel(HttpPostedFileBase ReclassInvoices)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.ActionMenuOperation = "Write";
            NewPPInvoicesVM vm = new NewPPInvoicesVM();
            vm.Invoices = new List<CXPVM>();

            try
            {
                if (ReclassInvoices != null)
                {
                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(ReclassInvoices.InputStream);

                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    foreach (DataRow row in dataTable.Rows)
                    {
                        string Folio = row.ItemArray[0].ToString();
                        var CFD = _PPInvoiceRepository.GetSingle(s => s.UUID == Folio && s.PP_InvoiceStatusID_FK != 5 && s.PP_InvoiceStatusID_FK != 9);

                        if (CFD != null)
                        {
                            CXPVM item = new CXPVM(CFD, "");
                            vm.Invoices.Add(item);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View("ReclassInvoices", vm);
        }
        #endregion

        #region MultiplesFacturas

        public ActionResult UpMultiInvoices()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";

            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.ActionMenuOperation = "Write";
            try
            {
            }
            catch { }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpMultiInvoices(List<HttpPostedFileBase> xml, 
            List<HttpPostedFileBase> PDF,
            int? ProviderId,
            int? TypeInvoiceId,
            int? ExpenseAccountId,
            List<int> BranchId,
            string Comment)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            var Agents = _IComboBox.GetCustomAgent(CurrentCompanyId, true).Select(s => s.Value).ToList();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.BranchOffice = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.ActionMenuOperation = "Write";

            int countxml = 0, countpdf = 0;

            var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
            List<Provider> prov_List = _ProviderRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).ToList();
            Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
            List<Currency> Curr_List = _CurrencyRepository.GetAll().ToList();
            List<PPInvoice> PPInvoice = new List<PPInvoice>();
            try
            {
                if (ProviderId == null || TypeInvoiceId == null || ExpenseAccountId == null || BranchId.Count() == 0)
                {
                    ModelState.AddModelError("",Resource.ErrorRequeridoMarcado);
                }

                if (ModelState.IsValid)
                {
                                Provider prov = prov_List.Single(s => s.Id == ProviderId);
                    foreach (var vm in xml)
                    {
                        PPInvoice NewInvoice = new PPInvoice();
                        NewInvoice.UsedPediment = false;
                        NewInvoice.Advance = false;
                        NewInvoice.Warranty = 0;
                        NewInvoice.Third_Parties = false;
                        NewInvoice.Cat_TypeInvoiceId_FK = TypeInvoiceId;
                        NewInvoice.Complement = true;
                        NewInvoice.Cat_AccountExpense_Id_FK = ExpenseAccountId;
                        NewInvoice.Comment = Comment;

                        decimal subtotal = 0;

                        if (vm != null)
                        {
                            int fileSize = vm.ContentLength;
                            string fileName = vm.FileName;
                            string mimeType = vm.ContentType;
                            List<string> csvData = new List<string>();
                            byte[] m_Bytes = ReadToEnd(vm.InputStream);
                            Stream stream = new MemoryStream(m_Bytes);
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(stream);


                            if (mimeType == "application/xml" || mimeType == "text/xml")
                            {

                                Comprobante40 ds = new Comprobante40();
                                XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                                ds = (Comprobante40)serial.Deserialize(vm.InputStream);
                                Currency Curr = Curr_List.Single(s => s.Code == ds.Moneda);
                                NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                NewInvoice.Cat_ProviderId_FK = prov.Id;
                                NewInvoice.Tax = false;
                                NewInvoice.Retention = 0;
                                NewInvoice.Comment = Comment;
                                NewInvoice.PP_InvoiceStatusID_FK = 2;
                                subtotal = Convert.ToDecimal(ds.SubTotal) * NewInvoice.Rate;
                                if (prov.SAT_TaxRegime == null)
                                {
                                    var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds.Emisor.RegimenFiscal);
                                    if (taxR != null)
                                        prov.SAT_TaxRegime_FK = taxR.Id;
                                }
                                DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-Period.Value);
                                
                                if (NewInvoice.InvoiceDate < StartDate)
                                {

                                    ModelState.AddModelError("", "Periodo Cerrado: Facturas fuera del rango:"+StartDate.ToShortDateString());
                                    return View(); 
                                }

                                DateTime InvoDate = Convert.ToDateTime(NewInvoice.InvoiceDate).Date;
                                if (Curr.Id != 1)
                                {
                                    if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                                    {
                                        NewInvoice.Rate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoDate).ExchangeRate;
                                    }
                                }

                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;

                                foreach (var concept in ds.Conceptos)
                                {
                                    if (concept.Impuestos != null)
                                    {
                                        if (concept.Impuestos.Traslados != null)
                                            if (concept.Impuestos.Traslados != null)
                                                foreach (var iva in concept.Impuestos.Traslados)
                                                {
                                                    PPTaxs PPT = new PPTaxs();
                                                    PPT.IVA = true;
                                                    PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                    PPT.TaxCodeSAT = iva.Impuesto;
                                                    PPT.Retention = false;
                                                    PPT.Total = Convert.ToDecimal(iva.Importe);
                                                    PPT.Created_Date = DateTime.Now;
                                                    PPT.Created_User = 1;
                                                    NewInvoice.PPTaxs.Add(PPT);
                                                }

                                        if (concept.Impuestos.Retenciones != null)
                                            foreach (var iva in concept.Impuestos.Retenciones)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                PPT.TaxCodeSAT = iva.Impuesto;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(iva.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                    }
                                }

                                if (ds.Complemento.ImpuestosLocales != null)
                                {
                                    if (ds.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                    {
                                        PPTaxs PPT = new PPTaxs();
                                        PPT.IVA = false;
                                        PPT.Tasa = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                        PPT.TaxCodeSAT = ds.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                        PPT.Retention = true;
                                        PPT.Total = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                        PPT.Created_Date = DateTime.Now;
                                        PPT.Created_User = 1;
                                        NewInvoice.PPTaxs.Add(PPT);
                                    }
                                }
                                countxml++;
                            }
                            System.IO.Stream fileStream = vm.InputStream;

                            string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                            if (!Directory.Exists(FileDirect))
                            {
                                Directory.CreateDirectory(FileDirect);
                            }

                            vm.SaveAs(FileDirect + fileName);

                            PPInvoiceFile NewFiles = new PPInvoiceFile();
                            NewFiles.Created_User = CurrentUserId;
                            NewFiles.Created_Date = DateTime.Now;
                            NewFiles.Name = fileName;
                            NewInvoice.PPInvoiceFile.Add(NewFiles);
                        }
                        if (PDF.Count != 0)
                        {
                            if (PDF.Any(a => a != null))
                            {
                                string FileNameXML = Path.GetFileNameWithoutExtension(vm.FileName);
                                HttpPostedFileBase pdf = PDF.FirstOrDefault(w => w.FileName.Contains(FileNameXML));
                                if (pdf != null)
                                {

                                    int fileSize = pdf.ContentLength;
                                    string fileName = pdf.FileName;
                                    string mimeType = pdf.ContentType;
                                    System.IO.Stream fileStream = pdf.InputStream;


                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    pdf.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);

                                    countpdf++;
                                }
                            }
                        }

                        decimal ExpenseAmount = (subtotal==0?NewInvoice.AmountMXN: subtotal) / BranchId.Count();

                        foreach (var b in BranchId)
                        {
                            PPInvoiceBranch PB = new PPInvoiceBranch();
                            PB.War_WarehouseId_FK = b;
                            PB.Expense_Amount = ExpenseAmount;
                            NewInvoice.PPInvoiceBranch.Add(PB);
                        }
                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                        NewInvoice.PPInvoiceHistorical.Add(Newlog);
                        NewInvoice.Created_User = CurrentUserId;
                        NewInvoice.Created_Date = DateTime.Now;

                        NewInvoice.Complement = true; 
                        NewInvoice.CreditNote = false;
                        if (NewInvoice.TipoDeComprobante == "E")
                        {
                            NewInvoice.Cat_TypeInvoiceId_FK = null;
                            NewInvoice.Cat_AccountExpense_Id_FK = null;
                            NewInvoice.Complement = false;
                            NewInvoice.CreditNote = true;
                        }

                        PPInvoice.Add(NewInvoice);
                    }

                    _PPInvoiceRepository.AddRange(PPInvoice);
                    _unitOfWork.Commit();

                    foreach (var i in PPInvoice)
                    {
                        if (i.TipoDeComprobante == "E")
                        {
                            _IPolicyService.CreatePolicy(224, i.Id, CurrentCompanyId);
                        }
                        else
                        {
                            _IPolicyService.CreatePolicy(220, i.Id, CurrentCompanyId, i.Cat_TypeInvoiceId_FK.Value);
                        }
                    }
                    ModelState.AddModelError("", Resource.ChangesSuccessfullySaved + " xml:" + countxml + " pdf:" + countpdf+" Saldo : " +string.Format("{0:c2}", PPInvoice.Sum(s=> s.AmountMXN)));
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            return View();
        }
        #endregion

        #region repratir NC en PO

        public ActionResult NcInPO()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.ActionMenuOperation = "Write";
            try
            {
            }
            catch { }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NcInPO(NewPPInvoicesVM vm, HttpPostedFileBase ReclassInvoices)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.ActionMenuOperation = "Write";
            try
            {
                if (ReclassInvoices != null)
                {
                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(ReclassInvoices.InputStream);

                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    var PPinvoice = _PPInvoiceRepository.GetSingle(s => s.Id == vm.PPInvoiceID);
                    foreach (DataRow row in dataTable.Rows)
                    {
                        int Folio = Convert.ToInt32(row.ItemArray[0].ToString().Substring(2));
                        decimal total = Convert.ToDecimal(row.ItemArray[1].ToString());
                        var po = _PurchaseOrderRepository.GetSingle(s => s.Folio == Folio && s.Sys_PurchaseStatusId_FK != 26);

                        if (po != null)
                        {
                            PPInvoiceOC OC = new PPInvoiceOC();
                            OC.Amount = total;
                            OC.Expense_Amount = 1;
                            OC.PO_PurchaseOrderId_FK = po.Id;
                            OC.PP_CN_InvoiceId_FK = vm.PPInvoiceID;

                            PPinvoice.PPInvoiceOC.Add(OC);
                        }
                    }

                    _unitOfWork.Commit();
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return RedirectToAction("Invoice");
        }
        #endregion

        #region repratir Gasto por sucursal

        public ActionResult BranchExpenses()
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.ActionMenuOperation = "Write";
            try
            {
            }
            catch { }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BranchExpenses(NewPPInvoicesVM vm, HttpPostedFileBase ReclassInvoices)
        {
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true, true);
            ViewBag.ActionMenuOperation = "Write";
            try
            {
                if (ReclassInvoices != null)
                {
                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(ReclassInvoices.InputStream);

                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == 1);

                    List<BrachExpensesVM> BE = new List<BrachExpensesVM>();
                    foreach (DataRow row in dataTable.Rows)
                    {
                        BrachExpensesVM item = new BrachExpensesVM();
                        item.ExpensesName = row.ItemArray[0].ToString().Trim();
                        item.Branch = row.ItemArray[1].ToString().Trim();
                        item.Expenses = Convert.ToDecimal(row.ItemArray[2].ToString());
                        BE.Add(item);
                    }

                    foreach (string ex in BE.Select(s => s.ExpensesName).Distinct())
                    {
                        PPInvoice NewInvoice = new PPInvoice();

                        var Expense = _TypeInvoiceProvider.GetSingle(s => s.Name == ex);
                        NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = BE.Where(s => s.ExpensesName == ex).Sum(s => s.Expenses);
                        NewInvoice.ToPay = BE.Where(s => s.ExpensesName == ex).Sum(s => s.Expenses);
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = DateTime.Now;
                        NewInvoice.Complement = true;
                        NewInvoice.CreditNote = false;
                        NewInvoice.Advance = false;
                        NewInvoice.InvoiceCP = false;
                        NewInvoice.Tax = false;
                        NewInvoice.InvoiceFolio = Expense.Code + DateTime.Now.ToShortDateString();
                        NewInvoice.Retention = 0;
                        NewInvoice.Comment = vm.Comment;
                        NewInvoice.Tax_Amount = 0;
                        NewInvoice.IVA = 0;
                        NewInvoice.Cat_TypeInvoiceId_FK = Expense.Id;
                        NewInvoice.Created_Date = DateTime.Now;
                        NewInvoice.Created_User = CurrentUserId;

                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                        NewInvoice.PPInvoiceHistorical.Add(Newlog);

                        foreach (BrachExpensesVM suc in BE.Where(s => s.ExpensesName == ex))
                        {
                            var W = _Warehouse.GetSingle(s => s.Code == suc.Branch && s.Cat_CompanyId_FK == CurrentCompanyId);
                            PPInvoiceBranch PB = new PPInvoiceBranch();
                            PB.War_WarehouseId_FK = W.Id;
                            PB.Expense_Amount = suc.Expenses;
                            NewInvoice.PPInvoiceBranch.Add(PB);
                        }
                        _PPInvoiceRepository.Add(NewInvoice);
                    }

                    _unitOfWork.Commit();
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return RedirectToAction("Invoice");
        }
        #endregion

        public ActionResult NewInvImpExp()
        {
            //ViewBag.ActionMenuUrl = "/ProviderP/Provider/NewInvImpExp";
            CXPVM Result = new CXPVM
            {
                InvoiceDateTime = DateTime.Now
            };

            ViewBag.Provider = _IComboBox.GetCustomAgent(CurrentCompanyId, true);//GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);
            try
            {
            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInvImpExp(CXPVM vm)
        {
            ViewBag.Provider = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Taxes = _IComboBox.GetValueTaxes(2, 2, true);

            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                if (Period == 0)
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (Convert.ToDateTime(vm.InvoiceDateTime) < StartDate)
                        ModelState.AddModelError("", Resource.ErrorPeriod);
                }
                else
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                    if (Convert.ToDateTime(vm.InvoiceDateTime) < StartDate)
                        ModelState.AddModelError("", Resource.ErrorPeriod);
                }
                if (vm.Complement == 1)
                {
                    if (prov.Retention && (vm.Retention <= 0 || vm.Retention == null))
                        ModelState.AddModelError("Retention", Resource.Required);
                }

                if (vm.CurrencyId == null)
                    ModelState.AddModelError("CurrencyId", Resource.Required);

                if (vm.ProviderId == 0)
                    ModelState.AddModelError("ProviderId", Resource.Required);

                if (vm.Amount == 0)
                    ModelState.AddModelError("Amount", Resource.Required);

                if (vm.Tax)
                {
                    if (vm.Amount != (vm.IVA + vm.Tax_Amount))
                    {
                        ModelState.AddModelError("IVA", Resource.ErrorIVA);
                        ModelState.AddModelError("Tax_Amount", Resource.ErrorIVA);
                    }
                }

                if (vm.National == true)
                {
                    if (vm.xml == null)
                        ModelState.AddModelError("xml", Resource.Required);
                }
                else
                {
                    if (vm.pdf == null)
                        ModelState.AddModelError("pdf", Resource.Required);
                }
                if (vm.FolioInvoice != "" && vm.FolioInvoice != null)
                {
                    if (_PPInvoiceRepository.GetAll().Any(a => a.InvoiceFolio.Trim() == vm.FolioInvoice.Trim() && a.PP_InvoiceStatusID_FK != 9))
                    {
                        ModelState.AddModelError("FolioInvoice", Resource.PP_FolioInvoiceError);
                    }

                    if (vm.Pediment)
                    {
                        if (vm.FolioInvoice.Trim().Length != 15)
                        {
                            ModelState.AddModelError("FolioInvoice", Resource.MaxStringLength + "15");
                        }
                    }
                }


                //se validarna nombres de archivos sean unicos, se estan sobre escribiendo
                if (ModelState.IsValid)
                {

                    if (vm.xml != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.xml.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.xml.FileName));

                    }

                    if (vm.pdf != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }

                    if (vm.Other != null)
                    {
                        var DataFile = _PPInvoiceFileRepository.FindBy(
                                                                   a => a.PPInvoice.ProviderRFC == prov.RFC &&
                                                                   a.Name == vm.pdf.FileName
                                                                  );

                        if (DataFile.Any())
                            ModelState.AddModelError("", string.Format("{0}: {1}, {2}: {3}", "El cliente", prov.RFC, "ya cuenta con un archivo con el mismo nombre", vm.pdf.FileName));
                    }
                }

                if (ModelState.IsValid)
                {
                    Comprobante33 ds = new Comprobante33();
                    Comprobante40 ds4 = new Comprobante40();
                    PPInvoice NewInvoice = new PPInvoice();
                    Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == vm.CurrencyId);
                    Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                    NewInvoice.Pedimento = vm.Pediment;
                    NewInvoice.UsedPediment = false;

                    NewInvoice.CostIndirect = false;
                    NewInvoice.Advance = false;
                    NewInvoice.Warranty = 0;
                    NewInvoice.Third_Parties = false;

                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;


                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            if (vm.Vsr)
                            {
                                System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                                XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                                ds = (Comprobante33)serial.Deserialize(fileContent);
                                NewInvoice.AddInvoice(ds, CurrentUserId, true);

                                foreach (var concept in ds.Conceptos)
                                {
                                    if (concept.Impuestos != null)
                                    {
                                        if (concept.Impuestos.Traslados != null)
                                            if (concept.Impuestos.Traslados != null)
                                                foreach (var iva in concept.Impuestos.Traslados)
                                                {
                                                    PPTaxs PPT = new PPTaxs();
                                                    PPT.IVA = true;
                                                    PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                    PPT.TaxCodeSAT = iva.Impuesto;
                                                    PPT.Retention = false;
                                                    PPT.Total = Convert.ToDecimal(iva.Importe);
                                                    PPT.Created_Date = DateTime.Now;
                                                    PPT.Created_User = 1;
                                                    NewInvoice.PPTaxs.Add(PPT);
                                                }

                                        if (concept.Impuestos.Retenciones != null)
                                            foreach (var iva in concept.Impuestos.Retenciones)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                PPT.TaxCodeSAT = iva.Impuesto;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(iva.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.Retention += PPT.Total;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                    }
                                }

                            }
                            else
                            {
                                System.IO.StreamReader fileContent = new System.IO.StreamReader(vm.xml.InputStream);
                                XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                                ds4 = (Comprobante40)serial.Deserialize(fileContent);
                                NewInvoice.AddInvoice(ds4, CurrentUserId, true);

                                if (prov.SAT_TaxRegime == null)
                                {
                                    var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds4.Emisor.RegimenFiscal);
                                    if (taxR != null)
                                        prov.SAT_TaxRegime_FK = taxR.Id;
                                }

                                foreach (var concept in ds4.Conceptos)
                                {
                                    if (concept.Impuestos != null)
                                    {
                                        if (concept.Impuestos.Traslados != null)
                                            if (concept.Impuestos.Traslados != null)
                                                foreach (var iva in concept.Impuestos.Traslados)
                                                {
                                                    PPTaxs PPT = new PPTaxs();
                                                    PPT.IVA = true;
                                                    PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                    PPT.TaxCodeSAT = iva.Impuesto;
                                                    PPT.Retention = false;
                                                    PPT.Total = Convert.ToDecimal(iva.Importe);
                                                    PPT.Created_Date = DateTime.Now;
                                                    PPT.Created_User = 1;
                                                    NewInvoice.PPTaxs.Add(PPT);
                                                }

                                        if (concept.Impuestos.Retenciones != null)
                                            foreach (var iva in concept.Impuestos.Retenciones)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                PPT.TaxCodeSAT = iva.Impuesto;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(iva.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.Retention += PPT.Total;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                    }
                                }
                                 
                                if (ds4.Complemento.ImpuestosLocales != null)
                                {
                                    if (ds4.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                    {
                                        PPTaxs PPT = new PPTaxs();
                                        PPT.IVA = false;
                                        PPT.Tasa = Convert.ToDecimal(ds4.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                        PPT.TaxCodeSAT = ds4.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                        PPT.Retention = true;
                                        PPT.Total = Convert.ToDecimal(ds4.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                        PPT.Created_Date = DateTime.Now;
                                        PPT.Created_User = 1;
                                        NewInvoice.PPTaxs.Add(PPT);
                                    }
                                }
                            }
                            NewInvoice.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = vm.ProviderId;
                            NewInvoice.Tax = vm.Tax;

                            if (vm.Tax)
                            {
                                NewInvoice.Tax_Amount = vm.Tax_Amount;
                                NewInvoice.IVA = vm.IVA;
                            }
                            else
                            {
                                NewInvoice.Tax_Amount = 0;
                                NewInvoice.IVA = 0;
                            }
                            NewInvoice.Complement = vm.Complement == 1 ? true : false;
                            NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.National == false)
                    {
                        NewInvoice.ProviderName = prov.Name;
                        NewInvoice.ProviderRFC = prov.RFC;
                        NewInvoice.Cat_ProviderId_FK = prov.Id;
                        NewInvoice.Cat_CompanyId_FK = Com.Id;
                        NewInvoice.ClientRFC = Com.RFC;
                        NewInvoice.TypeCoin = Curr.Code;
                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                        NewInvoice.Amount = vm.Amount;
                        NewInvoice.ToPay = vm.Amount;
                        NewInvoice.Rate = Curr.ExchangeRate;
                        NewInvoice.LastMonthRate = NewInvoice.Rate;
                        NewInvoice.Tax = false;
                        NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                        NewInvoice.PP_InvoiceStatusID_FK = 1;
                        NewInvoice.InvoiceDate = Convert.ToDateTime(vm.InvoiceDateTime);
                        NewInvoice.Complement = vm.Complement == 1 ? true : false;
                        NewInvoice.CreditNote = vm.Complement == 2 ? true : false;
                        NewInvoice.Tax = vm.Tax;
                        NewInvoice.Retention = vm.Retention == null ? 0 : vm.Retention.Value;
                        NewInvoice.InvoiceFolio = vm.FolioInvoice;
                        if (vm.Tax)
                        {
                            NewInvoice.Tax_Amount = vm.Tax_Amount;
                            NewInvoice.IVA = vm.IVA;
                        }
                        else
                        {
                            NewInvoice.Tax_Amount = 0;
                            NewInvoice.IVA = 0;
                        }
                    }

                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;


                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.poId.Count > 0)
                    {
                        foreach (var po in vm.poId)
                        {
                            if (po != 0)
                            {
                                PPInvoiceOC POID = new PPInvoiceOC();
                                POID.PO_PurchaseOrderId_FK = po;
                                NewInvoice.PPInvoiceOC.Add(POID);
                            }
                        }
                    }

                    if (vm.Complement == 3)
                    {
                        NewInvoice.Complement = true;
                        NewInvoice.CostIndirect = true;
                    }

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);

                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    int Account = 220;

                    if (!vm.Pediment)
                    {
                        if (vm.Impo)
                            Account = 221;
                        else
                            Account = 222;
                    }
                    else
                    {
                        if (vm.Impo)
                            Account = 220;
                        else
                            Account = 223;
                    }

                    _IPolicyService.CreatePolicy(Account, NewInvoice.Id, CurrentCompanyId);

                    return RedirectToAction("Invoice");
                }

            }
            catch
            { }

            return View(vm);
        }

        public ActionResult PedimentAdministration()
        {
            List<PedimentAdministrationVM> lst = new List<PedimentAdministrationVM>();
            try
            {
                var data = _PPInvoiceRepository.FindBy(a => a.Pedimento && a.InvoiceFolio != "" && a.UsedPediment != true && a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in data)
                    lst.Add(new PedimentAdministrationVM(item, CurrentPortalPURL));
            }
            catch
            {


            }
            ViewBag.Provider = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Used = false;
            return View(lst);
        }

        [HttpPost]
        public ActionResult PedimentAdministration(DateTime DateStart, DateTime DateEnd, int? CmbProvider, bool Used)
        {
            List<PedimentAdministrationVM> lst = new List<PedimentAdministrationVM>();
            try
            {


                var data = _PPInvoiceRepository.FindBy(a =>
                                                         a.Created_Date >= DateStart &&
                                                         a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                        a.Pedimento &&
                                                        a.InvoiceFolio != ""
                                                        && (Used == false || a.UsedPediment == true)
                                                        && (Used == true || a.UsedPediment != true)
                                                        && (CmbProvider == null || a.Cat_ProviderId_FK == CmbProvider)
                                                        && a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in data)
                    lst.Add(new PedimentAdministrationVM(item, CurrentPortalPURL));


            }
            catch
            {


            }
            ViewBag.Provider = _IComboBox.GetCustomAgent(CurrentCompanyId, true);
            ViewBag.Used = Used;
            return View(lst);
        }

        public ActionResult AddPicking(int Id)
        {
            PPInvoiceVM Result = new PPInvoiceVM();
            ViewBag.ActionMenuUrl = "/ProviderP/Provider/Invoice";
            try
            {
                var invoice = _PPInvoiceRepository.GetAll().Where(s => s.Id == Id).FirstOrDefault();
                Result = new PPInvoiceVM(invoice, "", CurrentPortalPURL, false);
            }
            catch (Exception e)
            { }

            return View(Result);
        }
        #endregion

        #region CP

        public ActionResult CreateCP()
        {

            ViewBag.Title = Resource.New + " CP";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Invoice = new List<SelectListItem>();

            CXPVM model = new CXPVM();
            model.Vsr = true;
            return View("CreateCP", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateCP(CXPVM vm)
        {
            ViewBag.Title = Resource.New + " CP";
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Invoice = new List<SelectListItem>();
            List<string> UUIDList = new List<string>();
            List<SelectListItem> ListInv = new List<SelectListItem>();
            try
            {
                #region Validaciones del modelo

                if (vm.xml == null)
                    ModelState.AddModelError("xml", Resource.Required);

                if (vm.pdf == null)
                {
                    ModelState.AddModelError("pdf", Resource.Required);
                    ModelState.AddModelError("", "PDF: " + Resource.Required);
                }
                #endregion 
                string FileDirect = "";
                string RFC = "";

                if (ModelState.IsValid)
                {
                    Comprobante40 ds4 = new Comprobante40();
                    PPInvoice NewInvoice = new PPInvoice();
                    NewInvoice.Voucher = "";
                    NewInvoice.PP_InvoiceStatusID_FK = 7;
                    NewInvoice.Complement = true;

                    #region Creacion de registro
                    if (vm.xml != null)
                    {

                        int fileSize = vm.xml.ContentLength;
                        string fileName = vm.xml.FileName;
                        string mimeType = vm.xml.ContentType;
                        byte[] m_Bytes = ReadToEnd(vm.xml.InputStream);
                        Stream stream = new MemoryStream(m_Bytes);


                        using (System.IO.StreamReader reader = new System.IO.StreamReader(vm.xml.InputStream))
                        {
                            while (!reader.EndOfStream)
                            {
                                string Red = reader.ReadLine();
                                if (Red.Contains("IdDocumento"))
                                {
                                    List<string> parameter = Red.Split(' ').ToList();

                                    foreach (var s in parameter)
                                    {
                                        if (s.Contains("IdDocumento"))
                                        {
                                            List<string> data = s.Split('"').ToList();
                                            UUIDList.Add(data.Where(w => w != "IdDocumento=" && w != "").FirstOrDefault());
                                        }
                                    }
                                }
                            }
                        }


                        if (mimeType == "application/xml" || mimeType == "text/xml")
                        {
                            System.IO.StreamReader fileContent = new System.IO.StreamReader(stream);
                            XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                            ds4 = (Comprobante40)serial.Deserialize(fileContent);

                            if (ds4.TipoDeComprobante != "P")
                            {
                                ModelState.AddModelError("", "No es un complemento de pago");
                                return View("CreateCP", vm);
                            }

                            Company Com = _CompanyRepository.GetSingle(s => s.RFC == ds4.Receptor.Rfc);
                            Provider prov = _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId);
                            Currency Curr = _CurrencyRepository.GetSingle(s => s.Code == (ds4.Moneda == "XXX" ? "MXN" : ds4.Moneda));
                            prov = prov == null ? _ProviderRepository.GetSingle(s => s.Id == vm.ProviderId) : prov;
                            RFC = prov == null ? "NoProveedor" : ds4.Emisor.Rfc;

                            if (prov.SAT_TaxRegime == null)
                            {
                                var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds4.Emisor.RegimenFiscal);
                                if (taxR != null)
                                    prov.SAT_TaxRegime_FK = taxR.Id;
                            }

                            ListInv = Inv_List(CurrentCompanyId, prov.Id, UUIDList);

                            if (ListInv.Count() == 0)
                            {
                                ModelState.AddModelError("", "No se encontraron facturas");
                                return View("CreateCP", vm);
                            }

                            NewInvoice.AddInvoice(ds4, CurrentUserId, true);
                            NewInvoice.TotalProduct = vm.TotalProduct;
                            NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                            NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                            NewInvoice.Cat_ProviderId_FK = prov.Id;

                            FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                            if (!Directory.Exists(FileDirect))
                            {
                                Directory.CreateDirectory(FileDirect);
                            }
                            DateTime InvoDate = Convert.ToDateTime(NewInvoice.InvoiceDate);
                            if (Curr.Id != 1)
                            {
                                if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoDate))
                                {
                                    NewInvoice.LastMonthRate = Curr.ExchangeRateHistoric.Where(a => a.Created_Date == InvoDate).FirstOrDefault().ExchangeRate;
                                    NewInvoice.Rate = NewInvoice.LastMonthRate;
                                }
                            }
                        }
                        System.IO.Stream fileStream = vm.xml.InputStream;

                        vm.xml.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    #endregion

                    #region otros documentos
                    if (vm.pdf != null)
                    {

                        int fileSize = vm.pdf.ContentLength;
                        string fileName = vm.pdf.FileName;
                        string mimeType = vm.pdf.ContentType;
                        System.IO.Stream fileStream = vm.pdf.InputStream;

                        vm.pdf.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }

                    if (vm.Other != null)
                    {

                        int fileSize = vm.Other.ContentLength;
                        string fileName = vm.Other.FileName;
                        string mimeType = vm.Other.ContentType;
                        System.IO.Stream fileStream = vm.Other.InputStream;

                        vm.Other.SaveAs(FileDirect + fileName);

                        PPInvoiceFile NewFiles = new PPInvoiceFile();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewInvoice.PPInvoiceFile.Add(NewFiles);
                    }
                    #endregion


                    #region Historico de Factura
                    PPInvoiceHistorical NewlogRE = new PPInvoiceHistorical();
                    NewlogRE.Created_Date = DateTime.Now;
                    NewlogRE.Created_User = CurrentUserId;
                    NewlogRE.Comments = Resource.Reclassify + " " + Resource.Invoice;
                    NewlogRE.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    NewInvoice.PPInvoiceHistorical.Add(NewlogRE);
                    #endregion
                    NewInvoice.InvoiceCP = true;
                    NewInvoice.Created_User = CurrentUserId;
                    NewInvoice.Created_Date = DateTime.Now;
                    _PPInvoiceRepository.Add(NewInvoice);

                    _unitOfWork.Commit();

                    #region Relacion OC CFDI
                    foreach (var inv in ListInv)
                    {
                        PPInvoiceCP CFDI_PO = new PPInvoiceCP();
                        CFDI_PO.PP_InvoiceId_FK = Convert.ToInt32(inv.Value);
                        CFDI_PO.PP_CP_InvoiceId_FK = NewInvoice.Id;
                        _PPInvoiceCPRepository.Add(CFDI_PO);
                    }
                    _unitOfWork.Commit();

                    #endregion

                    return RedirectToAction("Invoice");
                }

            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View("CreateCP", vm);
        }
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult GetPOs(string search)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {
                var Data = _PurchaseOrderRepository.FindBy(w => (w.Folio + "").Contains(search)
                    && w.Sys_PurchaseStatusId_FK == 24
                    && (w.Received != true || w.Logistic.Count != 0)
                    ).ToList()
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixPurchaseOrder, s.Folio)
                            ,
                        Value = s.Id.ToString()
                    }).Take(30).ToList();

                result = Data;
            }
            catch (Exception e)
            {

            }
            return Json(result);
        }

        
        [OutputCache(Duration = 60, VaryByParam = "TypeInvoiceId", Location = OutputCacheLocation.Server)]
        public ActionResult GetDefaultExpenseGroup(int TypeInvoiceId)
        {
            int ExpenseGroupIdDefault = -1;
           var TypeInvoiceData= _TypeInvoiceProvider.FindBy(a => a.Id == TypeInvoiceId)
                                                    .AsNoTracking()
                                                    .FirstOrDefault();

            if (TypeInvoiceData.Cat_ExpenseGroupId_FK == null)
            {
                var ExpenseGroupData = _ExpenseGroupRepository.FindBy(a => a.Code == "004").AsNoTracking().FirstOrDefault();
                if (ExpenseGroupData != null)
                    ExpenseGroupIdDefault = ExpenseGroupData.Id;
            } else
                ExpenseGroupIdDefault = TypeInvoiceData.Cat_ExpenseGroupId_FK.Value;

            return Json(ExpenseGroupIdDefault);
        }

        #region Invoice

        public ActionResult ChangeBoundInvoice(int PPInvoiceId, bool Outbound)
        {
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;

                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceStatus, i2 => i2.TypeInvoiceProvider);

                var ppInv = new PPInvoiceVM(PIN, "", CurrentPortalPURL, false);

                if (ppInv.TypeInvoiceId == Const_TypeInvoceProvider.Flete_R || ppInv.TypeInvoiceId == Const_TypeInvoceProvider.Flete_SR || ppInv.TypeInvoiceId == Const_TypeInvoceProvider.Ser_Logistica)
                {
                    PIN.Outbound = Outbound;
                }
                else if (ppInv.TypeInvoiceId == 0 && ppInv.IsLogistic == 1)
                {
                    PIN.Outbound = Outbound;
                }

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.Comments = "Cambio de Bound";
                Newlog.PP_InvoiceStatusID_FK = PIN.PP_InvoiceStatusID_FK;
                PIN.PPInvoiceHistorical.Add(Newlog);

                _PPInvoiceRepository.Edit(PIN);
                _unitOfWork.Commit();

                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }
        public ActionResult ChangeStatusInvoice(int PPInvoiceId, int PPInvoiceStatusId, string Comment, bool SendEmail, bool Outbound)
        {
            try
            {
                if (string.IsNullOrEmpty(Comment))
                    return Json(2);

                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;

                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoiceStatus, i2 => i2.TypeInvoiceProvider);
                PIN.PP_InvoiceStatusID_FK = PPInvoiceStatusId;
                PIN.Modified_Date = DateTime.Now;
                PIN.Modified_User = CurrentUserId;


                var ppInv = new PPInvoiceVM(PIN, "", CurrentPortalPURL, false);

                if (ppInv.TypeInvoiceId == Const_TypeInvoceProvider.Flete_R || ppInv.TypeInvoiceId == Const_TypeInvoceProvider.Flete_SR || ppInv.TypeInvoiceId == Const_TypeInvoceProvider.Ser_Logistica)
                {
                    PIN.Outbound = Outbound;
                }
                else if (ppInv.TypeInvoiceId == 0 && ppInv.IsLogistic == 1)
                {
                    PIN.Outbound = Outbound;
                }

                int resu = 0;
                int polyproceses = 220;

                if (PIN.Pedimento)
                {
                    polyproceses = 220;
                }
                else
                {
                    if (PIN.CreditNote)
                        polyproceses = 224;
                    else
                        polyproceses = 220;
                }

                if (PPInvoiceStatusId == 9)
                {
                    resu = _IPolicyService.CreatePolicy(226, PIN.Id, CurrentCompanyId);
                    if (SendEmail)
                    {
                        var us = _UserRepository.GetSingle(s => s.Id == CurrentUserId);
                        _NotificationServices.PPCancelProvider(PIN.Id, Comment, us.Email);
                    }
                }

                if (PPInvoiceStatusId == 2 && PIN.FromPortalP)
                {

                    if (_PPInvoiceRepository.GetAll().Any(a => a.ProviderRFC == PIN.ProviderRFC && a.InvoiceFolio == PIN.InvoiceFolio && a.PP_InvoiceStatusID_FK != 9 && a.Id != PIN.Id))
                    {
                        return Content("La factura ya existe en el sistema.", "text/plain");
                    }
                }

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.Comments = Comment;
                Newlog.PP_InvoiceStatusID_FK = PIN.PP_InvoiceStatusID_FK;
                PIN.PPInvoiceHistorical.Add(Newlog);

                if (PPInvoiceStatusId == 9 && PIN.InvoiceCP == true)
                { 
                    _PPInvoiceCPRepository.DeleteWhere(a => a.PP_CP_InvoiceId_FK == PPInvoiceId);
                }
                else
                if (PPInvoiceStatusId == 9 && PIN.InvoiceCP != true)
                {
                    _Kpi_CenterCostExp.DeleteWhere(s => s.PPInvoiceId_FK == PPInvoiceId); 
                }

                _PPInvoiceRepository.Edit(PIN);
                _unitOfWork.Commit();

                if (PPInvoiceStatusId == 9)
                {
                    var DataFiles = _PPInvoiceFileRepository.FindBy(a => a.PP_InvoiceId_FK == PPInvoiceId).ToList();

                    if (DataFiles != null)
                    {
                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + PIN.ProviderRFC + @"\";
                        foreach (var DataFile in DataFiles)
                        {

                            string FileName = DataFile.Name;

                            if (System.IO.File.Exists(FileDirect + FileName))
                            {
                                try
                                {
                                    System.IO.File.Move(FileDirect + FileName, FileDirect + "cancelado_" + FileName);

                                    DataFile.Name = "cancelado_" + FileName;

                                    _PPInvoiceFileRepository.Edit(DataFile);
                                    _unitOfWork.Commit();
                                }
                                catch (Exception e)
                                {


                                }

                            }


                        }
                    }
                }
                 
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult NewPolicy(int PPInvoiceId, int TypePolicy)
        {
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                var PolicyClass = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).PolicyClass;
                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);

                if (PolicyClass == 3)
                {
                    int resu = 0;
                    if (_PPInvoiceRepository.GetAll().Any(a => a.ProviderRFC == PIN.ProviderRFC && a.InvoiceFolio == PIN.InvoiceFolio && a.PP_InvoiceStatusID_FK != 9 && a.Id != PIN.Id))
                    {
                        return Content("La factura ya existe en el sistema.", "text/plain");
                    }
                    else if (Period == 0)
                    {
                        if (TypePolicy != 0)
                        {
                            PIN.Cat_TypeInvoiceId_FK = TypePolicy;
                            _PPInvoiceRepository.Edit(PIN);
                            _unitOfWork.Commit();
                        }
                        else if (PIN.CreditNote)
                        {
                            PIN.Cat_TypeInvoiceId_FK = Const_TypeInvoceProvider.Nota_Credito;
                            _PPInvoiceRepository.Edit(PIN);
                            _unitOfWork.Commit();
                        }
                        else
                        {
                            if (PIN.Complement == false)
                            {
                                PIN.Cat_TypeInvoiceId_FK = Const_TypeInvoceProvider.producto;
                                _PPInvoiceRepository.Edit(PIN);
                                _unitOfWork.Commit();
                            }
                            else
                            {
                                PIN.Cat_TypeInvoiceId_FK = Const_TypeInvoceProvider.Otro;
                                _PPInvoiceRepository.Edit(PIN);
                                _unitOfWork.Commit();
                            }
                        }

                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (PIN.InvoiceDate < StartDate)
                            return Content(Resource.ErrorPeriod, "text/plain");
                        else
                        {
                            if (TypePolicy == 0)
                            {
                                if (PIN.Pedimento)
                                {
                                    resu = _IPolicyService.CreatePolicy(220, PIN.Id, CurrentCompanyId);
                                }
                                else
                                {
                                    if (PIN.CreditNote)
                                        resu = _IPolicyService.CreatePolicy(224, PIN.Id, CurrentCompanyId);
                                    else
                                        resu = _IPolicyService.CreatePolicy(220, PIN.Id, CurrentCompanyId);
                                }
                            }
                            else
                            {
                                if (TypePolicy != 26 && TypePolicy != 30)
                                    resu = _IPolicyService.CreatePolicy(220, PIN.Id, CurrentCompanyId, TypePolicy);
                            }
                        }
                    }
                    else
                    {
                        if (TypePolicy != 0)
                        {
                            PIN.Cat_TypeInvoiceId_FK = TypePolicy;
                            _PPInvoiceRepository.Edit(PIN);
                            _unitOfWork.Commit();
                        }
                        else
                        {
                            if (PIN.Complement == false)
                            {
                                PIN.Cat_TypeInvoiceId_FK = Const_TypeInvoceProvider.producto;
                                _PPInvoiceRepository.Edit(PIN);
                                _unitOfWork.Commit();
                            }
                            else
                            {
                                PIN.Cat_TypeInvoiceId_FK = Const_TypeInvoceProvider.Otro;
                                _PPInvoiceRepository.Edit(PIN);
                                _unitOfWork.Commit();
                            }
                        }

                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        if (PIN.InvoiceDate < StartDate)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                        else
                        if (TypePolicy == 0)
                        {
                            if (PIN.Pedimento)
                            {
                                resu = _IPolicyService.CreatePolicy(220, PIN.Id, CurrentCompanyId);
                            }
                            else
                            {
                                if (PIN.CreditNote)
                                    resu = _IPolicyService.CreatePolicy(224, PIN.Id, CurrentCompanyId);
                                else
                                    resu = _IPolicyService.CreatePolicy(220, PIN.Id, CurrentCompanyId);
                            }
                        }
                        else
                        {
                            if (TypePolicy != 26 && TypePolicy != 30)
                                resu = _IPolicyService.CreatePolicy(220, PIN.Id, CurrentCompanyId, TypePolicy);
                        }

                    }
                }
                if (PolicyClass == 1)
                {
                    int resu = 0;

                    if (TypePolicy != 0)
                    {
                        PIN.Cat_SubGroupId_FK = TypePolicy;
                        _PPInvoiceRepository.Edit(PIN);
                        _unitOfWork.Commit();
                    }
                    resu = _IPolicyService.CreatePolicy(220, PIN.Id, CurrentCompanyId, TypePolicy);
                }
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }

        }

        public ActionResult LoadPO(int PPInvoiceId, DateTime? Start, DateTime? End)
        {
            ICollection<ProviderPVM> Result = new List<ProviderPVM>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
            var validation = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, u => u.CompanySystemAlteration).CompanySystemAlteration.PPReceptionOC;

            try
            {
                foreach (var item in Invoice.PPInvoiceOC.Select(s => s.PurchaseOrder))
                {
                    ProviderPVM po = new ProviderPVM(item, prefixPO);
                    po.in_use = (po.Received == true && Invoice.Complement == false && Invoice.CreditNote == false && Invoice.Advance == false && Invoice.Third_Parties == false && Invoice.Pedimento == false) ? true : false;

    

                    if (item.Company.CompanySystemAlteration.Branch)
                    {
                        po.in_use = false;
                    }else
                    if (!item.Company.CompanySystemAlteration.ReceptionWithInvoice)
                    {
                        po.in_use = false;
                    }
                    Result.Add(po);
                }

                if (Invoice.Advance)
                {

                    foreach (var item in _PurchaseOrderRepository.GetAll()
                                  .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                  && (w.Cat_Prodvider_CBId_FK == Invoice.Cat_ProviderId_FK || w.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK)
                                  //&& !w.PPInvoiceOC.Any(a=> a.PPInvoice.Advance==true && Invoice.Cat_TypeInvoiceId_FK != 30) 
                                  && w.Cat_CompanyId_FK == CurrentCompanyId))
                    {
                        if (!Result.Any(w => w.Id == item.Id))
                            Result.Add(new ProviderPVM(item, prefixPO));
                    }
                }
                else if (Invoice.Third_Parties)
                {

                    foreach (var item in _PurchaseOrderRepository.GetAll()
                                  .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                  //&& (w.Cat_Prodvider_CBId_FK == Invoice.Cat_ProviderId_FK || w.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK)
                                  && (w.Created_Date >= Start && w.Created_Date <= End)
                                  && w.Cat_CompanyId_FK == CurrentCompanyId))
                    {
                        if (!Result.Any(w => w.Id == item.Id))
                            Result.Add(new ProviderPVM(item, prefixPO));
                    }
                }
                else
                {
                    if (!validation && !Invoice.Complement)
                    {
                        //DateTime Star = DateTime.Now.AddMonths(-6);

                        foreach (var item in _PurchaseOrderRepository.GetAll()
                                      .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                      && (w.Cat_Prodvider_CBId_FK == Invoice.Cat_ProviderId_FK || w.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK)
                                      && (w.Created_Date >= Start && w.Created_Date <= End)
                                      && ( w.PPInvoiceOC.Where(inv=> inv.PPInvoice.Complement==false && inv.PPInvoice.PP_InvoiceStatusID_FK!=9).Sum(s=> s.PPInvoice.Amount)< w.Total || w.PPInvoiceOC.Count()==0)
                                      && w.Cat_CompanyId_FK == CurrentCompanyId))
                            if (!Result.Any(w => w.Id == item.Id))
                                Result.Add(new ProviderPVM(item, prefixPO));

                    }
                    else
                    if (Invoice.Company.CompanySystemAlteration.Waymatch && !Invoice.Complement)
                    {
                        if (Invoice.CreditNote)
                        {
                            var dataPO = _PurchaseOrderRepository.FindBy(a => a.Sys_PurchaseStatusId_FK == 24
                            && a.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK
                            && a.Quotation.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK
                            && a.Total >= Invoice.Amount
                            );

                            foreach (var item in dataPO)
                                if (!Result.Any(w => w.Id == item.Id))
                                    Result.Add(new ProviderPVM(item, prefixPO));
                        }
                        else
                        {
                            if (Invoice.PPInvoiceOC.Count == 0)
                            {

                                decimal amountP = Invoice.Amount * ((decimal)Invoice.Company.CompanySystemAlteration.Waymatch_Percentage / 100);

                                decimal amountS = Invoice.Amount - amountP;
                                decimal amountE = Invoice.Amount + amountP;

                                var pos = _PurchaseOrderRepository.GetAll()
                                              .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                              && w.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK
                                              && w.Quotation.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK
                                              && (w.PurchaseOrderItem.Sum(a => a.Quantity) == Invoice.TotalProduct || Invoice.TotalProduct == 0)
                                              && (w.PurchaseOrderItem.Any(a => a.UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK == Invoice.Cat_UnitOfMeasureID_FK) || Invoice.Cat_UnitOfMeasureID_FK == null)
                                              && (w.Received == null || w.Received == false || w.Company.CompanySystemAlteration.PPReceptionOC==true)
                                              && (w.Total >= amountS && w.Total <= amountE)
                                              && w.Cat_CompanyId_FK == CurrentCompanyId).ToList();
                                foreach (var item in pos)
                                {
                                    if (!Result.Any(w => w.Id == item.Id))
                                        Result.Add(new ProviderPVM(item, prefixPO));
                                }
                            }
                        }


                    }
                    else
                    {
                        if (Invoice.Company.CompanySystemAlteration.ExpensesPurchaseOrder && Invoice.Complement)
                        {
                            foreach (var item in _PurchaseOrderRepository.GetAll()
                                    .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                    && (w.Created_Date >= Start && w.Created_Date <= End)
                                    && w.Cat_CompanyId_FK == CurrentCompanyId))
                            {
                                if (!Result.Any(w => w.Id == item.Id))
                                    Result.Add(new ProviderPVM(item, prefixPO));
                            }
                        }
                        else
                        {
                            if (Invoice.Provider.IsAnInvoiceProvider)// es proveedor de facturas
                            {
                                //obtiene todas las OC de aquellos proveedores que no emiten facturas
                                foreach (var item in _PurchaseOrderRepository.FindBy(a => a.Sys_PurchaseStatusId_FK == 24
                                         && a.Provider.IssueInvoices == false
                                         && a.Quotation.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK
                                         && a.Received == true
                                         //  && (w.Received == null || w.Received == false)
                                         && a.Cat_CompanyId_FK == CurrentCompanyId
                                         && !a.PPInvoice.Any()
                                         ))
                                {
                                    if (!Result.Any(w => w.Id == item.Id))
                                        Result.Add(new ProviderPVM(item, prefixPO));
                                }

                            }
                            else
                            {
                                if (Invoice.Company.CompanySystemAlteration.Branch)
                                {
                                    foreach (var item in _PurchaseOrderRepository.GetAll()
                                              .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                              && w.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK
                                              && w.Quotation.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK 
                                              && w.Cat_CompanyId_FK == CurrentCompanyId).OrderByDescending(o => o.Created_Date).Take(150))
                                    {
                                        if (!Result.Any(w => w.Id == item.Id))
                                            Result.Add(new ProviderPVM(item, prefixPO));
                                    }
                                }
                                else
                                {
                                    foreach (var item in _PurchaseOrderRepository.GetAll()
                                              .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                              && w.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK
                                              && w.Quotation.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK
                                              && (Invoice.CreditNote ? w.Received == true : (w.Received == null || w.Received == false || w.Company.CompanySystemAlteration.PPReceptionOC == true)) 
                                              && w.Cat_CompanyId_FK == CurrentCompanyId))
                                    {
                                        if (!Result.Any(w => w.Id == item.Id))
                                            Result.Add(new ProviderPVM(item, prefixPO));
                                    }
                                }
                            }


                        }
                    }
                }

            }
            catch
            {
            }
            var json = Json(Result);
            json.MaxJsonLength = 1073741824;
            return json;
            //return Json(Result);
        }

        public ActionResult ChangeComInvoice(int PPInvoiceId)
        {
            PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
            bool Result = false;
            try
            {
                Invoice.Complement = true;

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.Comments = "Cambio complementaria";
                Newlog.PP_InvoiceStatusID_FK = 1;
                Invoice.PPInvoiceHistorical.Add(Newlog);

                _PPInvoiceRepository.Edit(Invoice);
                _unitOfWork.Commit();
                Result = true;
            }
            catch
            {
            }
            return Json(Result);
        }

        public ActionResult LoadPOinvoice(int Cat_ProviderId_FK, int? Cat_CurrencyId_FK, bool Third_Parties)
        {
            ICollection<SelectListItem> Result = new List<SelectListItem>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            var validation = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, u => u.CompanySystemAlteration).CompanySystemAlteration.PPReceptionOC;


            try
            {
                if (Third_Parties)
                {
                    DateTime Star = DateTime.Now.AddMonths(-48);

                    foreach (var item in _PurchaseOrderRepository.GetAll()
                                  .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                  && (w.Cat_Prodvider_CBId_FK == Cat_ProviderId_FK || w.Cat_ProviderId_FK == Cat_ProviderId_FK)
                                  && w.Created_Date > Star
                                  && w.Cat_CompanyId_FK == CurrentCompanyId))
                        Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = prefixPO + item.Folio });
                }
                else
                {
                    if (validation)
                    {
                        foreach (var item in _PurchaseOrderRepository.GetAll()
                                      .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                      && w.Cat_ProviderId_FK == Cat_ProviderId_FK
                                      && (w.Received == null || w.Received == false)
                                      && w.Cat_CompanyId_FK == CurrentCompanyId))
                            Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = prefixPO + item.Folio });
                    }
                    else
                    {
                        DateTime Star = DateTime.Now.AddMonths(-3);

                        foreach (var item in _PurchaseOrderRepository.GetAll()
                                      .Where(w => w.Sys_PurchaseStatusId_FK == 24
                                      && (w.Cat_Prodvider_CBId_FK == Cat_ProviderId_FK || w.Cat_ProviderId_FK == Cat_ProviderId_FK)
                                      && w.Created_Date > Star
                                      && w.Cat_CompanyId_FK == CurrentCompanyId))
                            Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = prefixPO + item.Folio });
                    }
                }
            }
            catch
            {
            }
            return Json(Result);
        }

        public ActionResult LoadNCinvoice(int Cat_ProviderId_FK)
        {
            ICollection<SelectListItem> Result = new List<SelectListItem>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);


            try
            {
                foreach (var item in _PPInvoiceRepository.GetAll()
                              .Where(w => w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 7
                              && w.Cat_ProviderId_FK == Cat_ProviderId_FK
                              && w.CreditNote == true
                              && w.Cat_CompanyId_FK == CurrentCompanyId))
                    Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.InvoiceFolio });

            }
            catch
            {
            }
            return Json(Result);
        }

        public ActionResult Loadinvoice(int Cat_ProviderId_FK)
        {
            ICollection<SelectListItem> Result = new List<SelectListItem>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);


            try
            {
                foreach (var item in _PPInvoiceRepository.GetAll()
                              .Where(w => w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 7
                              && w.Cat_ProviderId_FK == Cat_ProviderId_FK
                              && w.Cat_CompanyId_FK == CurrentCompanyId))
                    Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.InvoiceFolio });

            }
            catch
            {
            }
            return Json(Result);
        }

        public ActionResult SelectPO(int PPInvoiceId, List<ProviderPVM> PurchaseOrderId)
        {
            PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);

            try
            {
                foreach (var PO in PurchaseOrderId)
                {
                    if (!Invoice.PPInvoiceOC.Any(a => a.PO_PurchaseOrderId_FK == PO.Id))
                    {
                        string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
                        PurchaseOrder PurchaseOrder = _PurchaseOrderRepository.GetSingle(s => s.Id == PO.Id);

                        PPInvoiceOC New_PInvoiceOC = new PPInvoiceOC();
                        New_PInvoiceOC.PO_PurchaseOrderId_FK = PurchaseOrder.Id;
                        Invoice.PPInvoiceOC.Add(New_PInvoiceOC);

                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.Comments = Resource.PO_assigned + " : " + string.Format("{0}{1}", prefixPO, PurchaseOrder.Folio);
                        Newlog.PP_InvoiceStatusID_FK = 1;
                        Invoice.PPInvoiceHistorical.Add(Newlog);

                        _PPInvoiceRepository.Edit(Invoice);
                        _unitOfWork.Commit();

                        Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
                        var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate)/* / (Invoice.PPInvoiceOC.Count() == 0 ? 1 : Invoice.PPInvoiceOC.Count())*/;
                        var KG = Invoice.PPInvoiceOC.Sum(s => s.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent));
                        var Amount_KG = Amount / KG;
                        foreach (var po in Invoice.PPInvoiceOC)
                        {
                            po.Amount = Amount;
                            var KGPO = po.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent);
                            if (Invoice.Complement)
                                po.Expense_Amount = Amount_KG;
                            _PPInvoiceOCRepository.Edit(po);
                        }
                        _unitOfWork.Commit();
                    }
                }
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult DeletePO(int PPInvoiceId, int PurchaseOrderId)
        {

            try
            {
                _PPInvoiceOCRepository.DeleteWhere(w => w.PO_PurchaseOrderId_FK == PurchaseOrderId && w.PP_CN_InvoiceId_FK == PPInvoiceId);
                _unitOfWork.Commit();

                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
                var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate) / (Invoice.PPInvoiceOC.Count() == 0 ? 1 : Invoice.PPInvoiceOC.Count());
                var KG = Invoice.PPInvoiceOC.Sum(s => s.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent));
                var Amount_KG = Amount / KG;
                foreach (var po in Invoice.PPInvoiceOC)
                {
                    po.Amount = Amount;
                    po.Expense_Amount = Amount_KG;
                    _PPInvoiceOCRepository.Edit(po);
                }
                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult LoadNC(int PPInvoiceId)
        {
            ICollection<PPInvoiceVM> Result = new List<PPInvoiceVM>();
            PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);

            try
            {
                foreach (var item in Invoice.INV_PPInvoice)
                {
                    PPInvoiceVM po = new PPInvoiceVM(item.CN_PPInvoice, "");
                    po.in_use = true;
                    po.ToPay = item.Amount.ToString("$#.00");
                    Result.Add(po);
                }

                if (Invoice.PP_InvoiceStatusID_FK != 5)
                {
                    foreach (var item in _PPInvoiceRepository.GetAll()
                                  .Where(w => w.PP_InvoiceStatusID_FK != 7
                                  && w.Cat_ProviderId_FK == Invoice.Cat_ProviderId_FK
                                  && w.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK
                                  && w.CreditNote == true
                                  && (w.PP_InvoiceStatusID_FK != 9)
                                  && w.Cat_CompanyId_FK == CurrentCompanyId))
                        Result.Add(new PPInvoiceVM(item, ""));
                }
            }
            catch
            {
            }
            return Json(Result);
        }

        public ActionResult SelectNC(int PPInvoiceId, int NCId, decimal Amount)
        {
            PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            PPInvoice CreditNote = _PPInvoiceRepository.GetSingle(s => s.Id == NCId);

            try
            {
                if(Amount> CreditNote.ToPay)
                    return Content("El monto no puede ser mayor al de la NC", "text/plain");

                if (Amount > Invoice.ToPay)
                    return Content("El monto no puede ser mayor al pendiente por pagar", "text/plain");

                Invoice.ToPay = Invoice.ToPay - Amount;
                if (Invoice.ToPay == 0)
                    Invoice.PP_InvoiceStatusID_FK = 5;

                CreditNote.ToPay -= Amount;

                PPInvoiceCN CNA = new PPInvoiceCN();
                CNA.PP_CN_InvoiceId_FK = CreditNote.Id;
                CNA.PP_InvoiceId_FK = Invoice.Id;
                CNA.Amount = Amount;

                Invoice.INV_PPInvoice.Add(CNA);

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.Comments = Resource.NC_Assignet + " : " + string.Format("{0}{1}", prefixPO, CreditNote.InvoiceFolio);
                Newlog.PP_InvoiceStatusID_FK = 1;
                Invoice.PPInvoiceHistorical.Add(Newlog);

                if(CreditNote.ToPay <=0)
                    CreditNote.PP_InvoiceStatusID_FK = 7;

                _PPInvoiceRepository.Edit(Invoice);
                _PPInvoiceRepository.Edit(CreditNote);
                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult DeleteNC(int PPInvoiceId, int PPInvoiceNCId)
        {

            try
            {

                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
                PPInvoice InvoiceNC = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceNCId);
                PPInvoiceCN PInvoiceCN = _PPInvoiceCNRepository.GetSingle(w => w.PP_InvoiceId_FK == PPInvoiceId && w.PP_CN_InvoiceId_FK == PPInvoiceNCId);

                Invoice.ToPay += PInvoiceCN.Amount;
                InvoiceNC.ToPay += PInvoiceCN.Amount;
                InvoiceNC.PP_InvoiceStatusID_FK = 2;

                if (Invoice.ToPay == Invoice.Amount)
                    Invoice.PP_InvoiceStatusID_FK = 2;
                else
                    Invoice.PP_InvoiceStatusID_FK = 6;

                _PPInvoiceRepository.Edit(Invoice);
                _PPInvoiceRepository.Edit(InvoiceNC);
                _unitOfWork.Commit();
                _PPInvoiceCNRepository.DeleteWhere(w => w.PP_InvoiceId_FK == PPInvoiceId && w.PP_CN_InvoiceId_FK == PPInvoiceNCId);
                _unitOfWork.Commit();

                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult GetRetention(int providerId)
        {
            var Provider = _ProviderRepository.GetSingle(s => s.Id == providerId);
            if (Provider.Foreign == true)
                return Json(false);

            return Json(Provider.Retention);
        }

        public ActionResult GetIndirect(int providerId)
        {
            var Provider = _ProviderRepository.GetSingle(s => s.Id == providerId);
            if (Provider.Foreign == true)
                return Json(false);

            return Json(Provider.Indirect);
        }


        public ActionResult GetSLCXP(int providerId)
        {
            var Provider = _ProviderRepository.GetSingle(s => s.Id == providerId);

            return Json(Provider.NoLimitCXP);
        }
        public ActionResult LoadPIcking(int PPInvoiceId, DateTime Start, DateTime End)
        {
            ICollection<PickingListVM> Result = new List<PickingListVM>();

            try
            {
                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId, i => i.PPInvoicePIK);
                var data = _PickingListRepository.GetPickingList(Start, End, null, null, CurrentCompanyId, null);
                if (data != null)
                {
                    foreach (var item in data)
                    {
                        if (!Invoice.PPInvoicePIK.Any(a => a.PIK_PickingListId_FK == item.Id))
                            Result.Add(new PickingListVM(item));
                    }
                }
            }
            catch (Exception e)
            {
            }
            return Json(Result);
        }

        public ActionResult SelectPIcking(int PPInvoiceId, List<PickingListVM> PurchaseOrderId)
        {
            PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);

            try
            {
                foreach (var PO in PurchaseOrderId)
                {
                    if (!Invoice.PPInvoicePIK.Any(a => a.PIK_PickingListId_FK == PO.Id))
                    {
                        string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPickingList);
                        Model.PickingList PurchaseOrder = _PickingListRepository.GetSingle(s => s.Id == PO.Id);

                        PPInvoicePIK New_PInvoiceOC = new PPInvoicePIK();
                        New_PInvoiceOC.PIK_PickingListId_FK = PurchaseOrder.Id;
                        Invoice.PPInvoicePIK.Add(New_PInvoiceOC);

                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.Comments = Resource.PickingList + " : " + string.Format("{0}{1}", prefixPO, PurchaseOrder.Folio);
                        Newlog.PP_InvoiceStatusID_FK = 1;
                        Invoice.PPInvoiceHistorical.Add(Newlog);

                        _PPInvoiceRepository.Edit(Invoice);
                        _unitOfWork.Commit();

                        Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);
                        var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate)/* / (Invoice.PPInvoiceOC.Count() == 0 ? 1 : Invoice.PPInvoiceOC.Count())*/;
                        var KG = Invoice.PPInvoicePIK.Sum(s => s.PickingList.PickingListItem.Sum(s2 => s2.Quantity));
                        var Amount_KG = Amount / KG;
                        foreach (var po in Invoice.PPInvoicePIK)
                        {
                            po.Amount = Amount;
                            if (Invoice.Complement)
                                po.Expense_Amount = Amount_KG;
                            _PPInvoicePIKRepository.Edit(po);
                        }
                        _unitOfWork.Commit();
                    }
                }
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult ChangeTypePolicy(int PPInvoiceId, int TypePolicy)
        {
            try
            {
                PPInvoice PIN = _PPInvoiceRepository.GetSingle(s => s.Id == PPInvoiceId);

                if (PIN.Company.CompanySystemAlteration.Branch)
                {
                    PIN.Cat_TypeInvoiceId_FK = TypePolicy;

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.Comments = "Cambio tipo de factua";
                    Newlog.PP_InvoiceStatusID_FK = PIN.PP_InvoiceStatusID_FK;
                    PIN.PPInvoiceHistorical.Add(Newlog);

                    _PPInvoiceRepository.Edit(PIN);
                }
                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }

        }
        #endregion

        #region Manejo de archivos 

        public FileResult DownloadFile(int ID)
        {
            PPInvoiceFile file = _PPInvoiceFileRepository.GetAll().Where(m => m.Id == ID).FirstOrDefault();
            if (file != null)
            {
                string FileDirect = CurrentPathFiles + CurrentCompanyId + "/PPortal/" + file.PPInvoice.ProviderRFC + "/";
                byte[] fileBytes = System.IO.File.ReadAllBytes(FileDirect + file.Name);
                string fileName = file.Name;
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            return null;
        }

        public ActionResult Upload()
        {
            List<string> result = new List<string>();
            int POID = Convert.ToInt32(Request.Form["POID"]);
            PurchaseOrder PO = _PurchaseOrderRepository.GetSingle(s => s.Id == POID);
            decimal Amount = PO.Total + 1;

            try
            {
                Comprobante33 ds = new Comprobante33();

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);

                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                    ds = (Comprobante33)serial.Deserialize(fileContent);
                    User us = _UserRepository.GetSingle(s => s.Id == CurrentUserId);

                    if (!_CompanyRepository.GetAll().Any(a => a.RFC == ds.Receptor.Rfc && a.Id == CurrentCompanyId))
                    {
                        result.Add("La factura no corresponde a la compañia seleccionada.");
                    }
                    if (!_ProviderRepository.GetAll().Any(a => a.RFC == us.UserName && a.RFC == ds.Emisor.Rfc))
                    {
                        result.Add("La factura no coincide con el proveedor.");
                    }
                    if (_PPInvoiceRepository.GetAll().Any(a => a.ProviderRFC == ds.Emisor.Rfc && a.InvoiceFolio == ds.Folio && a.PP_InvoiceStatusID_FK != 3) && PO.PPInvoice.Count == 0)
                    {
                        result.Add("La factura ya existe en el sistema.");
                    }

                    decimal total = Convert.ToDecimal(ds.Total);
                    if (total > Amount)
                    {
                        result.Add("EL monto de orden de compra y la factura no coinciden");
                    }
                    if (ds.Moneda != PO.Quotation.Currency.Code)
                    {
                        result.Add("La moneda de orden de compra y la factura no coinciden");
                    }

                    if (CurrentConsultaCFDIService)
                    {
                        ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                        String Sello = ds.Sello.Substring((ds.Sello.Length - 8), 8);
                        string querySend = "?re=" + ds.Emisor.Rfc + "&rr=" + ds.Receptor.Rfc + "&tt=" + ds.Total + "&id=" + ds.Complemento.FirstOrDefault().UUID + "&fe=" + Sello;
                        Acuse ac = CFDI.Consulta(querySend);

                        if (ac.Estado != "Vigente")
                        {
                            result.Add("La factura no cumple los requerimientos del SAT.");
                        }
                    }

                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result });
                return Content(jsonData, "text/plain");
            }
            catch
            {
                return Content(Resource.Error, "text/plain");
            }
        }

        public ActionResult SaveInvoice()
        {
            try
            {
                Comprobante33 ds = new Comprobante33();
                int POID = Convert.ToInt32(Request.Form["POID"]);
                PurchaseOrder PO = _PurchaseOrderRepository.GetSingle(s => s.Id == POID);
                PPInvoice NewInvoice = new PPInvoice();

                NewInvoice.Advance = false;
                NewInvoice.Warranty = 0;
                NewInvoice.Third_Parties = false;
                NewInvoice.CostIndirect = false;

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = PO.Id + "_" + file.FileName;
                    string mimeType = file.ContentType;

                    if (mimeType == "application/xml" || mimeType == "text/xml")
                    {
                        System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);
                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                        ds = (Comprobante33)serial.Deserialize(fileContent);
                        if (PO.PPInvoice.Count != 0)
                        {
                            NewInvoice = PO.PPInvoice.FirstOrDefault();
                        }

                        NewInvoice.AddInvoice(ds, CurrentUserId, true);
                        NewInvoice.Cat_CurrencyId_FK = PO.Quotation.Cat_CurrencyId_FK;
                        NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                        NewInvoice.Cat_ProviderId_FK = PO.Cat_ProviderId_FK;
                    }
                    System.IO.Stream fileStream = file.InputStream;

                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    if (PO.PPInvoice.Count != 0)
                    {
                        _PPInvoiceFileRepository.DeleteWhere(dw => dw.PP_InvoiceId_FK == NewInvoice.Id);
                    }
                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                }

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                NewInvoice.PPInvoiceHistorical.Add(Newlog);
                if (NewInvoice.Id == 0)
                {
                    PO.PPInvoice.Add(NewInvoice);
                    _PurchaseOrderRepository.Edit(PO);
                }
                else
                {
                    _PPInvoiceRepository.Edit(NewInvoice);
                }

                _unitOfWork.Commit();

                _NotificationServices.PortalProviderNewInvoice(NewInvoice.Id);

                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult ValidCFDI()
        {
            List<string> result = new List<string>();
            string total = "";

            try
            {
                int Provider = Convert.ToInt32(Request.Form["Provider"]);
                bool Third_Parties = Convert.ToBoolean(Request.Form["Third_Parties"]);

                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);
                    bool vsr33 = false;
                    List<string> csvData = new List<string>();
                    byte[] m_Bytes = ReadToEnd(file.InputStream);
                    Stream stream = new MemoryStream(m_Bytes);
                    using (System.IO.StreamReader reader = new System.IO.StreamReader(file.InputStream))
                    {
                        while (!reader.EndOfStream)
                        {
                            string Red = reader.ReadLine();
                            if (Red.Contains("\"3.3\""))
                            {
                                vsr33 = true;
                                reader.Close();
                                break;
                            }
                        }
                    }

                    if (vsr33)
                    {
                        Comprobante33 ds = new Comprobante33();
                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante33));
                        ds = (Comprobante33)serial.Deserialize(stream);
                        Provider prov = _ProviderRepository.GetSingle(s => s.Id == Provider);
                        total = ds.SubTotal;
                        if (!_CompanyRepository.GetAll().Any(a => a.RFC == ds.Receptor.Rfc && a.Id == CurrentCompanyId))
                        {
                            result.Add("La factura no corresponde a la compañia seleccionada.");
                        }
                        if (!Third_Parties)
                        {
                            if (!_ProviderRepository.GetAll().Any(a => a.RFC == prov.RFC && a.RFC == ds.Emisor.Rfc))
                            {
                                result.Add("La factura no coincide con el proveedor.");
                            }
                        }

                        if (ds.Complemento.Count() == 1)
                            if (ds.Complemento[0].UUID != "" && ds.Complemento[0].UUID != null)
                            {
                                string UUID = ds.Complemento[0].UUID;

                                if (!Third_Parties)
                                {
                                    if (_PPInvoiceRepository.GetAll().Any(a => a.ProviderRFC == ds.Emisor.Rfc && a.UUID == UUID && a.PP_InvoiceStatusID_FK != 9))
                                    {
                                        result.Add("La factura ya existe en el sistema.");
                                    }
                                }
                                else
                                {
                                    if (_PPInvoiceRepository.GetAll().Any(a => a.UUID == UUID && a.PP_InvoiceStatusID_FK != 9 && a.Cat_ProviderId_FK == Provider))
                                    {
                                        result.Add("La factura ya existe en el sistema.");
                                    }

                                }
                            }

                        if (!Third_Parties)
                        {
                            if (Period == 0)
                            {
                                DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                                if (Convert.ToDateTime(ds.Fecha) < StartDate)
                                    result.Add(Resource.ErrorPeriod);
                            }
                            else
                            {
                                DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                                if (Convert.ToDateTime(ds.Fecha) < StartDate)
                                    result.Add(Resource.ErrorPeriod);
                            }
                        }

                        if (CurrentConsultaCFDIService)
                        {
                            if (Convert.ToDateTime(ds.Fecha).Year == DateTime.Now.Year)
                            {
                                ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                                String Sello = ds.Sello.Substring((ds.Sello.Length - 8), 8);
                                string querySend = "?re=" + ds.Emisor.Rfc + "&rr=" + ds.Receptor.Rfc + "&tt=" + ds.Total + "&id=" + ds.Complemento.FirstOrDefault().UUID;
                                Acuse ac = CFDI.Consulta(querySend);

                                if (ac.Estado != "Vigente")
                                {
                                    result.Add("La factura no cumple los requerimientos del SAT." + ac.Estado);
                                }
                            }
                        }
                    }
                    else
                    {
                        Comprobante40 ds4 = new Comprobante40();
                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                        ds4 = (Comprobante40)serial.Deserialize(stream);

                        decimal subtotal = Convert.ToDecimal(ds4.SubTotal) - Convert.ToDecimal(ds4.Descuento);

                        total = subtotal.ToString();
                        Provider prov = _ProviderRepository.GetSingle(s => s.Id == Provider);

                        if (!_CompanyRepository.GetAll().Any(a => a.RFC == ds4.Receptor.Rfc && a.Id == CurrentCompanyId))
                        {
                            result.Add("La factura no corresponde a la compañia seleccionada.");
                        }
                        if (!Third_Parties && prov.RFC != "XXAX010101XXX")
                        {
                            if (!_ProviderRepository.GetAll().Any(a => a.RFC == prov.RFC && a.RFC == ds4.Emisor.Rfc))
                            {
                                result.Add("La factura no coincide con el proveedor.");
                            }
                        }

                        if (ds4.Complemento.TimbreFiscalDigital !=null)
                            if (ds4.Complemento.TimbreFiscalDigital.UUID != "" && ds4.Complemento.TimbreFiscalDigital.UUID != null)
                            {
                                string UUID = ds4.Complemento.TimbreFiscalDigital.UUID;

                                if (!Third_Parties)
                                {
                                    if (_PPInvoiceRepository.GetAll().Any(a => a.ProviderRFC == ds4.Emisor.Rfc && a.UUID == UUID && a.PP_InvoiceStatusID_FK != 9))
                                    {
                                        result.Add("La factura ya existe en el sistema.");
                                    }
                                }
                                else
                                {
                                    if (_PPInvoiceRepository.GetAll().Any(a => a.UUID == UUID && a.PP_InvoiceStatusID_FK != 9 && a.Cat_ProviderId_FK == Provider))
                                    {
                                        result.Add("La factura ya existe en el sistema.");
                                    }

                                }
                            }

                        if (!Third_Parties)
                        {
                            if (Period == 0)
                            {
                                DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                                if (Convert.ToDateTime(ds4.Fecha) < StartDate)
                                    result.Add(Resource.ErrorPeriod);
                            }
                            else
                            {
                                DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                                if (Convert.ToDateTime(ds4.Fecha) < StartDate)
                                    result.Add(Resource.ErrorPeriod);
                            }
                        }
                        //else
                        //{
                        //    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        //    if (Convert.ToDateTime(ds4.Fecha).Year < StartDate.Year)
                        //    {
                        //        result.Add(Resource.ErrorPeriod);
                        //    }
                        //}

                        if (CurrentConsultaCFDIService)
                        {
                            if (Convert.ToDateTime(ds4.Fecha).Year == DateTime.Now.Year)
                            {
                                ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                                String Sello = ds4.Sello.Substring((ds4.Sello.Length - 8), 8);
                                string querySend = "?re=" + ds4.Emisor.Rfc + "&rr=" + ds4.Receptor.Rfc + "&tt=" + ds4.Total + "&id=" + ds4.Complemento.TimbreFiscalDigital.UUID + "&fe=" + Sello;
                                Acuse ac = CFDI.Consulta(querySend);

                                if (ac.Estado != "Vigente")
                                {
                                    result.Add("La factura no cumple los requerimientos del SAT." + ac.Estado);
                                }
                            }
                        }
                    }

                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult ValidCFDICP()
        {
            List<string> result = new List<string>();

            List<SelectListItem> Inv = new List<SelectListItem>();
            List<string> UUIDList = new List<string>();
            try
            {
                int Provider = Convert.ToInt32(Request.Form["Provider"]);

                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);
                    List<string> csvData = new List<string>();
                    byte[] m_Bytes = ReadToEnd(file.InputStream);
                    Stream stream = new MemoryStream(m_Bytes);

                    using (System.IO.StreamReader reader = new System.IO.StreamReader(file.InputStream))
                    {
                        while (!reader.EndOfStream)
                        {
                            string Red = reader.ReadLine();
                            if (Red.Contains("IdDocumento"))
                            {
                                List<string> parameter = Red.Split(' ').ToList();

                                foreach (var s in parameter)
                                {
                                    if (s.Contains("IdDocumento"))
                                    {
                                        List<string> data = s.Split('"').ToList();
                                        UUIDList.Add(data.Where(w => w != "IdDocumento=" && w != "").FirstOrDefault());
                                    }
                                }
                            }
                        }
                    }

                    Inv = Inv_List(CurrentCompanyId, Provider, UUIDList);
                    Comprobante40 ds4 = new Comprobante40();
                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                    ds4 = (Comprobante40)serial.Deserialize(stream);
                    Provider prov = _ProviderRepository.GetSingle(s => s.Id == Provider);

                    if (!_CompanyRepository.GetAll().Any(a => a.RFC == ds4.Receptor.Rfc && a.Id == CurrentCompanyId))
                    {
                        result.Add("La factura no corresponde a la compañia seleccionada.");
                    }

                    if (ds4.Complemento.TimbreFiscalDigital !=null)
                        if (ds4.Complemento.TimbreFiscalDigital.UUID != "" && ds4.Complemento.TimbreFiscalDigital.UUID != null)
                        {
                            string UUID = ds4.Complemento.TimbreFiscalDigital.UUID;
                            if (_PPInvoiceRepository.GetAll().Any(a => a.UUID == UUID && a.PP_InvoiceStatusID_FK != 9 && a.Cat_ProviderId_FK == Provider))
                            {
                                result.Add("La factura ya existe en el sistema.");
                            }
                        }

                    if (CurrentConsultaCFDIService)
                    {
                        if (Convert.ToDateTime(ds4.Fecha).Year == DateTime.Now.Year)
                        {
                            ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                            String Sello = ds4.Sello.Substring((ds4.Sello.Length - 8), 8);
                            string querySend = "?re=" + ds4.Emisor.Rfc + "&rr=" + ds4.Receptor.Rfc + "&tt=" + ds4.Total + "&id=" + ds4.Complemento.TimbreFiscalDigital.UUID + "&fe=" + Sello;
                            Acuse ac = CFDI.Consulta(querySend);

                            if (ac.Estado != "Vigente")
                            {
                                result.Add("La factura no cumple los requerimientos del SAT." + ac.Estado);
                            }
                        }
                    }
                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result, Inv = Inv_List(CurrentCompanyId, Provider, UUIDList) });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result, Inv = Inv });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult ReclaCP(int Id)
        {
            try
            {
                List<string> UUIDList = new List<string>();
                List<SelectListItem> ListInv = new List<SelectListItem>();
                var inv = _PPInvoiceRepository.GetSingle(s => s.Id == Id, i => i.PPInvoiceFile);

                string FromPortalP_URL = "";

                if (inv.FromPortalP)
                {
                    if (inv.Third_Parties)
                        FromPortalP_URL = CurrentPortalPURL + inv.Provider.RFC + "/";
                    else
                        FromPortalP_URL = CurrentPortalPURL + inv.ProviderRFC + "/";
                }

                foreach (var f in inv.PPInvoiceFile)
                {
                    if (f.Name.Contains(".xml"))
                    {
                        if (inv.FromPortalP)
                        {

                            XmlDocument weatherURL = new XmlDocument();
                            weatherURL.Load(FromPortalP_URL + f.Name);
                            var pagos = weatherURL.GetElementsByTagName("pago20:Pagos");

                            foreach (XmlNode xn in pagos)
                            {
                                foreach (XmlNode xn2 in xn.ChildNodes)
                                {
                                    foreach (XmlNode xn3 in xn2.ChildNodes)
                                    {
                                        foreach (XmlAttribute at in xn3.Attributes)
                                        {
                                            if (at.Name == "IdDocumento")
                                            {
                                                string na = at.Value;
                                                UUIDList.Add(na);
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        ListInv = Inv_List(CurrentCompanyId, inv.Cat_ProviderId_FK, UUIDList);

                        foreach (var InvCP in ListInv)
                        {
                            PPInvoiceCP CFDI_PO = new PPInvoiceCP();
                            CFDI_PO.PP_InvoiceId_FK = Convert.ToInt32(InvCP.Value);
                            CFDI_PO.PP_CP_InvoiceId_FK = inv.Id;
                            if (!inv.CP_PPInvoice.Any(a => a.PP_InvoiceId_FK == CFDI_PO.PP_InvoiceId_FK))
                            {
                                _PPInvoiceCPRepository.Add(CFDI_PO);
                            }
                        }
                        _unitOfWork.Commit();
                    }
                }

                return Json(1);
            }
            catch (Exception e)
            { }
            return Json(0);
        }
         
        public ActionResult ValidCFDIMulti()
        {
            List<string> result = new List<string>();
            string total = "";
            string fileName = "";

            try
            {
                int Provider = Convert.ToInt32(Request.Form["Provider"]); 
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                var Company = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                var UUIDList = _PPInvoiceRepository.GetAll().Where(s => s.PP_InvoiceStatusID_FK != 9).Select(s => s.UUID);
                Provider prov = _ProviderRepository.GetSingle(s => s.Id == Provider);
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);

                    List<string> csvData = new List<string>();
                    byte[] m_Bytes = ReadToEnd(file.InputStream);
                    Stream stream = new MemoryStream(m_Bytes);

                    Comprobante40 ds4 = new Comprobante40();
                    XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                    ds4 = (Comprobante40)serial.Deserialize(stream);
                    total = ds4.Total;

                    if (Company.RFC != ds4.Receptor.Rfc)
                    {
                        result.Add(ds4.Folio + " : " + "La factura no corresponde a la compañia seleccionada.");
                    }

                    if (!_ProviderRepository.GetAll().Any(a => a.RFC == prov.RFC && a.RFC == ds4.Emisor.Rfc))
                    {
                        result.Add(ds4.Folio + " : " + "La factura no coincide con el proveedor.");
                    }

                    if (ds4.Complemento.TimbreFiscalDigital != null)
                        if (ds4.Complemento.TimbreFiscalDigital.UUID != "" && ds4.Complemento.TimbreFiscalDigital.UUID != null)
                        {
                            string UUID = ds4.Complemento.TimbreFiscalDigital.UUID;
                            if (UUIDList.Any(a => a == UUID))
                            {
                                result.Add(ds4.Folio + " : " + "La factura ya existe en el sistema.");
                            }
                        }
                    if (Period == 0)
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (Convert.ToDateTime(ds4.Fecha) < StartDate)
                            result.Add(ds4.Folio + " : " + Resource.ErrorPeriod);
                    }
                    else
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        if (Convert.ToDateTime(ds4.Fecha) < StartDate)
                            result.Add(ds4.Folio + " : " + Resource.ErrorPeriod);
                    }

                    //if (CurrentConsultaCFDIService)
                    //{
                    //    if (Convert.ToDateTime(ds4.Fecha).Year == DateTime.Now.Year)
                    //    {
                    //        ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                    //        String Sello = ds4.Sello.Substring((ds4.Sello.Length - 8), 8);
                    //        string querySend = "?re=" + ds4.Emisor.Rfc + "&rr=" + ds4.Receptor.Rfc + "&tt=" + ds4.Total + "&id=" + ds4.Complemento.FirstOrDefault().UUID + "&fe=" + Sello;
                    //        Acuse ac = CFDI.Consulta(querySend);

                    //        if (ac.Estado != "Vigente")
                    //        {
                    //            result.Add(ds4.Folio + " : " + "La factura no cumple los requerimientos del SAT." + ac.Estado);
                    //        }
                    //    }
                    //}
                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult LoadExcelBranch()
        {
            List<string> result = new List<string>();
            List<BrachExpensesVM> BE = new List<BrachExpensesVM>();
            try
            {
                int ExpenseId = Convert.ToInt32(Request.Form["Expense"]);
                decimal Amount = Convert.ToDecimal(Request.Form["Amount"]);
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase ReclassInvoices = Request.Files[i];

                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(ReclassInvoices.InputStream);

                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    foreach (DataRow row in dataTable.Rows)
                    {
                        BrachExpensesVM item = new BrachExpensesVM();
                        item.ExpensesName = row.ItemArray[0].ToString().Trim();
                        item.Branch = row.ItemArray[1].ToString().Trim();
                        item.Expenses = Convert.ToDecimal(row.ItemArray[2].ToString());

                        if (_TypeInvoiceProvider.GetAll().Any(a => a.Name == item.ExpensesName))
                        {
                            var E = _TypeInvoiceProvider.GetAll().Single(a => a.Name == item.ExpensesName);
                            item.ExpensesId = E.Id;
                        }
                        if (_Warehouse.GetAll().Any(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Name == item.Branch))
                        {
                            var B = _Warehouse.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Name == item.Branch).FirstOrDefault();
                            item.BranchOffice = string.Format("{0} | {1}", B.Code, B.Name);
                            item.BranchOfficeId = B.Id;
                        }
                        if (item.BranchOfficeId != 0)
                            BE.Add(item);
                    }

                    if (!BE.Any(a => a.ExpensesId == ExpenseId))
                    {
                        result.Add("No existe el gasto selecionado en la lista");
                    }
                    if (BE.Sum(a => a.Expenses) != Amount)
                    {
                        result.Add("Los totales no coinciden");
                    }
                    if (BE.Select(s => s.ExpensesId).Distinct().Count() > 1)
                    {
                        result.Add("No puede dar de alta más de 2 gastos");
                    }
                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result, List = BE });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result, List = BE });
                return Content(jsonData, "text/plain");
            }
        }

        #endregion

        #region Guardar Extranjeros  

        public ActionResult SaveInvoiceEXT()
        {
            try
            {
                int POID = Convert.ToInt32(Request.Form["POID"]);
                DateTime InvoiceDate = Convert.ToDateTime(Request.Form["InvoiceDate"]);
                PurchaseOrder PO = _PurchaseOrderRepository.GetSingle(s => s.Id == POID);
                PPInvoice NewInvoice = new PPInvoice();

                NewInvoice.Advance = false;
                NewInvoice.Warranty = 0;
                NewInvoice.Third_Parties = false;
                NewInvoice.CreateInvoice(PO, InvoiceDate, CurrentUserId, true);

                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;

                    System.IO.Stream fileStream = file.InputStream;

                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                }

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                NewInvoice.PPInvoiceHistorical.Add(Newlog);
                PO.PPInvoice.Add(NewInvoice);

                _PurchaseOrderRepository.Edit(PO);
                _unitOfWork.Commit();

                _NotificationServices.PortalProviderNewInvoice(NewInvoice.Id);

                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }
        #endregion

        #region Pedimentos
        public ActionResult ChangeStatus(int Id)
        {
            try
            {
                var data = _PPInvoiceRepository.FindBy(a => a.Id == Id).FirstOrDefault();

                if (data == null)
                    return Json(0);

                if (data.UsedPediment == false || data.UsedPediment == null)
                    data.UsedPediment = true;
                else
                    data.UsedPediment = false;

                data.DateFinish = DateTime.Now;
                data.UserFinish_FK = CurrentUserId;

                _PPInvoiceRepository.Edit(data);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {

                return Json(0);
            }
        }

        public ActionResult GetstatusPediment(int Id)
        {
            try
            {
                var data = _PPInvoiceRepository.GetSingle(a => a.Id == Id);
                if (data == null)
                    return Json(0);

                bool status = true;

                if (data.UsedPediment == null || data.UsedPediment == false)
                    status = false;

                return Json(new { status, pedimento = data.InvoiceFolio });

            }
            catch
            {
                return Json(0);

            }
        }
        public ActionResult LogSee(int Id)
        {
            try
            {
                var data = _PPInvoiceRepository.GetSingle(a => a.Id == Id,
                    i => i.PPInvoiceHistorical.Select(s => s.User),
                    i => i.PPInvoiceHistorical.Select(s => s.PPInvoiceStatus));

                List<PPInvoiceHistoricalVM> Result = new List<PPInvoiceHistoricalVM>();
                foreach (var log in data.PPInvoiceHistorical)
                {
                    Result.Add(new PPInvoiceHistoricalVM(log));
                }

                return Json(Result);
            }
            catch
            {

                return Json(0);
            }
        }
        #endregion

        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_IComboBox.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetPlazaForCity(int CityId)
        {
            try
            {
                return Json(_IComboBox.GetPlaza(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetBranchForPlaza(int PlazaId)
        {
            try
            {
                return Json(_IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, true, PlazaId, "2"));
            }
            catch { return Json(0); }
        }

        public ActionResult GetDataExpenseAccount(int Id)
        {

            List<ProviderExpenseAccountVM> device = new List<ProviderExpenseAccountVM>();
            try
            {
                foreach (var s in _ProviderAccountExpense.GetAll().Where(w => w.Cat_ProviderId_FK == Id))
                {
                    device.Add(new ProviderExpenseAccountVM(s));
                }

            }
            catch { }

            return Json(device);
        }

        #endregion
        public List<SelectListItem> Inv_List(int CompanyId, int ProviderId, List<string> UUIDList)
        {
            List<SelectListItem> PO = new List<SelectListItem>();
            try
            {
                foreach (var item in _PPInvoiceRepository.GetAll()
                                              .Where(w =>
                                              w.CPINV_PPInvoice.Where(wp => wp.CP_PPInvoice.PP_InvoiceStatusID_FK != 9).Count() == 0
                                              && w.Cat_ProviderId_FK == ProviderId
                                              && w.TipoDeComprobante == "I"
                                              && w.Cat_CompanyId_FK == CompanyId
                                              && w.PP_InvoiceStatusID_FK != 9
                                              && (UUIDList.Count == 0 || UUIDList.Contains(w.UUID))))
                {
                    if (item.CP_PPInvoice.Where(wp => wp.PPInvoice.PP_InvoiceStatusID_FK != 9).Count() == 0)
                        PO.Add(new SelectListItem { Text = string.Format("{0}-{1}-${2}", item.InvoiceFolio, item.Currency.Code, item.Amount), Value = item.Id.ToString() });
                }

            }
            catch (Exception e)
            { }

            return PO;
        }
        public static byte[] ReadToEnd(System.IO.Stream stream)
        {
            long originalPosition = 0;

            if (stream.CanSeek)
            {
                originalPosition = stream.Position;
                stream.Position = 0;
            }

            try
            {
                byte[] readBuffer = new byte[4096];

                int totalBytesRead = 0;
                int bytesRead;

                while ((bytesRead = stream.Read(readBuffer, totalBytesRead, readBuffer.Length - totalBytesRead)) > 0)
                {
                    totalBytesRead += bytesRead;

                    if (totalBytesRead == readBuffer.Length)
                    {
                        int nextByte = stream.ReadByte();
                        if (nextByte != -1)
                        {
                            byte[] temp = new byte[readBuffer.Length * 2];
                            Buffer.BlockCopy(readBuffer, 0, temp, 0, readBuffer.Length);
                            Buffer.SetByte(temp, totalBytesRead, (byte)nextByte);
                            readBuffer = temp;
                            totalBytesRead++;
                        }
                    }
                }

                byte[] buffer = readBuffer;
                if (readBuffer.Length != totalBytesRead)
                {
                    buffer = new byte[totalBytesRead];
                    Buffer.BlockCopy(readBuffer, 0, buffer, 0, totalBytesRead);
                }
                return buffer;
            }
            finally
            {
                if (stream.CanSeek)
                {
                    stream.Position = originalPosition;
                }
            }
        }

        //Layout Articulos
        public ActionResult DownloadBranchExpensesLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/BranchExpenses.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "BranchExpenses.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }


        #region File
        public ActionResult AddFile()
        {

            List<string> result = new List<string>();
            try
            {

                int Id = Convert.ToInt32(Request.Form["Id"]);
               
                string Comment = Request.Form["Comment"];
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    PPInvoice NewInvoice = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.Stream fileStream = file.InputStream;
                  
                   
                
                    NewInvoice.Modified_Date = DateTime.Now;
                    NewInvoice.Modified_User = CurrentUserId;

                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                    if (!Directory.Exists(FileDirect))
                    {
                        Directory.CreateDirectory(FileDirect);
                    }

                    file.SaveAs(FileDirect + fileName);

                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                    NewFiles.Created_User = CurrentUserId;
                    NewFiles.Created_Date = DateTime.Now;
                    NewFiles.Name = fileName;
                    NewInvoice.PPInvoiceFile.Add(NewFiles);

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                    Newlog.Comments = "Archivo: " + string.Format("{0}" + Resource.Comments + ": ", Comment);
                    NewInvoice.PPInvoiceHistorical.Add(Newlog);
                    _unitOfWork.Commit();
                }
            }
            catch
            { }
            string jsonData = JsonConvert.SerializeObject(new { Error = result });
            return Content(jsonData, "text/plain");
        }

        #endregion
    }
}