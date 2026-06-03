using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Catalog.PriceList;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.PriceLists;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.PriceLists
{
    public class PriceListController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PriceList> _PriceListRepository;
        private readonly IEntityBaseRepository<PriceListItems> _PriceListItemRepository;
        private readonly IEntityBaseRepository<PriceList_Log> _PriceList_LogRepository;
        private readonly IEntityBaseRepository<Model.Article> _ItemsRepository;
        public  readonly IEntityBaseRepository<Model.Group> _GroupRepository;
        public readonly IEntityBaseRepository<Model.Company> _CompanyRepository;
        protected readonly IComboBox _IComboBox;

        #endregion
        #region Constructor

        public PriceListController(
            IEntityBaseRepository<PriceList> PriceListRepository,
            IEntityBaseRepository<Model.Article> ItemsRepository,
            IEntityBaseRepository<PriceListItems> PriceListItemRepository,
            IEntityBaseRepository<PriceList_Log> PriceList_LogRepository,
            IEntityBaseRepository<Model.Group> GroupRepository,
            IEntityBaseRepository<Model.Company> CompanyRepository,
             IComboBox IComboBox,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _PriceListRepository = PriceListRepository;
            _PriceListItemRepository = PriceListItemRepository;
            _ItemsRepository = ItemsRepository;
            _PriceList_LogRepository = PriceList_LogRepository;
            _GroupRepository = GroupRepository;
            _IComboBox = IComboBox;
            _CompanyRepository = CompanyRepository;
        }

        #endregion
        #region Actions

        // GET: Catalog/PriceList
        public ActionResult Index(bool IsMayoreo=false)
        {
            List<PriceListVM> lst = new List<PriceListVM>();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            DateTime DateStart = DateTime.Now.AddDays(-30);
            DateTime DateEnd = DateTime.Now.AddDays(15);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
                                                                        // se cargaran a primera pantalla topdos los aCTIVOS 
            _PriceListRepository.FindBy(a => a.Active && a.Cat_CompanyId_FK==CurrentCompanyId && a.POSMayoreo== IsMayoreo)//.GetPriceList(CurrentCompanyId, DateStart, DateEnd, true, null, IsMayoreo)
                                         .ToList().ForEach(pricel => lst.Add(new PriceListVMBuilder(pricel).Build()));

            ViewBag.IsMayoreo = IsMayoreo;
            ViewBag.ActionMenuUrl = IsMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.Title = IsMayoreo==false? Resource.Catalog + ": " + Resource.PriceList +" POS" : Resource.Catalog + ": " + Resource.PriceList + (InEnglish?"":" MAYOREO");
            ViewBag.ActionMenuOperation = "Detail";
            return View(lst);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd,bool? Active, bool? IsThisAPriceList, bool? IsMayoreo)
        {
            List<PriceListVM> lst = new List<PriceListVM>();
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;

            _PriceListRepository.GetPriceList(CurrentCompanyId, DateStart, DateEnd, Active, IsThisAPriceList, IsMayoreo)
                                             .ToList().ForEach(pricel => lst.Add(new PriceListVMBuilder(pricel).Build()));

       
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.ActionMenuUrl = IsMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.Title = IsMayoreo == false ? Resource.Catalog + ": " + Resource.PriceList + " POS" : Resource.Catalog + ": " + Resource.PriceList + (InEnglish ? "" : " MAYOREO");
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.IsMayoreo = IsMayoreo;
            return View(lst);
        }

        public ActionResult PriceListMayoreo()
        {

            return RedirectToAction("Index", new { IsMayoreo = true });
        }


        public ActionResult Create(int? IdToClone, bool Clone=false, bool PriceList=true, bool IsMayoreo=false )
        {
            PriceListVM vm = new PriceListVM();
            if(IdToClone!=null )
            {
               var DataToClone= _PriceListRepository.GetSingle(a => a.Id == IdToClone && a.Cat_CompanyId_FK==CurrentCompanyId);

                if (DataToClone != null)
                {
                    vm = new PriceListVM(DataToClone)
                    {
                        Id = null,
                        ParentPriceListId = IdToClone,
                        Clone=Clone,
                        
                    };
                    vm.Name = "";
                }
            }
            //else
            //{
            //    vm.PriceListItems = GetItemsLocal(null,null,null,null,null,null,null,null,null,null,null,null,null);
            //}

            vm.IsThisAPriceList = PriceList;
            

            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.PriceList);
            GetAllViewBags();
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = IsMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Write";
            vm.Action = ViewBag.Action;
            ViewBag.IsMayoreo = IsMayoreo;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PriceListVM vm)
        {
            ViewBag.IsMayoreo = vm.POSMayoreo;
            try
            {
                if (!ModelState.IsValid)
                    goto _return;


               if( _PriceListRepository.ExistName(CurrentCompanyId, null, vm.Name))
                    ModelState.AddModelError("Name", Resource.ItAlreadyExists);

                if (!ModelState.IsValid)
                    goto _return;

                if (vm.ParentPriceListId != null)
                {
                    var PriceListParent = _PriceListRepository.GetSingle(a => a.Id == vm.ParentPriceListId && a.Cat_CompanyId_FK==CurrentCompanyId);
                    int version = new PriceListVM(PriceListParent).Version??0;// PriceListParent.PriceList_Children.Count();

                    vm.Version = version + 1;
                }


                int NewFolio = _PriceListRepository.NextCode(CurrentCompanyId);
                PriceList NewPriceList = new PriceList();
                
                if(vm.IsThisAPriceList)//lista de precios se lleva todos los items 
                    vm.PriceListItems = GetItemsLocal(null, null, null, null, null, null, null, null, null, null, null, null, null);

                NewPriceList.UpdatePriceList(NewFolio,vm, CurrentUserId, CurrentCompanyId, true);
                _PriceListRepository.Add(NewPriceList);
                _unitOfWork.Commit();
              
                return RedirectToAction(vm.POSMayoreo? "PriceListMayoreo" : "Index");
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
        _return:

           
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.PriceList);
            GetAllViewBags();
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = vm.POSMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Write";
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            vm.Action = ViewBag.Action;

            return View(vm);

        }

        public ActionResult Edit(int Id)
        {
           var PriceListData= _PriceListRepository.GetSingle(a => a.Id == Id && 
                                                                  a.Cat_CompanyId_FK == CurrentCompanyId);

            if (PriceListData == null)
                return RedirectToAction("Index");
            PriceListVM vm = new PriceListVM(PriceListData,true);


            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PriceList);
            GetAllViewBags();
            ViewBag.Action = "Edit";
            vm.Action = ViewBag.Action;
            ViewBag.ActionMenuUrl = vm.POSMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.IsMayoreo = vm.POSMayoreo;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            return View("Create",vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PriceListVM vm)
        {
            var PriceListData = _PriceListRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (PriceListData == null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                goto _return;

            if (_PriceListRepository.ExistName(CurrentCompanyId, vm.Id, vm.Name))
                ModelState.AddModelError("Name", Resource.ItAlreadyExists);

            if (!ModelState.IsValid)
                goto _return;



            try
            {
                PriceListData.Name = vm.Name;
                PriceListData.Active = vm.Active;
                PriceListData.Description = vm.Description;
                PriceListData.DateStart = vm.DateStart.Value;
                PriceListData.DateEnd = vm.DateEnd.Value;
                PriceListData.Modified_User = CurrentUserId;
                PriceListData.Modified_Date = DateTime.Now;
                PriceListData.POSMayoreo = vm.POSMayoreo;

                if (PriceListData.IsThisAPriceList == false)//descuento
                {
                    //_PriceListItemRepository.RemoveRange(PriceListData.PriceListItems);

                    //ICollection<PriceListItems> lstItems = new List<PriceListItems>();
                    //vm.PriceListItems.ToList()
                    //                        .ForEach(item => lstItems.Add(new PriceListItems()
                    //                        {
                    //                            Cat_PriceListId_FK = PriceListData.Id,
                    //                            Cat_ItemId_FK = item.Cat_ItemId.Value,
                    //                            Price = item.Price.Value,
                    //                            Created_Date = DateTime.Now,
                    //                            Created_User = CurrentUserId,
                    //                        }));
                    //_PriceListItemRepository.AddRange(lstItems);
                }

                _unitOfWork.Commit();
                return RedirectToAction(vm.POSMayoreo ? "PriceListMayoreo" : "Index");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            
            _return:
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PriceList);
            GetAllViewBags();
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = vm.POSMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.IsMayoreo = vm.POSMayoreo;
            vm.Action = ViewBag.Action;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            return View("Create", vm);
        }

        public ActionResult AddPrices(int Id)
        {
            PriceListVM vm = new PriceListVM();
            try
            {
                var data = _PriceListRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (data == null)
                    return RedirectToAction("Index");
                IEnumerable<int> Nofound=null;// = new List<int>();
                
                //if (data.IsThisAPriceList)
                //{
                //    var dataItems = _ItemsRepository.FindBy(a => a.Active && a.Cat_CompanyId_FK == CurrentCompanyId).ToList();
                //    if (dataItems != null)
                //    {
                //        var ItemsIdList = dataItems.Select(a => a.Id).ToList();
                //        var ListaPriceId = data.PriceListItems.Select(a => a.Cat_ItemId_FK).ToList();
                //        Nofound = ListaPriceId.Except(ItemsIdList);

                //        if(Nofound!=null && Nofound.Count() > 0)
                //        {
                //            List<PriceListItems> Newitms = new List<PriceListItems>();
                //            foreach (var item in Nofound)
                //            {
                //                var NewPLItem = new PriceListItems()
                //                {
                //                    Cat_ItemId_FK = item,
                //                    Cat_PriceListId_FK = Id,
                //                    Price = 0,//item.AverageCost,
                //                    Created_Date = DateTime.Now,
                //                    Created_User = CurrentUserId,
                //                };
                //                Newitms.Add(NewPLItem);
                //                //_PriceListItemRepository.Add(NewPLItem);
                //            }

                //            if (Newitms.Count > 0)
                //            {
                //                _PriceListItemRepository.AddRange(Newitms);
                //                _unitOfWork.Commit();
                //            }
                //        }
                //    }
                //}
                

         
               
                if(Nofound!=null && Nofound.Count()>0)
                    data = _PriceListRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);




                vm = new PriceListVMBuilder(data)
                                                .AddItems(data.PriceListItems.ToList())
                                                .Build();
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.Title = string.Format("{0}", Resource.PriceList);
            GetAllViewBags();
            ViewBag.Action = "AddPrices";
            ViewBag.ActionMenuUrl = vm.POSMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddPrices(PriceListVM vm)
        {
            try
            {
                var PriceList = _PriceListRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (PriceList == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    //if (PriceList.IsThisAPriceList == false)//lista de promociones
                    //{
              

                    //_PriceListItemRepository.DeleteWhere(a => a.Cat_PriceListId_FK == vm.Id);
                    _PriceListItemRepository.RemoveRange(PriceList.PriceListItems);
                    _unitOfWork.Commit();

                        ICollection<PriceListItems> NewPriceItems = new List<PriceListItems>();
                        foreach (var item in vm.PriceListItems.Where(a => a.Price != null).ToList())
                        {
                            NewPriceItems.Add(new PriceListItems()
                            {
                                Cat_ItemId_FK = item.Cat_ItemId.Value,
                                Cat_PriceListId_FK = PriceList.Id,
                                Price = item.Price.Value,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                            });
                        }

                    _PriceListItemRepository.AddRange(NewPriceItems);


                    PriceList.Modified_Date = DateTime.Now;
                        PriceList.Modified_User = CurrentUserId;
                    //PriceList.PriceListItems = NewPriceItems;
                    
                 
                    _PriceListRepository.Edit(PriceList);

                    _unitOfWork.Commit();

                    //}
                    //else{
                    //    //Lista de precio
                    //    foreach (var item in vm.PriceListItems.Where(a => a.Price != null).ToList())
                    //    {

                    //        var ItemPrice = _PriceListItemRepository.GetSingle(a => a.Id == item.Id);
                    //        if (ItemPrice != null)
                    //        {
                    //            ItemPrice.Price = item.Price.Value;
                    //            ItemPrice.Modified_Date = System.DateTime.Now;
                    //            ItemPrice.Modified_User = CurrentUserId;
                    //            _PriceListItemRepository.Edit(ItemPrice);

                    //            //_PriceList_LogRepository.Add(new PriceList_Log()
                    //            //{
                    //            //    PriceListItemId_FK = ItemPrice.Id,
                    //            //    OldPrice = item.OldPrice ?? 0,
                    //            //    NewPrice = item.Price ?? 0,
                    //            //    Created_Date = DateTime.Now,
                    //            //    Created_User = CurrentUserId
                    //            //});

                    //        }
                    //    }
                    //    _unitOfWork.Commit();
                    //}

                 

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = string.Format("{0}", Resource.PriceList);
            GetAllViewBags();
            ViewBag.Action = "AddPrices";
            ViewBag.ActionMenuUrl = vm.POSMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            vm.Action = ViewBag.Action;
            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            
            PriceListVM vm = new PriceListVM();
            try
            {
                var data = _PriceListRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (data == null)
                    return RedirectToAction("Index");

                 vm = new PriceListVM(data,true);

                
            }
            catch 
            {
                return RedirectToAction("Index");
            }
            ViewBag.IsMayoreo = vm.POSMayoreo;
            ViewBag.Title = string.Format("{0} {1}", Resource.Detail, Resource.PriceList);
            GetAllViewBags();
            ViewBag.Action = "Detail";
            ViewBag.ActionMenuUrl = vm.POSMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Detail";
            vm.Action = ViewBag.Action;
            var CompanySystemAlteration = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ViewBag.InEnglish = InEnglish;
            return View("Create", vm);
        }

        
        public  ActionResult AddPricesGralMayoreo()
        {
            List<PriceListVM> PriceLists = _PriceListRepository.FindBy(a => a.Active &&
                                                                                    //// a.IsThisAPriceList && 
                                                                                    a.POSMayoreo == true &&
                                                                                    a.Cat_CompanyId_FK == CurrentCompanyId)
                                                                       .Select(a => new PriceListVM()
                                                                       {
                                                                           Id = a.Id,
                                                                           Name = a.Name
                                                                       })
                                                                       .ToList();



            ViewBag.PriceLists = PriceLists;
            GetAllViewBags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Prices);
            ViewBag.ActionMenuUrl = "/Catalog/PriceList/PriceListMayoreo";
            ViewBag.ActionMenuOperation = "Edit";

            var vm = new PriceListUpdateData
            {
                Mayoreo = true
            };
            ViewBag.Action = "AddPricesGral";
            return View("AddPricesGral", vm);
        }

       public ActionResult AddPricesGral()
        {

           List<PriceListVM> PriceLists= _PriceListRepository.FindBy(a => a.Active && 
                                                                         //// a.IsThisAPriceList && 
                                                                          a.POSMayoreo==false &&
                                                                          a.Cat_CompanyId_FK == CurrentCompanyId)
                                                              .Select(a => new PriceListVM() { Id = a.Id, 
                                                                                                Name = a.Name 
                                                                                             })
                                                              .ToList();

            

            ViewBag.PriceLists = PriceLists;
            GetAllViewBags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Prices);
            ViewBag.ActionMenuUrl = "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            var vm = new PriceListUpdateData
            {
                Mayoreo = false
            };
            ViewBag.Action = "AddPricesGral";
            return View("AddPricesGral",vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AddPricesGral(PriceListUpdateData vm, HttpPostedFileBase fileUpload)
        {
           
            try
            {
               
                if (fileUpload != null)
                {
                    vm.Items= ProcessLayout(fileUpload);
                    if (vm.Items.Count == 0)
                        goto _return;
                }        

                var ItemsModified = vm.Items.Where(a => a.Items.Any(b => b.ChangePrice)).ToList();
                if(ItemsModified!=null)
                {
                    List<PriceList_Log> Log_changes = new List<PriceList_Log>();
                    List<PriceListItems> NewItems = new List<PriceListItems>();

                    foreach(var itemP in ItemsModified)
                    {
                        var ItemsChange = itemP.Items.Where(a => a.ChangePrice && a.NewPrice > 0).ToList();
                        foreach (var item in ItemsChange)
                        {
                           var PriceListItem= _PriceListItemRepository.GetSingle(a => a.Id == item.PiceListItemId &&
                                                                                      a.Cat_PriceListId_FK == item.PricelistId &&
                                                                                      a.PriceList.Cat_CompanyId_FK==CurrentCompanyId
                                                                                      );

                            if(PriceListItem!=null)
                            {
                                PriceListItem.Price = item.NewPrice.Value;
                                PriceListItem.Modified_Date = DateTime.Now;
                                PriceListItem.Modified_User = CurrentUserId;

                                Log_changes.Add(new PriceList_Log() {
                                    Cat_PriceListId_FK= PriceListItem.Cat_PriceListId_FK,
                                    //PriceListItemId_FK = item.PiceListItemId.Value,
                                    Cat_ArticleId_FK= PriceListItem.Cat_ItemId_FK,
                                    OldPrice =item.Price??0,
                                    NewPrice=item.NewPrice.Value,
                                    Created_Date=DateTime.Now,
                                    Created_User=CurrentUserId,
                                });

                                _PriceListItemRepository.Edit(PriceListItem);
                            }
                        }

                        foreach (var item in itemP.Items.Where(a => a.ChangePrice && a.NewPrice > 0 && a.NewItemPrice))
                        {

                            NewItems.Add(new PriceListItems()
                            {
                                Cat_PriceListId_FK = item.PricelistId.Value,
                                Cat_ItemId_FK = item.Cat_ItemId.Value,
                                Price = item.NewPrice.Value,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            });  
                        }
                    }


                    if (NewItems.Count > 0)
                        _PriceListItemRepository.AddRange(NewItems);
                    
                    if (Log_changes.Count > 0)
                        _PriceList_LogRepository.AddRange(Log_changes);


                    if(NewItems.Count>0 || Log_changes.Count>0)
                        _unitOfWork.Commit();


                

                    
                }

                
                if (vm.Mayoreo)
                    return RedirectToAction("Index", new { IsMayoreo = true });
                else
                    return RedirectToAction("Index");
                


            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
           List<PriceListVM> PriceLists = _PriceListRepository.FindBy(a => a.Active && a.IsThisAPriceList && a.Cat_CompanyId_FK == CurrentCompanyId).Select(a => new PriceListVM() { Id = a.Id, Name = a.Name }).ToList();
            ViewBag.PriceLists = PriceLists;
            GetAllViewBags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Prices);
            ViewBag.ActionMenuUrl = vm.Mayoreo? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "AddPricesGral";

            return View("AddPricesGral",vm);
        }



        public ActionResult AddPricesGralV2()
        {
            if (!User.IsInRole("Admin"))
                return RedirectToAction("Working", "Error", new { Area = "" });

            List<PriceListVM> PriceLists = _PriceListRepository.FindBy(a => a.Active &&
                                                                            //// a.IsThisAPriceList && 
                                                                            a.POSMayoreo == false &&
                                                                            a.Cat_CompanyId_FK == CurrentCompanyId)
                                                               .Select(a => new PriceListVM()
                                                               {
                                                                   Id = a.Id,
                                                                   Name = a.Name
                                                               })
                                                               .ToList();



            ViewBag.PriceLists = PriceLists;
            GetAllViewBags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Prices);
            ViewBag.ActionMenuUrl = "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "AddPricesGralv2";
            var vm = new PriceListUpdateData
            {
                Mayoreo = false
            };

            return View("AddPricesGral", vm);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult AddPricesGralV2(PriceListUpdateData vm, HttpPostedFileBase fileUpload)
        {
            if (!User.IsInRole("Admin"))
                return RedirectToAction("Working", "Error", new { Area = "" });

            try
            {

                if (fileUpload != null)
                {
                    vm.Items = ProcessLayoutV2(fileUpload);
                    if (vm.Items.Count == 0)
                        goto _return;
                }

                var ItemsModified = vm.Items.Where(a => a.Items.Any(b => b.ChangePrice)).ToList();
                if (ItemsModified != null)
                {
                    List<PriceList_Log> Log_changes = new List<PriceList_Log>();
                    List<PriceListItems> NewItems = new List<PriceListItems>();
                    List<PriceListItems> ItemsToRemove = new List<PriceListItems>();

                    foreach (var itemP in ItemsModified)
                    {
                        var ItemsChange = itemP.Items.Where(a => a.ChangePrice).ToList();
                        foreach (var item in ItemsChange)
                        {
                            var PriceListItem = _PriceListItemRepository.GetSingle(a => a.Id == item.PiceListItemId &&
                                                                                        a.Cat_PriceListId_FK == item.PricelistId &&
                                                                                        a.PriceList.Cat_CompanyId_FK == CurrentCompanyId
                                                                                       );

                            if (PriceListItem == null)
                                continue;


                            if (item.NewPrice == null)//si el precio es null se elimino del excel
                            {
                                ItemsToRemove.Add(PriceListItem);

                                Log_changes.Add(new PriceList_Log()
                                {
                                    Cat_PriceListId_FK = PriceListItem.Cat_PriceListId_FK,
                                    Cat_ArticleId_FK = PriceListItem.Cat_ItemId_FK,
                                    OldPrice = item.Price ?? 0,
                                    NewPrice =-1,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                });
                            }
                            else
                            {
                                PriceListItem.Price = item.NewPrice.Value;
                                PriceListItem.Modified_Date = DateTime.Now;
                                PriceListItem.Modified_User = CurrentUserId;

                                Log_changes.Add(new PriceList_Log()
                                {
                                    Cat_PriceListId_FK = PriceListItem.Cat_PriceListId_FK,
                                    //PriceListItemId_FK = item.PiceListItemId.Value,
                                    Cat_ArticleId_FK = PriceListItem.Cat_ItemId_FK,
                                    OldPrice = item.Price ?? 0,
                                    NewPrice = item.NewPrice.Value,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                });

                                _PriceListItemRepository.Edit(PriceListItem);
                            }


                           
                            
                        }

                        foreach (var item in itemP.Items.Where(a => a.ChangePrice && a.NewPrice > 0 && a.NewItemPrice))
                        {

                            NewItems.Add(new PriceListItems()
                            {
                                Cat_PriceListId_FK = item.PricelistId.Value,
                                Cat_ItemId_FK = item.Cat_ItemId.Value,
                                Price = item.NewPrice.Value,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId
                            });
                        }
                    }


                    if (NewItems.Count > 0)
                        _PriceListItemRepository.AddRange(NewItems);

                    if (Log_changes.Count > 0)
                        _PriceList_LogRepository.AddRange(Log_changes);

                    if (ItemsToRemove.Count() > 0)
                        _PriceListItemRepository.RemoveRange(ItemsToRemove);

                    if (NewItems.Count > 0 || Log_changes.Count > 0 || ItemsToRemove.Count>0)
                        _unitOfWork.Commit();

                }


                if (vm.Mayoreo)
                    return RedirectToAction("Index", new { IsMayoreo = true });
                else
                    return RedirectToAction("Index");



            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
        _return:
            List<PriceListVM> PriceLists = _PriceListRepository.FindBy(a => a.Active && a.IsThisAPriceList && a.Cat_CompanyId_FK == CurrentCompanyId).Select(a => new PriceListVM() { Id = a.Id, Name = a.Name }).ToList();
            ViewBag.PriceLists = PriceLists;
            GetAllViewBags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Prices);
            ViewBag.ActionMenuUrl = vm.Mayoreo ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Action = "AddPricesGralv2";

            return View("AddPricesGral", vm);
        }


        public ActionResult PriceListLog()
        {

           DateTime DateStart = DateTime.Now.AddDays(-15);
          DateTime  DateEnd = DateTime.Now;
            List<PriceListLogVM> log = new List<PriceListLogVM>();
            _PriceList_LogRepository.FindBy(a => a.Created_Date > DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)).Include(a => a.User).OrderByDescending(c=>c.Created_Date)
                                    .ToList()
                                    .ForEach(item => log.Add(new PriceListLogVM(item)));


                ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.PricesList= _IComboBox.GetPricesList(CurrentCompanyId, true, null, null);
            return View("PriceListLog", log);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PriceListLog(DateTime DateStart, DateTime DateEnd, int? PriceListId, int? Article)
        {


            List<PriceListLogVM> log = new List<PriceListLogVM>();



            _PriceList_LogRepository.FindBy(a => a.Created_Date > DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                            (PriceListId == null || a.Cat_PriceListId_FK == PriceListId) &&
                                            (Article == null || a.Cat_ArticleId_FK == Article)
                                            ).Include(a => a.User).OrderByDescending(c => c.Created_Date).ToList()
                                    .ForEach(item => log.Add(new PriceListLogVM(item)));


            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.PricesList = _IComboBox.GetPricesList(CurrentCompanyId, true, null, null);
            return View("PriceListLog", log);
        }

        public ActionResult ReportPriceList(bool IsMayoreo=false)
        {
            List<PriceListVM> PriceLists= _PriceListRepository.FindBy(a => a.Active && 
                                                                          a.IsThisAPriceList && 
                                                                          a.POSMayoreo == IsMayoreo &&
                                                                          a.Cat_CompanyId_FK == CurrentCompanyId)
                                                              .Select(a => new PriceListVM() { Id = a.Id, 
                                                                                                Name = a.Name 
                                                                                             })
                                                              .ToList();

            

            ViewBag.PriceLists = PriceLists;
            ViewBag.IsMayoreo = IsMayoreo;
            GetAllViewBags();
            ViewBag.Title = IsMayoreo == true ? string.Format("{0} {1}{2}", Resource.Report, Resource.PriceList, " MAYOREO") : string.Format("{0} {1}{2}", Resource.Report, Resource.PriceList," POS");
            ViewBag.ActionMenuUrl = IsMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("ReportPriceList");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportPriceList(int? Type, int? Class, int? Brand, int? GroupId, int? SubgroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id, int? ItemId, string ItemCode, bool IsMayoreo = false)
        {
            SearchItemsPriceList(Type, Class, Brand, GroupId, SubgroupId, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id, ItemId, ItemCode, IsMayoreo, out List<PriceListVM> PriceLists, out List<PriceListUpdatePrices> PListItenms);
            PriceListUpdateData priceListUpdateData = new PriceListUpdateData
            {
                Items = PListItenms
            };

            ViewBag.PriceLists = PriceLists;
            ViewBag.IsMayoreo = IsMayoreo;
            GetAllViewBags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Report, Resource.PriceList);
            ViewBag.ActionMenuUrl = IsMayoreo == true ? "/Catalog/PriceList/PriceListMayoreo" : "/Catalog/PriceList/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Group2 = SubgroupId;
            ViewBag.Group3 = Group3Id;
            return View("ReportPriceList", priceListUpdateData);
        }

        public ActionResult GetExcelServer(int? Type, int? Class, int? Brand, int? Group, int? SubgroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id, int? ItemId, string ItemCode, bool IsMayoreo)
        {
            try
            {
                PriceListUpdateData priceListUpdateData = new PriceListUpdateData();


                SearchItemsPriceList(Type, Class, Brand, Group, SubgroupId, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id, ItemId, ItemCode, IsMayoreo, out List<PriceListVM> PriceLists, out List<PriceListUpdatePrices> PListItenms);
                priceListUpdateData.Items = PListItenms;
                
                if(PListItenms==null)
                    return Content("No file name provided");


                DataTable dt = new DataTable();
                dt.Columns.Add("ID", typeof(int));
                dt.Columns.Add(Resource.Code, typeof(string));
                dt.Columns.Add(Resource.Article, typeof(string));
                dt.Columns.Add(Resource.AverageCost, typeof(decimal));
                PriceLists.ForEach(pl => dt.Columns.Add(pl.Name, typeof(decimal)));
                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                for(int i=0; i<PListItenms.Count; i++)
                {
                    var newRow = dt.NewRow();
                    newRow["ID"] = PListItenms[i].ItemId;
                    newRow[Resource.Code] = PListItenms[i].Code;
                    newRow[Resource.Article] = PListItenms[i].Item;
                    newRow[Resource.AverageCost]= PListItenms[i].AverageCost;
                   
                    foreach(var PriceLst in PriceLists)
                    {
                    
                        if(PListItenms[i].Items.FindIndex(a => a.PricelistId == PriceLst.Id && a.Cat_ItemId == PListItenms[i].ItemId)!=-1)
                        {
                            int Index = PListItenms[i].Items.FindIndex(a => a.PricelistId == PriceLst.Id && a.Cat_ItemId == PListItenms[i].ItemId);
                            newRow[PriceLst.Name] = decimal.Round(PListItenms[i].Items[Index].Price ?? 0, 2);
                        }
                        
                    }
                    dt.Rows.Add(newRow);

                }

                var fileBytes = Utilities.DataTableToExcel(dt, "PrecioLista", true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", "PrecioLista"));

            }
            catch (Exception e)
            {

                return Content("No file name provided xxxx");
            }
        }

        public ActionResult ReportPriceListMayoreo()
        {
            return RedirectToAction("ReportPriceList", new { IsMayoreo = true });
        }



        #endregion
        #region Private

        public void GetAllViewBags()
        {
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            

 
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
        }

        private List<PriceListItemsVM> GetItemsLocal(int? Type, int? Class, int? Brand, int? GroupId, int? SubgroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id,string ItemCode, List<int> CurrentItemsIds,bool AddPrice=false, int? ItemId=null)
        {


            if (CurrentItemsIds == null)
                CurrentItemsIds = new List<int>();

            var PriceListItems = new List<PriceListItemsVM>();
            List<int> TypeP = new List<int>
                {
                    2,7
                };

            _ItemsRepository.GetArticles(CurrentCompanyId,Type,Class, GroupId, SubgroupId, TypeP, Brand,ItemId, Cl1, Cl2, Cl3, Cl4, Cl5, true, Group3Id, ItemCode)
                            .ToList()
                            .Where(a=>(CurrentItemsIds.Count == 0 || !CurrentItemsIds.Contains(a.Id)))
                            .ToList()
                            .ForEach(item => {
                                var PriceItem = new PriceListItemsVM()
                                {
                                    Cat_ItemId = item.Id,
                                    Item = item.GetFullName_POS,
                                   
                                    Group = item.SubGroup?.Group?.Name,
                                    SubGroup = item.SubGroup?.Name,
                                    Group3 = item.ThirdGroup?.Name

                                };

                                if(!AddPrice)
                                {
                                    PriceItem.Price = item.AverageCost * 2;
                                }
                                else
                                {
                                    PriceItem.OldPrice = 0;
                                }


                                PriceListItems.Add(PriceItem);
                            });

            return PriceListItems;
        }
        #endregion

        #region Ajax

        public ActionResult GetItems(int? GroupId, int? SubgroupId, string Action , int? PriceListId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id,bool searInOwnList,List<int> CurrentItemsIds, bool IsThisAPriceList,int? ItemId, string ItemCode=null)
        {

            List<PriceListItemsVM> PriceListItems = new List<PriceListItemsVM>();
            ViewBag.Action = Action;
            if (string.IsNullOrEmpty(ItemCode) || string.IsNullOrWhiteSpace(ItemCode))
                ItemCode = null;

            if (CurrentItemsIds == null)
                CurrentItemsIds = new List<int>();
            try
            {
                ViewBag.CurrentItemsIdsCount = CurrentItemsIds.Count;
                if (Action== "AddPrices" && searInOwnList)
                {
                  
               _PriceListItemRepository.FindBy(a =>
                         a.Cat_PriceListId_FK == PriceListId
                      && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                      && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                      && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                      && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                      && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                      && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                      && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                      && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                      && (ItemCode==null || a.Article.Code== ItemCode)
                      &&(CurrentItemsIds.Count==0 || !CurrentItemsIds.Contains( a.Cat_ItemId_FK))
                    ).ToList()?.ForEach(item => PriceListItems.Add(new PriceListItemsVM(item)));
                    
             

                    
                }
                else
                {
                    
                    PriceListItems = GetItemsLocal(null,null,null, GroupId, SubgroupId, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id,ItemCode,CurrentItemsIds, Action == "AddPrices", ItemId);
                }
               
                return PartialView("pvPriceListTbody", new PriceListVM() { PriceListItems = PriceListItems,IsThisAPriceList= IsThisAPriceList });
            }
            catch (System.Exception e)
            {

                return Json(0);
            }
           
        }

        public ActionResult DeletePriceList(int Id)
        {
            try
            {
                var PriceData = _PriceListItemRepository.GetSingle(a => a.Id == Id);
                if (PriceData == null)
                    return Json(0);

                _PriceListItemRepository.DeleteWhere(a => a.Cat_PriceListId_FK == Id);
                 _PriceListRepository.DeleteWhere(a => a.Id == Id);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult SearchItemsInPriceLists(int? Type, int? Class, int? Brand, int? GroupId, int? SubgroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id,int? ItemId, string ItemCode,bool IsMayoreo)
        {

            PriceListUpdateData priceListUpdateData = new PriceListUpdateData();

         
            SearchItemsPriceList(Type, Class, Brand, GroupId, SubgroupId, Cl1, Cl2, Cl3, Cl4, Cl5, Group3Id, ItemId, ItemCode, IsMayoreo, out List<PriceListVM> PriceLists, out List<PriceListUpdatePrices> PListItenms);
            priceListUpdateData.Items = PListItenms;
            ViewBag.PriceLists = PriceLists;
            return PartialView("dtPriceListItemsEditGral", priceListUpdateData);
        }

 
        #endregion

        #region Private 

        private void SearchItemsPriceList(int? Type, int? Class, int? Brand, int? GroupId, int? SubgroupId, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id, int? ItemId, string ItemCode,bool? IsMayoreo, out List<PriceListVM> PriceLists, out List<PriceListUpdatePrices> PListItenms)
        {
            List<PriceListItemsVM> PrecioListaItems = new List<PriceListItemsVM>();

            List<int> TypeP = new List<int>
                {
                    2,7
                };

            if (ItemId != null && ItemId != 0)
            {
                _PriceListItemRepository.FindBy(a => a.PriceList.Cat_CompanyId_FK == CurrentCompanyId &&
                                              ///////a.PriceList.IsThisAPriceList &&
                                              a.PriceList.POSMayoreo==IsMayoreo&&
                                              a.PriceList.Active && a.Cat_ItemId_FK == ItemId)
                                        .ToList()
                                        .ForEach(item => PrecioListaItems.Add(new PriceListItemsVM(item, true)));
            }
            else
            {
                _PriceListItemRepository.FindBy(a => a.PriceList.Cat_CompanyId_FK == CurrentCompanyId &&
                                                //////a.PriceList.IsThisAPriceList &&
                                                a.PriceList.Active &&
                                                a.PriceList.POSMayoreo == IsMayoreo &&
                                                (ItemId == null || a.Cat_ItemId_FK == ItemId) &&
                                                (Class == null || a.Article.Cat_ClassId_FK == Class) &&
                                                (Type == null || a.Article.Cat_TypeId_FK == Type) &&
                                                (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId) &&
                                               (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                                               && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                                               && (TypeP.Count == 0 || a.Article.ArticleTypeProduct.Any(b => TypeP.Contains(b.Sys_TypeProductId_FK)))
                                               && (Brand == null || a.Article.Cat_BrandId_FK == Brand)
                                               && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                                               && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                                               && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                                               && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                                               && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                                                )
                               .ToList()
                               .ForEach(item => PrecioListaItems.Add(new PriceListItemsVM(item, true)));

            }





            var Productos = _ItemsRepository.GetArticles(CurrentCompanyId, Type, Class, GroupId, SubgroupId, TypeP, Brand, ItemId, Cl1, Cl2, Cl3, Cl4, Cl5, true, Group3Id)
                            .ToList();
            //List<PriceListVM> PriceLists
            PriceLists = new List<PriceListVM>();
                 PriceLists = _PriceListRepository.FindBy(a => a.Active &&
                                                                            //a.IsThisAPriceList &&
                                                                            (IsMayoreo==null || a.POSMayoreo == IsMayoreo)&&
                                                                            a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            ).Select(a => new PriceListVM()
                                                                            {
                                                                                Id = a.Id,
                                                                                Name = a.Name,
                                                                                IsThisAPriceList=a.IsThisAPriceList
                                                                            }).ToList();

            //List<PriceListUpdatePrices> PListItenms = new List<PriceListUpdatePrices>();

            PListItenms = new List<PriceListUpdatePrices>();

            for (int i = 0; i < Productos.Count; i++)
            {
                PriceListUpdatePrices newItem = new PriceListUpdatePrices
                {
                    ItemId = Productos[i].Id,
                    Item = Productos[i].GetFullName_POS,
                    AverageCost = Productos[i].AverageCost,
                    Code= Productos[i].Code,
                    Items = new List<PriceListUpdatePricesItems>()
                };

                var PrecioListaItemsByItem = PrecioListaItems.Where(a => a.Cat_ItemId == Productos[i].Id).ToList();

                List<PriceListUpdatePricesItems> lstItemsPList = new List<PriceListUpdatePricesItems>();
                PrecioListaItemsByItem.Where(a => a.Cat_ItemId == Productos[i].Id)
                    .ToList()
                    .ForEach(item =>
                    {

                        lstItemsPList.Add(new PriceListUpdatePricesItems()
                        {
                            PricelistId = item.Cat_PriceListId,
                            PriceListName = item.PriceListName,
                            PiceListItemId = item.Id,
                            Price = item.Price,
                            NewPrice = item.Price,
                            Cat_ItemId = item.Cat_ItemId,
                            ChangePrice = false,
                            IsMayoreo= IsMayoreo??false
                        
                        });


                    });

                var PricesLitsId = lstItemsPList.Select(a => a.PricelistId)
                                               .Distinct()
                                               .ToList();

                var PricesLitsNoFound = PriceLists.Where(a=>a.IsThisAPriceList).Where(a => !PricesLitsId.Contains(a.Id)).ToList();
                foreach (var item in PricesLitsNoFound)
                {
                    newItem.Items.Add(new PriceListUpdatePricesItems()
                    {
                        PricelistId = item.Id,
                        PriceListName = item.Name,
                        //PiceListItemId = item.Id,
                        Price =99999,
                        //NewPrice = ,
                        Cat_ItemId = Productos[i].Id,
                        ChangePrice = false,
                        NewItemPrice = true,
                        IsMayoreo = IsMayoreo??false
                    });
                }

                newItem.Items.AddRange(lstItemsPList);

                PListItenms.Add(newItem);
            }

            //return PListItenms;
        }
        private List<PriceListUpdatePrices> ProcessLayout(HttpPostedFileBase file)
        {
            List<PriceListUpdatePrices> Lst = new List<PriceListUpdatePrices>();

            try
            {
                string FileExtension = Path.GetExtension(file.FileName);
                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                {
                    ModelState.AddModelError("", Resource.ExcelError);
                    goto _return;
                }

                ISheet sheet_Plist = (FileExtension == ".xls" ? new HSSFWorkbook(file.InputStream).GetSheetAt(0) :
                                                                new XSSFWorkbook(file.InputStream).GetSheetAt(0));


                int Ncolumns = sheet_Plist.GetRow(0).LastCellNum+1;

                IDictionary<int, int> LstHeadIds = new Dictionary<int, int>();
                IDictionary<int, string> LstHeadNames = new Dictionary<int, string>();
                for (int col = 4; col < Ncolumns; col++)
                {
                    var PListaCol = sheet_Plist.GetRow(0).GetCell(col);

                    if (PListaCol == null)
                        continue;

                    string POlistaName = Utilities.ValidateTextCellNPOI(PListaCol);
                    var PLData = _PriceListRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Name == POlistaName && a.Active)
                                                     .AsNoTracking()
                                                     .FirstOrDefault();
                    if (PLData == null)
                        goto _return;

                    LstHeadIds.Add(col, PLData.Id);
                    LstHeadNames.Add(col, POlistaName);
                }


                for (int row = 1; row < sheet_Plist.LastRowNum + 1; row++)
                {
                    if (sheet_Plist.GetRow(row) == null)
                        continue;

                    string _ItemId = Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(0));
                    string Item = Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(2));
                    string CostoPromedio = Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(3));

                    int ItemId = int.Parse(_ItemId);
                    var NewItem = new PriceListUpdatePrices()
                    {
                        ItemId = ItemId,
                        Item = Item,
                    };

                    List<PriceListUpdatePricesItems> ItemsToUpdate = new List<PriceListUpdatePricesItems>();
                    for (int i = 4; i < Ncolumns; i++)
                    {
                        try
                        {
                            if (sheet_Plist.GetRow(row).GetCell(i) == null)
                                continue;

                            decimal Price = decimal.Parse(Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(i)));
                            LstHeadIds.TryGetValue(i, out int PListId);
                            LstHeadNames.TryGetValue(i, out string PriceListName);

                            var PItemData = _PriceListItemRepository.FindBy(a => a.Cat_PriceListId_FK == PListId && a.Cat_ItemId_FK == ItemId).AsNoTracking().FirstOrDefault();


                            bool ChangePrice = (PItemData == null || (decimal.Round(PItemData.Price, 2) != decimal.Round(Price, 2)));

                            ItemsToUpdate.Add(new PriceListUpdatePricesItems()
                            {
                                PricelistId = PListId,
                                Cat_ItemId = ItemId,
                                PiceListItemId = PItemData?.Id,
                                PriceListName = PriceListName,
                                Price = PItemData?.Price,
                                ChangePrice = ChangePrice,//(PItemData == null || (PItemData.Price != Price)),
                                NewPrice = Price,
                                NewItemPrice = (PItemData == null),
                                //IsMayoreo= PItemData.PriceList.POSMayoreo

                            }); ;
                        }
                        catch (Exception e)
                        {

                            
                        }

                    }
                    NewItem.Items = ItemsToUpdate;
                    Lst.Add(NewItem);
                }


            }
            catch(Exception e)
            {

                ModelState.AddModelError("", "Error al procesar el excel");
            }
            _return:
            return Lst;

        }

        private List<PriceListUpdatePrices> ProcessLayoutV2(HttpPostedFileBase file)
        {
            List<PriceListUpdatePrices> Lst = new List<PriceListUpdatePrices>();

            try
            {
                string FileExtension = Path.GetExtension(file.FileName);
                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                {
                    ModelState.AddModelError("", Resource.ExcelError);
                    goto _return;
                }

                ISheet sheet_Plist = (FileExtension == ".xls" ? new HSSFWorkbook(file.InputStream).GetSheetAt(0) :
                                                                new XSSFWorkbook(file.InputStream).GetSheetAt(0));


                int Ncolumns = sheet_Plist.GetRow(0).LastCellNum + 1;

                IDictionary<int, int> LstHeadIds = new Dictionary<int, int>();
                IDictionary<int, string> LstHeadNames = new Dictionary<int, string>();
                for (int col = 4; col < Ncolumns; col++)
                {
                    var PListaCol = sheet_Plist.GetRow(0).GetCell(col);

                    if (PListaCol == null)
                        continue;

                    string POlistaName = Utilities.ValidateTextCellNPOI(PListaCol);
                    var PLData = _PriceListRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Name == POlistaName && a.Active)
                                                     .AsNoTracking()
                                                     .FirstOrDefault();
                    if (PLData == null)
                        goto _return;

                    LstHeadIds.Add(col, PLData.Id);
                    LstHeadNames.Add(col, POlistaName);
                }


                for (int row = 1; row < sheet_Plist.LastRowNum + 1; row++)
                {
                    if (sheet_Plist.GetRow(row) == null)
                        continue;

                    string _ItemId = Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(0));
                    string Item = Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(2));
                    string CostoPromedio = Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(3));

                    int ItemId = int.Parse(_ItemId);
                    var NewItem = new PriceListUpdatePrices()
                    {
                        ItemId = ItemId,
                        Item = Item,
                    };

                    List<PriceListUpdatePricesItems> ItemsToUpdate = new List<PriceListUpdatePricesItems>();
                    for (int i = 4; i < Ncolumns; i++)
                    {
                        try
                        {
                            if (sheet_Plist.GetRow(row).GetCell(i) == null)
                                continue;

                            string _Price = Utilities.ValidateTextCellNPOI(sheet_Plist.GetRow(row).GetCell(i));
                            decimal? Price = null;
                            if (!string.IsNullOrEmpty(_Price))
                                Price = decimal.Parse(_Price);
                            


                            LstHeadIds.TryGetValue(i, out int PListId);
                            LstHeadNames.TryGetValue(i, out string PriceListName);

                            var PItemData = _PriceListItemRepository.FindBy(a => a.Cat_PriceListId_FK == PListId && a.Cat_ItemId_FK == ItemId).AsNoTracking().FirstOrDefault();


                            bool ChangePrice = (PItemData == null || (decimal.Round(PItemData.Price, 2) != decimal.Round((Price??-1), 2)));

                            ItemsToUpdate.Add(new PriceListUpdatePricesItems()
                            {
                                PricelistId = PListId,
                                Cat_ItemId = ItemId,
                                PiceListItemId = PItemData?.Id,
                                PriceListName = PriceListName,
                                Price = PItemData?.Price,
                                ChangePrice = ChangePrice,//(PItemData == null || (PItemData.Price != Price)),
                                NewPrice = Price,
                                NewItemPrice = (PItemData == null),
                                //IsMayoreo= PItemData.PriceList.POSMayoreo

                            }); ;
                        }
                        catch (Exception e)
                        {


                        }

                    }
                    NewItem.Items = ItemsToUpdate;
                    Lst.Add(NewItem);
                }


            }
            catch (Exception e)
            {

                ModelState.AddModelError("", "Error al procesar el excel");
            }
        _return:
            return Lst;

        }


        


        #endregion
    }
}