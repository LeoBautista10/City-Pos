using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class SpecialOfferController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<SpecialOffer> _SpecialOfferRepository;
        private readonly IEntityBaseRepository<SpecialOfferItems> _SpecialOfferItemsRepository;
        private readonly IEntityBaseRepository<SpecialOfferItemsGift> _SpecialOfferItemsGiftRepository;
        private readonly IEntityBaseRepository<SpecialOfferDays> _SpecialOfferDaysRepository;
        private readonly IEntityBaseRepository<SpecialOfferSpecificCustomers> _SpecialOfferSpecificCustomersRepository;
        private readonly IEntityBaseRepository<SpecialOfferSpecificWarehouses> _SpecialOfferSpecificWarehousesRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        protected readonly IComboBox _IComboBox;
        #endregion
        public SpecialOfferController(
            IEntityBaseRepository<SpecialOffer> SpecialOfferRepository,
            IEntityBaseRepository<SpecialOfferItems> SpecialOfferItemsRepository,
            IEntityBaseRepository<SpecialOfferItemsGift> SpecialOfferItemsGiftRepository,
            IEntityBaseRepository<SpecialOfferDays> SpecialOfferDaysRepository,
            IEntityBaseRepository<SpecialOfferSpecificCustomers> SpecialOfferSpecificCustomersRepository,
            IEntityBaseRepository<SpecialOfferSpecificWarehouses> SpecialOfferSpecificWarehousesRepository,
            IEntityBaseRepository<Company> CompanyRepository,
            IEntityBaseRepository<Warehouse> WarehouseRepository,
            IEntityBaseRepository<Customer> CustomerRepository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SpecialOfferRepository = SpecialOfferRepository;
            _SpecialOfferItemsRepository = SpecialOfferItemsRepository;
            _SpecialOfferItemsGiftRepository = SpecialOfferItemsGiftRepository;
            _SpecialOfferDaysRepository = SpecialOfferDaysRepository;
            _SpecialOfferSpecificCustomersRepository = SpecialOfferSpecificCustomersRepository;
            _SpecialOfferSpecificWarehousesRepository = SpecialOfferSpecificWarehousesRepository;
            _IComboBox = IComboBox;
            _CompanyRepository = CompanyRepository;
            _WarehouseRepository = WarehouseRepository;
            _CustomerRepository = CustomerRepository;
        }

        // GET: Catalog/SpecialOffer
        public ActionResult Index()
        {
            var  lstData = _SpecialOfferRepository.GetSpecialOffers(true)
                                   .ToList().Select(item=>new SpecialOfferVM(item));

            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ActionMenuUrl = "/Catalog/SpecialOffer/Index";
            return View(lstData);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index( bool? Active)
        {
            var lstData = _SpecialOfferRepository.GetSpecialOffers(Active)
                                   .ToList().Select(item => new SpecialOfferVM(item));

            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ActionMenuUrl = "/Catalog/SpecialOffer/Index";
            return View(lstData);
        }


        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.SpecialOffer);
            ViewBag.Action = "Create";
            SpecialOfferVM vm = new SpecialOfferVM();

            int dia = 0;
            List<SpecialOfferDaysVM> dias = new List<SpecialOfferDaysVM>();
            while (dia < 7)
            {
                dias.Add(new SpecialOfferDaysVM()
                {
                    Day = (DayOfWeek)dia,
                    DayName = Utilities.GetDayByDayOfWeek((DayOfWeek)dia),
                    Enable = true,
                });
                dia++;
            }
            vm.Days = dias;

            //vm.SpecificWarehouses = new List<SpecialOfferWarehousesVM>();
            _WarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active)
                                .ToList()
                                .ForEach(warehouse => vm.SpecificWarehouses.Add(new SpecialOfferWarehousesVM(warehouse)));

            _CustomerRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.TypeCustomer== TypeCustomer.Customer)
                                .ToList()
                                .ForEach(provider => vm.SpecificCustomers.Add(new SpecialOfferCustomersVM(provider)));

            GetViewbags();
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SpecialOfferVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                SpecialOffer newSpecialOffer = new SpecialOffer();
          
                newSpecialOffer.UpdateSpecialOffer(vm, CurrentUserId, CurrentCompanyId, true);
                #region Respaldo
                /*
                      //{
                //    Cat_CompanyId_FK=CurrentCompanyId,
                //    Name = vm.Name,
                //    DateStart = vm.DateStart.Value,
                //    DateEnd = vm.DateEnd.Value,
                //    Active = vm.Active,
                //    Description = vm.Description,
                //    Created_Date = DateTime.Now,
                //    Created_User = CurrentUserId
                //}; 

                   List<SpecialOfferDays> SO_SpecialOfferDays = new List<SpecialOfferDays>();

                if (vm.Days != null)
                {
                    foreach(var item in vm.Days.Where(a => a.Enable == true).ToList())
                    {
                        SO_SpecialOfferDays.Add(new SpecialOfferDays()
                        {
                            Day = item.Day,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId

                        });
                    }
                }

                newSpecialOffer.SpecialOfferDays = SO_SpecialOfferDays;

                List<SpecialOfferItems> _SpecialOfferItems = new List<SpecialOfferItems>();

                foreach(var item in vm.Items)
                {
                    var SpecialOfferItem = new SpecialOfferItems()
                    {
                        Cat_GroupSpecialOfferId_FK = item.Cat_GroupSpecialOfferId.Value,
                        SpecialOffer_Quantity = item.SpecialOffer_Quantity.Value,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                    };

                    List<SpecialOfferItemsGift> gifts = new List<SpecialOfferItemsGift>();
                    foreach(var gift in item.SpecialOfferItemGifts)
                    {
                        gifts.Add(new SpecialOfferItemsGift() { 
                        Cat_GroupGiftId_Fk=gift.Cat_GroupGiftId.Value,
                         Gift_Quantity=gift.Gift_Quantity.Value
                        });
                    }
                    SpecialOfferItem.SpecialOfferItemsGift = gifts;

                    _SpecialOfferItems.Add(SpecialOfferItem);
                }

                newSpecialOffer.SpecialOfferItems = _SpecialOfferItems;
                 */
                #endregion

                _SpecialOfferRepository.Add(newSpecialOffer);
                _unitOfWork.Commit();
                return RedirectToAction("Index");

            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            _return:
            ViewBag.Title = string.Format("{0} {1}", Resource.New2, Resource.SpecialOffer);
            ViewBag.Action = "Create";
            GetViewbags();
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var OfferData = _SpecialOfferRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (OfferData == null)
                return RedirectToAction("Index");

            var vm = new SpecialOfferVM(OfferData);

            List<int> CurrentWarehouse = vm.SpecificWarehouses.Where(a => a.WarehouseId != null)?.Select(a => a.WarehouseId.Value).ToList();
            List<int> CurrentProviders = vm.SpecificCustomers.Where(a => a.CustomerId != null)?.Select(a => a.CustomerId.Value).ToList();
            _WarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && !CurrentWarehouse.Contains(a.Id))
                             .ToList()
                             .ForEach(warehouse => vm.SpecificWarehouses.Add(new SpecialOfferWarehousesVM(warehouse)));

            _CustomerRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.TypeCustomer==TypeCustomer.Customer && !CurrentProviders.Contains(a.Id))
                                .ToList()
                                .ForEach(customer => vm.SpecificCustomers.Add(new SpecialOfferCustomersVM(customer)));


            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.SpecialOffer);
            ViewBag.Action = "Edit";
            GetViewbags();
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create",vm);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(SpecialOfferVM vm)
        {
            

            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                var SpecialOfferData = _SpecialOfferRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (SpecialOfferData == null)
                    return RedirectToAction("Index");

                var ItemGiftTOdelete = SpecialOfferData.SpecialOfferItems.Select(a => a.Id).ToList();
                _SpecialOfferItemsGiftRepository.DeleteWhere(a => ItemGiftTOdelete.Contains(a.Cat_SpecialOfferItemsId_FK));
                _SpecialOfferItemsRepository.DeleteWhere(a => a.Cat_SpecialOfferId_FK == SpecialOfferData.Id);
                _SpecialOfferDaysRepository.DeleteWhere(a => a.Cat_SpecialOfferId_FK == SpecialOfferData.Id);
                _SpecialOfferSpecificWarehousesRepository.DeleteWhere(a => a.Cat_SpecialOfferId_FK == SpecialOfferData.Id);
                _SpecialOfferSpecificCustomersRepository.DeleteWhere(a => a.Cat_SpecialOfferId_FK == SpecialOfferData.Id);
                _unitOfWork.Commit();

                SpecialOfferData.UpdateSpecialOffer(vm, CurrentUserId, CurrentCompanyId, false);
                _SpecialOfferRepository.Edit(SpecialOfferData);
                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            _return:
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.SpecialOffer);
            ViewBag.Action = "Edit";
            GetViewbags();
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create",vm);
        }

        public ActionResult Detail(int Id)
        {
            var OfferData = _SpecialOfferRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (OfferData == null)
                return RedirectToAction("Index");

            ViewBag.Title = string.Format("{0} {1}", Resource.Detail, Resource.SpecialOffer);
            ViewBag.Action = "Detail";
            GetViewbags();
            ViewBag.ActionMenuOperation = "Detail";
            return View("Create", new SpecialOfferVM(OfferData));

        }
        #region Private
        private void GetViewbags()
        {
            ViewBag.ActionMenuUrl = "/Catalog/SpecialOffer/Index";

            ViewBag.GroupSpecialOffer = _IComboBox.Get_GroupSpecialOffer(CurrentCompanyId, false, true);
            ViewBag.GroupSpecialOfferGifts = _IComboBox.Get_GroupSpecialOffer(CurrentCompanyId, true, true);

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
                if (User.IsInRole("POS_Supervisor"))
                {
                    return Json(_IComboBox.GetPlaza(CurrentCompanyId, true).Where(w => w.Value == CurrentUserPlazaId + ""));
                }
                return Json(_IComboBox.GetPlaza(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }
    }
}