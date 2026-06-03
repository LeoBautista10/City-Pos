using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Model.System.enums.TaxesConfig;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Invoice.InvoiceTaxDirect;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;


namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class InvoiceTaxDirectController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly PolicyService _IPolicyService;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Warehouse> _warehouseRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved_Historical> _Warehouse_Reserved_HistoricalRepository;
        private readonly IStampedServices _IStampedServices;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<Model.PickingListItemLot> _PickingListItemLotRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethodRepository;

        #endregion
        #region Constructor

        public InvoiceTaxDirectController(IEntityBaseRepository<CFDI_Invoice> InvoiceRepository,
            IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository,
            IEntityBaseRepository<Company> CompanyRepository,
            IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository,
            IEntityBaseRepository<SA_POS> SA_POSRepository,
            IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository,
             PolicyService IPolicyService,
            INotificationServices NotificationServices,
            IComboBox ComboBoxExtensions,
             IEntityBaseRepository<Article> ArticleRepository,
             IEntityBaseRepository<Warehouse> warehouseRepository,
             IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository,
             IEntityBaseRepository<Warehouse_Reserved_Historical> Warehouse_Reserved_HistoricalRepository,
             IStampedServices IStampedServices,
             IEntityBaseRepository<Customer> CustomerRepository,
             IEntityBaseRepository<ValueTaxes> ValueTaxesRepository,
             IEntityBaseRepository<Model.PickingList> PickingListRepository,
             IEntityBaseRepository<Model.PickingListItemLot> PickingListItemLotRepository,
             IEntityBaseRepository<Currency> CurrencyRepository,
             IEntityBaseRepository<Parameter> ParameterRepository,
             IEntityBaseRepository<SAT_PaymentMethod> SAT_PaymentMethodRepository,
            IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IPolicyService = IPolicyService;
            _NotificationServices = NotificationServices;
            _ComboBoxExtensions = ComboBoxExtensions;
            _ArticleRepository = ArticleRepository;
            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _warehouseRepository = warehouseRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _Warehouse_Reserved_HistoricalRepository = Warehouse_Reserved_HistoricalRepository;
            _IStampedServices = IStampedServices;
            _CustomerRepository = CustomerRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _PickingListRepository = PickingListRepository;
            _PickingListItemLotRepository = PickingListItemLotRepository;
            _CurrencyRepository = CurrencyRepository;
            _ParameterRepository = ParameterRepository;
            _SAT_PaymentMethodRepository = SAT_PaymentMethodRepository;
        }

        #endregion
        // GET: Sales/InvoiceTaxDirect
        #region Actions
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Create()
        {
            InvoiceTaxDirectVM vm = new InvoiceTaxDirectVM()
            {
                POS_DateStart = DateTime.Now.AddDays(-1),
                POS_DateEnd =DateTime.Now.AddDays(-1)
            };
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.Invoice.ToLower());
            GetViewbags();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(InvoiceTaxDirectVM vm)
        {

           

            if (!ModelState.IsValid)
                goto _return;

            var CustomerF = _CustomerRepository.GetSingle(a => a.Id == vm.CustomerId);

            if (CustomerF.SuspendedBilling || CustomerF.Suspended)
                ModelState.AddModelError("CustomerId", Resource.Warning + ": " + Resource.MSJ_SuspendedBilling);




            try
            {

                var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
                bool AddReservado = true;

                if (CompanySystemAlteration.CompanySystemAlteration.Branch == true || CompanySystemAlteration.CompanySystemAlteration.PickingListTakesInventory == true)
                    AddReservado = false;

                if (vm != null && vm.TypeSale != -5)
                {

                    foreach (var item in vm.Lst_Items.Where(a => a.ToInvoice))
                    {
                        var pick = _PickingListRepository.FindBy(a => a.Id == item.OperationToInvoiceId &&
                                                                         a.Invoiced != true &&
                                                                         a.Sale.Cat_CompanyId_FK == CurrentCompanyId)
                                                                         .AsNoTracking()
                                                                         .FirstOrDefault();

                        if (pick == null)
                        {
                            ModelState.AddModelError("", "Picking  No localizado " + item.Folio);
                            continue;
                        }

                        if (pick.SA_StatusId_FK != 110)
                        {
                            ModelState.AddModelError("", Resource.MsjInvoicesCancelPicking);
                            continue;
                        }

                        if (AddReservado)
                        {
                            if (pick.Sale.Sys_TypeSaleId_FK == 1 || pick.Sale.Sys_TypeSaleId_FK == 4)
                            {
                                pick.PickingListItem.ToList()
                                                    .ForEach(piking =>
                                                    {
                                                        piking.PickingListItemLot.ToList()
                                                                                .ForEach(loteRe =>
                                                                                {
                                                                                    var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK && a.Quantity >= loteRe.Quantity).AsNoTracking();

                                                                                    if (reservado == null)
                                                                                        ModelState.AddModelError("", string.Format("{0}: {1}", Resource.ErrorInvoiceReserved, loteRe.WHS_WarehouseLotItemId_FK));

                                                                                });
                                                    });

                            }
                        }

                    }
                }



                if (!ModelState.IsValid)
                    goto _return;





                vm.Cat_SAT_UseCFDIId = CustomerF.Cat_SAT_UseCFDIId_FK;

                var ImpuestoTRrasladadoIVA = _ValueTaxesRepository.GetSingle(a => a.Id == vm.ValueTaxesId);


                vm.ExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency(vm.CurrencyId.Value);
                vm.IVA = ImpuestoTRrasladadoIVA.Value;

                CFDI_Invoice NewInvoice = new CFDI_Invoice
                {
                    Cat_CompanyId_FK = CurrentCompanyId,
                    CurrentCfdiVersion = CurrentCfdiVersion,
                };


                NewInvoice.NewInvoice(vm, CurrentUserId, ImpuestoTRrasladadoIVA);
                ResponseStamped ResponseInvoice = new ResponseStamped();
                int? newInvoiceId = null;

                if (vm.TypeSaleId == -5)
                {
                    string _SAT_PaymentMethodCode = _SAT_PaymentMethodRepository.GetSingle(a => a.Id == vm.Cat_SAT_PaymentMethodId).Code;
                    if (_SAT_PaymentMethodCode == "PPD")
                        NewInvoice.InvoiceStatusId_FK = 1;
                }

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    NewInvoice.Folio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    _InvoiceRepository.Add(NewInvoice);
                    _unitOfWork.Commit();


                    ResponseInvoice = _IStampedServices.StampedInvoice(NewInvoice.Id, CurrentAppPruduction);


                    if (ResponseInvoice.Error)
                    {
                        ModelState.AddModelError("", ResponseInvoice.Msj);
                        goto _return;
                    }


                    newInvoiceId = NewInvoice.Id;
                    _unitOfWork.Commit();
                    scope.Complete();

                }

                switch (vm.TypeSaleId)
                {
                    case -5://POS
                        List<int> PosInvoicedId = vm.Lst_Items.Where(a => a.OperationToInvoiceId != null).Select(a => a.OperationToInvoiceId.Value).ToList();
                        //var PosInvoiced = _SA_POSRepository.FindBy(a => PosInvoicedId.Contains(a.Id)).ToList();
                        string QueryUpdateSql = string.Format("UPDATE Tb_SA_POS SET Invoiced=1, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", PosInvoicedId));
                        Dictionary<string, object> Parameters = new Dictionary<string, object>
                            {
                                { "UserId", CurrentUserId },
                            };
                        int posInvoiced = _SA_POSRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters);
                        break;
                    case 1:
                    case 2:
                    case 4:
                    default:



                        var toInvoces = vm.Lst_Items.Where(a => a.ToInvoice == true).ToList();

                        List<int> PickingIds = toInvoces.Select(a => a.OperationToInvoiceId.Value).ToList();

                        string QueryUpdatePickingSql = string.Format("update Tb_PiL_PickingList set Invoiced=1, Modified_Date=(select GETDATE()), Modified_User=@UserId where Id IN({0})", string.Join(", ", PickingIds));
                        Dictionary<string, object> ParametersPicking = new Dictionary<string, object>
                            {
                                { "UserId", CurrentUserId },
                            };
                        int pickingInvoiced = _SA_POSRepository.ExecuteSqlCommand(QueryUpdatePickingSql, ParametersPicking);

                        string QueryUpdatePickingItemSql = string.Format("update Tb_PiL_PickingListItem set Invoiced=1, Modified_Date=(select GETDATE()),Modified_User=@UserId where Pil_PickingListId_FK IN ({0})", string.Join(", ", PickingIds));
                        Dictionary<string, object> ParametersPickingItem = new Dictionary<string, object>
                            {
                                { "UserId", CurrentUserId },
                            };
                        int pickingItemInvoiced = _SA_POSRepository.ExecuteSqlCommand(QueryUpdatePickingItemSql, ParametersPickingItem);


                        if (AddReservado)
                        {
                            List<Warehouse_Reserved_Historical> ReservedHistorical = new List<Warehouse_Reserved_Historical>();


                            var lotsToInvoiced = _PickingListItemLotRepository.FindBy(a => PickingIds.Contains(a.PickingListItem.Pil_PickingListId_FK))
                                                                              .AsNoTracking()
                                                                              .ToList();


                            foreach (var loteRe in lotsToInvoiced.AsParallel())
                            {
                                var reservado = _Warehouse_ReservedRepository.FindBy(a => a.WHS_WarehouseLotItemId_FK == loteRe.WHS_WarehouseLotItemId_FK)
                                                                            .AsNoTracking()
                                                                            .FirstOrDefault();

                                if (reservado == null)
                                    continue;


                                decimal Initial = reservado.Quantity, Movement = loteRe.Quantity;

                                reservado.UpdateOnlyWarehouseReserved(loteRe.WHS_WarehouseLotItemId_FK, loteRe.Quantity, reservado.Quantity, 2, NewInvoice.Id, CurrentUserId, false, false, NewInvoice.Folio);
                                _Warehouse_ReservedRepository.Edit(reservado);


                                ReservedHistorical.Add(new Warehouse_Reserved_Historical
                                {
                                    Warehouse_ReservedId_FK = reservado.WHS_WarehouseLotItemId_FK,
                                    Sys_HistoricalTypeMovementId_FK = 2,
                                    OperationId = NewInvoice.Id,
                                    Initial = Initial,
                                    Movement = -(Movement),
                                    Balance = reservado.Quantity,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                    Folio = string.Format("{0}", NewInvoice.Folio),
                                });

                            }

                            _Warehouse_Reserved_HistoricalRepository.AddRange(ReservedHistorical);
                            _unitOfWork.Commit();
                        }




                        break;
                }

                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == newInvoiceId);
                string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                string PathXml = Path.Combine(PathSystem, Invoice.Cat_CompanyId_FK.ToString(), "Ingreso", Invoice.Folio.ToString(), string.Format("{0}_Timbrado.xml", Invoice.Folio));


                string uuid = new XMlToClassCFDI(Invoice.CurrentCfdiVersion, PathXml).Get_UUID();

                if (uuid != "")
                {
                    Invoice.UUID = uuid;
                    _InvoiceRepository.Edit(Invoice);
                    _unitOfWork.Commit();
                }

                //if(vm.TypeSaleId!=-5)//POS
                _IPolicyService.CreatePolicy(100, newInvoiceId.Value, CurrentCompanyId);


                return RedirectToAction("Detail", "Invoices", new { Id = newInvoiceId, Area = "Sales" });
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            _return:
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.Invoice.ToLower());
            GetViewbags();
            ViewBag.Errors = true;



            return View(vm);
        }
        #endregion

        #region Ajax
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetCustomerDefaultData(int CustomerId)
        {
            try
            {
                var CustomerData = _CustomerRepository.GetSingle(a => a.Id == CustomerId && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (CustomerData == null)
                    return Json(1);

                if(!CustomerData.Active || CustomerData.Suspended|| CustomerData.SuspendedBilling)
                    return Json(2);

                
                var ShipTo = CustomerData.CustomerShipTo.Where(a=>a.Active).ToList().ConvertAll(a => { return new SelectListItem() { Text = a.Name, Value = a.Id.ToString()}; });

                return Json(new {
                    Cat_CurrencyId= CustomerData.Cat_CurrencyId_FK,
                    Cat_PaymentTermsId=CustomerData.Cat_PaymentTermsId_FK,
                    Cat_SAT_WayToPayId=CustomerData.Cat_SAT_WayToPayId_FK,
                    Cat_SAT_PaymentMethodId=CustomerData.Cat_SAT_PaymentMethodId_FK,
                    CustomerData.Foreign,
                    CustomerData.Suspended,
                    ShipTo,
                    
                });
            }
            catch (Exception)
            {
                return Json(0);
            }
        }

        public ActionResult GetPickingListToInvoice(int CustomerId, int ShiptoId, int CurrencyId,int PayTermsId, int TaxId)
        {


            var TaxesVal = _ValueTaxesRepository.GetSingle(a => a.Id == TaxId);


            if (TaxesVal == null)
                return Json(2);

            string PrefixPickingList = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixPickingList;

            List<InvoicePOSVM> lst_picking = new List<InvoicePOSVM>();

            _PickingListRepository.FindBy(a => a.Sale.Cat_CustomerShipToId_FK == ShiptoId &&
                                             a.Sale.Cat_CustomerId_FK == CustomerId &&
                                             a.SA_StatusId_FK == 110 &&
                                             a.Invoiced != true &&
                                             a.Sale.Customer.SuspendedBilling == false &&
                                             a.Sale.Cat_CurrencyId_FK == CurrencyId &&
                                             a.Sale.Sys_TypeSaleId_FK == 1 &&//VENTA DE ARTICULOS
                                             a.Sale.Cat_PaymentTermsId_FK == PayTermsId&&
                                             a.Sale.Cat_CompanyId_FK==CurrentCompanyId
                                             ).ToList()
                                              .ForEach(pick => lst_picking.Add(new InvoicePOSVM(pick, PrefixPickingList,TaxesVal.Value)));

            if (lst_picking.Count == 0)
                return Json(1);

            var vm = new InvoiceTaxDirectVM()
            {
                Lst_Items = lst_picking,
                TypeSaleId=1,
                //WithIVA = true,
                IVA = TaxesVal.Value//BranchOfficeData.ValueTaxes.Value 
            };


            return PartialView("pvTbodyPosItemsToInvoice", vm);
        }

        [HttpPost]
        public ActionResult GetTicketsToInvoice(int CustomerId, int? BranchOfficeId, DateTime DateStart, DateTime DateEnd, int? TaxId, int? POS_TypeSaleId)
        {

            try
            {

                if (BranchOfficeId != null)
                {
                    var BranchOfficeData = _warehouseRepository.GetSingle(a => a.Id == BranchOfficeId && a.Cat_CompanyId_FK == CurrentCompanyId);

                    if (BranchOfficeData == null)
                        return Json(0);
                  
                }

              
                var TaxesVal = _ValueTaxesRepository.GetSingle(a => a.Id == TaxId);


                if (TaxesVal == null)
                    return Json(2);



                
               var _Items= _SA_POSRepository.FindBy(a => a.Created_Date >= DateStart &&
                                                               a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                               (BranchOfficeId==null ||a.Cat_BranchOfficeId_FK == BranchOfficeId) &&
                                                               a.Cat_CustomerId_FK == CustomerId &&
                                                               a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                               a.RetailTypeSale.ItsALayaway == false &&
                                                               a.RetailTypeSale.ItsAPayment == false &&
                                                               a.RetailTypeSale.ItsAReturn == false &&
                                                               a.RetailTypeSale.ItsACancel == false &&
                                                               a.RetailTypeSale.ItsASwap==false &&
                                                               a.RequireInvoice == false &&
                                                               a.Invoiced == false &&
                                                               a.SA_POSInvoice == null&&
                                                               (a.Status==Model.System.enums.Retail.POSStatus.VentaCerrada||
                                                               a.Status==Model.System.enums.Retail.POSStatus.VentaTerminada) &&
                                                              (POS_TypeSaleId==null ||  a.RetailTypeSaleId_FK==POS_TypeSaleId)
                                                              
                                                         )
                                                    .AsNoTracking()
                                                    .ToList()
                                                    .Select(item=> new InvoicePOSVM(item, TaxesVal.Value));

                if (_Items.Count() == 0)
                    return Json(1);


                var vm = new InvoiceTaxDirectVM()
                {
                    Lst_Items = _Items.ToList(),
                    TypeSaleId = 5,//POS
                    IVA = TaxesVal.Value
                };
                return PartialView("pvTbodyPosItemsToInvoice", vm);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }


        #endregion

        #region Private
        private void GetViewbags()
        {
            ViewBag.TransferredVATTax = _ComboBoxExtensions.GetValueTaxes(eClassTaxes.Trasladado, eTaxes.IVA, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.PaymentMethod = _ComboBoxExtensions.GetPaymentMethod(true);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.PaymentTerm = _ComboBoxExtensions.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouseByTypeWareHouse(CurrentCompanyId, 1, true, false);//SOlo warehouses Facturables
            ViewBag.TypeSales = _ComboBoxExtensions.GetTypeSales(CurrentCompanyId);
            ViewBag.RetailTypeSale = _ComboBoxExtensions.GetRetailTypeSale(CurrentCompanyId, true,string.Empty,false);
            ViewBag.Errors = false;
        }
        #endregion

        

    }
}