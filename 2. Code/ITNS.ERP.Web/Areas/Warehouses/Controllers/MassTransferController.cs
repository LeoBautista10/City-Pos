using ExcelDataReader;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers;
using ITNSPDF;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class MassTransferController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        private readonly IEntityBaseRepository<MassTransferItem> _MassTransferItemRepository;
        private readonly IEntityBaseRepository<MassTransferAdjustment> _MassTransferAdjustmentRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Adjust> _AdjustRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<TypeMassTransfer> _TypeMassTransferRepository;
        private readonly IEntityBaseRepository<POSItems_Denied> _POSItems_DeniedRepository;
        private readonly IEntityBaseRepository<TypeProductMassTransfer> _TypeProductMassTransferRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<MassTransferStatus> _MassTransferStatusRepository;
        private readonly IEntityBaseRepository<Group_SpecialOfferItems> _Group_SpecialOfferItemsRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public MassTransferController(
            IEntityBaseRepository<MassTransfer> MassTransferRepository
            , IEntityBaseRepository<MassTransferItem> MassTransferItemRepository
            , IEntityBaseRepository<MassTransferAdjustment> MassTransferAdjustmentRepository
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<TypeMassTransfer> TypeMassTransferRepository
            , IEntityBaseRepository<POSItems_Denied> POSItems_DeniedRepository
            , IEntityBaseRepository<TypeProductMassTransfer> TypeProductMassTransferRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IEntityBaseRepository<MassTransferStatus> MassTransferStatusRepository
            , IEntityBaseRepository<Group_SpecialOfferItems> Group_SpecialOfferItemsRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , PolicyService IPolicyService
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _MassTransferRepository = MassTransferRepository;
            _MassTransferItemRepository = MassTransferItemRepository;
            _MassTransferAdjustmentRepository = MassTransferAdjustmentRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _AdjustRepository = AdjustRepository;
            _CompanyRepository = CompanyRepository;
            _IPolicyService = IPolicyService;
            _TypeMassTransferRepository = TypeMassTransferRepository;
            _POSItems_DeniedRepository = POSItems_DeniedRepository;
            _TypeProductMassTransferRepository = TypeProductMassTransferRepository;
            _ArticleRepository = ArticleRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _IComboBox = IComboBox;
            _MassTransferStatusRepository = MassTransferStatusRepository;
            _Group_SpecialOfferItemsRepository = Group_SpecialOfferItemsRepository;
            _ProviderRepository = ProviderRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {

            var _CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.ProviderTransit = _IComboBox.GetProviderCarrier(CurrentCompanyId, true, true);
            ViewBag.Type = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Status = CbmStatusDefaultSelected;
            ViewBag.MassTransferSend = _CompanyData.CompanySystemAlteration.MassTransferSend;

            ICollection<MassTransferVM> Result = new List<MassTransferVM>();
           
               ViewBag.POS_Admin = User.IsInRole("POS_Admin") || User.IsInRole("Admin");
                ViewBag.POS_Auditor = User.IsInRole("POS_Auditor");
                ViewBag.POS_Mermas = User.IsInRole("POS_Mermas");
                
                DateTime DateStart = DateTime.Now.AddDays(-2);
                DateTime DateEnd = DateTime.Now;
              

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "3" && w.Value != "4" && w.Value != "6");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    //WarehouseList = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId).Select(s => s.Id).ToList();
                }
                else if (User.IsInRole("POS_Mermas"))
                {
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true)
                                                         .Where(w => w.Value == "4" || w.Value == "5");
                    var WarehouseListS = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2")
                                                            .Select(s => s.Id + "")
                                                            .ToList();
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true)
                                                  .Where(w => WarehouseListS.Contains(w.Value));
                }
                else if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                {
                    if (User.IsInRole("POS_Supervisor"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3");
                    if (User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "2");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    //WarehouseList = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId).Select(s => s.Id).ToList();
                }

          
               
          
            ViewBag.GetLabels = (User.IsInRole("Admin") || User.IsInRole("POS_Almacen"));
            return View(Result);

            //return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Warehouse_Start, int? Warehouse_End, int? Folio,List<int> Status, int? Type)
        {
            //var watch = System.Diagnostics.Stopwatch.StartNew();

            ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.ProviderTransit = _IComboBox.GetProviderCarrier(CurrentCompanyId, true, true);
            ViewBag.Type = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Status = CbmStatusDefaultSelected;
            ViewBag.MassTransferSend = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.MassTransferSend;

            IEnumerable<MassTransferVM> Result = new List<MassTransferVM>();
            try
            {
                List<int> WarehouseList = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();

                ViewBag.POS_Admin = User.IsInRole("POS_Admin") || User.IsInRole("Admin");
                ViewBag.POS_Auditor = User.IsInRole("POS_Auditor");
                ViewBag.POS_Mermas = User.IsInRole("POS_Mermas");

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "3" && w.Value != "4" && w.Value != "4");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    WarehouseList = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId)
                                                        .Select(s => s.Id)
                                                        .ToList();
                }
                else if (User.IsInRole("POS_Mermas"))
                {
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value == "4" || w.Value=="5");
                    WarehouseList = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2")
                                                        .Select(s => s.Id)
                                                        .ToList();

                    var WarehouseListS = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2").Select(s => s.Id + "").ToList();
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => WarehouseListS.Contains(w.Value));
                }
                else if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                {
                    if (User.IsInRole("POS_Supervisor"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3");
                    if (User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "2");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    WarehouseList = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId)
                                                        .Select(s => s.Id)
                                                        .ToList();
                }

              Result = _MassTransferRepository.GetMassTransfers(DateStart, DateEnd, CurrentCompanyId, Folio, Status, Warehouse_Start, Warehouse_End, Type, WarehouseList)
                                                .AsNoTracking()
                                                .ToList()
                                                .Select(a => new MassTransferVM(a,true, WarehouseList));
              

                //Result = Result.Where(w => WarehouseList.Contains(w.Warehouse_Start_Id.Value) || WarehouseList.Contains(w.Warehouse_End_Id.Value)).ToList();
            }
            catch (Exception e)
            { }

            ViewBag.GetLabels = (User.IsInRole("Admin") || User.IsInRole("POS_Almacen"));
            //watch.Stop();
            //var elapsedMs = watch.ElapsedMilliseconds;
            return View(Result);
        }

        public ActionResult Create(int type)
        {
            if(type==1)//SURTIDO
                return RedirectToAction("CreateSol", new {  type });

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();

            var WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);

            if (!User.IsInRole("Admin"))
            {
                switch (type)
                {

                    case 1:// SURTIDO
                        return RedirectToAction("CreateSol", new { type = type });
                    case 2: // SUCURSAL
                        if (User.IsInRole("POS_Vendedor"))
                        {
                            WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true)
                                .Where(w => w.Value == "" + CurrentUserWarehouseId );
                        }
                        else
                        if (User.IsInRole("POS_Supervisor"))
                        {
                            WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                        }
                        break;
                    case 3:// DISTRIBUCION   
                        WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                        break;
                    case 4:// TRASPASO  
                        if (User.IsInRole("POS_Vendedor"))
                        {
                           WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                        }else
                        if (User.IsInRole("POS_Mermas"))
                        {
                            var WarehouseListS = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2").Select(s => s.Id + "").ToList();
                           WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => WarehouseListS.Contains(w.Value));
                        }
                        else
                        if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                        {
                           WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                        }
                        break;
                    case 5:// GARANTIA  
                        if (User.IsInRole("POS_Vendedor"))
                        {
                           WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                        }
                        else
                        if (User.IsInRole("POS_Mermas"))
                        {
                            var WarehouseListS = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2").Select(s => s.Id + "").ToList();
                           WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => WarehouseListS.Contains(w.Value));
                        }
                        else
                        if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                        {
                           WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                        }
                        break;
                    case 6:// Indirectos  
                           //Almacen Indirectos
                       WarehouseSelect = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, true, null, "7");
                        break;
                }

            }

            var com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration);

            ViewBag.Warehouse = WarehouseSelect;
            if (com.CompanySystemAlteration.POSType != 2 && type!=3)
            {
                var WareAuditId = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.Active &&
                (w.Inventory.Where(i => i.Sys_InventoryStatusId_FK != 6 && i.Sys_InventoryStatusId_FK != 10 && i.Sys_TypeInventoryId_FK == 4).Count() == 0 
                || w.Company.CompanySystemAlteration.POSType== 2 || w.BranchType.Code == "1")

                ).Select(s => s.Id + "").ToList();
                ViewBag.Warehouse = WarehouseSelect.Where(w => WareAuditId.Contains(w.Value));
            } 

            ViewBag.Type = type;
            ViewBag.TypeName = _TypeMassTransferRepository.GetSingle(s => s.Id == type).Name;
            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " " + Resource.Transfer + " | " + ViewBag.TypeName;

            return View("MassTransfer");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MassTransferVM vm)
        {

            ViewBag.Type = vm.TypeMassTransferId;
            ViewBag.TypeName = vm.TypeMassTransferName;
            ViewBag.TypeinvoiceProvider = _IComboBox.GetTypeinvoiceProviderExpense(true, false).ToList();
            List<WarehouseLotVM> inventory = new List<WarehouseLotVM>();
            var WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);
            try
            {
                if (!User.IsInRole("Admin"))
                {
                    switch (vm.TypeMassTransferId)
                    {

                        case 1:// SURTIDO
                            break;
                        case 2: // SUCURSAL
                            if (User.IsInRole("POS_Vendedor"))
                            {
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                            }
                            else
                            if (User.IsInRole("POS_Supervisor"))
                            {
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                            }
                            break;
                        case 3:// DISTRIBUCION  
                               //Almacen CEDIS
                            WarehouseSelect = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, true, null, "1");
                            break;
                        case 4:// TRASPASO  
                            if (User.IsInRole("POS_Vendedor"))
                            {
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                            }
                            else  if (User.IsInRole("POS_Mermas"))
                            {
                                var WarehouseListS = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2").Select(s => s.Id + "").ToList();
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => WarehouseListS.Contains(w.Value));
                            }
                            else
                            if (User.IsInRole("POS_Supervisor"))
                            {
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                            }
                            break;
                        case 5:// GARANTIA 

                            if (User.IsInRole("POS_Vendedor"))
                            {
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                            }
                            else if (User.IsInRole("POS_Mermas"))
                            {
                                var WarehouseListS = _WarehouseRepository.FindBy(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.BranchType.Code == "2").Select(s => s.Id + "").ToList();
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => WarehouseListS.Contains(w.Value));
                            }
                            else
                            if (User.IsInRole("POS_Supervisor"))
                            {
                                WarehouseSelect = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                            }
                            break;
                        case 6:// Indirectos  
                               //Almacen Indirectos
                            WarehouseSelect = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true, true, null, "7");
                            break;
                    }
                } 

                var CompanyData = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration);

                ViewBag.Warehouse = WarehouseSelect;
                if (CompanyData.CompanySystemAlteration.POSType != 2 && vm.TypeMassTransferId != 3 && vm.TypeMassTransferId != 1)
                {
                    var WareAuditId = _WarehouseRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.Active &&
                   ( w.Inventory.Where(i => i.Sys_InventoryStatusId_FK != 6 && i.Sys_InventoryStatusId_FK != 10 && i.Sys_TypeInventoryId_FK == 4).Count() == 0 
                   || w.Company.CompanySystemAlteration.POSType == 2 || w.BranchType.Code == "1"
                   )).Select(s => s.Id + "").ToList();
                    ViewBag.Warehouse = WarehouseSelect.Where(w => WareAuditId.Contains(w.Value));
                }

                if (vm != null)
                {

                    if (vm.Warehouse_Start_Id != null)
                    {
                        if (_WarehouseRepository.GetSingle(a => a.Id == vm.Warehouse_Start_Id).DoingInventory)
                            ModelState.AddModelError("Warehouse_Start_Id", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));
                    }

                    if (vm.Warehouse_Start_Id != null)
                    {
                        if (_WarehouseRepository.GetSingle(a => a.Id == vm.Warehouse_Start_Id).DoingInventory)
                            ModelState.AddModelError("Warehouse_Start_Id", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));
                    }

                    if (vm.Item != null)
                    {
                        List<int> lotid = vm.Item.Select(s => Convert.ToInt32( s.LotItemId)).ToList();

                        var Item = _Warehouse_LotItemRepository.FindBy(a => lotid.Contains(a.Id)  )
                                                                 .Select(s => s.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                                                                 .Distinct()
                                                                 .ToList();

                        inventory = StockSurtidoListArticle(vm.Warehouse_Start_Id.Value, Item);
                        foreach (var item in vm.Item)
                        {
                            var List_lots_parse = JsonConvert.DeserializeObject(item.LotItemId);
                            IList objectList = List_lots_parse as IList;
                            //List<int> listLots = new List<int>();
                            item.lst_LotItemId = new List<int>();

                            if (objectList == null)
                                item.lst_LotItemId.Add(int.Parse(List_lots_parse + ""));
                            else
                                for (int i = 0; i < objectList.Count; i++)
                                    item.lst_LotItemId.Add(int.Parse(objectList[i].ToString()));
                            

                            var LotsConsolidated = _Warehouse_LotItemRepository.FindBy(a => item.lst_LotItemId.Contains(a.Id)
                                && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                 a.Finished == false).ToList();

                            decimal totalInventario = inventory.Where(w => w.ArticleId == LotsConsolidated.FirstOrDefault().Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).Sum(s => s.CurrentQuantity); // LotsConsolidated.Sum(a => a.CurrentQuantity);


                            if (item.Quantity > totalInventario)
                                ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.Quantity));
                        }
                    }


                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {

                        #region MassTransfer 
                        int Folio = _MassTransferRepository.NextFolio(_CompanyRepository, CurrentCompanyId);

                        MassTransfer NewMassTransfer = new MassTransfer();
                        NewMassTransfer.AddMassTransfer(vm, Folio, CurrentCompanyId, CurrentUserId);

                        bool MassTransferSend = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.MassTransferSend;
                        if (MassTransferSend == true)
                            NewMassTransfer.Sys_MassTransferStatusId_FK = 5;

                        _MassTransferRepository.Add(NewMassTransfer);
                        _unitOfWork.Commit();

                        ICollection<MassTransferItem> MassTransferItems = new List<MassTransferItem>();
                        List<Warehouse_LotItem> Warehouse_LotItem = new List<Warehouse_LotItem>();
                        #endregion

                        #region Warehouse
                        List<int> lst_LotItemId = vm.Item.SelectMany(s => s.lst_LotItemId).ToList();
                        Warehouse_LotItem.AddRange(_Warehouse_LotItemRepository.FindBy(a => lst_LotItemId.Contains(a.Id) && !a.Finished && a.CurrentQuantity > 0).ToList());
                        List<Warehouse_Historical> Warehouse_Historical = new List<Warehouse_Historical>();
                        List<Warehouse_Reserved> Warehouse_Reserved = new List<Warehouse_Reserved>();
                        foreach (var item in vm.Item.AsParallel())
                        {
                            decimal Movement = item.Quantity.Value;
                            decimal RemainingMovement = 0;

                            List<Warehouse_LotItem> LotItemOriginals = Warehouse_LotItem
                                .Where(a =>
                                (item.lst_LotItemId.Contains(a.Id))
                                && !a.Finished && a.CurrentQuantity > 0).ToList();

                            foreach (var LotAdjust in LotItemOriginals)
                            {
                                if (RemainingMovement > 0 || Movement > 0)
                                {
                                    int ArticleId = LotAdjust.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                                    decimal totalInv = 1;
                                    if (LotAdjust.Warehouse_Lot.WarehouseItem.Article != null)
                                    {
                                        if (!LotAdjust.Warehouse_Lot.WarehouseItem.Article.Serialized)
                                        {
                                            totalInv = inventory.Where(w => w.ArticleId == ArticleId).Sum(s => s.CurrentQuantity);
                                        }
                                    }
                                    else
                                        totalInv = inventory.Where(w => w.ArticleId == ArticleId).Sum(s => s.CurrentQuantity);



                                    #region Definiendo los restantes a los lotes
                                    decimal CurrentMovement = Movement;
                                    decimal AverageCostLot = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                    #endregion

                                    decimal NewValue = LotAdjust.CurrentQuantity - CurrentMovement;// LotItem.CurrentQuantity - item.Quantity.Value;
                                    decimal NewQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity - CurrentMovement; //LotItem.Warehouse_Lot.WarehouseItem.Quantity - item.Quantity.Value;

                                    #region Historical

                                    decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;//LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                    decimal CurrentQuantity = LotAdjust.CurrentQuantity;// LotItem.CurrentQuantity;
                                    decimal WarehouseItemCurrentQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity;//LotItem.Warehouse_Lot.WarehouseItem.Quantity;

                                    Warehouse_Historical Historical = new Warehouse_Historical();
                                    Historical.AddWarehouseHistorical(LotAdjust, 17, NewMassTransfer.Id, totalInv, CurrentMovement, false, CurrentUserId, NewMassTransfer.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                    //_Warehouse_HistoricalRepository.Add(Historical);
                                    Warehouse_Historical.Add(Historical);

                                    #endregion

                                    #region Reserved

                                    var Reserved = LotAdjust.Warehouse_Reserved; //_Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotAdjust.Id);
                                    if (Reserved == null)
                                    {
                                        Reserved = new Warehouse_Reserved();
                                        Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity.Value, 0, 17, NewMassTransfer.Id, CurrentUserId, true, true, Folio);
                                        Warehouse_Reserved.Add(Reserved);
                                    }
                                    else
                                        Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity.Value, Reserved.Quantity, 17, NewMassTransfer.Id, CurrentUserId, false, true, Folio);

                                    #endregion

                                    #region Update LotItem and WarehouseItem

                                    //LotItem 
                                    LotAdjust.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                    //WarehouseItem
                                    LotAdjust.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                                    #endregion

                                    MassTransferItems.Add(new MassTransferItem()
                                    {
                                        Tran_MassTransferId_FK = NewMassTransfer.Id
                                                ,
                                        WHS_Start_WarehouseLotItemId_FK = LotAdjust.Id//item.LotItemId.Value
                                                ,
                                        Quantity = CurrentMovement//item.Quantity.Value
                                                ,
                                        RealQuantity = 0
                                                ,
                                        Difference = 0
                                                ,
                                        Created_User = CurrentUserId
                                                ,
                                        Created_Date = DateTime.Now
                                        ,
                                        Sys_TypeProductMassTransferId_FK = 1
                                    });

                                }

                            }
                            NewMassTransfer.MassTransferItem = MassTransferItems;
                        }

                        _Warehouse_HistoricalRepository.AddRange(Warehouse_Historical);
                        _Warehouse_ReservedRepository.AddRange(Warehouse_Reserved);
                        _unitOfWork.Commit();
                        #endregion

                        scope.Complete();
                    }


                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError + " " + e.Message); }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);

            ViewBag.Action = "Create";
            ViewBag.Title = Resource.New + " " + Resource.Transfer + " | " + ViewBag.TypeName;

            return View("MassTransfer", vm);
        }

        public ActionResult Reception(int Id)
        {
            return RedirectToAction("Reception", "MassTransferV2", new { Id });

            MassTransferVM vm = new MassTransferVM();
            try
            {
                var MT = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (MT == null || MT.Sys_MassTransferStatusId_FK != 5)
                    return RedirectToAction("Index");

                vm = new MassTransferVM(MT);
                ViewBag.Type = vm.TypeMassTransferId;
                ViewBag.TypeName = vm.TypeMassTransferName;

                if(MT.IsInReception ==false)
                { 
                    MT.IsInReception = true;
                    MT.UserReceptionId_FK = CurrentUserId;
                    _MassTransferRepository.Edit(MT);
                        _unitOfWork.Commit();
                }
            }
            catch { }

            //ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.Action = "Reception";
            ViewBag.Title = Resource.Receive + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;

            return View("MassTransfer", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reception(MassTransferVM vm)
        {


            Stopwatch Timers = new Stopwatch();
            Timers.Start();
            try
            {
                ViewBag.Type = vm.TypeMassTransferId;
                ViewBag.TypeName = vm.TypeMassTransferName;
                var MT = _MassTransferRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();

                if (MT.UserReceptionId_FK != null)
                    if (MT.UserReceptionId_FK != CurrentUserId)
                        ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, "No se puede recibir esta reservada por: " + MT.User_Reception.FullName));

                if (MT == null || MT.Sys_MassTransferStatusId_FK != 5 || MT.Received_Date != null)
                    return RedirectToAction("Index");

                if (vm.Item != null)
                {
                    foreach (var item in vm.Item)
                    {

                        List<Ids_OP> Ids_OP = JsonConvert.DeserializeObject<List<Ids_OP>>(item.Ids_OP);
                        item.LST_Ids_OPs = Ids_OP;
                    }
                }

                if (vm.Item != null)
                {
                    if (vm.Item.Where(a => a.ToReceive != 0 && a.ToReceive != null).Count() == 0)
                    {
                        ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, "Debe capturar mínimo un Articulo como recibido"));
                    }
                    if (vm.Item.Where(a => a.ToReceive > a.Quantity).Count() != 0)
                    {
                        ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, "No puede recibir mas de lo enviado"));
                    }
                }
                if (ModelState.IsValid)
                {
                    var _Warehouse_LotItem = _Warehouse_LotItemRepository.GetAll().Where(w => w.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == MT.WHS_Start_WarehouseId_FK).ToList();
                    var _WarehouseItem = _WarehouseItemRepository.GetAll().Where(a => a.WHS_WarehouseId_FK == MT.WHS_End_WarehouseId_FK).ToList();
                    List<int> ArtcileList = MT.MassTransferItem.Select(s => s.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).ToList();
                    var Inventory = StockSurtidoListArticle(MT.WHS_End_WarehouseId_FK, ArtcileList);
                    List<WarehouseItem> WarehouseItem = new List<WarehouseItem>();
                    using (TransactionScope scope = new TransactionScope())
                    {
                        bool WithDifference = false;
                        bool WithError = false;
                        int NextFolio_In = _Warehouse_LotItemRepository.NextFolio();
                        List<Warehouse_Historical> Warehouse_Historical = new List<Warehouse_Historical>();
                        foreach (var item in vm.Item)
                        {
                            var MTItems = MT.MassTransferItem.Where(a => item.LST_Ids_OPs.Select(b => b.Id_Item).Contains(a.Id)).ToList();
                            if (MTItems == null)
                                WithError = true;

                            if (item.ToReceive == null || item.ToReceive == 0 || item.Quantity != item.ToReceive)
                                WithDifference = true;

                            int LotItemId = 0;
                            if (item.ToReceive != null && item.ToReceive != 0)
                            {
                                var ArticleId = MTItems.FirstOrDefault().Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                                decimal totalInv = 0;
                                if (MTItems.FirstOrDefault().Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article != null)
                                {
                                    if (MTItems.FirstOrDefault().Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Serialized == false)
                                        totalInv = Inventory.Where(w => w.ArticleId == ArticleId).Sum(s => s.CurrentQuantity);
                                }
                                else
                                {
                                    totalInv = Inventory.Where(w => w.ArticleId == ArticleId).Sum(s => s.CurrentQuantity);
                                }

                                decimal Quantity = 0;// item.ToReceive.Value;
                                string NewShelf = (item.Shelf == "" ? "A1" : item.Shelf); //"A1";

                                decimal Movement = item.ToReceive.Value;
                                decimal RemainingMovement = 0;

                                foreach (var lotItem in item.LST_Ids_OPs)
                                {
                                    var MTItem = MT.MassTransferItem.Where(a => a.Id == lotItem.Id_Item).FirstOrDefault();
                                    #region Definiendo los restantes a los lotes
                                    decimal CurrentMovement = 0;

                                    if (RemainingMovement > 0)
                                    {
                                        Movement = RemainingMovement;
                                        RemainingMovement = 0;
                                    }

                                    decimal RestanteTentativo = (Movement - MTItem.Quantity);

                                    if (RestanteTentativo <= 0)
                                    {

                                        CurrentMovement = Movement;
                                        RemainingMovement = 0;

                                    }
                                    else
                                    {
                                        CurrentMovement = Movement - RestanteTentativo;
                                        RemainingMovement = RestanteTentativo;

                                    }

                                    Movement -= CurrentMovement;
                                    Quantity = CurrentMovement;

                                    #endregion

                                    var LotItemOriginal = _Warehouse_LotItem.Where(a => a.Id == lotItem.LotItemId).FirstOrDefault();
                                    #region Warehouse To Transfer

                                    #region WarehouseItem To Transfer

                                    var WarehouseItemToTransfer = _WarehouseItem
                                        .Where(a =>
                                            a.Cat_ArticleId_FK == ArticleId
                                            && a.WHS_WarehouseId_FK == MT.WHS_End_WarehouseId_FK
                                        )
                                        .FirstOrDefault();
                                    if (WarehouseItemToTransfer == null)
                                    {
                                        WarehouseItemToTransfer = WarehouseItem
                                        .Where(a =>
                                            a.Cat_ArticleId_FK == ArticleId
                                            && a.WHS_WarehouseId_FK == MT.WHS_End_WarehouseId_FK
                                        )
                                        .FirstOrDefault();
                                        if (WarehouseItemToTransfer == null)
                                        {
                                            WarehouseItem WIT = new WarehouseItem();
                                            WIT.Cat_ArticleId_FK = ArticleId;
                                            WIT.WHS_WarehouseId_FK = MT.WHS_End_WarehouseId_FK;
                                            WIT.Quantity = 0;
                                            WIT.Active = true;
                                            WIT.Created_Date = DateTime.Now;
                                            WIT.Created_User = CurrentUserId;
                                            WarehouseItemToTransfer = WIT;
                                        }
                                    }
                                    if (!WarehouseItem.Any(a => a.Cat_ArticleId_FK == WarehouseItemToTransfer.Cat_ArticleId_FK))
                                        WarehouseItem.Add(WarehouseItemToTransfer);


                                    decimal AverageCost = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.AverageCost;//MTItems.FirstOrDefault().Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.AverageCost;//LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                    decimal WarehouseItemCurrentQuantity = WarehouseItemToTransfer.Quantity;// LotAdjust.Warehouse_Lot.WarehouseItem.Quantity;//LotItem.Warehouse_Lot.WarehouseItem.Quantity;
                                    decimal CurrentQuantity = 0;
                                    Warehouse_LotItem Warehouse_LotItemTM_Final = null;
                                    decimal NewQuantity = WarehouseItemToTransfer.Quantity + Quantity;
                                    WarehouseItemToTransfer.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                    #endregion

                                    #region Warehouse_Lot To Transfer
                                    var Extra = WarehouseItem.Sum(s => s.Warehouse_Lot.Where(w => w.Id == 0).Sum(sl => sl.Warehouse_LotItem.Count()));
                                    int FolioLotItem = NextFolio_In + Extra;

                                    Warehouse_Lot NewWarehouseLot = new Warehouse_Lot();
                                    if (!LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.Lot && !LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.Serialized)
                                    {
                                        #region Only Inventory

                                        if (WarehouseItemToTransfer.Warehouse_Lot != null && WarehouseItemToTransfer.Warehouse_Lot.Count > 0)
                                        {
                                            NewWarehouseLot = WarehouseItemToTransfer.Warehouse_Lot.FirstOrDefault();
                                            Warehouse_LotItemTM_Final = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();

                                            if (NewWarehouseLot != null && NewWarehouseLot.Warehouse_LotItem != null)
                                            {
                                                var NewLotItem = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();

                                                CurrentQuantity = NewLotItem.CurrentQuantity;

                                                NewLotItem.Warehouse_Lot.UnitCost = NewWarehouseLot.UnitCost;
                                                NewLotItem.Quantity += Quantity;
                                                NewLotItem.CurrentQuantity += Quantity;

                                                LotItemId = NewLotItem.Id;
                                            }
                                            else
                                                WithError = true;
                                        }
                                        else
                                        {
                                            NewWarehouseLot = new Warehouse_Lot();
                                            NewWarehouseLot.AddWarehouseLot(LotItemOriginal, WarehouseItemToTransfer.Id, LotItemOriginal.Warehouse_Lot.Lot, FolioLotItem, LotItemOriginal.Id, Quantity, NewShelf, CurrentUserId);

                                            foreach (var wi in NewWarehouseLot.Warehouse_LotItem)
                                            {
                                                wi.Quantity = 0;
                                            }
                                            _Warehouse_LotRepository.Add(NewWarehouseLot);
                                            Warehouse_LotItemTM_Final = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                            LotItemId = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Id;
                                        }

                                        #endregion
                                    }
                                    else
                                    {
                                        #region Lot and Lot-Serial 
                                        NewWarehouseLot = new Warehouse_Lot();
                                        NewWarehouseLot.AddWarehouseLot(LotItemOriginal, WarehouseItemToTransfer.Id, LotItemOriginal.Warehouse_Lot.Lot, FolioLotItem, LotItemOriginal.Id, Quantity, NewShelf, CurrentUserId);

                                        LotItemId = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Id;
                                        Warehouse_LotItemTM_Final = NewWarehouseLot.Warehouse_LotItem.FirstOrDefault();
                                        #endregion
                                    }

                                    #endregion

                                    #region Historical

                                    Warehouse_Historical Historical = new Warehouse_Historical();
                                    Historical.AddWarehouseHistorical(Warehouse_LotItemTM_Final, 17, MT.Id, totalInv, CurrentMovement, true, CurrentUserId, MT.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                    NewWarehouseLot.Warehouse_LotItem.FirstOrDefault().Warehouse_Historical.Add(Historical);

                                    #endregion
                                    if (NewWarehouseLot.Id == 0)
                                        WarehouseItemToTransfer.Warehouse_Lot.Add(NewWarehouseLot);

                                    #endregion

                                    #region Warehouse Original

                                    var Reserved = LotItemOriginal.Warehouse_Reserved;
                                    Reserved.UpdateWarehouseReserved(LotItemOriginal.Id, Quantity, Reserved.Quantity, 17, MT.Id, CurrentUserId, false, false, MT.Folio);

                                    if (item.Quantity != item.ToReceive)
                                        WithDifference = true;
                                    MTItem.ToReceiveMassTransferItem(item, LotItemId, CurrentUserId);
                                }
                                #endregion
                            }
                        }

                        //MT.ToReceiveMassTransfer(WithDifference, CurrentUserId);

                        if (!WithError)
                        {
                            #region Update Mass Transfer
                            MT.ReceivedMassTransfer(WithDifference, CurrentUserId);
                            #endregion

                            if (WarehouseItem.Any(w => w.Id == 0))
                                _WarehouseItemRepository.AddRange(WarehouseItem.Where(w => w.Id == 0));

                            _unitOfWork.Commit();

                            #region Policy
                            int ERPOperation = 311;
                            _IPolicyService.CreatePolicy(ERPOperation, MT.Id, CurrentCompanyId);
                            #endregion

                            scope.Complete();
                            Timers.Stop();
                            return RedirectToAction("Index");
                        }
                        else
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                    }
                }
            }
            catch (Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Action = "Reception";
            ViewBag.Title = Resource.Receive + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;
            Timers.Stop();
            return View("MassTransfer", vm);
        }

        public ActionResult Reconcile(int Id)
        {
            MassTransferVM vm = new MassTransferVM();
            try
            {
                var MT = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (MT == null || MT.Sys_MassTransferStatusId_FK != 3)
                    return RedirectToAction("Index");

                vm = new MassTransferVM(MT, true);
                ViewBag.Type = vm.TypeMassTransferId;
                ViewBag.TypeName = vm.TypeMassTransferName;
            }
            catch { }

            ViewBag.Reason = _IComboBox.GetReason(CurrentCompanyId, 2, true);

            ViewBag.Action = "Reconcile";
            ViewBag.Title = Resource.Reconcile + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;

            return View("MassTransfer", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reconcile(MassTransferVM vm)
        {
            try
            {
                ViewBag.Type = vm.TypeMassTransferId;
                ViewBag.TypeName = vm.TypeMassTransferName;
                var MT = _MassTransferRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (MT == null || MT.Sys_MassTransferStatusId_FK != 3)
                    return RedirectToAction("Index");

                if (vm.Item != null)
                {
                    foreach (var item in vm.Item)
                    {
                        List<Ids_OP> Ids_OP = JsonConvert.DeserializeObject<List<Ids_OP>>(item.Ids_OP);
                        item.LST_Ids_OPs = Ids_OP;
                    }
                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        foreach (var item in vm.Item)
                        {
                            MassTransferAdjustment newMassTransferAdjustment = new MassTransferAdjustment();
                            newMassTransferAdjustment.ReconcileMassTransfer(item, CurrentUserId);
                            _MassTransferAdjustmentRepository.Add(newMassTransferAdjustment);

                            var MTItems = MT.MassTransferItem.Where(a => item.LST_Ids_OPs.Select(b => b.Id_Item).Contains(a.Id)).ToList();

                            decimal Movement = item.Difference.Value;
                            decimal RemainingMovement = 0;

                            if (Movement > 0)
                            {
                                foreach (var Item_Lot in item.LST_Ids_OPs)
                                {
                                    var LotItemOriginal = _Warehouse_LotItemRepository.FindBy(a => a.Id == Item_Lot.LotItemId).FirstOrDefault(); //item.LotItemId).FirstOrDefault();

                                    var MTItem = MT.MassTransferItem.Where(a => a.Id == Item_Lot.Id_Item).FirstOrDefault();
                                    #region Definiendo los restantes a los lotes
                                    decimal CurrentMovement = 0;
                                    // int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);

                                    if (RemainingMovement > 0)
                                    {
                                        Movement = RemainingMovement;
                                        RemainingMovement = 0;
                                    }

                                    decimal RestanteTentativo = (Movement - MTItem.Difference);

                                    if (RestanteTentativo <= 0)
                                    {
                                        CurrentMovement = Movement;
                                        RemainingMovement = 0;
                                    }
                                    else
                                    {
                                        CurrentMovement = Movement - RestanteTentativo;
                                        RemainingMovement = RestanteTentativo;
                                    }
                                    if (CurrentMovement == 0)
                                    {
                                        CurrentMovement = Movement;
                                        RemainingMovement = 0;
                                    }

                                    #endregion

                                    #region Reserved

                                    var Reserved = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotItemOriginal.Id);
                                    Reserved.UpdateWarehouseReserved(LotItemOriginal.Id, item.Difference.Value, Reserved.Quantity, 17, MT.Id, CurrentUserId, false, false, MT.Folio);

                                    #endregion

                                    #region Return Difference to Original

                                    decimal NewValue = LotItemOriginal.CurrentQuantity + CurrentMovement;//item.Difference.Value;
                                    decimal NewQuantity = LotItemOriginal.Warehouse_Lot.WarehouseItem.Quantity + CurrentMovement;//item.Difference.Value;

                                    #region Historical

                                    decimal AverageCost = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                    decimal CurrentQuantity = LotItemOriginal.CurrentQuantity;
                                    decimal WarehouseItemCurrentQuantity = LotItemOriginal.Warehouse_Lot.WarehouseItem.Quantity;

                                    Warehouse_Historical Historical = new Warehouse_Historical();
                                    //Historical.AddWarehouseHistorical(LotItemOriginal, 17, MT.Id, CurrentQuantity, item.Difference.Value, true, CurrentUserId, MT.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                    Historical.AddWarehouseHistorical(LotItemOriginal, 17, MT.Id, CurrentQuantity, CurrentMovement, true, CurrentUserId, MT.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                    _Warehouse_HistoricalRepository.Add(Historical);

                                    #endregion

                                    #region Update LotItem and WarehouseItem

                                    //LotItem
                                    LotItemOriginal.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                    //WarehouseItem
                                    LotItemOriginal.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                                    #endregion

                                    _unitOfWork.Commit();

                                    #endregion

                                    if (item.Action == false)
                                    {
                                        NewValue = LotItemOriginal.CurrentQuantity - CurrentMovement;//item.Difference.Value;
                                        NewQuantity = LotItemOriginal.Warehouse_Lot.WarehouseItem.Quantity - CurrentMovement;// item.Difference.Value;

                                        #region Adjust

                                        int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                        decimal New = LotItemOriginal.CurrentQuantity - CurrentMovement;//item.Difference.Value;

                                        Adjust NewAdjust = new Adjust();
                                        NewAdjust.AddAdjust(Folio, LotItemOriginal, true, AverageCost, New, CurrentCompanyId, CurrentUserId);
                                        _AdjustRepository.Add(NewAdjust);

                                        _unitOfWork.Commit();

                                        #endregion

                                        #region Historical

                                        CurrentQuantity = LotItemOriginal.CurrentQuantity;
                                        WarehouseItemCurrentQuantity = LotItemOriginal.Warehouse_Lot.WarehouseItem.Quantity;

                                        Warehouse_Historical HistoricalAjust = new Warehouse_Historical();
                                        //HistoricalAjust.AddWarehouseHistorical(LotItemOriginal, 4, NewAdjust.Id, CurrentQuantity, item.Difference.Value, false, CurrentUserId, NewAdjust.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                        HistoricalAjust.AddWarehouseHistorical(LotItemOriginal, 4, NewAdjust.Id, CurrentQuantity, CurrentMovement, false, CurrentUserId, NewAdjust.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                        _Warehouse_HistoricalRepository.Add(HistoricalAjust);

                                        #endregion

                                        #region Update LotItem and WarehouseItem

                                        //LotItem
                                        LotItemOriginal.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                        //WarehouseItem
                                        LotItemOriginal.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                                        #endregion

                                        #region Policy

                                        bool Indirect = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                                        if (!Indirect)
                                        {
                                            int ERPOperation = 320;
                                            _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId, 2);
                                        }
                                        #endregion
                                    }

                                    MT.ReconcileMassTransfer(CurrentUserId);

                                    _unitOfWork.Commit();

                                }
                            }
                            else
                            {
                                decimal CurrentMovement = Movement * -1;
                                foreach (var Item_Lot in item.LST_Ids_OPs)
                                {
                                    var End = _MassTransferItemRepository.GetSingle(s => s.Id == Item_Lot.Id_Item);
                                    var LotItemOriginal = _Warehouse_LotItemRepository.FindBy(a => a.Id == End.WHS_End_WarehouseLotItemId_FK).FirstOrDefault(); //item.LotItemId).FirstOrDefault();


                                    if (item.Action == false)
                                    {
                                        decimal NewValue = LotItemOriginal.CurrentQuantity + CurrentMovement;//item.Difference.Value;
                                        decimal NewQuantity = LotItemOriginal.Warehouse_Lot.WarehouseItem.Quantity + CurrentMovement;// item.Difference.Value; 
                                        decimal AverageCost = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                        decimal CurrentQuantity = LotItemOriginal.CurrentQuantity;
                                        decimal WarehouseItemCurrentQuantity = LotItemOriginal.Warehouse_Lot.WarehouseItem.Quantity;
                                        #region Adjust

                                        int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                        decimal New = LotItemOriginal.CurrentQuantity + CurrentMovement;//item.Difference.Value;

                                        Adjust NewAdjust = new Adjust();
                                        NewAdjust.AddAdjust(Folio, LotItemOriginal, true, AverageCost, New, CurrentCompanyId, CurrentUserId);
                                        _AdjustRepository.Add(NewAdjust);

                                        _unitOfWork.Commit();

                                        #endregion

                                        #region Historical

                                        CurrentQuantity = LotItemOriginal.CurrentQuantity;
                                        WarehouseItemCurrentQuantity = LotItemOriginal.Warehouse_Lot.WarehouseItem.Quantity;

                                        Warehouse_Historical HistoricalAjust = new Warehouse_Historical();
                                        HistoricalAjust.AddWarehouseHistorical(LotItemOriginal, 4, NewAdjust.Id, CurrentQuantity, CurrentMovement, true, CurrentUserId, NewAdjust.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                        _Warehouse_HistoricalRepository.Add(HistoricalAjust);

                                        #endregion

                                        #region Update LotItem and WarehouseItem

                                        LotItemOriginal.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                        LotItemOriginal.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                                        #endregion

                                        #region Policy

                                        bool Indirect = LotItemOriginal.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                                        if (!Indirect)
                                        {
                                            int ERPOperation = 320;
                                            _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId, 2);
                                        }
                                        #endregion

                                    }

                                    MT.ReconcileMassTransfer(CurrentUserId);

                                    _unitOfWork.Commit();

                                }

                            }
                        }

                        scope.Complete();

                        return RedirectToAction("Index");
                    }
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Reason = _IComboBox.GetReason(CurrentCompanyId, 2, true);

            ViewBag.Action = "Reconcile";
            ViewBag.Title = Resource.Reconcile + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;

            return View("MassTransfer", vm);
        }

        public ActionResult Detail(int Id)
        {
            MassTransferVM vm = new MassTransferVM();
            try
            {
                var MT = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (MT == null)
                    return RedirectToAction("Index");

                vm = new MassTransferVM(MT);
                ViewBag.Type = vm.TypeMassTransferId;
                ViewBag.TypeName = vm.TypeMassTransferName;
            }
            catch { }

            //ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.Action = "Detail";
            ViewBag.Title = Resource.Detail + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;

            return View("MassTransfer", vm);
        }

        public ActionResult Retag(int Id)
        {
            MassTransferVM vm = new MassTransferVM();
            try
            {
                var MT = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (MT == null)
                    return RedirectToAction("Index");

                vm = new MassTransferVM(MT);
            }
            catch { }

            //ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            ViewBag.Action = "Retag";
            ViewBag.Title = Resource.Retag + " " + Resource.Transfer + " | " + ViewBag.TypeName + " " + Resource.Folio + ": " + vm.Folio;

            return View("MassTransfer", vm);
        }

        public ActionResult Pdf(int Id)
        {
            MassTransferVM vm = new MassTransferVM();
            var ComoanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            int POSType = ComoanySystemAlteration.POSType;
            try
            {
                var MT = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (MT == null)
                    return RedirectToAction("Index");

                vm = new MassTransferVM(MT);
                vm.POSType = POSType;
                foreach (var itemSol in vm.ItemSol)
                {
                    var ListLot = StockSurtido(vm.Warehouse_Start_Id.Value, itemSol.Cat_ArticleId_FK);
                    itemSol.Stock = ListLot.Sum(s => s.Quantity);
                }
            }
            catch { }

            var builder = new PDFResult(this, "Pdf", vm, false, "");
            return builder.GetPdf();

            //return View(vm);
        }

        public ActionResult GetExcelMassTransfer(DateTime DateStart, DateTime DateEnd, int? Warehouse_Start, int? Warehouse_End, int? Folio, int? Status, int? Type)
        {

            ICollection<MassTransferVM> Result = new List<MassTransferVM>();
            try
            {
                DataTable DT = new DataTable();

                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Complete, typeof(string));
                DT.Columns.Add(Resource.Type, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Warehouse, Resource.Origin), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Warehouse, Resource.Destiny), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Create, Resource.User), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Create, Resource.Date), typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Sending, Resource.User), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Sending, Resource.Date), typeof(DateTime));
                DT.Columns.Add(Resource.Carrier, typeof(string));
                DT.Columns.Add(Resource.TrackingNumber, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Received, Resource.User), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Received, Resource.Date), typeof(DateTime));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Reconcile, Resource.User), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Reconcile, Resource.Date), typeof(DateTime));
                DT.Columns.Add(Resource.Expenses, typeof(string));
                DT.Columns.Add(Resource.TransferInvoice, typeof(string));

                List<int> WarehouseList = _WarehouseRepository.GetAll()
                    .Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId)
                    .Select(s => s.Id)
                    .ToList();

                if (User.IsInRole("POS_Vendedor"))
                {
                    WarehouseList = _WarehouseRepository.GetAll()
                        .Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId)
                        .Select(s => s.Id)
                        .ToList();
                }
                else if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                {
                    WarehouseList = _WarehouseRepository.GetAll()
                        .Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId)
                        .Select(s => s.Id)
                        .ToList();
                }
                foreach (var item in _MassTransferRepository.GetMassTransfers(DateStart, DateEnd, CurrentCompanyId, Folio, Status, Warehouse_Start, Warehouse_End, Type))
                    Result.Add(new MassTransferVM(item, WarehouseList));

                Result = Result.Where(w => WarehouseList.Contains(w.Warehouse_Start_Id.Value) || WarehouseList.Contains(w.Warehouse_End_Id.Value)).ToList();

                foreach (var item in Result)
                {
                    string GetStatusText(int? statusId)
                    {
                        switch (statusId)
                        {
                            case 1: return Resource.Created;
                            case 2: return Resource.MassTransferStatus2;
                            case 3: return Resource.MassTransferStatus3;
                            case 4: return Resource.MassTransferStatus4;
                            case 5: return Resource.Sending;
                            case 6: return item.StatusName;
                            case 7: return item.StatusName;
                            default: return "Desconocido";
                        }


                    }
                    DT.Rows.Add(
                        GetStatusText(item.StatusId),
                        string.Format("{0:p0}", item.Complete),
                        item.TypeMassTransferName,
                        item.Folio,
                        item.Warehouse_Start,
                        item.Warehouse_End,
                        item.Created_User,
                        item.Created_Date,
                        item.Send_User,
                        item.Send_Date,
                        item.Carrier,
                        item.TrackingNumber,
                        item.Received_User,
                        item.Received_Date,
                        item.Adjust_User,
                        item.Adjust_Date,
                        item.TypeExpense,
                        item.Cfdi_InvoiceTransferId
                        );
                }
                string FileName = string.Format("{0}", Resource.MassTransfer);
                var FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));
            }
            catch (Exception e)
            {
                return Content(e.Message);
            }

        }

        public ActionResult Edit(int Id)
        {
            var MassTranferData = _MassTransferRepository.FindBy(a => a.Id == Id &&
                                                                      a.Sys_MassTransferStatusId_FK == 1 &&
                                                                      a.Cat_CompanyId_FK == CurrentCompanyId)
                .AsNoTracking()
                .FirstOrDefault();


            if (MassTranferData == null)
                return RedirectToAction("Index");
            var vm = new MassTransferVM(MassTranferData, null, true);

            ViewBag.Type = vm.TypeMassTransferId;
            ViewBag.TypeName = vm.TypeMassTransferName;


            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}|{2} {3}", Resource.Edit, Resource.Transfer, vm.TypeMassTransferName, vm.Folio);

            return View("MassTransfer", vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(MassTransferVM vm)
        {
            if (!ModelState.IsValid)
                goto _return;
            try
            {

                var MassTranferData = _MassTransferRepository.FindBy(a => a.Id == vm.Id &&
                                                                         a.Sys_MassTransferStatusId_FK == 1 &&
                                                                         a.Cat_CompanyId_FK == CurrentCompanyId)
                                                                .FirstOrDefault();


                if (MassTranferData == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                List<WarehouseLotVM> inventory = new List<WarehouseLotVM>();


                var LotsId = vm.Item.Select(s => Convert.ToInt32(s.LotItemId)).ToList();




                var LotItemsData = _Warehouse_LotItemRepository.FindBy(a => LotsId.Contains(a.Id))
                                                         .Select(s => s.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                                                         .Distinct()
                                                         .ToList();

                inventory = StockSurtidoListArticle(vm.Warehouse_Start_Id.Value, LotItemsData);
                foreach (var item in vm.Item)
                {
                    var List_lots_parse = JsonConvert.DeserializeObject(item.LotItemId);
                    IList objectList = List_lots_parse as IList;
                    //List<int> listLots = new List<int>();
                    item.lst_LotItemId = new List<int>();

                    if (objectList == null)
                        item.lst_LotItemId.Add(int.Parse(List_lots_parse + ""));
                    else
                        for (int i = 0; i < objectList.Count; i++)
                            item.lst_LotItemId.Add(int.Parse(objectList[i].ToString()));


                    var LotData = inventory.Where(a => item.lst_LotItemId.Contains(a.LotItemId));
                    //var LotData = _Warehouse_LotItemRepository.FindBy(a => item.lst_LotItemId.Contains(a.Id) &&
                    //                                                                a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId )
                    //                                                                //a.Finished == false)
                    //                                                    .AsNoTracking()
                    //                                                    .ToList();

                    if (LotData == null)
                    {
                        ModelState.AddModelError("", string.Format("{0} {1}", Resource.Lot, Resource.NotFound));
                        continue;
                    }

                    //var ItemId = LotData.First().Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                    decimal totalInventario = LotData.Sum(a => a.CurrentQuantity);
                        //inventory.Where(w => w.ArticleId == ItemId)
                          //                              .Sum(s => s.CurrentQuantity); 

                    decimal QtyToValidate = item.Quantity??0;

                    if (item.Id != null)
                    {
                       var _MassTransferItem= MassTranferData.MassTransferItem.Where(a => a.Id == item.Id).FirstOrDefault();
                        var CambiosItem = item.Quantity - _MassTransferItem.Quantity;

                        if (CambiosItem == 0)//no tiene actualizacion
                            continue;

                        QtyToValidate -= _MassTransferItem.Quantity;
                    }

                    if (QtyToValidate > totalInventario)
                        ModelState.AddModelError("", string.Format("{0}: {1}", Resource.Error, Resource.Quantity));
                }

                if (!ModelState.IsValid)
                    goto _return;

                using (TransactionScope scope = new TransactionScope())
                {

                    #region MassTransfer 


                    MassTranferData.Modified_Date = DateTime.Now;
                    MassTranferData.Modified_User = CurrentUserId;


                    bool MassTransferSend = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.MassTransferSend;
                    if (MassTransferSend == true)
                        MassTranferData.Sys_MassTransferStatusId_FK = 5;

                    //_MassTransferRepository.Add(NewMassTransfer);
                    //_unitOfWork.Commit();

                    ICollection<MassTransferItem> MassTransferItems = new List<MassTransferItem>();
                    List<Warehouse_LotItem> Warehouse_LotItem = new List<Warehouse_LotItem>();
                    #endregion

                    #region Warehouse
                    List<int> lst_LotItemId = vm.Item.SelectMany(s => s.lst_LotItemId).ToList();
                    Warehouse_LotItem.AddRange(_Warehouse_LotItemRepository.FindBy(a => lst_LotItemId.Contains(a.Id) && !a.Finished && a.CurrentQuantity > 0).ToList());
                    List<Warehouse_Historical> Warehouse_Historical = new List<Warehouse_Historical>();
                    List<Warehouse_Reserved> Warehouse_Reserved = new List<Warehouse_Reserved>();
                    foreach (var item in vm.Item)
                    {
                        decimal Movement = item.Quantity.Value;
                        if (item.Id != null)
                        {
                            var ItemData = MassTranferData.MassTransferItem.Where(a => a.Id == item.Id).FirstOrDefault();

                            var CambiosItem = item.Quantity - ItemData.Quantity;

                            if (CambiosItem == 0)//no tiene actualizacion
                                continue;

                            if (CambiosItem >= 1)
                                Movement = CambiosItem ?? 0;
                            else
                            {
                                //hay q eliminar 
                                continue;
                            }



                        }



                        decimal RemainingMovement = 0;

                        var LotItemOriginals = Warehouse_LotItem.Where(a => (item.lst_LotItemId.Contains(a.Id)) &&
                                                                            !a.Finished &&
                                                                            a.CurrentQuantity > 0)
                                                                .ToList();


                        foreach (var LotAdjust in LotItemOriginals)
                        {
                            if (!(RemainingMovement > 0 || Movement > 0))
                                break;

                            int ArticleId = LotAdjust.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;
                            decimal totalInv = 1;
                            if (LotAdjust.Warehouse_Lot.WarehouseItem.Article != null)
                            {
                                if (!LotAdjust.Warehouse_Lot.WarehouseItem.Article.Serialized)
                                {
                                    totalInv = inventory.Where(w => w.ArticleId == ArticleId).Sum(s => s.CurrentQuantity);
                                }
                            }
                            else
                                totalInv = inventory.Where(w => w.ArticleId == ArticleId).Sum(s => s.CurrentQuantity);



                            #region Definiendo los restantes a los lotes
                            decimal CurrentMovement = Movement;
                            decimal AverageCostLot = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                            #endregion

                            decimal NewValue = LotAdjust.CurrentQuantity - CurrentMovement;// LotItem.CurrentQuantity - item.Quantity.Value;
                            decimal NewQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity - CurrentMovement; //LotItem.Warehouse_Lot.WarehouseItem.Quantity - item.Quantity.Value;

                            #region Historical

                            decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;//LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                            decimal CurrentQuantity = LotAdjust.CurrentQuantity;// LotItem.CurrentQuantity;
                            decimal WarehouseItemCurrentQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity;//LotItem.Warehouse_Lot.WarehouseItem.Quantity;

                            Warehouse_Historical Historical = new Warehouse_Historical();
                            Historical.AddWarehouseHistorical(LotAdjust, 17, MassTranferData.Id, totalInv, CurrentMovement, false, CurrentUserId, MassTranferData.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                            //_Warehouse_HistoricalRepository.Add(Historical);
                            Warehouse_Historical.Add(Historical);

                            #endregion

                            #region Reserved

                            var Reserved = LotAdjust.Warehouse_Reserved; //_Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotAdjust.Id);
                            if (Reserved == null)
                            {
                                Reserved = new Warehouse_Reserved();
                                Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity.Value, 0, 17, MassTranferData.Id, CurrentUserId, true, true, MassTranferData.Folio);
                                Warehouse_Reserved.Add(Reserved);
                            }
                            else
                                Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity.Value, Reserved.Quantity, 17, MassTranferData.Id, CurrentUserId, false, true, MassTranferData.Folio);

                            #endregion

                            #region Update LotItem and WarehouseItem
                            LotAdjust.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                            LotAdjust.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                            #endregion

                            if (MassTranferData.MassTransferItem.Any(a=>a.WHS_Start_WarehouseLotItemId_FK== LotAdjust.Id))
                            {
                               var MassTransferitem_Data= MassTranferData.MassTransferItem.Where(a => a.WHS_Start_WarehouseLotItemId_FK == LotAdjust.Id).FirstOrDefault();

                                MassTransferitem_Data.Quantity += CurrentMovement;
                                MassTransferitem_Data.Modified_Date = DateTime.Now;
                                MassTransferitem_Data.Modified_User = CurrentUserId;
                            }
                            else
                            {
                                MassTransferItems.Add(new MassTransferItem()
                                {
                                    Tran_MassTransferId_FK = MassTranferData.Id,
                                    WHS_Start_WarehouseLotItemId_FK = LotAdjust.Id,
                                    Quantity = CurrentMovement,
                                    RealQuantity = 0,
                                    Difference = 0,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now,
                                    Sys_TypeProductMassTransferId_FK = 1
                                });
                            }
                     



                        }

                        //MassTranferData.MassTransferItem.Add(MassTransferItems);
                    }
                    _MassTransferItemRepository.AddRange(MassTransferItems);
                    _Warehouse_HistoricalRepository.AddRange(Warehouse_Historical);
                    _Warehouse_ReservedRepository.AddRange(Warehouse_Reserved);
                    _MassTransferRepository.Edit(MassTranferData);
                    _unitOfWork.Commit();
                    #endregion

                    scope.Complete();
                    return RedirectToAction("Index");
                }



            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            ViewBag.Type = vm.TypeMassTransferId;
            ViewBag.TypeName = vm.TypeMassTransferName;
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}|{2} {3}", Resource.Edit, Resource.Transfer, vm.TypeMassTransferName, vm.Folio);

            return View("MassTransfer", vm);
        }
        #endregion

        #region Solicitud

        public ActionResult CreateSol(int type)
        {
            ViewBag.Submit = "";
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);

            ViewBag.Type = type;
            ViewBag.TypeName = _TypeMassTransferRepository.GetSingle(s => s.Id == type).Name;
            ViewBag.Action = "CreateSol";
            ViewBag.Title = Resource.New + " " + Resource.Transfer + " | " + ViewBag.TypeName;

            MassTransferVM vm = new MassTransferVM();

            try
            {
                vm.Item = new List<MassTransferItemVM>();
                int WarehouseId = CurrentUserWarehouseId;
                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                }
                else if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    WarehouseId = Convert.ToInt32(_IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId).FirstOrDefault().Value);
                }

                //List<MassTransferItemResult> sale =  GetItemsReorder(WarehouseId);
                //foreach (var s in sale)
                //{
                //    MassTransferItemVM item = new MassTransferItemVM();
                //    item.TPId = s.TPId;
                //    item.TPName = s.TPName;
                //    item.ArticleFullName = s.Name;
                //    item.Quantity = s.Reorder;
                //    item.MaxArt = s.MaxArt;
                //    item.Reorder = s.Reorder;
                //    item.ItemId = s.ItemId;
                //    item.Existence = s.Existence;
                //    item.Sale = s.Sale; 
                //    vm.Item.Add(item); 
                //    ViewBag.Submit = "Submit";
                //}
            }
            catch
            { }

            return View("CreateSol", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateSol(MassTransferVM vm)
        {
            ViewBag.Submit = "Submit";
            ViewBag.Type = vm.TypeMassTransferId;
            ViewBag.TypeName = vm.TypeMassTransferName;
            try
            {
                if (vm != null)
                {

                    if (vm.Warehouse_Start_Id != null)
                    {
                        if (_WarehouseRepository.GetSingle(a => a.Id == vm.Warehouse_Start_Id).DoingInventory)
                            ModelState.AddModelError("Warehouse_Start_Id", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));
                    }

                    if (vm.Warehouse_Start_Id != null)
                    {
                        if (_WarehouseRepository.GetSingle(a => a.Id == vm.Warehouse_Start_Id).DoingInventory)
                            ModelState.AddModelError("Warehouse_Start_Id", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));
                    }

                    if (vm.Item != null)
                    {
                        foreach (var item in vm.Item)
                        {
                            if (item.Quantity == 0)
                                ModelState.AddModelError("Items", string.Format("{0}: {1}", item.ArticleFullName, Resource.QuantityGreatherThanZero));
                        }
                    }
                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        #region MassTransfer

                        int Folio = _MassTransferRepository.NextFolio(_CompanyRepository, CurrentCompanyId);

                        MassTransfer NewMassTransfer = new MassTransfer();
                        NewMassTransfer.AddMassTransfer(vm, Folio, CurrentCompanyId, CurrentUserId);
                        NewMassTransfer.Sys_MassTransferStatusId_FK = 7;
                        NewMassTransfer.WHS_Start_WarehouseId_FK = vm.Warehouse_End_Id.Value;
                        NewMassTransfer.WHS_End_WarehouseId_FK = vm.Warehouse_Start_Id.Value;
                        _MassTransferRepository.Add(NewMassTransfer);
                        _unitOfWork.Commit();

                        #endregion

                        #region Warehouse

                        foreach (var item in vm.Item)
                        {

                            if (!NewMassTransfer.MassTransferItemSol.Any(a => a.Cat_ArticleId_FK == item.ItemId.Value))
                                NewMassTransfer.MassTransferItemSol.Add(new MassTransferItemSol()
                                {
                                    Tran_MassTransferId_FK = NewMassTransfer.Id
                                            ,
                                    Cat_ArticleId_FK = item.ItemId.Value
                                            ,
                                    Quantity = item.Quantity.Value
                                            ,
                                    Sys_TypeProductMassTransferId_FK = item.TPId.Value
                                            ,
                                    Created_User = CurrentUserId
                                            ,
                                    Created_Date = DateTime.Now
                                });

                        }


                        _unitOfWork.Commit();
                        #endregion 
                        scope.Complete();
                    }


                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);
            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
            }
            else if (User.IsInRole("POS_Supervisor"))
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
            }
            ViewBag.Action = "CreateSol";
            ViewBag.Title = Resource.New + " " + Resource.Transfer + " | " + ViewBag.TypeName;


            return View("CreateSol", vm);
        }

        public ActionResult Supply(int Id)
        {
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);
            int type = 0;
            MassTransferVM vm = new MassTransferVM();
            try
            {
                var MT = _MassTransferRepository.GetSingle(s => s.Id == Id);
                type = MT.Sys_TypeMassTransferId_FK;
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == MT.WHS_Start_WarehouseId_FK + "");

                vm = new MassTransferVM(MT);
                List<int> ArtID = new List<int>();
                var stok = StockSurtidoListArticleExcel(vm.Warehouse_Start_Id.Value, vm.ItemSol.Select(s => s.Cat_ArticleId_FK).ToList());
                foreach (var itemSol in vm.ItemSol)
                {
                    var ListLot = stok.Where(W => W.ArticleId == itemSol.Cat_ArticleId_FK).Select(item => new MassTransferItemResult
                    {
                        Name = item.ArticleFullName,
                        Existence = item.CurrentQuantity,
                        Id = item.Folio,
                        ItemId = item.ArticleId,
                        Group = item.Group,
                        Series = item.NoSerie,
                        LotFolio = item.Lot,
                        LotItemId = item.LotItemId,
                        SCurrentQuantity = item.CurrentQuantity,
                        Quantity = item.CurrentQuantity
                    });
                    itemSol.Stock = ListLot.Sum(s => s.Quantity);

                    if (itemSol.Stock != 0)
                    {
                        decimal qtys = 0;
                        foreach (var l in ListLot)
                        {
                            if (itemSol.Quantity == qtys)
                                break;
                            MassTransferItemVM item = new MassTransferItemVM(l);
                            item.Quantity = itemSol.Quantity <= itemSol.Stock ? itemSol.Quantity : itemSol.Stock;
                            qtys += item.Quantity.Value;
                            vm.Item.Add(item);
                        }
                    }
                }
            }
            catch
            { }
            ViewBag.Type = type;
            ViewBag.TypeName = _TypeMassTransferRepository.GetSingle(s => s.Id == type).Name;

            vm.TypeMassTransferId = type;
            vm.TypeMassTransferName = ViewBag.TypeName;

            ViewBag.Action = "Supply";
            ViewBag.Title = Resource.New + " " + Resource.Transfer + " | " + ViewBag.TypeName;

            return View("MassTransfer", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Supply(MassTransferVM vm)
        {
            ViewBag.Type = vm.TypeMassTransferId;
            ViewBag.TypeName = vm.TypeMassTransferName;
            try
            {
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == vm.Warehouse_Start_Id + "");

                if (vm != null)
                {

                    if (vm.Warehouse_Start_Id != null)
                    {
                        if (_WarehouseRepository.GetSingle(a => a.Id == vm.Warehouse_Start_Id).DoingInventory)
                            ModelState.AddModelError("Warehouse_Start_Id", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));
                    }

                    if (vm.Warehouse_Start_Id != null)
                    {
                        if (_WarehouseRepository.GetSingle(a => a.Id == vm.Warehouse_Start_Id).DoingInventory)
                            ModelState.AddModelError("Warehouse_Start_Id", string.Format("{0}: {1}", Resource.Error, Resource.WarehouseInventory));
                    }

                    if (vm.Item != null)
                    {
                        int index = 0;
                        foreach (var item in vm.Item)
                        {
                            var List_lots_parse = JsonConvert.DeserializeObject(item.LotItemId);
                            IList objectList = List_lots_parse as IList;
                            item.lst_LotItemId = new List<int>();

                            if (objectList == null)
                                item.lst_LotItemId.Add(int.Parse(List_lots_parse + ""));
                            else
                                for (int i = 0; i < objectList.Count; i++)
                                    item.lst_LotItemId.Add(int.Parse(objectList[i].ToString()));

                            var LotsConsolidated = _Warehouse_LotItemRepository.FindBy(a => item.lst_LotItemId.Contains(a.Id)
                                && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                 a.Finished == false);


                            if (LotsConsolidated.Any(a => a.Consolidated == true))
                                ModelState.AddModelError("Item[" + index + "].Quantity", string.Format("{0}: {1}", Resource.Error, Resource.ErrorPickingConsolidated));

                            decimal totalInventario = LotsConsolidated.Sum(a => a.CurrentQuantity);

                            if (item.Quantity > totalInventario)
                                ModelState.AddModelError("Item[" + index + "].Quantity", string.Format("{0}: {1}", Resource.Error, "No hay suficiente stock en inventario"));

                            index++;
                        }
                    }

                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope())
                    {
                        #region MassTransfer 
                        MassTransfer NewMassTransfer = _MassTransferRepository.GetAll().Where(w => w.Id == vm.Id).FirstOrDefault();
                        ICollection<MassTransferItem> MassTransferItems = new List<MassTransferItem>();
                        #endregion

                        #region Warehouse
                        List<Warehouse_Historical> Warehouse_Historical = new List<Warehouse_Historical>();
                        List<Warehouse_Reserved> Warehouse_Reserved = new List<Warehouse_Reserved>();
                        foreach (var item in vm.Item)
                        {

                            decimal Movement = item.Quantity.Value;
                            decimal RemainingMovement = 0;

                            var LotItemOriginals = _Warehouse_LotItemRepository.FindBy(a => item.lst_LotItemId.Contains(a.Id) && !a.Finished && a.CurrentQuantity > 0);

                            foreach (var LotAdjust in LotItemOriginals)
                            {
                                if (RemainingMovement > 0 || Movement > 0)
                                {
                                    int ArticleId = LotAdjust.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;

                                    #region Definiendo los restantes a los lotes
                                    decimal CurrentMovement = 0;
                                    decimal AverageCostLot = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                    if (RemainingMovement > 0)
                                    {
                                        Movement = RemainingMovement;
                                        RemainingMovement = 0;
                                    }

                                    decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);

                                    if (RestanteTentativo <= 0)
                                    {

                                        CurrentMovement = Movement;
                                        RemainingMovement = 0;
                                    }
                                    else
                                    {
                                        CurrentMovement = Movement - RestanteTentativo;
                                        RemainingMovement = RestanteTentativo;

                                    }

                                    Movement -= CurrentMovement;

                                    #endregion

                                    decimal NewValue = LotAdjust.CurrentQuantity - CurrentMovement;// LotItem.CurrentQuantity - item.Quantity.Value;
                                    decimal NewQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity - CurrentMovement; //LotItem.Warehouse_Lot.WarehouseItem.Quantity - item.Quantity.Value;

                                    #region Historical

                                    decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;//LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                                    decimal CurrentQuantity = LotAdjust.CurrentQuantity;// LotItem.CurrentQuantity;
                                    decimal WarehouseItemCurrentQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity;//LotItem.Warehouse_Lot.WarehouseItem.Quantity;

                                    Warehouse_Historical Historical = new Warehouse_Historical();
                                    Historical.AddWarehouseHistorical(LotAdjust, 17, NewMassTransfer.Id, CurrentQuantity, CurrentMovement, false, CurrentUserId, NewMassTransfer.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                                    Warehouse_Historical.Add(Historical);
                                    //_Warehouse_HistoricalRepository.Add(Historical);

                                    #endregion

                                    #region Reserved

                                    var Reserved = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotAdjust.Id);
                                    if (Reserved == null)
                                    {
                                        Reserved = new Warehouse_Reserved();
                                        Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity.Value, 0, 17, NewMassTransfer.Id, CurrentUserId, true, true, NewMassTransfer.Folio);
                                        Warehouse_Reserved.Add(Reserved);
                                        //_Warehouse_ReservedRepository.Add(Reserved);
                                    }
                                    else
                                        Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity.Value, Reserved.Quantity, 17, NewMassTransfer.Id, CurrentUserId, false, true, NewMassTransfer.Folio);

                                    #endregion
                                    #region Update LotItem and WarehouseItem 
                                    LotAdjust.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                                    LotAdjust.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                                    #endregion
                                    MassTransferItems.Add(new MassTransferItem()
                                    {
                                        Tran_MassTransferId_FK = NewMassTransfer.Id
                                                ,
                                        WHS_Start_WarehouseLotItemId_FK = LotAdjust.Id//item.LotItemId.Value
                                                ,
                                        Quantity = CurrentMovement//item.Quantity.Value
                                                ,
                                        RealQuantity = 0
                                                ,
                                        Difference = 0
                                                ,
                                        Created_User = CurrentUserId
                                                ,
                                        Created_Date = DateTime.Now
                                        ,
                                        Sys_TypeProductMassTransferId_FK = 1
                                    });

                                }
                            }
                            NewMassTransfer.MassTransferItem = MassTransferItems;
                        }

                        #endregion

                        _Warehouse_ReservedRepository.AddRange(Warehouse_Reserved);
                        _Warehouse_HistoricalRepository.AddRange(Warehouse_Historical);
                        NewMassTransfer.Modified_Date = DateTime.Now;
                        NewMassTransfer.Modified_User = CurrentUserId;
                        NewMassTransfer.Sys_MassTransferStatusId_FK = 1;
                        _MassTransferRepository.Edit(NewMassTransfer);
                        _unitOfWork.Commit();
                        scope.Complete();
                    }

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true);

            ViewBag.Action = "Supply";
            ViewBag.Title = Resource.New + " " + Resource.Transfer + " | " + ViewBag.TypeName;

            return View("MassTransfer", vm);
        }
        #endregion

        #region Report

        public ActionResult ReportMassTransfer()
        {

            ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.ProviderTransit = _IComboBox.GetProviderCarrier(CurrentCompanyId, true, true);
            ViewBag.Type = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Status = CbmStatus;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Group2 = null;
            ViewBag.Group3 = null;
            ICollection<MassTransferReportItemVM> Result = new List<MassTransferReportItemVM>();
            try
            {
                ViewBag.POS_Admin = User.IsInRole("POS_Admin");
                ViewBag.POS_Auditor = User.IsInRole("POS_Auditor");
                ViewBag.POS_Mermas = User.IsInRole("POS_Mermas");
                List<int> WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3" && w.Value != "4");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId).Select(s => s.Id).ToList();
                }
                else if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                {
                    if (User.IsInRole("POS_Supervisor"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3");
                    if (User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "2" && w.Value != "4");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId).Select(s => s.Id).ToList();
                }

            }
            catch { }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportMassTransfer(DateTime DateStart, DateTime DateEnd, int? Warehouse_Start, int? Warehouse_End, int? Folio, int? Status, int? Article, int? GroupId, int? SubGroupId, int? Group3Id)
        {
            ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, null);
            ViewBag.ProviderTransit = _IComboBox.GetProviderCarrier(CurrentCompanyId, true, true);
            ViewBag.Type = _IComboBox.GetTypeMassTransfer(true);
            ViewBag.Status = CbmStatus;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Group2 = SubGroupId;
            ViewBag.Group3 = Group3Id;

            ICollection<MassTransferReportItemVM> Result = new List<MassTransferReportItemVM>();
            try
            {
                List<int> WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();

                ViewBag.POS_Admin = User.IsInRole("POS_Admin");
                ViewBag.POS_Auditor = User.IsInRole("POS_Auditor");
                ViewBag.POS_Mermas = User.IsInRole("POS_Mermas");

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3" && w.Value != "4");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId).Select(s => s.Id).ToList();
                }
                else if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                {
                    if (User.IsInRole("POS_Supervisor"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3");
                    if (User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "2" && w.Value != "4");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId).Select(s => s.Id).ToList();
                }

                foreach (var item in _MassTransferItemRepository.GetAll().Where(w =>
                    (Status == null || w.MassTransfer.Sys_MassTransferStatusId_FK == Status)
                    && (Folio == null || w.MassTransfer.Folio == Folio)
                    && (Warehouse_Start == null || w.MassTransfer.WHS_Start_WarehouseId_FK == Warehouse_Start)
                    && (Warehouse_End == null || w.MassTransfer.WHS_End_WarehouseId_FK == Warehouse_End)
                    && (w.MassTransfer.Created_Date >= DateStart && w.MassTransfer.Created_Date <= DateEnd)
                    && (Article == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article)
                    && (GroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (SubGroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (Group3Id == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && w.MassTransfer.Cat_CompanyId_FK == CurrentCompanyId
                    && (WarehouseList.Contains(w.MassTransfer.WHS_Start_WarehouseId_FK) || WarehouseList.Contains(w.MassTransfer.WHS_End_WarehouseId_FK))
                    ))
                    Result.Add(new MassTransferReportItemVM(item, WarehouseList));
            }
            catch (Exception e)
            { }


            return View(Result);
        }


        public ActionResult GetDataReportMassTransfer(DateTime DateStart, DateTime DateEnd, int? Warehouse_Start, int? Warehouse_End, int? Folio, int? Status, int? Article, int? GroupId, int? SubGroupId, int? Group3Id, int? Type
            , int? offset, int? limit
            )
        {
            ICollection<MassTransferReportItemVM> Result = new List<MassTransferReportItemVM>();
            offset = offset == null || limit == null || offset == 0 ? 0 : offset - limit;
            limit = limit == null ? 100 : limit;
            TotalInventoryVM total = new TotalInventoryVM();

            List<int> WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();

            ViewBag.POS_Admin = User.IsInRole("POS_Admin");
            ViewBag.POS_Auditor = User.IsInRole("POS_Auditor");
            ViewBag.POS_Mermas = User.IsInRole("POS_Mermas");

            if (User.IsInRole("POS_Vendedor"))
            {
                ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3" && w.Value != "4");
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId).Select(s => s.Id).ToList();
            }
            else if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
            {
                if (User.IsInRole("POS_Supervisor"))
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3");
                if (User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "2" && w.Value != "4");
                ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId).Select(s => s.Id).ToList();
            }
            try
            {

                _MassTransferItemRepository.GetAll().Where(w =>
                    (Status == null || w.MassTransfer.Sys_MassTransferStatusId_FK == Status)
                    && (Folio == null || w.MassTransfer.Folio == Folio)
                    && (Warehouse_Start == null || w.MassTransfer.WHS_Start_WarehouseId_FK == Warehouse_Start)
                    && (Warehouse_End == null || w.MassTransfer.WHS_End_WarehouseId_FK == Warehouse_End)
                    && (Type == null || w.MassTransfer.Sys_TypeMassTransferId_FK == Type)
                    && (w.MassTransfer.Created_Date >= DateStart && w.MassTransfer.Created_Date <= DateEnd)
                    && (Article == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article)
                    && (GroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (SubGroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (Group3Id == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && w.MassTransfer.Cat_CompanyId_FK == CurrentCompanyId
                    && (WarehouseList.Contains(w.MassTransfer.WHS_Start_WarehouseId_FK) || WarehouseList.Contains(w.MassTransfer.WHS_End_WarehouseId_FK))
                   ).OrderByDescending(o => o.MassTransfer.Created_Date).Skip(offset.Value).Take(limit.Value).ToList().ForEach(s =>
                   Result.Add(new MassTransferReportItemVM(s, WarehouseList))
                   );

                total.totalCount = _MassTransferItemRepository.GetAll().Where(w =>
                     (Status == null || w.MassTransfer.Sys_MassTransferStatusId_FK == Status)
                     && (Folio == null || w.MassTransfer.Folio == Folio)
                     && (Warehouse_Start == null || w.MassTransfer.WHS_Start_WarehouseId_FK == Warehouse_Start)
                     && (Warehouse_End == null || w.MassTransfer.WHS_End_WarehouseId_FK == Warehouse_End)
                     && (Type == null || w.MassTransfer.Sys_TypeMassTransferId_FK == Type)
                     && (w.MassTransfer.Created_Date >= DateStart && w.MassTransfer.Created_Date <= DateEnd)
                     && (Article == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article)
                     && (GroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == GroupId)
                     && (SubGroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroupId)
                     && (Group3Id == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                     && w.MassTransfer.Cat_CompanyId_FK == CurrentCompanyId
                     && (WarehouseList.Contains(w.MassTransfer.WHS_Start_WarehouseId_FK) || WarehouseList.Contains(w.MassTransfer.WHS_End_WarehouseId_FK))
                    ).Count();

                if (offset > total.totalCount)
                    offset = 0;

            }
            catch (Exception e)
            { }

            return Json(new { total = total.totalCount, totalNotFiltered = total, rows = Result, Result = total });
        }

        public ActionResult GetExcelMassTransferItem(DateTime DateStart, DateTime DateEnd, int? Warehouse_Start, int? Warehouse_End, int? Folio, int? Status, int? Article, int? GroupId, int? SubGroupId, int? Group3Id, int? Type)
        {
            try
            {
                ICollection<MassTransferReportItemVM> Result = new List<MassTransferReportItemVM>();
                List<int> WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();

                ViewBag.POS_Admin = User.IsInRole("POS_Admin");
                ViewBag.POS_Auditor = User.IsInRole("POS_Auditor");
                ViewBag.POS_Mermas = User.IsInRole("POS_Mermas");

                if (User.IsInRole("POS_Vendedor"))
                {
                    ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3" && w.Value != "4");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true).Where(w => w.Value == "" + CurrentUserWarehouseId);
                    WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Id == CurrentUserWarehouseId).Select(s => s.Id).ToList();
                }
                else if (User.IsInRole("POS_Supervisor") || User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                {
                    if (User.IsInRole("POS_Supervisor"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "3");
                    if (User.IsInRole("Almacen") || User.IsInRole("POS_Almacen"))
                        ViewBag.TypeMassTransfer = _IComboBox.GetTypeMassTransfer(true).Where(w => w.Value != "1" && w.Value != "2" && w.Value != "4");
                    ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true, true, CurrentUserPlazaId);
                    WarehouseList = _WarehouseRepository.GetAll().Where(w => w.Active == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.Cat_PlazaId_FK == CurrentUserPlazaId).Select(s => s.Id).ToList();
                }

                foreach (var item in _MassTransferItemRepository.GetAll().Where(w =>
                    (Status == null || w.MassTransfer.Sys_MassTransferStatusId_FK == Status)
                    && (Folio == null || w.MassTransfer.Folio == Folio)
                    && (Warehouse_Start == null || w.MassTransfer.WHS_Start_WarehouseId_FK == Warehouse_Start)
                    && (Warehouse_End == null || w.MassTransfer.WHS_End_WarehouseId_FK == Warehouse_End)
                     && (Type == null || w.MassTransfer.Sys_TypeMassTransferId_FK == Type)
                    && (w.MassTransfer.Created_Date >= DateStart && w.MassTransfer.Created_Date <= DateEnd)
                    && (Article == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article)
                    && (GroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (SubGroupId == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (Group3Id == null || w.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && w.MassTransfer.Cat_CompanyId_FK == CurrentCompanyId
                    && (WarehouseList.Contains(w.MassTransfer.WHS_Start_WarehouseId_FK) || WarehouseList.Contains(w.MassTransfer.WHS_End_WarehouseId_FK))
                    ))
                    Result.Add(new MassTransferReportItemVM(item, WarehouseList));


                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Type, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(Resource.Warehouse + " " + Resource.Origin + " " + Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Warehouse + " " + Resource.Origin, typeof(string));
                DT.Columns.Add(Resource.Warehouse + " " + Resource.Destiny + " " + Resource.Code, typeof(string));
                DT.Columns.Add(Resource.Warehouse + " " + Resource.Destiny, typeof(string));
                DT.Columns.Add(Resource.Code + Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Article, typeof(string));
                DT.Columns.Add(Resource.Description, typeof(string));
                DT.Columns.Add("Articulo con Descpricion", typeof(string));
                DT.Columns.Add(Resource.Brand, typeof(string));
                DT.Columns.Add(Resource.Division + " " + Resource.Origin, typeof(string));
                DT.Columns.Add(Resource.Zone + " " + Resource.Origin, typeof(string));
                DT.Columns.Add(Resource.Plaza + " " + Resource.Origin, typeof(string));
                DT.Columns.Add(Resource.State + " " + Resource.Origin, typeof(string));
                DT.Columns.Add(Resource.City + " " + Resource.Origin, typeof(string));
                DT.Columns.Add(Resource.Division + " " + Resource.Destiny, typeof(string));
                DT.Columns.Add(Resource.Zone + " " + Resource.Destiny, typeof(string));
                DT.Columns.Add(Resource.Plaza + " " + Resource.Destiny, typeof(string));
                DT.Columns.Add(Resource.State + " " + Resource.Destiny, typeof(string));
                DT.Columns.Add(Resource.City + " " + Resource.Destiny, typeof(string));
                DT.Columns.Add(Resource.Quantity, typeof(string));
                DT.Columns.Add(Resource.ToReceive, typeof(string));
                DT.Columns.Add(Resource.Received, typeof(string));
                DT.Columns.Add(Resource.CreatedBy, typeof(string));
                DT.Columns.Add(Resource.CreatedDate, typeof(string));
                DT.Columns.Add(Resource.Sending + " " + Resource.User, typeof(string));
                DT.Columns.Add(Resource.Sending + " " + Resource.Date, typeof(string));
                DT.Columns.Add(Resource.Carrier, typeof(string));
                DT.Columns.Add(Resource.TrackingNumber, typeof(string));
                DT.Columns.Add(Resource.Received + " " + Resource.User, typeof(string));
                DT.Columns.Add(Resource.Received + " " + Resource.Date, typeof(string));
                DT.Columns.Add(Resource.Reconcile + " " + Resource.User, typeof(string));
                DT.Columns.Add(Resource.Reconcile + " " + Resource.Date, typeof(string));

                foreach (var item in Result)
                {
                    DT.Rows.Add(
                        item.StatusName,
                        item.TypeMassTransferName,
                        item.Folio,
                        item.Warehouse_StartCode,
                        item.Warehouse_StartName,
                        item.Warehouse_EndCode,
                        item.Warehouse_EndName,
                        item.ArticleCode,
                        item.ArticleName,
                        item.ArticleDes,
                       item.ArticleName + " " + item.ArticleDes,
                        item.Brand,
                       item.DivisionStart,
                       item.ZonaStart,
                       item.PlazaStart,
                       item.EstadoStart,
                       item.CiudadStart,
                       item.DivisionEnd,
                       item.ZonaEnd,
                       item.PlazaEnd,
                       item.EstadoEnd,
                       item.CiudadEnd,

                        string.Format("{0:n0}", item.Quantity),
                        string.Format("{0:n0}", item.ToReceive),
                        string.Format("{0:n0}", item.Received),

                        item.Created_User,
                        string.Format("{0:yyyy-MM-dd}", item.Created_Date),
                        item.Send_User,
                        string.Format("{0:yyyy-MM-dd}", item.Send_Date),
                        item.Carrier,
                        item.TrackingNumber,
                        item.Received_User,
                        string.Format("{0:yyyy-MM-dd}", item.Received_Date),
                        item.Adjust_User,
                        string.Format("{0:yyyy-MM-dd}", item.Adjust_Date)
                        );
                }

                string FileName = string.Format("{0}", Resource.MassTransfer);
                byte[] FileBytes = Utilities.DataTableToExcel(DT, FileName, true);

                if (FileBytes == null)
                    return Content("No file name provided");
                else
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

            }
            catch (Exception e)
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult ReportSurtido()
        {
            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.CityId = "";
            ViewBag.PlazaId = "";
            try
            {

            }
            catch { }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportSurtido(
                    DateTime DateStart,
                    DateTime DateEnd,
                    int? TypeWarehouse,
                    int? Zone, int? Division,
                    int? State, int? City,
                    int? Plaza, int? BranchClassification,
                    int? BranchType)
        {

            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration)
                .CompanySystemAlteration.Branch;
            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);

            ViewBag.Zone = _IComboBox.GetZone(CurrentCompanyId, true);
            ViewBag.Division = _IComboBox.GetDivision(CurrentCompanyId, true);
            ViewBag.Plaza = _IComboBox.GetPlaza(CurrentCompanyId, true);
            ViewBag.BranchClassification = _IComboBox.GetBranchClassification(CurrentCompanyId, true);
            ViewBag.BranchType = _IComboBox.GetBranchType(CurrentCompanyId, true);
            ViewBag.State = _IComboBox.GetState(1, true);

            ViewBag.CityId = City;
            ViewBag.PlazaId = Plaza;
            ICollection<WarehouseVM> Result = new List<WarehouseVM>();
            try
            {
                var result = _WarehouseRepository.GetAll()
                .Where(a =>
                    a.Cat_CompanyId_FK == CurrentCompanyId
                        && a.Active == true
                    && (TypeWarehouse == null || a.Sys_TypeWarehouseId_FK == TypeWarehouse)
                    && (Zone == null || a.Cat_ZoneId_FK == Zone)
                    && (Division == null || a.Cat_DivisionId_FK == Division)
                    && (Plaza == null || a.Cat_PlazaId_FK == Plaza)
                    && (State == null || a.City.Cat_StateId_FK == State)
                    && (City == null || a.Cat_CityId_FK == City)
                    && (BranchClassification == null || a.Cat_BranchClassificationId_FK == BranchClassification)
                    && (BranchType == null || a.Cat_BranchTypeId_FK == BranchType)
                    && (a.MassTransfer_End.Any(w => w.Sys_TypeMassTransferId_FK == 1 && w.Created_Date >= DateStart && w.Created_Date <= DateEnd) == false || a.MassTransfer_End.Count() == 0)
                ).ToList();
                foreach (var item in result)
                {
                    Result.Add(new WarehouseVM(item)); ;
                }

            }
            catch { }


            return View(Result);
        }

    

        #endregion

        #region Ajax

        public ActionResult ReleaseReserved(int Id)
        {
            try
            {
                var MT = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (MT.IsInReception == true)
                {
                    MT.IsInReception = false;
                    MT.UserReceptionId_FK = null;
                    _MassTransferRepository.Edit(MT);
                    _unitOfWork.Commit();
                }

                return Json(1);
            }
            catch
            {
            }
            return Json(0);
        }
        public ActionResult GetWarehousesByWarehouse(int Warehouse, int type)
        {
            try
            {
                ICollection<SelectListItem> Warehouses = new List<SelectListItem>();
                var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Warehouse);
                if (_Warehouse == null)
                    return Json(0);

                string BranchType = "";
                bool MPlaza = false;
                switch (type)
                {
                    case 1:// SURTIDO
                        BranchType = "2";
                        break;
                    case 2: // SUCURSAL
                        BranchType = "2";
                        if (User.IsInRole("POS_Vendedor"))
                        {
                            MPlaza = true;
                        }
                        break;
                    case 3:// DISTRIBUCION
                        BranchType = "2";
                        break;
                    case 4:// TRASPASO
                        BranchType = "1";
                        break;
                    case 5:// GARANTIA
                        BranchType = "3";
                        break;
                    case 6:// INDIRECTOS
                        BranchType = "2";
                        break;
                } 
                var TypeProducts = _Warehouse.WarehouseTypeProduct.Select(a => a.Sys_TypeProductId_FK).ToList();
                var _Warehouses = _WarehouseRepository
                    .FindBy(a =>
                        a.WarehouseTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                        && a.Id != _Warehouse.Id
                        && !a.DoingInventory
                        && a.Active == true
                        && a.Cat_CompanyId_FK == CurrentCompanyId
                        && (MPlaza == false || (MPlaza == true && a.Cat_PlazaId_FK == CurrentUserPlazaId))
                    && (a.Inventory.Where(i => i.Sys_InventoryStatusId_FK != 6 && i.Sys_InventoryStatusId_FK != 10 && i.Sys_TypeInventoryId_FK == 4).Count() == 0 || a.Company.CompanySystemAlteration.POSType == 2 || a.BranchType.Code == "1")
                        && (BranchType == "" || a.BranchType.Code == BranchType)
                     );

                if (type == 3)
                {
                    var ASOCIADO = _WarehouseRepository
                .FindBy(a =>
                    a.WarehouseTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                    && a.Id != _Warehouse.Id
                    && !a.DoingInventory
                    && a.Cat_CompanyId_FK == CurrentCompanyId
                    && a.Active == true
                    && (a.Inventory.Where(i => i.Sys_InventoryStatusId_FK != 6 && i.Sys_InventoryStatusId_FK != 10 && i.Sys_TypeInventoryId_FK == 4).Count() == 0 || a.Company.CompanySystemAlteration.POSType == 2 || a.BranchType.Code == "1")
                    && (MPlaza == false || (MPlaza == true && a.Cat_PlazaId_FK == CurrentUserPlazaId))
                    && (a.BranchType.Code == "5" || a.BranchType.Code == "1" || a.BranchType.Code == "3")
                 );
                }
                if (type == 3 || type == 1)
                {
                    _Warehouses = _WarehouseRepository
                           .FindBy(a =>
                               a.WarehouseTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                               && a.Id != _Warehouse.Id
                               && !a.DoingInventory
                               && a.Active == true
                               && a.Cat_CompanyId_FK == CurrentCompanyId
                               && (MPlaza == false || (MPlaza == true && a.Cat_PlazaId_FK == CurrentUserPlazaId))
                              && (BranchType == "" || a.BranchType.Code == BranchType)
                            );

                }

                foreach (var item in _Warehouses)
                    Warehouses.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,
                        Value = item.Id.ToString()
                    });

                if (type == 3)
                {
                    var ASOCIADO = _WarehouseRepository
                .FindBy(a =>
                    a.WarehouseTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                    && a.Id != _Warehouse.Id
                    && !a.DoingInventory
                    && a.Cat_CompanyId_FK == CurrentCompanyId
                    && (a.Inventory.Where(i => i.Sys_InventoryStatusId_FK != 6 && i.Sys_InventoryStatusId_FK != 10 && i.Sys_TypeInventoryId_FK == 4).Count() == 0 || a.Company.CompanySystemAlteration.POSType == 2 || a.BranchType.Code == "1")
                    && a.Active == true
                    && (MPlaza == false || (MPlaza == true && a.Cat_PlazaId_FK == CurrentUserPlazaId))
                    && (a.BranchType.Code == "5")
                 );
                    foreach (var item in ASOCIADO)
                        Warehouses.Add(new SelectListItem()
                        {
                            Text = string.Format("{0} | {1}", item.Code, item.Name)
                            ,
                            Value = item.Id.ToString()
                        });

                }
                List<int> WarehouseL = new List<int>();
                WarehouseL.Add(Warehouse);

                return Json(new { Warehouses = Warehouses, Result = new List<WarehouseLotVM>() });
            }
            catch { return Json(0); }
        }

        public ActionResult GetWarehousesByWarehouseSurtido(int Warehouse, int type)
        {
            try
            {
                ICollection<SelectListItem> Warehouses = new List<SelectListItem>();
                var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Warehouse);
                if (_Warehouse == null)
                    return Json(0);

                string BranchType = "1";
                bool MPlaza = false;

                var TypeProducts = _Warehouse.WarehouseTypeProduct.Select(a => a.Sys_TypeProductId_FK).ToList();
                var _Warehouses = _WarehouseRepository
                    .FindBy(a =>
                        a.WarehouseTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                        && a.Id != _Warehouse.Id
                        && !a.DoingInventory
                        && a.Active == true
                        && a.Cat_CompanyId_FK == CurrentCompanyId
                        && (MPlaza == false || (MPlaza == true && a.Cat_PlazaId_FK == CurrentUserPlazaId))
                        && (BranchType == "" || a.BranchType.Code == BranchType)
                     );

                foreach (var item in _Warehouses)
                    Warehouses.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name)
                        ,
                        Value = item.Id.ToString()
                    });

                List<int> WarehouseL = new List<int>();
                WarehouseL.Add(Warehouse);

                List<MassTransferItemResult> sale = GetItemsReorder(Warehouse);
                List<MassTransferItemVM> Item = new List<MassTransferItemVM>();
                foreach (var s in sale)
                {
                    MassTransferItemVM item = new MassTransferItemVM();
                    item.TPId = s.TPId;
                    item.TPName = s.TPName;
                    item.ArticleFullName = s.Name;
                    item.Quantity = s.Reorder;
                    item.MaxArt = s.MaxArt;
                    item.Reorder = s.Reorder;
                    item.ItemId = s.ItemId;
                    item.Existence = s.Existence;
                    item.Sale = s.Sale;
                    Item.Add(item);
                }

                return Json(new { Warehouses = Warehouses, Result = new List<WarehouseLotVM>(), Item = Item.OrderBy(o => o.ArticleFullName) });
            }
            catch (Exception e) { return Json(0); }
        }
        public ActionResult GetLotItem(int LotItemFolio, int Warehouse_Start, int Warehouse_End)
        {
            try
            {
                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == LotItemFolio, a => a.Warehouse_Lot.WarehouseItem.Article.UnitOfMeasure);
                if (LotItem == null)
                    return Json(2);

                //if (LotItem.CurrentQuantity <= 0)
                //    return Json(3);

                //if (LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK != Warehouse_Start)
                //    return Json(4);

                if (LotItem.Consolidated == true)
                    return Json(10);

                var Childrens = Utilities.GetLotItemChildrens(LotItem, Warehouse_Start);
                var ParentLot = Utilities.GetLotItemParent(LotItem);


                if (Childrens == null || Childrens.Any(a => a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == Warehouse_End))
                    return Json(4);

                decimal CurrentQuantity = Childrens.Sum(a => a.CurrentQuantity);
                if (CurrentQuantity <= 0)
                    return Json(3);

                if (!_WarehouseItemRepository
                    .FindBy(a =>
                        a.WHS_WarehouseId_FK == Warehouse_End
                        && a.Cat_ArticleId_FK == LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK
                        && a.Active
                    )
                    .Any()
                )
                    return Json(7);

                var Article = LotItem.Warehouse_Lot.WarehouseItem.Article.GetFullName_POS;

                return Json(new
                {
                    Article
                    ,
                    LotItemId = Json(Childrens.Select(a => a.Id).ToList())
                    ,
                    LotItem.Warehouse_Lot.Lot
                    ,
                    CurrentQuantity = CurrentQuantity.ToString("n4")
                    ,
                    SCurrentQuantity = CurrentQuantity.ToString("n4")
                    ,
                    Series = ParentLot.ReceptionItem.FirstOrDefault().NoSerialized
                });
            }
            catch { return Json(0); }
        }

        public ActionResult GetItemsByTypesaleBranch(int BranchId, string Search, int MassTransferId)
        {
            string Code = Search.Replace("PLOWS", "");
            Search = Code;
            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            List<int> WarehouseL = new List<int>();
            WarehouseL.Add(BranchId);
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();
            var R = _Warehouse_LotItemRepository.GetWarehouse_LotItemsSearch(CurrentCompanyId, WarehouseL, "", Search).ToList();




            if (_MassTransferRepository.GetAll().Any(a => a.Id == MassTransferId && a.Sys_TypeMassTransferId_FK == 1))
            {
                List<int> Articleid = _MassTransferRepository.GetSingle(a => a.Id == MassTransferId && a.Sys_TypeMassTransferId_FK == 1, i => i.MassTransferItemSol).MassTransferItemSol.Select(s => s.Cat_ArticleId_FK).ToList();
                R = R.Where(w => Articleid.Contains(w.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)).ToList();
            }

            foreach (var item in R.Where(w => w.CurrentQuantity > 0))
            {
                var _Item = new WarehouseLotVM(item, true);

                //if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                //{
                //    var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                //    Item.CurrentQuantity += _Item.CurrentQuantity;
                //    Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                //    Item.Subtotal += _Item.Subtotal;
                //}
                //else
                Result.Add(new WarehouseLotVM(item, true));
            }

            Result.Where(w => w.CurrentQuantity > 0).ToList().ForEach(item => Lst_Items.Add(new MassTransferItemResult
            {
                Name = item.ArticleFullName,
                Existence = item.CurrentQuantity,
                Id = item.Folio,
                ItemId = item.ArticleId,
                Group = item.Group,
                Series = item.NoSerie,
                LotFolio = item.Lot,
                LotItemId = item.LotItemId,
                SCurrentQuantity = item.CurrentQuantity,
                Quantity = item.CurrentQuantity
            }));

            return Json(Lst_Items);

        }

        public ActionResult GetItemsByTypeProduct(int BranchId, int type, string Search, int? CEDIS)
        {
            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            var TP = _TypeProductMassTransferRepository.GetSingle(s => s.Id == type);

            #region GruposValidos
            var Comp = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
            int MassTransferSaleDay = Comp.CompanyConfigPOS.MassTransferSaleDay;
            int MassTransferRepositionDay = Comp.CompanyConfigPOS.MassTransferRepositionDay;

            List<int> GroupID = new List<int>();
            if (Comp.CompanyConfigPOS.MassTransferJsonGroupId != "")
            {
                GroupID = JsonConvert.DeserializeObject<List<int>>(Comp.CompanyConfigPOS.MassTransferJsonGroupId);
            }

            DateTime Start = DateTime.Now.AddDays(MassTransferSaleDay * -1);
            DateTime End = DateTime.Now.AddDays(1);
            #endregion

            switch (type)
            {
                case 2:
                    var Negados = _POSItems_DeniedRepository.GetAll().Where(w => w.Cat_WarehouseId_FK == BranchId
                    && w.Cat_ItemId_FK != null
                    && GroupID.Contains(w.Article.SubGroup.Cat_GroupId_FK)
                    && (w.Created_Date >= Start && w.Created_Date <= End)
                    ).ToList().GroupBy(g => g.Cat_ItemId_FK).Select(s => new
                    {
                        Name = s.Max(m => m.Article.GetFullName_POS),
                        Existence = s.Sum(q => q.Quantity),
                        Id = s.Key,
                        ItemId = s.Key,
                        Group = s.Max(m => m.Article.SubGroup.Group.Name),
                        SCurrentQuantity = s.Sum(q => q.Quantity),
                        Quantity = s.Sum(q => q.Quantity),
                        TPId = TP.Id,
                        TPName = TP.Name
                    }
                    ).Where(w => Search == "" || w.Name.ToUpper().Contains(Search.ToUpper())).Take(200).ToList();

                    Negados.ForEach(item => Lst_Items.Add(new MassTransferItemResult
                    {
                        Name = item.Name,
                        Existence = item.Existence.Value,
                        Id = item.Id.Value,
                        ItemId = item.ItemId.Value,
                        Group = item.Group,
                        Series = "",
                        LotFolio = 0,
                        LotItemId = 0,
                        SCurrentQuantity = item.Quantity.Value,
                        Quantity = item.Quantity.Value,
                        TPId = item.TPId,
                        TPName = item.TPName
                    }));
                    break;
                case 3:
                    var WS = _WarehouseItemRepository.GetAll().Where(s => s.WHS_WarehouseId_FK == BranchId).Select(s => s.Cat_ArticleId_FK).ToList();
                    var Nuevos = _WarehouseItemRepository.GetAll().Where(s => s.WHS_WarehouseId_FK == CEDIS
                      && !WS.Contains(s.Cat_ArticleId_FK)
                      && s.Quantity != 0
                      && GroupID.Contains(s.Article.SubGroup.Cat_GroupId_FK)).ToList().Select(m => new
                      {
                          Name = m.Article.GetFullName_POS,
                          Existence = 0,
                          Id = m.Cat_ArticleId_FK,
                          ItemId = m.Cat_ArticleId_FK,
                          Group = m.Article.SubGroup.Group.Name,
                          SCurrentQuantity = 0,
                          Quantity = 0,
                          TPId = TP.Id,
                          TPName = TP.Name
                      }
                    ).Where(w => Search == "" || w.Name.ToUpper().Contains(Search.ToUpper())).ToList();


                    Nuevos.ForEach(item => Lst_Items.Add(new MassTransferItemResult
                    {
                        Name = item.Name,
                        Existence = item.Existence,
                        Id = item.Id,
                        ItemId = item.ItemId,
                        Group = item.Group,
                        Series = "",
                        LotFolio = 0,
                        LotItemId = 0,
                        SCurrentQuantity = item.Quantity,
                        Quantity = item.Quantity,
                        TPId = item.TPId,
                        TPName = item.TPName
                    }));
                    break;
                case 4:
                    //List<WarehouseLotVM> Reorden = new List<WarehouseLotVM>();
                    //List<int> WahouseL = new List<int>();
                    //WahouseL.Add(BranchId);
                    //var R = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, WahouseL, null, null, null,
                    //null, null, null, null, true, null, null, null, null, null, null, null, null, null, null, null, null, null, null, Search, GroupID).ToList();
                    //foreach (var item in R.Take(200))
                    //{
                    //    var _Item = new WarehouseLotVM(item);

                    //    if (Reorden.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                    //    {
                    //        var Item = Reorden.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                    //        Item.CurrentQuantity += _Item.CurrentQuantity;
                    //        Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                    //        Item.Subtotal += _Item.Subtotal;
                    //    }
                    //    else
                    //        Reorden.Add(new WarehouseLotVM(item));
                    //}

                    //Reorden.ToList().ForEach(item => Lst_Items.Add(new
                    //{
                    //    Name = item.ArticleFullName,
                    //    Existence = item.ArticleMaxRestock,
                    //    Id = item.ArticleId,
                    //    ItemId = item.ArticleId,
                    //    Group = item.Group,
                    //    Series = "",
                    //    LotFolio = "",
                    //    LotItemId = "",
                    //    SCurrentQuantity = item.Quantity,
                    //    Quantity = item.Quantity,
                    //    TPId = TP.Id,
                    //    TPName = TP.Name
                    //}));
                    break;
                case 5:
                    var Sale = _SA_POSItemsRepository.GetAll().Where(w => w.SA_POS.Cat_BranchOfficeId_FK == BranchId
                    && (w.Created_Date >= Start && w.Created_Date <= End)
                    && GroupID.Contains(w.Article.SubGroup.Cat_GroupId_FK)
                    ).ToList().GroupBy(g => g.Cat_ItemId_FK).Select(s => new
                    {
                        Name = s.Max(m => m.Article.GetFullName_POS),
                        Existence = 0,
                        Sale = s.Sum(q => q.Quantity),
                        Id = s.Key,
                        ItemId = s.Key,
                        Group = s.Max(m => m.Article.SubGroup.Group.Name),
                        Promedio = s.Sum(q => q.Quantity) / MassTransferSaleDay,
                        MaxArt = s.Max(m => m.Article.WarehouseItem.Where(w => w.WHS_WarehouseId_FK == BranchId).FirstOrDefault().MaxArticle),
                        TPId = TP.Id,
                        TPName = TP.Name
                    }
                    ).Where(w => Search == "" || w.Name.ToUpper().Contains(Search.ToUpper())).Take(200).ToList();

                    foreach (var item in Sale)
                    {
                        var i = new MassTransferItemResult
                        {
                            Name = item.Name,
                            Existence = StockSurtido(BranchId, item.ItemId).Sum(s => s.Quantity),// item.Existence,
                            Id = item.Id,
                            ItemId = item.ItemId,
                            Group = item.Group,
                            Sale = item.Sale,
                            Series = "",
                            LotFolio = 0,
                            LotItemId = 0,
                            Promedio = item.Promedio,
                            Reorder = Math.Round((item.Promedio == 0 ? 1 : item.Promedio) * MassTransferRepositionDay),
                            MaxArt = item.MaxArt, //Math.Round((item.Promedio == 0 ? 1 : item.Promedio) * MassTransferRepositionDay) * 2,
                            TPId = item.TPId,
                            TPName = item.TPName
                        };
                        i.SCurrentQuantity = i.Existence < i.Reorder ? i.Reorder : 0;

                        if (i.SCurrentQuantity > 0)
                            Lst_Items.Add(i);
                    }

                    break;
                case 6:

                    var Group_SpecialOffer = _Group_SpecialOfferItemsRepository.GetAll()
                        .Where(w => w.Group_SpecialOffer.Cat_CompanyId_FK == CurrentCompanyId
                    && w.Group_SpecialOffer.Active == true
                    && w.Group_SpecialOffer.IsItAGiftGroup == true
                    ).ToList().GroupBy(g => g.Cat_ItemId_FK).Select(s => new
                    {
                        Name = s.Max(m => m.Article.GetFullName_POS),
                        Existence = 0,
                        Sale = 0,
                        Id = s.Key,
                        ItemId = s.Key,
                        Group = s.Max(m => m.Article.SubGroup.Group.Name),
                        TPId = TP.Id,
                        TPName = TP.Name
                    }
                    ).Where(w => Search == "" || w.Name.ToUpper().Contains(Search.ToUpper())).Take(200).ToList();

                    foreach (var item in Group_SpecialOffer)
                    {
                        var i = new MassTransferItemResult
                        {
                            Name = item.Name,
                            Existence = item.Existence,
                            Id = item.Id,
                            ItemId = item.ItemId,
                            Group = item.Group,
                            Sale = item.Sale,
                            Series = "",
                            LotFolio = 0,
                            LotItemId = 0,
                            TPId = item.TPId,
                            TPName = item.TPName
                        };
                        Lst_Items.Add(i);
                    }
                    break;
            }
            return Json(Lst_Items);

        }

        public Warehouse_LotItem GetLotItemParent(Warehouse_LotItem wli)
        {
            if (wli.Warehouse_LotItem_Parent != null)
            {
                var Parent = GetLotItemParent(wli.Warehouse_LotItem_Parent);
                return Parent;
            }
            else
                return wli;
        }

        public ActionResult SetTrackingNumber(int Id, int ProviderTransitId, string TrackingNumber, bool RequireInvoiceTraslate = false)
        {
            try
            {
                var mt = _MassTransferRepository.GetSingle(s => s.Id == Id && s.Cat_CompanyId_FK == CurrentCompanyId);

                if (mt == null)
                    return Json(0);

                if (mt.Sys_MassTransferStatusId_FK == 6)
                    return Json(0);

                mt.Cat_ProviderId_FK = ProviderTransitId;
                mt.TrackingNumber = TrackingNumber;
                mt.Sys_MassTransferStatusId_FK = 5;
                mt.Send_Date = DateTime.Now;
                mt.Admin_Send_UserId_FK = CurrentUserId;
                mt.RequireInvoiceTraslate = RequireInvoiceTraslate;

                _MassTransferRepository.Edit(mt);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch
            { }
            return Json(0);
        }

        public ActionResult DeleteTrans(int Id)
        {
            try
            {
                List<WarehouseLotVM> inventory = new List<WarehouseLotVM>();
                List<Warehouse_Historical> Warehouse_Historical = new List<Warehouse_Historical>();
                var mt = _MassTransferRepository.GetSingle(s => s.Id == Id);

                if (mt.Sys_MassTransferStatusId_FK == 6)
                    return Json(1);

                using (TransactionScope scope = new TransactionScope())
                {
                    #region MassTransfer  
                    //var mt = _MassTransferRepository.GetSingle(s => s.Id == Id);

                    mt.Sys_MassTransferStatusId_FK = 6;
                    mt.Modified_Date = DateTime.Now;
                    mt.Modified_User = CurrentUserId;

                    ICollection<MassTransferItem> MassTransferItems = new List<MassTransferItem>();

                    #endregion

                    #region Warehouse
                    List<int> lotid = mt.MassTransferItem.Select(s => s.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK).Select(s => s).ToList();
                    inventory = StockSurtidoListArticle(mt.WHS_Start_WarehouseId_FK, lotid);

                    foreach (var item in mt.MassTransferItem)
                    {

                        decimal Movement = item.Quantity;
                        decimal RemainingMovement = 0;

                        var LotAdjust = item.Warehouse_LotItem_Start;


                        if (RemainingMovement > 0 || Movement > 0)
                        {
                            int ArticleId = LotAdjust.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK;

                            decimal totalInv = inventory.Where(w => w.ArticleId == ArticleId).Sum(s => s.CurrentQuantity);
                            #region Definiendo los restantes a los lotes
                            decimal CurrentMovement = 0;
                            decimal AverageCostLot = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                            CurrentMovement = Movement;

                            #endregion
                            decimal NewValue = LotAdjust.CurrentQuantity + CurrentMovement;
                            decimal NewQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity + CurrentMovement;

                            #region Historical 
                            decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                            decimal CurrentQuantity = LotAdjust.CurrentQuantity;
                            decimal WarehouseItemCurrentQuantity = LotAdjust.Warehouse_Lot.WarehouseItem.Quantity;

                            Warehouse_Historical Historical = new Warehouse_Historical();
                            Historical.AddWarehouseHistorical(LotAdjust, 17, mt.Id, totalInv, CurrentMovement, true, CurrentUserId, mt.Folio, WarehouseItemCurrentQuantity, AverageCost, AverageCost);
                            Warehouse_Historical.Add(Historical);
                            //_Warehouse_HistoricalRepository.Add(Historical);

                            #endregion

                            #region Reserved

                            var Reserved = _Warehouse_ReservedRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == LotAdjust.Id);
                            if (Reserved == null)
                            {
                                Reserved = new Warehouse_Reserved();
                                Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity, 0, 17, mt.Id, CurrentUserId, true, false, mt.Folio);
                                _Warehouse_ReservedRepository.Add(Reserved);
                            }
                            else
                                Reserved.UpdateWarehouseReserved(LotAdjust.Id, item.Quantity, Reserved.Quantity, 17, mt.Id, CurrentUserId, false, false, mt.Folio);

                            #endregion

                            #region Update LotItem and WarehouseItem 
                            //LotItem 
                            LotAdjust.UpdateWarehouseLotItemValue(NewValue, CurrentUserId);
                            //WarehouseItem
                            LotAdjust.Warehouse_Lot.WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);

                            #endregion 

                        }
                    }

                    #endregion

                    _MassTransferRepository.Edit(mt);
                    _Warehouse_HistoricalRepository.AddRange(Warehouse_Historical);
                    _unitOfWork.Commit();
                    scope.Complete();

                    return Json(1);
                }
            }
            catch
            { }
            return Json(0);
        }

        public ActionResult GetValidateInterCarrier(int ProviderId)
        {
            try
            {
                var PData = _ProviderRepository.GetSingle(a => a.Id == ProviderId && a.Carrier && a.Active);

                if (PData == null)
                    return Json(0);

                return Json(PData.InterCarrier);
            }
            catch
            {
                return Json(0);

            }

        }



        #endregion

        #region Private

        private IEnumerable<SelectListItem> CbmStatusDefaultSelected
        {
            get
            {
                var Status = _MassTransferStatusRepository.GetAll()
                                                          .AsNoTracking()
                                                          .ToList();


                foreach (var item in Status)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} ", item.Name)
                        ,
                        Value = item.Id.ToString(),
                        Selected=(item.Id!=2 && item.Id!=6 && item.Id!=4 && item.Id != 3)
                    };
                }
            }
        }

        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                var Status = _MassTransferStatusRepository.GetAll()
                                                          .AsNoTracking()
                                                          .ToList();


                foreach (var item in Status)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} ", item.Name)
                        ,
                        Value = item.Id.ToString()
                    };
                }
            }
        }

        public List<MassTransferItemResult> StockSurtido(int BranchId, int Article)
        {
            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            List<int> WarehouseL = new List<int>();
            WarehouseL.Add(BranchId);
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            //var R = _Warehouse_LotItemRepository.GetWarehouse_LotItemsSearch(CurrentCompanyId, WarehouseL, "", Search).ToList();
            var R = _Warehouse_LotItemRepository.GetWarehouse_LotItems(CurrentCompanyId, WarehouseL, null, Article, null,
              null, null, null, null, true, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null).ToList();
            foreach (var item in R.Take(200))
            {
                var _Item = new WarehouseLotVM(item);

                if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                {
                    var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                    Item.CurrentQuantity += _Item.CurrentQuantity;
                    Item.TotalCurrentQuantity += _Item.TotalCurrentQuantity;
                    Item.Subtotal += _Item.Subtotal;
                }
                else
                    Result.Add(new WarehouseLotVM(item));
            }

            Result.Where(w => w.CurrentQuantity > 0).ToList().ForEach(item => Lst_Items.Add(new MassTransferItemResult
            {
                Name = item.ArticleFullName,
                Existence = item.CurrentQuantity,
                Id = item.Folio,
                ItemId = item.ArticleId,
                Group = item.Group,
                Series = item.NoSerie,
                LotFolio = item.Lot,
                LotItemId = item.LotItemId,
                SCurrentQuantity = item.CurrentQuantity,
                Quantity = item.CurrentQuantity
            }));

            return Lst_Items;

        }


        public List<WarehouseLotVM> StockSurtidoListArticle(int BranchId, List<int> Article)
        {
            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            List<int> WarehouseL = new List<int>();
            WarehouseL.Add(BranchId);
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            var R = _Warehouse_LotItemRepository.GetWarehouse_LotItemsReportInventory(CurrentCompanyId, WarehouseL, "", "", null, Article).ToList();
            foreach (var item in R)
            {
                var _Item = new WarehouseLotVM(item, true);

                if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                {
                    var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                    Item.CurrentQuantity += _Item.CurrentQuantity;
                }
                else
                    Result.Add(new WarehouseLotVM(item, true));
            }

            return Result.Where(w => w.CurrentQuantity > 0).ToList();
        }


        public List<WarehouseLotVM> StockSurtidoListArticleExcel(int BranchId, List<int> Article)
        {
            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            List<int> WarehouseL = new List<int>();
            WarehouseL.Add(BranchId);
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            var R = _Warehouse_LotItemRepository.GetWarehouse_LotItemsReportInventory(CurrentCompanyId, WarehouseL, "", "", null, Article).Where(w => w.CurrentQuantity != 0 && !w.Finished).ToList();
            foreach (var item in R)
            {
                var _Item = new WarehouseLotVM(item, true);

                if (Result.Any(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId))
                {
                    var Item = Result.Where(a => a.Folio == _Item.Folio && a.WarehouseId == _Item.WarehouseId).FirstOrDefault();
                    Item.CurrentQuantity += _Item.CurrentQuantity;
                    Item.Lst_LotItemId.Add(item.Id);
                }
                else
                {

                    Result.Add(new WarehouseLotVM(item, true));
                }
            }

            return Result.Where(w => w.CurrentQuantity > 0).ToList();
        }

        public List<MassTransferItemResult> GetItemsReorder(int BranchId)
        {
            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            var TP = _TypeProductMassTransferRepository.GetSingle(s => s.Id == 5);

            #region GruposValidos
            var Comp = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
            int MassTransferSaleDay = Comp.CompanyConfigPOS.MassTransferSaleDay;
            int MassTransferRepositionDay = Comp.CompanyConfigPOS.MassTransferRepositionDay;

            List<int> GroupID = new List<int>();
            if (Comp.CompanyConfigPOS.MassTransferJsonGroupId != "")
            {
                GroupID = JsonConvert.DeserializeObject<List<int>>(Comp.CompanyConfigPOS.MassTransferJsonGroupId);
            }

            DateTime Start = DateTime.Now.AddDays(MassTransferSaleDay * -1);
            DateTime End = DateTime.Now.AddDays(1);
            #endregion
            var Sale = _SA_POSItemsRepository.GetAll().Where(w => w.SA_POS.Cat_BranchOfficeId_FK == BranchId
                   && (w.Created_Date >= Start && w.Created_Date <= End)
                   && GroupID.Contains(w.Article.SubGroup.Cat_GroupId_FK)
                   ).ToList().GroupBy(g => g.Cat_ItemId_FK).Select(s => new
                   {
                       Name = s.Max(m => m.Article.GetFullName_POS),
                       Existence = 0,
                       Sale = s.Sum(q => q.Quantity),
                       Id = s.Key,
                       ItemId = s.Key,
                       Group = s.Max(m => m.Article.SubGroup.Group.Name),
                       Promedio = s.Sum(q => q.Quantity) / MassTransferSaleDay,
                       MaxArt = s.Max(m => m.Article.WarehouseItem.Where(w => w.WHS_WarehouseId_FK == BranchId).FirstOrDefault().MaxArticle),
                       TPId = TP.Id,
                       TPName = TP.Name
                   }
                   ).ToList();

            foreach (var item in Sale)
            {
                var i = new MassTransferItemResult
                {
                    Name = item.Name,
                    Existence = StockSurtido(BranchId, item.ItemId).Sum(s => s.Quantity),// item.Existence,
                    Sale = item.Sale,
                    Id = item.Id,
                    ItemId = item.ItemId,
                    Group = item.Group,
                    Series = "",
                    LotFolio = 0,
                    LotItemId = 0,
                    Promedio = item.Promedio,
                    Reorder = Math.Round((item.Promedio == 0 ? 1 : item.Promedio) * MassTransferRepositionDay),
                    MaxArt = item.MaxArt == 0 ? Math.Round((item.Promedio == 0 ? 1 : item.Promedio) * MassTransferRepositionDay) * 2 : item.MaxArt,
                    MaxArtCal = Math.Round((item.Promedio == 0 ? 1 : item.Promedio) * MassTransferRepositionDay) * 2,
                    TPId = item.TPId,
                    TPName = item.TPName,
                    BranchId = BranchId
                };
                i.SCurrentQuantity = i.Existence < i.Reorder ? i.Reorder : 0;

                if (i.SCurrentQuantity > 0)
                    Lst_Items.Add(i);
            }

            return Lst_Items;

        }



        #endregion



        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetThirdGroupBySubGroup(int SubGroupId)
        {
            try
            {
                return Json(_IComboBox.GetThirdGroup(CurrentCompanyId, SubGroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult LoadExcel()
        {
            List<MassTransferItemResult> Lst_Items = new List<MassTransferItemResult>();
            List<MassTransferItemResult> Lst_Items_Result = new List<MassTransferItemResult>();
            List<string> result = new List<string>(); 
            List<WarehouseLotVM> Result = new List<WarehouseLotVM>();

            try
            {
                int BranchId = Convert.ToInt32(Request.Form["Warehouse_Start_Id"]);
                var R = StockSurtidoListArticleExcel(BranchId, null);
                R.Where(w => w.CurrentQuantity > 0).ToList();

                Lst_Items = R.Select(item => new MassTransferItemResult
                {
                    Name = item.ArticleFullName,
                    Existence = item.CurrentQuantity,
                    Id = item.Folio,
                    ItemId = item.ArticleId,
                    Group = item.Group,
                    Series = item.NoSerie ?? "",
                    LotFolio = item.Lot,
                    LotItemId = item.LotItemId,
                    SCurrentQuantity = item.CurrentQuantity,
                    Quantity = item.CurrentQuantity,
                    Lst_LotItemId = item.Lst_LotItemId
                }).ToList();

                string Normalize(string s) => (s ?? "").Trim().ToUpperInvariant();

                var bySeries = Lst_Items
                    .Where(x => !string.IsNullOrWhiteSpace(x.Series));
                 
                var byItemId = Lst_Items
                    .GroupBy(x => x.ItemId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var requestedBySeries = new HashSet<string>();  
                var requestedQtyByCode = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);


                for (int i = 0; i < Request.Files.Count; i++)
                {
                    var file = Request.Files[i];

                    var reader = ExcelReaderFactory.CreateReader(file.InputStream);
                    var conf = new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                    };

                    var ds = reader.AsDataSet(conf);
                    var table = ds.Tables[0];

                    foreach (DataRow row in table.Rows)
                    {
                        var artCode = (row.ItemArray.Length > 0 ? row.ItemArray[0]?.ToString() : null)?.Trim();
                        var qtyStr = (row.ItemArray.Length > 1 ? row.ItemArray[1]?.ToString() : null)?.Trim();
                        var serie = (row.ItemArray.Length > 2 ? row.ItemArray[2]?.ToString() : null)?.Trim();

                        if (string.IsNullOrWhiteSpace(artCode) && string.IsNullOrWhiteSpace(serie))
                            continue;

                        int qty = 1;
                        if (!string.IsNullOrWhiteSpace(qtyStr) && int.TryParse(qtyStr, out var parsed))
                            qty = parsed;

                        if (!string.IsNullOrWhiteSpace(serie))
                        {
                            requestedBySeries.Add(Normalize(serie));
                        }
                        else if (!string.IsNullOrWhiteSpace(artCode))
                        {
                            if (requestedQtyByCode.TryGetValue(artCode, out var current))
                                requestedQtyByCode[artCode] = current + qty;
                            else
                                requestedQtyByCode[artCode] = qty;
                        }
                    }
                }
                 
                var codes = requestedQtyByCode.Keys.ToList();
                 
                var articles = _ArticleRepository.GetAll()
                    .Where(a => codes.Contains(a.Code) && a.Cat_CompanyId_FK == CurrentCompanyId)
                    .ToList();

                var articleByCode = articles.ToDictionary(a => a.Code, a => a, StringComparer.OrdinalIgnoreCase);

                foreach (var serieKey in requestedBySeries)
                { 
                    if (bySeries.Any(a => a.Series.Contains(serieKey))) 
                    {
                        var item = Lst_Items.Where(a => a.Series.Contains(serieKey)).FirstOrDefault();
                        item.SCurrentQuantity = 1;
                        if (item.Existence >= 1)
                            Lst_Items_Result.Add(item);
                        else
                            result.Add($"{serieKey}: No existe suficiente Stock");
                    }
                    else
                    {
                        result.Add($"{serieKey}: No existe suficiente Stock");
                    }
                }

                foreach (var kv in requestedQtyByCode)
                {
                    var artCode = kv.Key;
                    var qty = kv.Value;

                    if (!articleByCode.TryGetValue(artCode, out var art) || art == null)
                    {
                        result.Add($"{artCode}: No se encontró el artículo");
                        continue;
                    }

                    if (!byItemId.TryGetValue(art.Id, out var lots) || lots.Count == 0)
                    {
                        result.Add($"{artCode}: No existe suficiente Stock");
                        continue;
                    }

                    var totalStock = lots.Sum(l => l.Existence);
                    if (totalStock < qty)
                    {
                        result.Add($"{artCode}: No existe suficiente Stock");
                        continue;
                    }

                    // Asignar de lotes (greedy)
                    decimal remaining = qty;
                    foreach (var lot in lots)
                    {
                        if (remaining <= 0) break;

                        var take = Math.Min(lot.Existence, remaining);
                        if (take <= 0) continue;

                        lot.SCurrentQuantity = take;
                        Lst_Items_Result.Add(lot);

                        remaining -= take;
                    }
                }                 

                #region Agrupacion de lotes 
                if (Lst_Items_Result.Any(a => a.Lst_LotItemId.Count() > 1)) 
                {
                    List<int> Ids = Lst_Items_Result.Where(a => a.Lst_LotItemId.Count() > 1).SelectMany(s => s.Lst_LotItemId).ToList();
                    var WLI = _Warehouse_LotItemRepository.GetAll().Where(w=> Ids.Contains(w.Id));
                    foreach (var l in Lst_Items_Result.Where(a => a.Lst_LotItemId.Count() > 1))
                    {
                         WLI.Single(s => s.Id == l.LotItemId).CurrentQuantity = WLI.Where(w => l.Lst_LotItemId.Contains(w.Id)).Sum(s=> s.CurrentQuantity);
                        foreach (var WLS in WLI.Where(w => l.Lst_LotItemId.Contains(w.Id)))
                        {
                            if (WLS.Id != l.LotItemId)
                            {
                                WLS.CurrentQuantity = 0;
                                WLS.Finished = true;
                            }
                        } 
                    }
                    _unitOfWork.Commit();
                }
                #endregion

                string jsonData = JsonConvert.SerializeObject(new { Error = result, List = Lst_Items_Result });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                string jsonData = JsonConvert.SerializeObject(new { Error = result, List = Lst_Items_Result });
                return Content(jsonData, "text/plain");
            }
        }
        public ActionResult DownloadLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/TM_Layout.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "TM_Layout.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
    }
}