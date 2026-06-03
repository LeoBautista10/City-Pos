using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Purchases.ComInvoice;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Receptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;


namespace ITNS.ERP.Web.Areas.Purchases.Controllers
{
    public class ComInvoiceController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        private readonly IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<Complement> _ComplementRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository; 
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public ComInvoiceController(
            IEntityBaseRepository<Reception> ReceptionRepository
            , IEntityBaseRepository<ReceptionItem> ReceptionItemRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<Complement> ComplementRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _ReceptionRepository = ReceptionRepository;
            _ReceptionItemRepository = ReceptionItemRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _CompanyRepository = CompanyRepository;
            _ComplementRepository = ComplementRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        #region Actions
         
        public ActionResult Assigned()
        {
            //ViewBag.ActionMenuUrl = "/Purchases/ComInvoice/Historical";
            ComInvoiceVM Result = new ComInvoiceVM();
            ViewBag.Confirmet = false;
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            string prefixRE = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReception);
            DateTime LasYear = new DateTime(DateTime.Now.Year - 1, 1, 1);
            try
            {
                foreach (var item in _ReceptionRepository.GetReceptionsCom(DateTime.Now.AddMonths(-12), DateTime.Now, CurrentCompanyId, null))
                    Result.ReceptionVM.Add(new ReceptionVM(item,0));

                foreach (var item in _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                           && w.Complements.Count == 0
                           && w.PP_InvoiceStatusID_FK != 1
                           && w.PP_InvoiceStatusID_FK != 9
                           && w.InvoiceDate>= LasYear
                           && w.Complement== true
                           && w.CostIndirect == true))
                        Result.PPInvoiceVM.Add(new PPInvoiceVM(item, prefixPO, prefixRE,false));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo ComInvoice;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");


            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);

