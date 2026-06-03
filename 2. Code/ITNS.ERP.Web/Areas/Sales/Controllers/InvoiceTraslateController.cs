using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services.Stamped;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.Invoice.Complementos;
using ITNS.ERP.Web.ViewModels.Invoice.Traslate;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class InvoiceTraslateController : BaseController
    {
        // GET: Sales/InvoiceTraslate
        #region Properties

        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Sale_ProjectConcept> _Sale_ProjectConceptRepository;
        private readonly IEntityBaseRepository<Sale_ProjectConceptItem> _Sale_ProjectConceptItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<PickingListItem> _PickingListItemRepository;
        private readonly IEntityBaseRepository<PickingListItemLot> _PickingListItemLotRepository;
        private readonly IEntityBaseRepository<PickingListItem_ProjectGroupItem> _PickingListItem_ProjectGroupItemRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<PlanningHead> _PlanningHeadRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _RepositorySAT_TypeRelation;
        private readonly IEntityBaseRepository<ArticleTaxes> _ArticleTaxesRelation;
        private readonly IEntityBaseRepository<CFDI_InvoiceItemTaxes> _CFDI_InvoiceItemTaxesRepository;
        private readonly IEntityBaseRepository<IdentificacionVehicular> _IdentificacionVehicularRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        private readonly IEntityBaseRepository<MassTransferItem> _MassTransferItemRepository;
        private readonly IEntityBaseRepository<MassTransferInvoiceTraslate> _MassTransferInvoiceTraslateRepositoy;

        private readonly PolicyService _IPolicyService;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        private readonly IStampedServices _StampedServices;

        #endregion

        #region Constructor
        public InvoiceTraslateController(
            IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SaleItem> SaleItemRepository
            , IEntityBaseRepository<Sale_ProjectConcept> Sale_ProjectConceptRepository
            , IEntityBaseRepository<Sale_ProjectConceptItem> Sale_ProjectConceptItemRepository
            , IEntityBaseRepository<Parameter> Parameter
            , IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<PickingListItem> PickingListItemRepository
            , IEntityBaseRepository<PickingListItemLot> PickingListItemLotRepository
            , IEntityBaseRepository<PickingListItem_ProjectGroupItem> PickingListItem_ProjectGroupItemRepository
            , IEntityBaseRepository<CFDI_Invoice> InvoiceReposirotry
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<Company> Companyrepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<PlanningHead> PlanningHeadRepository
            , IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
            , IEntityBaseRepository<SAT_TypeRelation> RepositorySAT_TypeRelation
            , IEntityBaseRepository<ArticleTaxes> ArticleTaxesRelation
            , IEntityBaseRepository<CFDI_InvoiceItemTaxes> CFDI_InvoiceItemTaxesRepository
            , IEntityBaseRepository<IdentificacionVehicular> IdentificacionVehicularRepository
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<MassTransfer> MassTransferRepository
            , IEntityBaseRepository<MassTransferItem> MassTransferItemRepository
            , IEntityBaseRepository<MassTransferInvoiceTraslate> MassTransferInvoiceTraslateRepositoy
            , PolicyService IPolicyService
            , INotificationServices NotificationServices
            , IComboBox ComboBoxExtensions
            , IStampedServices StampedServices
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _Sale_ProjectConceptRepository = Sale_ProjectConceptRepository;
            _Sale_ProjectConceptItemRepository = Sale_ProjectConceptItemRepository;
            _ParameterRepository = Parameter;
            _PickingListRepository = PickingListRepository;
            _PickingListItemRepository = PickingListItemRepository;
            _PickingListItemLotRepository = PickingListItemLotRepository;
            _InvoiceRepository = InvoiceReposirotry;
            _InvoiceItemRepository = InvoiceItemRepository;
            _CompanyRepository = Companyrepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CustomerRepository = CustomerRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _CurrencyRepository = CurrencyRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _IPolicyService = IPolicyService;
            _NotificationServices = NotificationServices;
            _CustomerShipToRepository = CustomerShipToRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _PlanningHeadRepository = PlanningHeadRepository;
            _PickingListItem_ProjectGroupItemRepository = PickingListItem_ProjectGroupItemRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _RepositorySAT_TypeRelation = RepositorySAT_TypeRelation;
            _ArticleTaxesRelation = ArticleTaxesRelation;
            _CFDI_InvoiceItemTaxesRepository = CFDI_InvoiceItemTaxesRepository;
            _IdentificacionVehicularRepository = IdentificacionVehicularRepository;
            _StampedServices = StampedServices;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _WarehouseRepository = WarehouseRepository;
            _ArticleRepository= ArticleRepository;

            _MassTransferRepository = MassTransferRepository;
            _MassTransferItemRepository = MassTransferItemRepository;
            _MassTransferInvoiceTraslateRepositoy = MassTransferInvoiceTraslateRepositoy;

        }
        #endregion

        #region Actions

        public ActionResult Index() {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();


            try
            {

                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now;

                int? cmbSeller = null;
                if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                    cmbSeller = CurrentUserId;

                var data = _InvoiceRepository.GetInvoices(DateStart, DateEnd, null, CurrentCompanyId, null, null, null, cmbSeller,3,null);

        
                if (data != null)
                {
                    ViewBag.Sellers = GetSellers(data);
                    ViewBag.Users = GetUsers(data);
                }


                foreach (var item in data)
                    vm.Add(new InvoiceVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo InvoiceTraslate;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch 
            {

               
            }

            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
            ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);



            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd,int? CmbCustomer, int? CmbApplicant,List< int> CmbStatus, int? CmbSeller)
        {
            ICollection<InvoiceVM> vm = new List<InvoiceVM>();


            try
            {

           

                //int? cmbSeller = null;
                //if (User.IsInRole("Vendedor") && _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerOnlySeesTheirOperations)
                //    cmbSeller = CurrentUserId;

                var data = _InvoiceRepository.GetInvoices(DateStart, DateEnd,CmbCustomer, CurrentCompanyId,CmbApplicant, null, CmbStatus, CmbSeller, 3,null);


                if (data != null)
                {
                    ViewBag.Sellers = GetSellers(data);
                    ViewBag.Users = GetUsers(data);
                }


                foreach (var item in data)
                    vm.Add(new InvoiceVM(item));

            }
            catch 
            {

                
            }

            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.Cunrrencys = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
            ViewBag.Sellers = _ComboBoxExtensions.GetSellerByCustomer(CurrentCompanyId, true);



            return View(vm);
        }

        public ActionResult Create(int? TransferId)
        {
          
          
            InvoiceTraslateVM TraslateVM = new InvoiceTraslateVM
            {
                WithCartaPorte = false,
                //FromInvoice=false,
                InvoiceTransferInformationVM=new InvoiceTransferInformationVM()
                {
                    TranspInternac=false,
                    DepartureDate=DateTime.Now
                }
            };

            if (TransferId != null)
                {
                    TraslateVM.TransferId = TransferId;
                    TraslateVM.FromTransfer = true;
                    TraslateVM.FromInvoice = false;
                    TraslateVM.WithCartaPorte = true;

                    var MassTransferData = _MassTransferRepository.FindBy(a => a.Id == TransferId &&
                                                                                  a.Sys_MassTransferStatusId_FK == 5 &&//Enviado
                                                                                  a.Cat_CompanyId_FK == CurrentCompanyId

                                                                                  && a.MassTransferInvoiceTraslate == null
                                                                                  ).AsNoTracking()
                                                                                  .FirstOrDefault();


                    if (MassTransferData == null)
                        return RedirectToAction("Index");

                    //TraslateVM.InvoiceTransferInformationVM.Lst_LocationsVM
                    List<InvoiceTransferInformation_LocationsVM> lstLocalisations = new List<InvoiceTransferInformation_LocationsVM>
                    {
                        new InvoiceTransferInformation_LocationsVM()
                        {
                            TipoUbicacion = CartaPorteTipoUbicacion.Origen,
                            TipoUbicacionText = Resource.Origin,
                            ID_Ubicacion = "OR000001",
                            RFC_RemitenteDestinatario = MassTransferData.Company.RFC,
                            NombreRemitenteDestinatario = MassTransferData.Company.Name,
                            FechaHora_SalidaLlegada = DateTime.Now,
                            HoraSalidaLlegada = string.Format("{0:hh:mm tt}", DateTime.Now),
                            DistanciaRecorrida = 0,
                            Street = MassTransferData.Warehouse_Start.Street,
                            OutdoorNumber = MassTransferData.Warehouse_Start.OutdoorNumber,
                            InteriorNumber = MassTransferData.Warehouse_Start.InteriorNumber,
                            Colony = MassTransferData.Warehouse_Start.Colony,
                            CityId = MassTransferData.Warehouse_Start.Cat_CityId_FK,
                            StateId = MassTransferData.Warehouse_Start.City?.Cat_StateId_FK,
                            CountryId = MassTransferData.Warehouse_Start.City?.State?.Cat_CountryId_FK,
                            City = MassTransferData.Warehouse_Start.City?.Name,
                            State = MassTransferData.Warehouse_Start.City?.State?.Name,
                            Country = MassTransferData.Warehouse_Start.City?.State?.Country?.Name,
                            PostalCode = string.Format("{0}", MassTransferData.Warehouse_Start.PostalCode),
                            WarehouseId=MassTransferData.WHS_Start_WarehouseId_FK,
                            WarehouseName=string.Format("{0} | {1}",MassTransferData.Warehouse_Start.Code,MassTransferData.Warehouse_Start.Name),
                            Domicilio=MassTransferData.Warehouse_Start.FullAddresWithCountry
                        },

                        new InvoiceTransferInformation_LocationsVM()
                        {
                            WarehouseId=MassTransferData.WHS_End_WarehouseId_FK,
                            WarehouseName=string.Format("{0} | {1}",MassTransferData.Warehouse_End.Code,MassTransferData.Warehouse_End.Name),
                            TipoUbicacion = CartaPorteTipoUbicacion.Destino,
                            TipoUbicacionText = Resource.Destination,
                            ID_Ubicacion = "DE000001",
                            RFC_RemitenteDestinatario = MassTransferData.Company.RFC,
                            NombreRemitenteDestinatario = MassTransferData.Company.Name,
                            FechaHora_SalidaLlegada = DateTime.Now,
                            HoraSalidaLlegada = string.Format("{0:hh:mm tt}", DateTime.Now.AddHours(1)),
                            DistanciaRecorrida = 0,
                            Street = MassTransferData.Warehouse_End.Street,
                            OutdoorNumber = MassTransferData.Warehouse_End.OutdoorNumber,
                            InteriorNumber = MassTransferData.Warehouse_End.InteriorNumber,
                            Colony = MassTransferData.Warehouse_End.Colony,
                            CityId = MassTransferData.Warehouse_End.Cat_CityId_FK,
                            StateId = MassTransferData.Warehouse_End.City?.Cat_StateId_FK,
                            CountryId = MassTransferData.Warehouse_End.City?.State?.Cat_CountryId_FK,
                            City = MassTransferData.Warehouse_End.City?.Name,
                            State = MassTransferData.Warehouse_End.City?.State?.Name,
                            Country = MassTransferData.Warehouse_End.City?.State?.Country?.Name,
                            PostalCode = string.Format("{0}", MassTransferData.Warehouse_End.PostalCode),
                            Domicilio=MassTransferData.Warehouse_End.FullAddresWithCountry

                        }
                    };

                    TraslateVM.InvoiceTransferInformationVM.Lst_LocationsVM = lstLocalisations;
             

                    List<InvoiceTransferInformation_GoodsVM> Lst_GoodsVM = new List<InvoiceTransferInformation_GoodsVM>();

                   var ItemGroupByCode= MassTransferData.MassTransferItem.GroupBy(a => a.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK);

                foreach(var itemGroup in ItemGroupByCode)
                {
                    var items = MassTransferData.MassTransferItem.Where(a => a.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK==itemGroup.Key);

                    var ItemData = items.First().Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article;
                    

                    if (ItemData.Serialized)
                    {
                      var Lst_series=  items.Select(a => a.Warehouse_LotItem_Start.NoSerie);
                        string series = "";
                        decimal Quantity = 0;
                        int GetFullName_POSLength = ItemData.GetFullName_POS.Length;
                        foreach (var item in items)
                        {
                            string _serie=item.Warehouse_LotItem_Start.NoSerie.Split(',')[0];
                            if ((series.Length + _serie.Length + GetFullName_POSLength) < 980)
                            {
                                series += _serie+ ", ";
                                Quantity += item.Quantity;
                            }
                            else
                            {
                                Lst_GoodsVM.Add(SetGoodsInfo(ItemData, string.Format("{0} {1}", ItemData.GetFullName_POS,series), Quantity));
                                Quantity = 0;
                                series = _serie;

                            }

                            
                        }

                        Lst_GoodsVM.Add(SetGoodsInfo(ItemData, string.Format("{0}, {1}", ItemData.GetFullName_POS, series), Quantity));
                        //if (ItemData.GetFullName_POS.Length+)


                    }
                    else
                    {
                        decimal Quantity = items.Sum(a => a.Quantity);
                        Lst_GoodsVM.Add(SetGoodsInfo(ItemData, ItemData.GetFullName_POS, Quantity));
                    }

                    
                    


                }

                TraslateVM.InvoiceTransferInformationVM.Lst_GoodsVM = Lst_GoodsVM;
            }
       



            ViewBag.Title = string.Format("{0} {1} {2}", Resource.New, Resource.Invoice, Resource.Transfert);
            ViewBag.Action = "Create";
            GetViewbags();
            return View(TraslateVM);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Create(InvoiceTraslateVM vm)
        {
            try
            {
                
                
              
                    var company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
                    var _customer = _CustomerRepository.GetSingle(a => a.RFC == company.RFC && a.Cat_CompanyId_FK==CurrentCompanyId);

                    if (_customer == null)
                        ModelState.AddModelError("", "Agregar la compania como cliente");
                    else
                        vm.CustomerVM = new CustomerVM(_customer);

           

                

                if (ModelState.IsValid)
                {
                    int newInvoiceId = 0;
                    using (TransactionScope scope = new TransactionScope())
                    {


                        Model.CFDI_Invoice NewInvoice = new CFDI_Invoice();
                        int NextFolio = _InvoiceRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                      
                            NewInvoice.NewInvoiceTraslate(vm, CurrentCfdiVersion, NextFolio, CurrentUserId);



                        _InvoiceRepository.Add(NewInvoice);
                        _unitOfWork.Commit();

                        if (vm.TransferId != null)
                        {

                            var _MassTransferInvoiceTraslate = new MassTransferInvoiceTraslate()
                            {
                                Cfdi_InvoiceId_FK = NewInvoice.Id,
                                MassTransferId_FK = vm.TransferId.Value,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                            };
                            _MassTransferInvoiceTraslateRepositoy.Add(_MassTransferInvoiceTraslate);
                            _unitOfWork.Commit();
                        }

                        var Response = SendInvoicePack(NewInvoice.Id);
                        if (!Response.Error)
                        {
                 

                            newInvoiceId = NewInvoice.Id;
                            scope.Complete();
                        }
                        else
                            ModelState.AddModelError("", Response.Msj);

                        
                    }

                    if (newInvoiceId > 0)
                    {
                        var _NewInvoiceData = _InvoiceRepository.GetSingle(a => a.Id == newInvoiceId);

                        if (_NewInvoiceData != null)
                        {
                            string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                            string PathXml = Path.Combine(PathSystem, _NewInvoiceData.Cat_CompanyId_FK.ToString(), "Traslado", _NewInvoiceData.Folio.ToString(), string.Format("{0}_Timbrado.xml", _NewInvoiceData.Folio));

                            string uuid = new XMlToClassCFDI(_NewInvoiceData.CurrentCfdiVersion, PathXml).Get_UUID();
                            if (uuid != "")
                            {
                                _NewInvoiceData.UUID = uuid;
                                _InvoiceRepository.Edit(_NewInvoiceData);
                                _unitOfWork.Commit();
                                
                            }
                            return RedirectToAction("Detail", new { Id = newInvoiceId, FromTransfer=vm.FromTransfer });
                        }
                    }
                }
            }

            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError+"=> "+ e.Message);
            }

            ViewBag.Title = string.Format("{0} {1} {2}", Resource.New, Resource.Invoice, Resource.Transfert);
            ViewBag.Action = "Create";
            GetViewbags();
            return View(vm);
        }

        public ActionResult Detail(int Id, bool FromTransfer=false)
        {
            InvoiceTraslateVM vm = new InvoiceTraslateVM();
            var InvoiceData = _InvoiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            vm = new InvoiceTraslateVM(InvoiceData);

            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Detail, Resource.Invoice, Resource.Transfert);
            ViewBag.Action = "Detail";
            GetViewbags();
            vm.FromTransfer = FromTransfer;
            return View("Create", vm);
        }

        public ActionResult GetPdfInvoice(int Id)
        {
            InvoicePDF vm = new InvoicePDF();
            Stamped timbre = new Stamped();

            Comprobante comprobante = new Comprobante();
            CFDI_Invoice data = new CFDI_Invoice();
            string PathTemp = "";
            try
            {
                data = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.SAT_PaymentMethod, a => a.SAT_WayToPay, a => a.SAT_UseCFDI, a => a.Company, a => a.Customer, a => a.CustomerShipTo, a => a.CFDI_InvoiceItem.Select(s => s.Article), a => a.InvoiceRelationNC.Select(s => s.Invoice_OR));

                if (data == null)
                    return RedirectToAction("Index");

                vm = new InvoicePDF(data)
                {
                    Folio = data.Folio.ToString()
                };





                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");
                PathTemp = Patxml;



                Patxml += "/" + data.Cat_CompanyId_FK + "/Traslado/" + vm.Folio + "/" + vm.Folio + "_Timbrado.xml";

                PathTemp += "/" + data.Cat_CompanyId_FK + "/Traslado/" + vm.Folio + "/" + vm.Folio + ".png";
                PathTemp = Server.MapPath(PathTemp);

                switch (data.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI.GetDataCfdi_33())
                        {
                            CadenaOriginal = _XMlToClassCFDI.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        XMlToClassCFDI _XMlToClassCFDI40 = new XMlToClassCFDI(data.CurrentCfdiVersion, Patxml);
                        vm = new InvoicePDF(data, _XMlToClassCFDI40.GetDataCfdi_40())
                        {
                            CadenaOriginal = _XMlToClassCFDI40.GeneradorCadenas(data.CurrentCfdiVersion)
                        };
                        break;
                }
                ViewBag.IVA = data.IVA;





                if (!data.Customer.ReportES_IN)
                    ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                else
                {
                    if (ViewBag.Language == 2)
                        ViewBag.Numbertxt = NumberToText_IN.Convert(vm.Total, false, "", data.Currency.Code);
                    else
                        ViewBag.Numbertxt = NumberToText_ES.Convert(vm.Total, false, "pesos", data.Currency.Code);
                } 

                Image img =ITNSPDF.AnyUtilities.Base64ToImage(vm.QR_Base64);
                img.Save(PathTemp);
                ViewBag.IMG = PathTemp;
            }
            catch (Exception e)
            {

                return RedirectToAction("Index");
            }
            PDFResult builder;



            if (data.InvoiceStatusId_FK == 8 || data.InvoiceStatusId_FK == 9 || data.InvoiceStatusId_FK == 10)
                builder = new PDFResult(this, "PdfInvoice", vm, false, Resource.Cancelled);
            else
                builder = new PDFResult(this, "PdfInvoice", vm);



            var pdf = builder.GetPdf();
            System.IO.File.Delete(PathTemp);
            return pdf;

        }

     


        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult CancelTransfer(int InvoiceId, string Comments)
        {
            try
            {
                
                var data = _InvoiceRepository.GetSingle(a => a.Id == InvoiceId);

                if (data == null)
                    return Json(0);

                var cancelado = SendInvoiceCancel(InvoiceId);
                
                
                if (!cancelado.Error)
                {
                    if (cancelado.Msj == "9")
                    {
                        data.InvoiceStatusId_FK = 9;
                       
                    }
                    else
                    {
                        data.InvoiceStatusId_FK = 8;
                       

                    }

                    data.Observations = string.Format("{0}**{1}**{2}", data.Observations, Resource.CancellationComments, Comments);
                    data.Modified_Date = DateTime.Now;
                    data.Modified_User = CurrentUserId;

                    _unitOfWork.Commit();
                }

                return Json(cancelado);
            }
            catch
            {
                
                    
            }

            return Json(0);

        }

        [HttpPost]
        public ActionResult GetInvoicesByCustomer(int CustomerId)
        {
            try
            {
                DateTime DateStart = DateTime.Now.AddDays(-15);
                DateTime DateEnd = DateTime.Now;

                List<int> status = new List<int>() { 1,2};
                var data = _InvoiceRepository.GetInvoices(DateStart, DateEnd, CustomerId, CurrentCompanyId, null, null, status, null, 1,1);

                List<InvoiceVM> Invoices = new List<InvoiceVM>();
                foreach (var item in data)
                {
                    if (item.CFDI_InvoiceChildren.Any() && item.CFDI_InvoiceChildren.Any(a => a.Cat_TypeInvoiceId_FK == 7))
                        continue;

                    Invoices.Add(new InvoiceVM(item));
                }

              return Json(  Invoices.Select(a => new SelectListItem {Selected=Invoices.Count==1, Value=a.Id.ToString(), Text=string.Format("{0} | {1}",  a.FolioNomenclature, a.UUID ) }));


            }
            catch(Exception e)
            {

                return Json(0);
            }

        }

        [HttpPost]
        public ActionResult GetDataByWarehouse(int WarehouseId)
        {

            try
            {
                var WarehouseData = _WarehouseRepository.GetSingle(a => a.Id == WarehouseId);

                if (WarehouseData == null)
                    return Json(0);


                var company = WarehouseData.Company;

                return Json(new
                {
                    WarehouseData.Company.RFC,
                    WarehouseData.Company.LegalName,
                    WarehouseData.Street,
                    WarehouseData.OutdoorNumber,
                    WarehouseData.InteriorNumber,
                    WarehouseData.Colony,
                    CityId=   WarehouseData.Cat_CityId_FK,
                   StateId= WarehouseData.City.Cat_StateId_FK,
                    CountryId=WarehouseData.City.State.Cat_CountryId_FK,
                    WarehouseData.PostalCode
                });
            }
            catch 
            {

                return Json(0);

            }
        }

        [HttpPost]
        public ActionResult GetHistoricTransferByWarehouses( List<int> WarehouseDestinationsIds)
        {
            try
            {
                DateTime DateStart = DateTime.Now.AddDays(-4);
                DateTime DateEnd = DateTime.Now;

                var Historical = _Warehouse_HistoricalRepository.FindBy(a=>
                       a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && WarehouseDestinationsIds.Contains( a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK) 
                    //&& a.Sys_HistoricalTypeMovementId_FK == 5
                    && ( a.Sys_HistoricalTypeMovementId_FK==5 || a.Sys_HistoricalTypeMovementId_FK==17)//5=Tranferencia entre almacenes, 17=Transferencia masiva
                    //&& a.Movement>0
                    );

                if (Historical == null)
                    return Json(1);

                var PrefixTransfer = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanyStartFolio.PrefixTransferWarehouse;

                var dataHistoric_Destination = Historical.Select(a => new
                {
                    PrefixTransfer,
                    a.Movement,
                    a.Folio,
                    ItemName = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name,
                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SAT_ProdServ_Key,
                    UnitOfMeasureId = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_UnitOfMeasureId_FK,
                    UnitOfMeasure_Code = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.Code,
                    UM_SAT=a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure.CodeSat,
                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.HazardousMaterial,
                    Sys_SAT_CPorte_HazardousMaterialId = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Sys_SAT_CPorte_HazardousMaterialId_FK,
                    HazardousMaterial_Code = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SAT_CPorte_MaterialPeligroso.Code,
                    HazardousMaterial_Description = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SAT_CPorte_MaterialPeligroso.Description,
                    Sys_SAT_CPorte_PackagingTypeId = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Sys_SAT_CPorte_PackagingTypeId_FK,
                    PackagingType_Code = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SAT_CPorte_TipoEmbalaje.Code,
                    PackagingType_Description = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SAT_CPorte_TipoEmbalaje.Description,
                    WarehouseId = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK,
                    Cat_ArticleId = a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK
                }).ToList();

                List<object> listDestiations = new List<object>();
                if (dataHistoric_Destination != null)
                {
                    foreach(var item in dataHistoric_Destination.GroupBy(a => a.Folio))
                    {
                        var _Origin = dataHistoric_Destination.Where(a => a.Folio == item.Key && a.Movement < 0).FirstOrDefault();
                        var _Destination= dataHistoric_Destination.Where(a => a.Folio == item.Key && a.Movement > 0).FirstOrDefault();

                        if (_Origin == null || _Destination == null)
                            continue;

                        listDestiations.Add(new
                        {
                            _Destination.PrefixTransfer,
                            _Destination.Folio,
                            _Destination.ItemName,
                            _Destination.Movement,
                            _Destination.SAT_ProdServ_Key,
                            _Destination.UnitOfMeasureId,
                            _Destination.UnitOfMeasure_Code,
                            _Destination.HazardousMaterial,
                            HazardousMaterialId=_Destination.Sys_SAT_CPorte_HazardousMaterialId,
                            HazardousMaterial_Code = _Destination.HazardousMaterial==true ? _Destination.HazardousMaterial_Code : "",
                            HazardousMaterial_Description = _Destination.HazardousMaterial==true ? _Destination.HazardousMaterial_Description : "",
                            _Destination.Sys_SAT_CPorte_PackagingTypeId,
                            //Sys_SAT_CPorte_PackagingTypeId = _Destination.HazardousMaterial ? _Destination.Sys_SAT_CPorte_PackagingTypeId : 0,
                            PackagingType_Code = _Destination.HazardousMaterial==true ? _Destination.PackagingType_Code : "",
                            PackagingType_Description = _Destination.HazardousMaterial==true ? _Destination.PackagingType_Description : "",
                            Origin = _Origin?.WarehouseId,
                            Destination = _Destination.WarehouseId,
                            WeightKg = string.Equals(_Destination.UM_SAT, "KGM") ? _Destination.Movement : 0,
                            _Destination.Cat_ArticleId
                        });

                    }
                }
                if(listDestiations.Count==0)
                    return Json(1);

                return Json(listDestiations);
        
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetInvoiceData(int InvoiceId)
        {
            try
            {
                var invoiceData = _InvoiceRepository.GetSingle(a => a.Id == InvoiceId && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (invoiceData == null)
                    return Json(1);

                DateTime CommitmentDate = invoiceData.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.CommitmentDate;

                string _Origin = invoiceData.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.FullAddres;
                string _Destination = invoiceData.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.CustomerShipTo.FullAddres;

                var warehouse = invoiceData.CFDI_InvoiceItem.Select(a => a.SaleItem.Sale.Warehouse).Distinct().ToList(); ;

                
                List<InvoiceTransferInformation_LocationsVM> listOrigins = new List<InvoiceTransferInformation_LocationsVM>();
                int i = 1;
                foreach (var OriginData in warehouse)
                {
                    listOrigins.Add(new InvoiceTransferInformation_LocationsVM
                    {
                        WarehouseId = OriginData.Id,
                        TipoUbicacion = CartaPorteTipoUbicacion.Origen,
                        ID_Ubicacion = i < 10 ? "OR00000" + i : "OR0000" + i,
                        RFC_RemitenteDestinatario = invoiceData.Company.RFC,
                        NombreRemitenteDestinatario = invoiceData.Company.LegalName,
                        _FechaHora_SalidaLlegada = DateTime.Now.ToString("yyyy-MM-dd"),
                        DistanciaRecorrida = 0,
                        Street = OriginData.Street,
                        OutdoorNumber = OriginData.OutdoorNumber,
                        CityId = OriginData.Cat_CityId_FK,
                        City = OriginData.City.Name,
                        StateId = OriginData.City.Cat_StateId_FK,
                        State = OriginData.City.State.Name,
                        CountryId = OriginData.City.State.Cat_CountryId_FK,
                        Country = OriginData.City.State.Country.Name,
                        PostalCode = OriginData.PostalCode.ToString(),
                        Domicilio = OriginData.FullAddres,
                    }
    );
                }



 

                if (CommitmentDate < DateTime.Now)
                    CommitmentDate = DateTime.Now;

                var _DestinationData = invoiceData.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.CustomerShipTo;
                InvoiceTransferInformation_LocationsVM Destination = new InvoiceTransferInformation_LocationsVM()
                {
                    TipoUbicacion = CartaPorteTipoUbicacion.Destino,
                    ID_Ubicacion = "DE000001",
                    RFC_RemitenteDestinatario = _DestinationData.Customer.RFC,
                    NombreRemitenteDestinatario = _DestinationData.Customer.CustomerBillTo.LegalName,
                    _FechaHora_SalidaLlegada = CommitmentDate.ToString("yyyy-MM-dd"),
                    DistanciaRecorrida = 0,
                    Street = _DestinationData.Street,
                    OutdoorNumber = _DestinationData.OutdoorNumber,
                    CityId = _DestinationData.Cat_CityId_FK,
                    City = _DestinationData.City.Name,
                    StateId = _DestinationData.City.Cat_StateId_FK,
                    State = _DestinationData.City.State.Name,
                    CountryId = _DestinationData.City.State.Cat_CountryId_FK,
                    Country = _DestinationData.City.State.Country.Name,
                    PostalCode = _DestinationData.PostalCode,
                    Domicilio = _DestinationData.FullAddres,
                };

                List<InvoiceTransferInformation_GoodsVM> Goods = new List<InvoiceTransferInformation_GoodsVM>();

                
                foreach(var item in invoiceData.CFDI_InvoiceItem)
                {
                    var Origin = listOrigins.Where(a => a.WarehouseId == item.PickingListItem.SaleItem.Sale.WHS_WarehouseId_FK).FirstOrDefault();
                    var Lst_localOrgin = new List<InvoiceTransferInformation_GoodsQuantityTransportedVM>
                    {
                        new InvoiceTransferInformation_GoodsQuantityTransportedVM()
                        {
                            IDOrigen = Origin.ID_Ubicacion,
                            IDDestino = Destination.ID_Ubicacion,
                            Quantity = item.Quantity,

                        }
                    };

                    bool addGoods = false;
                    if (Goods.Count() == 0)
                    {
                        addGoods = true;
                    }
                    else
                    {
                        var existGoods = Goods.Where(a => a.BienesTransp == item.Article.SAT_ProdServ_Key).FirstOrDefault();

                        if (existGoods!=null)
                            addGoods = true;
                        else
                        {
                            existGoods.Lst_QuantityTransportedVM.AddRange(Lst_localOrgin);
                        }
                    }

                    if (addGoods)
                    {
                        decimal _Peso_Kg = 0;
                        if (item.Article.Weight == null)
                        {
                            if (item.Article.UnitOfMeasure.CodeSat == "KGM")
                                _Peso_Kg = item.Quantity;

                        }
                        else
                            _Peso_Kg = item.Article.Weight.Value * item.Quantity;

                        var sbPedimentos = new StringBuilder();
                        List<string> lstPedimentos = new List<string>();
                        foreach (var lots in item.PickingListItem.PickingListItemLot)
                        {
                            var LotParent = Utilities.GetLotItemParent(lots.Warehouse_LotItem);
                            var _pedimentos = LotParent.ReceptionItem.Select(a => a.Reception.Pedimento).ToList();
                            if (_pedimentos.Any())
                                lstPedimentos.AddRange(_pedimentos);
                        }
                        if (lstPedimentos.Any())
                        {
                            var _lstPedimentos = lstPedimentos.Distinct();
                            foreach (string pedimento in _lstPedimentos)
                                sbPedimentos.AppendFormat("{0},", pedimento);

                        }

                        Goods.Add(new InvoiceTransferInformation_GoodsVM()
                        {
                            Cat_ArticleId = item.Cat_ArticleId_FK,
                            BienesTransp = item.SaleItem.Article.SAT_ProdServ_Key,
                            Descripcion = item.Article.Name,
                            Cantidad = item.Quantity,
                            UnitOfMeasure = item.Article.UnitOfMeasure.Code,
                            UnitOfMeasureId = item.Article.Cat_UnitOfMeasureId_FK,
                            MaterialPeligroso = item.Article.HazardousMaterial,
                            MaterialPeligrosoId = item.Article.Sys_SAT_CPorte_HazardousMaterialId_FK,
                            CveMaterialPeligroso = item.Article.SAT_CPorte_MaterialPeligroso?.Code??"",
                            TipoEmbalajeId = item.Article.Sys_SAT_CPorte_PackagingTypeId_FK,
                            TipoEmbalaje = item.Article.SAT_CPorte_TipoEmbalaje?.Code??"",
                            Peso_Kg = _Peso_Kg,// item.Article.Weight ?? 1 * item.Quantity,
                            Lst_QuantityTransportedVM = Lst_localOrgin,
                            Pedimentos= sbPedimentos.ToString()??""

                        });

                       

                    }

                    
                    
        
                }

                return Json(new { listOrigins, Destination, Goods });
            }
            catch 
            {

                return Json(0);
            }

        }
        [HttpPost]
        public ActionResult GetDataItem(int ItemId)
        {
            try
            {
                var itemData = _ArticleRepository.GetSingle(a => a.Id == ItemId && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (itemData == null)
                    return Json(0);

                return Json(new
                {
                    itemData.SAT_ProdServ_Key,
                    itemData.Name,
                    UnitOfMeasureId = itemData.Cat_UnitOfMeasureId_FK,
                    itemData.HazardousMaterial,
                    HazardousMaterialId = itemData.Sys_SAT_CPorte_HazardousMaterialId_FK,
                    PackagingTypeId=itemData.Sys_SAT_CPorte_PackagingTypeId_FK
                });
            }
            catch 
            {

                return Json(0);
            }
        }
        #endregion

        #region Private

        private InvoiceTransferInformation_GoodsVM SetGoodsInfo(Article ItemData,string Description, decimal Quantity)
        {
            return  new InvoiceTransferInformation_GoodsVM()
            {
                Cat_ArticleId = ItemData.Id,
                BienesTransp = ItemData.SAT_ProdServ_Key,
                Descripcion = Description,
                UnitOfMeasure = ItemData.UnitOfMeasure?.Code,
                UnitOfMeasureId = ItemData.Cat_UnitOfMeasureId_FK,
                Peso_Kg = decimal.Round((ItemData.Weight * Quantity) ?? 0, 2),
                MaterialPeligroso = false,
                Cantidad = decimal.Round(Quantity, 2),
                Lst_QuantityTransportedVM = new List<InvoiceTransferInformation_GoodsQuantityTransportedVM> {
                            new InvoiceTransferInformation_GoodsQuantityTransportedVM() {
                                IDOrigen = "OR000001",
                                IDDestino = "DE000001",
                                Quantity = Quantity
                            }
                        }
            };
        }
        public IEnumerable<SelectListItem> GetSellers(IEnumerable<CFDI_Invoice> data)
        {
            var users = data.Where(w => w.CFDI_InvoiceItem.FirstOrDefault().PickingListItem != null).Select(a => a.CFDI_InvoiceItem.FirstOrDefault().PickingListItem.SaleItem.Sale.User_Seller).Distinct();

            foreach (var item in users)//data.Select(a => new { a .Created_User, a.User.FullName }).Distinct())
            {
                if (item != null)
                {
                    yield return new SelectListItem
                    {
                        Text = item.FullName
                        ,
                        Value = item.Id.ToString()
                    };
                }
            }
        }

        public IEnumerable<SelectListItem> GetUsers(IEnumerable<CFDI_Invoice> data)
        {




            foreach (var item in data.Select(a => new { a.Created_User, a.User.FullName }).Distinct())
            {
                yield return new SelectListItem
                {
                    Text = item.FullName
                    ,
                    Value = item.Created_User.ToString()
                };
            }
        }

        private ResponseStamped SendInvoiceCancel(int Id)
        {
            try
            {
                var data = _InvoiceRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                string PathFiles = Path.Combine(Server.MapPath("~/Files/SAT_Files/"), Path.Combine(CurrentCompanyId.ToString(), CurrentCompanyId + ".pfx"));
                if (!System.IO.File.Exists(PathFiles))
                {
                    var PFX = GeneratePFX();
                    if (PFX.Error)
                        return new ResponseStamped(PFX.Msj, PFX.Error);
                }


                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                string UserPAQ = DtaCompany.UserNamePac;
                string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = CurrentCompanyId + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = CurrentCompanyId + @"\" + DtaCompany.FileName_Key;
                string PathSystem = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");

                CancelInvoice cancel = new CancelInvoice();


                string PathXml = Path.Combine(PathSystem, data.Cat_CompanyId_FK.ToString(), "Traslado", data.Folio.ToString(), string.Format("{0}_Timbrado.xml", data.Folio));


                string EmisorRFC = "", ReceptorRFC = "";
                XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(data.CurrentCfdiVersion, PathXml);
                switch (data.CurrentCfdiVersion)
                {
                    case CfdiVersion.cfdi_33:

                        var dataCFDI33 = _XMlToClassCFDI.GetDataCfdi_33();
                        EmisorRFC = dataCFDI33.Emisor.Rfc;
                        ReceptorRFC = dataCFDI33.Receptor.Rfc;
                        break;
                    case CfdiVersion.cfdi_40:
                        var dataCFDI40 = _XMlToClassCFDI.GetDataCfdi_40();
                        EmisorRFC = dataCFDI40.Emisor.Rfc;
                        ReceptorRFC = dataCFDI40.Receptor.Rfc;
                        break;
                }
                ViewBag.IVA = data.IVA;

                var CurrenPAc = DtaCompany.CompanySystemAlteration.CurrentPAC;

                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }

                return cancel.Cancel(PathFiles, PassSAT, data.UUID, ReceptorRFC, EmisorRFC, UserPAQ, PassPaq, data.Total, PathSystem, CurrentCompanyId, data.Folio, CurrentAppPruduction, CurrenPAc, PathCER, PathKEY);
                


            }
            catch (Exception e)
            {
                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }

        }

        public ResponseStamped GeneratePFX()
        {
            try
            {

                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);



                string DirectoryOPenSSL = _ParameterRepository.GetParameter("Admin", "DirectoryOPenSSL");
                string UserPAQ = DtaCompany.UserNamePac;
                string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = CurrentCompanyId + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = CurrentCompanyId + @"\" + DtaCompany.FileName_Key;


                PFX pfx = new PFX();

                return pfx.GeneratePFX(PathCER, PathKEY, PassSAT, CurrentCompanyId, DirectoryOPenSSL);
            }
            catch
            {

                return new ResponseStamped(Resource.AnUnexpectedError, true);
            }
            //
        }


        private void GetViewbags()
        {

            ViewBag.Customers = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.CveTransporte = _ComboBoxExtensions.GetCveTransporte(true);
            ViewBag.Countries = _ComboBoxExtensions.GetCountry(true);
            ViewBag.UnitOfMeasure = _ComboBoxExtensions.GetUnitOfMeasure(true);
            ViewBag.PackagingType = _ComboBoxExtensions.GetPackagingType(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.MaterialPeligroso = _ComboBoxExtensions.GetHazardousWaste(true);

            ViewBag.AutoTransporte = _ComboBoxExtensions.GetAutoTransporte(CurrentCompanyId, true);
            ViewBag.IdentificacionVehicular = _ComboBoxExtensions.GetIdentificacionVehicular(CurrentCompanyId, true);
            ViewBag.Seguro = _ComboBoxExtensions.GetSeguro(CurrentCompanyId, true);
            ViewBag.Remolque = _ComboBoxExtensions.GetRemolque(CurrentCompanyId, true);
            ViewBag.TiposFiguraTransporte = _ComboBoxExtensions.GetTiposFiguraTransporte(CurrentCompanyId, true);
            ViewBag.UMPreselected = GetUMSelectDeafault();

            ViewBag.Warehouses = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);
            ICollection<int> TypeProduct = new List<int>
                {
                    2,
                    4
                };
            ViewBag.Articles = _ComboBoxExtensions.GetArticleByTypeProduct(CurrentCompanyId, TypeProduct, true);
        }

        private IEnumerable<SelectListItem> GetUMSelectDeafault()
        {

            var unitOfMeasures = _UnitOfMeasureRepository.FindBy(a => a.Active == true);

            foreach (var item in unitOfMeasures)
                yield return new SelectListItem
                {
                    Selected = (item.CodeSat == "KGM"),
                    Text = string.Format("{0}", item.CodeSat),
                    Value = item.Id.ToString()
                };

        }

        private ResponseStamped SendInvoicePack(int IdInvoice)
        {
            try
            {

                int Company = 0;
                string FolioInvoice = "";
                RingingData data = new RingingData();
                decimal retention = 0;
                var dataInvoiceLocal = _InvoiceRepository.GetSingle(
                   a => a.Id == IdInvoice
                   , a => a.SAT_WayToPay
                   , a => a.SAT_PaymentMethod
                   , a => a.Company
                   , a=>a.Company.SAT_TaxRegime
                   , a => a.CFDI_InvoiceItem
                   , a=>a.Currency
                   , a => a.SAT_UseCFDI
                   , a => a.CFDI_InvoiceItem.Select(s => s.Article)
                   , a => a.Customer.CustomerBillTo
                   , a => a.CFDI_InvoiceTransferInformation
                   , a => a.CFDI_InvoiceTransferInformation.Country
                   , a => a.CFDI_InvoiceTransferInformation.AutoTransporte
                   , a => a.CFDI_InvoiceTransferInformation.TiposFigura
                   , a => a.CFDI_InvoiceTransferInformation.Seguros
                   , a => a.CFDI_InvoiceTransferInformation.Remolques
                   , a => a.CFDI_InvoiceTransferInformation.UnitOfMeasure
                   , a => a.CFDI_InvoiceTransferInformation.IdentificacionVehicular
                   , a => a.CFDI_InvoiceTransferInformation.SAT_CPorte_CveTransporte
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations.Select(b => b.City)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations.Select(b => b.City.State)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations.Select(b => b.City.State.Country)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.UnitOfMeasure)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.Currency)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.SAT_CPorte_TipoEmbalaje)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.SAT_CPorte_MaterialPeligroso)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.CFDI_InvoiceTransferInformation_GoodsQuantityTransported.Select(c => c.SAT_CPorte_CveTransporte))
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.CFDI_InvoiceTransferInformation_GoodsPedimentos)
                   , a => a.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(b => b.CFDI_InvoiceTransferInformation_GoodsIdentificationGuides)



                   );

                if (dataInvoiceLocal == null)
                    return new ResponseStamped(Resource.TheInformationToTingWasNotFound, true);

                Company = dataInvoiceLocal.Cat_CompanyId_FK;
                FolioInvoice = dataInvoiceLocal.Folio.ToString();



                ///Emisor
                data.DataEmisor = new DataEmisor
                {
                    RFCEmisor = dataInvoiceLocal.Company.RFC,// .CustomerRequest.Company.RFC;
                    RegimenFiscal = "601", //dataInvoiceLocal.Company. CustomerRequest.Company.TaxRegime.Code.ToString();// "601";
                    RazonSocial = dataInvoiceLocal.Company.LegalName
                };

                if (dataInvoiceLocal.Company.SAT_TaxRegime != null)
                    data.DataEmisor.RegimenFiscal = dataInvoiceLocal.Company.SAT_TaxRegime.Name;

                //receptor
                data.DataReceptor = new DataReceptor
                {

                    RegimenFiscalReceptor = dataInvoiceLocal.Customer.SAT_TaxRegime?.Code,
                    DomicioFIscal = dataInvoiceLocal.Customer.PostalCode,
                    RFC = dataInvoiceLocal.Company.RFC,
                    RazonSocial=data.DataEmisor.RazonSocial,


            };

                data.DataReceptor.UsoCFDI = dataInvoiceLocal.SAT_UseCFDI.Code;
            
                //concepto

                if (dataInvoiceLocal.CFDI_InvoiceItem != null)
                {
                    data.ListDataComprobanteConcepto = new DataComprobanteConcepto();
                    List<ComprobanteConcepto> lstConceptos = new List<ComprobanteConcepto>();
                    //Conceptos

                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceItem.AsParallel())
                    {

                        ComprobanteConcepto oConcepto = new ComprobanteConcepto
                        {
                            Importe = 0m,//Tofixed._Tofixed(item.Amount, 2),
                            ClaveProdServ = item.Article.SAT_ProdServ_Key.Trim(),
                            Cantidad = item.Quantity,
                            ClaveUnidad = item.Article.UnitOfMeasure.CodeSat,
                            Descripcion = item.Article.SAT_ProdServ_KeyDescription,
                            ValorUnitario = 0m,//Tofixed._Tofixed(item.UnitPrice, 4),
                           
                            //Unidad= item.Article.UnitOfMeasure
                            //Descuento = 0.0m
                        };

                        item.UnitPrice = oConcepto.ValorUnitario;
                        item.Quantity = oConcepto.Cantidad;
                        item.Amount = oConcepto.Importe;
                        _InvoiceItemRepository.Edit(item);

                        
                        List<ComprobanteConceptoImpuestosTraslado> lstImpuestosTrasladados = new List<ComprobanteConceptoImpuestosTraslado>();
                        List<ComprobanteConceptoImpuestosRetencion> lstImpuestosRetenidos = new List<ComprobanteConceptoImpuestosRetencion>();

                        decimal TasaIva = 0.000000m;
                        

                        ComprobanteConceptoImpuestosTraslado oImpuestoTrasladado = new ComprobanteConceptoImpuestosTraslado
                        {
                            Base = Tofixed._Tofixed(item.Amount, 2),
                            TasaOCuota = TasaIva,//0.160000m,
                            TipoFactor = "Tasa",
                            Impuesto = "002",
                            Importe = Tofixed._Tofixed((item.Amount * TasaIva), 2)
                           
                        };
                        lstImpuestosTrasladados.Add(oImpuestoTrasladado);


                        if (item.Invoice.Retention)
                        {
                            ComprobanteConceptoImpuestosRetencion impuestosRetencion = new ComprobanteConceptoImpuestosRetencion
                            {
                                Base = Tofixed._Tofixed(item.Amount, 2),
                                TasaOCuota = item.Invoice.RetentionRate.Value / 100,
                                TipoFactor = "Tasa",
                                Impuesto = "002",
                                Importe = Tofixed._Tofixed(item.RetentionAmount.Value, 2)
                            };
                            lstImpuestosRetenidos.Add(impuestosRetencion);

                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray(),
                                Retenciones = lstImpuestosRetenidos.ToArray()
                            };
                        }
                        else
                        {
                            oConcepto.Impuestos = new ComprobanteConceptoImpuestos
                            {
                                Traslados = lstImpuestosTrasladados.ToArray(),
                            };
                        }


                        //

                        if (item.ImportRequest != "" && item.ImportRequest != null)
                        {
                            List<ComprobanteConceptoInformacionAduanera> Pedimentos = new List<ComprobanteConceptoInformacionAduanera>();

                            ComprobanteConceptoInformacionAduanera pedimento = new ComprobanteConceptoInformacionAduanera
                            {
                                NumeroPedimento = item.ImportRequest
                            };

                            Pedimentos.Add(pedimento);

                            oConcepto.InformacionAduanera = Pedimentos.ToArray();
                        }

                        lstConceptos.Add(oConcepto);
                    }

                    data.ListDataComprobanteConcepto.ListConceptos = lstConceptos;
                }


                ///Comprobante
                ///
                data.DataComprobante = new DataComprobante
                {
                    TipoDeComprobante = "T",
                    MetodoPago = dataInvoiceLocal.SAT_PaymentMethod.Code
                };

                if (dataInvoiceLocal.Currency.Code != "MXN")
                    data.DataComprobante.TipoDeCambio = decimal.Parse(string.Format("{0:0.0000}", dataInvoiceLocal.Currency.ExchangeRate));


                data.DataComprobante.CodigoPostal = dataInvoiceLocal.Company.PostalCode.ToString();

                data.DataComprobante.FolioInterno = string.Format("{0}-{1}{2}", dataInvoiceLocal.Company.Prefix, "SO", dataInvoiceLocal.Folio);
                data.DataComprobante.FormaPago = dataInvoiceLocal.SAT_WayToPay.Code;
                data.DataComprobante.SubTotal = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);
                //data.DataComprobante.Descuento = 0.0m;
                data.DataComprobante.Moneda = dataInvoiceLocal.Currency.Code;
                data.DataComprobante.PurchaseOrder = dataInvoiceLocal.PurchaseOrder;

                data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total;
                //data.DataComprobante.CondicionesDePago = dataInvoiceLocal.PaymentTerms?.Name;

                if (!dataInvoiceLocal.Customer.Foreign && dataInvoiceLocal.CustomerShipTo?.TypeOperationId != 1 && dataInvoiceLocal.ZeroRate == false)
                {
                    decimal sub = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe); //dataInvoiceLocal.Total; 

                    decimal impuesto = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Traslados.Sum(b => b.Importe));

                    data.DataComprobante.Total = Tofixed._Tofixed((impuesto + sub), 2); ////el IVA se busacara por cliente

                    if (dataInvoiceLocal.Retention)
                    {
                        retention = data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Impuestos.Retenciones.Sum(b => b.Importe));
                        data.DataComprobante.Total -= retention;
                    }
                }
                else
                {
                    data.DataComprobante.Total = Tofixed._Tofixed(data.ListDataComprobanteConcepto.ListConceptos.Sum(a => a.Importe), 2);//dataInvoiceLocal.Total; 
                }

                dataInvoiceLocal.Total = data.DataComprobante.Total;
                dataInvoiceLocal.ToPay = data.DataComprobante.Total;
                dataInvoiceLocal.SubTotal = data.DataComprobante.SubTotal;
                dataInvoiceLocal.RetentionAmount = retention;





                #region Carta Porte
                if (dataInvoiceLocal.CFDI_InvoiceTransferInformation != null)
                {




                    data.CartaPorte31 = new CartaPorte31.CartaPorte
                    {
                        TranspInternac = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport ? "Sí" : "No",

                        EntradaSalidaMerc =( dataInvoiceLocal.CFDI_InvoiceTransferInformation.EntradaSalidaMerc ? CartaPorteEntradaSalidaMerc.Entrada : CartaPorteEntradaSalidaMerc.Salida).ToString(),
                        EntradaSalidaMercSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport,
                        PaisOrigenDestino = dataInvoiceLocal.CFDI_InvoiceTransferInformation.Country?.Code,
                        PaisOrigenDestinoSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport,

                        TotalDistRec = dataInvoiceLocal.CFDI_InvoiceTransferInformation.DistanciaRecorrida.Value,
                        TotalDistRecSpecified = true,

                        ViaEntradaSalida = dataInvoiceLocal.CFDI_InvoiceTransferInformation.IdentificacionVehicular?.Code,
                        ViaEntradaSalidaSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport
                       // RegimenAduanero = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport ? "IMD" : "",//se tiene que sacar del catalogo
                       // RegimenAduaneroSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport
                      ,
                        IdCCP = Utilities.GetIdCCP()

                    };

                    if (dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport)
                    {
                        

                        List<CartaPorte31.CartaPorteRegimenAduaneroCCP> regimenes = new List<CartaPorte31.CartaPorteRegimenAduaneroCCP>
                        {
                            new CartaPorte31.CartaPorteRegimenAduaneroCCP()
                            {
                                RegimenAduanero = dataInvoiceLocal.CFDI_InvoiceTransferInformation.SAT_CPorte_RegimenAduanero.Code
                            }
                        };
                        data.CartaPorte31.RegimenesAduaneros = regimenes.ToArray();
                    }


                    #region Ubicacion

                    var Lst_OrigenDestino = new List<CartaPorte31.CartaPorteUbicacion>();
                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Locations)
                    {
                        Lst_OrigenDestino.Add(new CartaPorte31.CartaPorteUbicacion()
                        {
                            TipoUbicacion = (item.TipoUbicacion == CartaPorteTipoUbicacion.Origen ? "Origen" :"Destino"),
                            IDUbicacion = item.ID_Ubicacion,
                            RFCRemitenteDestinatario = item.RFC_RemitenteDestinatario,
                            NombreRemitenteDestinatario = item.NombreRemitenteDestinatario,
                            NumRegIdTrib = item.NumRegIdTrib,
                            ResidenciaFiscal = item.Country?.Code,
                            ResidenciaFiscalSpecified = item.Country != null,
                            FechaHoraSalidaLlegada = item.FechaHora_SalidaLlegada.ToString("yyyy-MM-ddTHH:mm:ss"),
                            DistanciaRecorrida = item.DistanciaRecorrida,
                            DistanciaRecorridaSpecified = item.DistanciaRecorrida > 0,
                            Domicilio = new CartaPorte31.CartaPorteUbicacionDomicilio()
                            {
                                Calle = string.IsNullOrEmpty(item.Street) ? null : item.Street,
                                NumeroExterior = item.OutdoorNumber,
                                NumeroInterior = item.InteriorNumber,
                               /// Colonia = string.IsNullOrEmpty(item.Colony) ? null : item.Colony, 
                                Referencia = item.Reference,
                                Municipio = item.City.SAT_Code,
                                Estado = item.City.State.CustomCode,
                                Pais = item.City.State.Country.Code,
                                CodigoPostal = item.PostalCode,
                            }

                        });
                    }

                    data.CartaPorte31.Ubicaciones = Lst_OrigenDestino.ToArray();

                    #endregion

                    #region Mercancias
                    var  Lst_mercancias = new List<CartaPorte31.CartaPorteMercanciasMercancia>();

                    var CodesToFInd = dataInvoiceLocal.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods.Select(a => a.BienesTransp).Distinct();

                    var ItemsData = dataInvoiceLocal.CFDI_InvoiceItem.Where(a => CodesToFInd.Contains(a.Article.SAT_ProdServ_Key))
                                                                     .Select(a => a.Article)
                                                                     .ToList()
                                                                     .Distinct();

                    foreach (var item in dataInvoiceLocal.CFDI_InvoiceTransferInformation.CFDI_InvoiceTransferInformation_Goods)
                    {
                       var ItemData= ItemsData.Where(a => a.SAT_ProdServ_Key == item.BienesTransp).FirstOrDefault();
                        bool MaterialPeligrosoSpecified= item.MaterialPeligroso;
                        if (ItemData != null)
                            MaterialPeligrosoSpecified = ItemData.HazardousMaterial != false;

                        var cartaPorteMercancias = new CartaPorte31.CartaPorteMercanciasMercancia()
                        {
                            BienesTransp = item.BienesTransp,
                            Descripcion =Services.Stamped.Utilities.Helpers.SecuenciasDeEscape(item.Descripcion.TrimEnd()),
                           
                            Cantidad = item.Cantidad,
                            ClaveUnidad = item.UnitOfMeasure.CodeSat,
                            Dimensiones = item.Dimensiones,
                            PesoEnKg = item.Peso_Kg,
                            MaterialPeligroso = (item.MaterialPeligroso ? "Sí" : "No"),
                            MaterialPeligrosoSpecified = MaterialPeligrosoSpecified,//item.MaterialPeligroso,//item.MaterialPeligroso,
                            CveMaterialPeligroso = item.MaterialPeligroso ? item.SAT_CPorte_MaterialPeligroso?.Code : string.Empty,
                            CveMaterialPeligrosoSpecified = item.MaterialPeligroso,
                            Embalaje = item.MaterialPeligroso ? item.SAT_CPorte_TipoEmbalaje?.Code : string.Empty,
                            DescripEmbalaje = item.MaterialPeligroso ? item.DescripEmbalaje : null,
                            Moneda = item.Currency?.Code,
                            MonedaSpecified = item.Currency != null,
                            ValorMercancia = item.ValorMercancia ?? 0,
                            ValorMercanciaSpecified = item.ValorMercancia != null,
                            FraccionArancelaria = item.FraccionArancelaria,
                            FraccionArancelariaSpecified = !string.IsNullOrEmpty(item.FraccionArancelaria),
                            UUIDComercioExt = item.UUIDComercioExt,
                            TipoMateria = "03"///Deberia sacarse del catalogo 
                            ,
                            TipoMateriaSpecified = dataInvoiceLocal.CFDI_InvoiceTransferInformation.InternationalTransport,

                        };
                        var _CartaPorteMercanciasMercanciaCantidadTransporta = new List<CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta>();
                        foreach (var itemQuantity in item.CFDI_InvoiceTransferInformation_GoodsQuantityTransported)
                        {
                            _CartaPorteMercanciasMercanciaCantidadTransporta.Add(new CartaPorte31.CartaPorteMercanciasMercanciaCantidadTransporta()
                            {
                                Cantidad = itemQuantity.Quantity,
                                IDDestino = itemQuantity.IDDestino,
                                IDOrigen = itemQuantity.IDOrigen,
                                CvesTransporte = itemQuantity.SAT_CPorte_CveTransporte?.Code,
                                CvesTransporteSpecified = itemQuantity.SAT_CPorte_CveTransporte != null

                            });
                        }



                        cartaPorteMercancias.CantidadTransporta = _CartaPorteMercanciasMercanciaCantidadTransporta.ToArray();

                        Lst_mercancias.Add(cartaPorteMercancias);
                    }

                    data.CartaPorte31.Mercancias = new CartaPorte31.CartaPorteMercancias
                    {
                        PesoBrutoTotal = dataInvoiceLocal.CFDI_InvoiceTransferInformation.PesoBrutoTotal.Value,
                        UnidadPeso = dataInvoiceLocal.CFDI_InvoiceTransferInformation.UnitOfMeasure.CodeSat,
                        NumTotalMercancias = Lst_mercancias.Count(),
                        Mercancia = Lst_mercancias.ToArray()
                    };


                    #endregion

                    var CartaPorteData = dataInvoiceLocal.CFDI_InvoiceTransferInformation;

                    #region AutoTransporte



                    string NumPermisoSCT = CartaPorteData.AutoTransporte.NumPermiso;

                    if (string.IsNullOrEmpty(CartaPorteData.AutoTransporte.NumPermiso))
                        NumPermisoSCT = "Permiso no contemplado en el catálogo";

                    var AutoTransporte = new CartaPorte31.CartaPorteMercanciasAutotransporte
                    {
                        PermSCT = CartaPorteData.AutoTransporte.SAT_CPorte_TipoPermiso.Code,
                        NumPermisoSCT = NumPermisoSCT
                        ,
                    };

                    ///-------------------------------------------------------------
                    ///##############Datos del vehiculo############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.IdentificacionVehicular != null)
                    {
                       var  identificacionvehicular = new CartaPorte31.CartaPorteMercanciasAutotransporteIdentificacionVehicular
                       {
                            ConfigVehicular = CartaPorteData.IdentificacionVehicular.SAT_CPorte_ConfiguracionVehicular.Code,
                            PlacaVM = CartaPorteData.IdentificacionVehicular.Placa,
                            AnioModeloVM = CartaPorteData.IdentificacionVehicular.AnioModelo,
                           PesoBrutoVehicular = string.Format("{0:0.00}", (CartaPorteData.IdentificacionVehicular.Max_Load ?? 0))

                       };

                        AutoTransporte.IdentificacionVehicular = identificacionvehicular;
                    }

                    ///-------------------------------------------------------------
                    ///##############Datos del seguro############################
                    ///-------------------------------------------------------------

                    if (CartaPorteData.Seguros != null)
                    {

                        var seguro = new CartaPorte31.CartaPorteMercanciasAutotransporteSeguros
                        {
                            AseguraCarga = CartaPorteData.Seguros.AseguraCarga,// "SW Seguros",
                            AseguraRespCivil = CartaPorteData.Seguros.AseguraRespCivil,// "SW Seguros",
                            PolizaRespCivil = CartaPorteData.Seguros.PolizaRespCivil,// "123456789",

                            PolizaCarga = CartaPorteData.Seguros.PolizaCarga,
                            PrimaSeguroSpecified = (CartaPorteData.Seguros.PrimaSeguro != null && CartaPorteData.Seguros.PrimaSeguro > 0),



                        };

                        if (Lst_mercancias.Any(a => a.MaterialPeligroso == "Sí"))
                        {
                            seguro.AseguraMedAmbiente = CartaPorteData.Seguros.AseguraMedAmbiente;
                            seguro.PolizaMedAmbiente = CartaPorteData.Seguros.PolizaMedAmbiente;
                        }
                        seguro.PrimaSeguro = (seguro.PrimaSeguroSpecified ? CartaPorteData.Seguros.PrimaSeguro.Value : 0);

                        AutoTransporte.Seguros = seguro;
                    }

                    if (CartaPorteData.Remolques != null)
                    {
                        var remolques = new List<CartaPorte31.CartaPorteMercanciasAutotransporteRemolque>();
                        var remolque = new CartaPorte31.CartaPorteMercanciasAutotransporteRemolque()
                        {
                            Placa = CartaPorteData.Remolques.Placa,
                            SubTipoRem = CartaPorteData.Remolques.SAT_CPorte_SubTipoRemolque.Code,
                        };

                        remolques.Add(remolque);
                        AutoTransporte.Remolques = remolques.ToArray();
                    }
                    data.CartaPorte31.Mercancias.Autotransporte = AutoTransporte;
                    #endregion

                    #region Figura Transporte
                    var Lst_CartaPorteTiposFiguraPartesTransporte = new List<CartaPorte31.CartaPorteTiposFigura>
                {
                    new CartaPorte31.CartaPorteTiposFigura()
                    {
                        TipoFigura = CartaPorteData.TiposFigura.SAT_CPorte_TiposFigura.Code,//"01",
                        RFCFigura = CartaPorteData.TiposFigura.RFCFigura,//"CUMP391215F4A",
                        NumLicencia = CartaPorteData.TiposFigura.NumeroLiciencia,//"000004",
                        NombreFigura=CartaPorteData.TiposFigura.NombreFigura,//"juanito Perez", 
                        Domicilio=new CartaPorte31.CartaPorteTiposFiguraDomicilio()
                        {
                            Calle=CartaPorteData.TiposFigura.Street,//"5 de mayo",
                             NumeroExterior=CartaPorteData.TiposFigura.OutdoorNumber,//"22",
                             Municipio=CartaPorteData.TiposFigura.City.SAT_Code,//"001",
                             Estado=CartaPorteData.TiposFigura.City.State.CustomCode,//"AGU",
                             Pais=CartaPorteData.TiposFigura.City.State.Country.Code,//"MEX",
                             CodigoPostal=CartaPorteData.TiposFigura.PostalCode,//"20174", 
                        }

                    }
                };

                    data.CartaPorte31.FiguraTransporte = Lst_CartaPorteTiposFiguraPartesTransporte.ToArray();
                    data.CartaPorte31.TotalDistRec = data.CartaPorte31.Ubicaciones.Where(a => a.DistanciaRecorridaSpecified == true).Sum(a => a.DistanciaRecorrida);
                    data.CartaPorte31.TotalDistRecSpecified = true;
                    #endregion
                }
                #endregion


                _InvoiceRepository.Edit(dataInvoiceLocal);
                _unitOfWork.Commit();

                string Patxml = _ParameterRepository.GetParameter("Invoice", "RouteInvoiceFiles");


                Security security = new Security();

                var DtaCompany = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId).FirstOrDefault();

                if (DtaCompany.PasswordSAT == "" || DtaCompany.PasswordSAT == null ||
                    DtaCompany.UserNamePac == null || DtaCompany.UserNamePac == "" ||
                    DtaCompany.UserPasswordPac == null || DtaCompany.UserPasswordPac == "" ||
                    DtaCompany.FileName_Cer == null || DtaCompany.FileName_Cer == "" ||
                    DtaCompany.FileName_Key == null || DtaCompany.FileName_Key == ""
                    )
                    return new ResponseStamped(Resource.ErroEmptyDataInvoiceCompany, true);

                //string UserPAQ = DtaCompany.UserNamePac;
                //string PassPaq = DtaCompany.UserPasswordPac;
                string PassSAT = DtaCompany.PasswordSAT;
                string PathCER = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Cer;
                string PathKEY = dataInvoiceLocal.Cat_CompanyId_FK + @"\" + DtaCompany.FileName_Key;

                string UserPAQ = "";
                string PassPaq = "";
                if (DtaCompany.ConfigPACS.Any(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC))
                {
                    var dataCurrentPac = DtaCompany.ConfigPACS.Where(a => a.PACId == DtaCompany.CompanySystemAlteration.CurrentPAC).FirstOrDefault();

                    UserPAQ = EncryptionService.Decrypt(dataCurrentPac.UserName);
                    PassPaq = EncryptionService.Decrypt(dataCurrentPac.Password);
                }
                else
                {
                    UserPAQ = DtaCompany.UserNamePac;
                    PassPaq = DtaCompany.UserPasswordPac;
                }


                Stamped stamped = new Stamped();
                return stamped.NewStamped(
                    data,
                    Patxml,
                    Company,
                    FolioInvoice,
                    UserPAQ,
                    PassPaq,
                    PassSAT,
                    PathCER,
                    PathKEY,
                    CurrentAppPruduction,
                    DtaCompany.CompanySystemAlteration.CurrentCfdiVersion,
                    DtaCompany.CompanySystemAlteration.CurrentPAC
                    );


            }

            catch (Exception e)
            {
                return new ResponseStamped(e.GetaAllMessages(), true);
            }
        }

        #endregion
    }
}