            ViewBag.PrefixReception = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReception);
            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Assigned(ComInvoiceVM Com)
        {
            //ViewBag.ActionMenuUrl = "/Purchases/ComInvoice/Historical"; 
            ComInvoiceVM Result = new ComInvoiceVM();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            string prefixRE = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReception);
            bool Exist = false;
            DateTime LasYear = new DateTime(DateTime.Now.Year - 1, 1, 1);
            if (Com.PPInvoce != null && Com.Reception != null)
            {
                List<string> Invoce = Com.PPInvoce.Split(',').ToList();
                List<string> Reception = Com.Reception.Split(',').ToList();

                foreach (var inv in Invoce)
                {
                    foreach (var Re in Reception)
                    {
                        Complement Comp = new Complement();
                        Comp.PP_InvoiceId_FK = Convert.ToInt32(inv);
                        Comp.RE_ReceptionId_FK = Convert.ToInt32(Re);
                        if (_ComplementRepository.GetAll().Any(a => a.PP_InvoiceId_FK == Comp.PP_InvoiceId_FK && a.RE_ReceptionId_FK == Comp.RE_ReceptionId_FK))
                            Exist = true; 
                    }
                }
                if (Exist)
                {
                    ModelState.AddModelError("", Resource.InvAssingedError1);
                }
                else
                {
                    ViewBag.Confirmet = true;
                    try
                    {
                        foreach (var item in _ReceptionRepository.GetAll().Where(w => Reception.Contains(w.Id + "")))
                            Result.ReceptionVM.Add(new ReceptionVM(item,0));

                        foreach (var item in _PPInvoiceRepository.GetAll().Where(w => Invoce.Contains(w.Id + "")))
                            Result.PPInvoiceVM.Add(new PPInvoiceVM(item, prefixPO, prefixRE, false));
                    }
                    catch { }

                    ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);

                    ViewBag.PrefixReception = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReception);
                    ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);

                    return View(Result);
                }
            }
            else { 

                ModelState.AddModelError("", Resource.InvAssingedError2);
            }
            ViewBag.Confirmet = false;
            try
            {
                foreach (var item in _ReceptionRepository.GetReceptionsCom(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, null))
                    Result.ReceptionVM.Add(new ReceptionVM(item,0));

                foreach (var item in _PPInvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                           && w.Complements.Count == 0
                           && w.PP_InvoiceStatusID_FK != 1
                           && w.PP_InvoiceStatusID_FK != 9
                           && w.InvoiceDate >= LasYear
                           && w.Complement == true
                           && w.CostIndirect == true))
                    Result.PPInvoiceVM.Add(new PPInvoiceVM(item, prefixPO, prefixRE, false));
            }
            catch { }

            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, null);

            ViewBag.PrefixReception = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixReception);
            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);

            return View(Result);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveAssigned(ComInvoiceVM Com)
        {
            //ViewBag.ActionMenuUrl = "/Purchases/ComInvoice/Historical";
            try
            {
                List<string> Invoce = Com.PPInvoce.Split(',').ToList();
                List<string> Reception = Com.Reception.Split(',').ToList();
                List<int> ReceptionID = new List<int>();
                foreach (var inv in Invoce)
                {
                    foreach (var Re in Reception)
                    {
                        Complement Comp = new Complement();
                        Comp.PP_InvoiceId_FK = Convert.ToInt32(inv);
                        Comp.RE_ReceptionId_FK = Convert.ToInt32(Re);
                        Comp.Created_Date = DateTime.Now;
                        Comp.Created_User = 1;
                        ReceptionID.Add(Comp.RE_ReceptionId_FK);
                        _ComplementRepository.Add(Comp);
                        _unitOfWork.Commit();
                    }
                }
                foreach (var Re in Reception)
                {
                    int reID = Convert.ToInt32(Re);
                    var recep = _ReceptionRepository.GetAll().Where(s => s.Id == reID).FirstOrDefault();
                    foreach (var ri in recep.ReceptionItem)
                    {
                        decimal? unitCost = 0;
                        decimal? unicostre = 0;
                        foreach (var inv in Invoce)
                        {
                            int InvID = Convert.ToInt32(inv);
                            PurchaseOrder PO = _ReceptionRepository.GetAll().Where(s => s.Id == reID).FirstOrDefault().PurchaseOrder;
                            PPInvoice pPInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == InvID, a => a.Complements.Select(b => b.Reception)); 
                            InvoiceMatrizVM InvoiceMatriz = new InvoiceMatrizVM(pPInvoice);
                            unitCost = (InvoiceMatriz.IntegralCost * (ri.ToReceive * ri.PurchaseOrderItem.UnitCost * ri.Reception.ExchangeRate));
                            unicostre = unicostre + (unitCost / ri.ToReceive);
                        }
                        ri.Warehouse_LotItem.Warehouse_Lot.UnitCost = ri.Warehouse_LotItem.Warehouse_Lot.UnitCost + unicostre.Value; // decimal.Round((unicostre.Value + (ri.PurchaseOrderItem.UnitCost * ri.Reception.ExchangeRate)), 6 , MidpointRounding.AwayFromZero);

                        #region AverageCost
                        decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                             .FindBy(a =>
                                 a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ri.PurchaseOrderItem.Article.Id
                                 && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                             )
                             .Select(a => a.CurrentQuantity)
                             .DefaultIfEmpty(0)
                             .Sum();

                        decimal Reserved = _Warehouse_ReservedRepository
                            .FindBy(a =>
                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ri.PurchaseOrderItem.Article.Id
                                && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId 
                            )
                            .Select(a => a.Quantity)
                            .DefaultIfEmpty(0)
                            .Sum();
                        decimal AddQuantity = ri.Warehouse_LotItem.Warehouse_Lot.Warehouse_LotItem.Sum(a => a.Quantity);
                        decimal CurrentCalAverageCost = ri.PurchaseOrderItem.Article.AverageCost * ((AllCurrentQuantity + Reserved)- AddQuantity);
                        decimal CurrentAverageCost = ri.PurchaseOrderItem.Article.AverageCost;
                        decimal NewAverageCost = CurrentAverageCost;
                        decimal UnitCost = (decimal)(CurrentAverageCost + unicostre);
                        var AverageCost = UnitCost * AddQuantity; 
                        NewAverageCost = (AverageCost + CurrentCalAverageCost) / (AllCurrentQuantity + Reserved);
                        //ri.Warehouse_LotItem.Warehouse_Lot.UnitCost = UnitCost;
                        ri.PurchaseOrderItem.Article.AverageCost = NewAverageCost;

                        Warehouse_Historical NewHistorical = new Warehouse_Historical();
                        NewHistorical.AddWarehouseHistorical(ri.Warehouse_LotItem, 19, ri.RE_ReceptionId_FK, ri.Warehouse_LotItem.CurrentQuantity, 0, false, CurrentUserId, ri.Reception.Folio, ri.Warehouse_LotItem.CurrentQuantity, CurrentAverageCost, NewAverageCost);
                        _Warehouse_HistoricalRepository.Add(NewHistorical);
                        #endregion

                        LotChildren(ri.Warehouse_LotItem, ri.Warehouse_LotItem.Warehouse_Lot.UnitCost); 
                        _ReceptionItemRepository.Edit(ri);
                        _unitOfWork.Commit();
                    }
                } 
            }
            catch (Exception e)
            { }

            return RedirectToAction("Assigned");
        }
         
        public ActionResult PurchaseOrders()
        {
            //ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";


           

            ICollection<PurchaseOrderVM> Result = new List<PurchaseOrderVM>();
            try
            { 

                foreach (var item in _PurchaseOrderRepository.GetPurchaseOrders(DateTime.Now.AddMonths(-3), DateTime.Now, CurrentCompanyId, null, null, null,24,null,false,null))
                    Result.Add(new PurchaseOrderVM(item, null, CurrentUserId));
            }
            catch { }

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true); 

            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.PrefixQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixQuotation);
            ViewBag.PrefixDirectQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDirectQuotation);


            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PurchaseOrders(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Group )
        {
            //ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";

            ICollection<PurchaseOrderVM> Result = new List<PurchaseOrderVM>();
            try
            {
              
                foreach (var item in _PurchaseOrderRepository.GetPurchaseOrders(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, Group, 24,null,false,null))
                    Result.Add(new PurchaseOrderVM(item, null, CurrentUserId));
            }
            catch { }

            //ViewBag.ActionMenuUrl = "/Purchases/Quotations/Index";

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true); 

            ViewBag.PrefixPurchaseOrder = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);
            ViewBag.PrefixQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixQuotation);
            ViewBag.PrefixDirectQuotation = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixDirectQuotation);

            return View(Result);
        }
         
        public ActionResult Matriz(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Purchases/PurchaseOrders/Index";
            CostMatrizVM Model = new CostMatrizVM(); 
            ViewBag.PaymentTerms = _IComboBox.GetPaymentTerm(CurrentCompanyId, null);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.CustomAgent = _IComboBox.GetCustomAgent(CurrentCompanyId, null);
            var PO = _PurchaseOrderRepository.GetSingle(s => s.Id == Id);
            if (PO != null)
            {
                Model = new CostMatrizVM(PO);
            }

            return View(Model);
        }

        public void LotChildren(Warehouse_LotItem Item, decimal Unitcost)
        {  
                foreach (var item in Item.Warehouse_LotItem_Children)
                {
                    item.Warehouse_Lot.UnitCost = Unitcost;
                    _Warehouse_LotRepository.Edit(item.Warehouse_Lot);
                    LotChildren(item, Unitcost);
                } 
        }
        #endregion
    }
}