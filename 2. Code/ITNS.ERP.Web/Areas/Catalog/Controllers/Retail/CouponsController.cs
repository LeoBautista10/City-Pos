using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Sales.Coupons;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Web.ViewModels.Sales.Coupons;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class CouponsController : BaseController
    {
        // GET: Catalog/Coupons

        #region Properties
        private readonly IEntityBaseRepository<Coupons> _CouponsRepository;
        protected readonly IComboBox _IComboBox;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        #endregion

        Sqids.SqidsEncoder _sqidsEncoder = new Sqids.SqidsEncoder(new Sqids.SqidsOptions
        {
            MinLength = 10,
            Alphabet = "123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"
        });
        #region Contructor
        public CouponsController(IEntityBaseRepository<Coupons> couponsRepository,
            IEntityBaseRepository<Company> CompanyRepository,
             IComboBox IComboBox,
             Sqids.SqidsEncoder sqids,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CouponsRepository = couponsRepository;
            _CompanyRepository = CompanyRepository;
            _IComboBox = IComboBox;
            _sqids = sqids;
        }
        #endregion
        public ActionResult Index()
        {
            
            DateTime StarDate = DateTime.Now.Date;//.AddDays(-1);
            DateTime EndDate = DateTime.Now.Date.AddDays(1);

            var CompanyData = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                .AsNoTracking()
                                                .FirstOrDefault();
            var Coupons = new List<Coupons>();
            //if (CompanyData.CompanySystemAlteration.POSType == 2)
            //{
                int? PlazaId = null, ZonaId = null, BranchOfficeId = null;
                if (User.IsInRole("POS_Vendedor") || User.IsInRole("CKT_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;

                Coupons = _CouponsRepository.GetCoupons(CurrentCompanyId, StarDate, EndDate, false, null, BranchOfficeId, PlazaId, ZonaId).ToList();
            //}
            //else
            //{
            //    Coupons = _CouponsRepository.GetCoupons(CurrentCompanyId, StarDate, EndDate, false, null, null, null, null).ToList();
            //}




            var Lst_coupons = new List<CouponVM>();
            foreach (var item in Coupons)
            {
                var vm = new CouponVM(item)
                {
                    CodeEncode = _sqidsEncoder.Encode(item.Code)
                };
                
                Lst_coupons.Add(vm);
            }
                       
            ViewBag.StarDate = StarDate;
            ViewBag.EndDate = EndDate;
            ViewBag.ActionMenuUrl = "/Catalog/Coupons/Index";
            ViewBag.ActionMenuOperation = "Detail";
            GetViewbags();
            return View(Lst_coupons);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime StarDate, DateTime EndDate, bool? Used, bool? Discount)
        {
            List<CouponVM> Lst_coupons = new List<CouponVM>();

            var CompanyData = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                .AsNoTracking()
                                                .FirstOrDefault();
            var Coupons = new List<Coupons>();
            //if (CompanyData.CompanySystemAlteration.POSType == 2)
            //{
                int? PlazaId = null, ZonaId = null, BranchOfficeId = null;
                if (User.IsInRole("POS_Vendedor") || User.IsInRole("CKT_Vendedor"))
                    BranchOfficeId = CurrentUserWarehouseId;
                if (User.IsInRole("POS_Supervisor"))
                    PlazaId = CurrentUserPlazaId;
                if (User.IsInRole("POS_Coordinador"))
                    ZonaId = CurrentUserZoneId;

                Coupons = _CouponsRepository.GetCoupons(CurrentCompanyId, StarDate, EndDate, Used, Discount, BranchOfficeId, PlazaId, ZonaId).ToList();
            //}
            //else
            //{
            //    Coupons = _CouponsRepository.GetCoupons(CurrentCompanyId, StarDate, EndDate, Used,Discount, null, null, null).ToList();
            //}

                      foreach(var item in Coupons) 
                            Lst_coupons.Add(new CouponVM(item) { CodeEncode = _sqidsEncoder.Encode((int)item.Code).ToUpper() });

            ViewBag.StarDate = StarDate;
            ViewBag.EndDate = EndDate;
            ViewBag.ActionMenuUrl = "/Catalog/Coupons/Index";
            ViewBag.ActionMenuOperation = "Detail";
            GetViewbags();
            return View(Lst_coupons);
        }


        
        public ActionResult Create()
        {

            GetViewbags();
            ViewBag.Action = "Create";
            ViewBag.Title =string.Format("{0} {1}",Resource.Create,Resource.Coupon);
            ViewBag.ActionMenuUrl = "/Catalog/Coupons/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(new CouponVM() { Percentage = false }); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CouponVM vm)
        {
            if (!ModelState.IsValid)
                goto _return;

            var companyData = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                .AsNoTracking()
                                                .FirstOrDefault();

            decimal MaxCouponPercentage = companyData.CompanyConfigPOS.MaxCouponPercentage;
            decimal MaxCouponAmount = companyData.CompanyConfigPOS.MaxCouponAmount; 

            if (vm.Percentage)
            {
                if (vm.AmountPercentage > MaxCouponPercentage)
                    ModelState.AddModelError("AmountPercentage", string.Format("{0} {1}%", Resource.MaxDecimalValue, (int)MaxCouponPercentage));
            }
            else
            {
                if (vm.Amount > MaxCouponAmount)
                    ModelState.AddModelError("Amount", string.Format("{0} {1}", Resource.MaxDecimalValue, MaxCouponAmount));
            }
            if (!ModelState.IsValid)
                goto _return;

            Coupons NewCoupon = new Coupons();
            var NextCode = _CouponsRepository.NextCoupon(CurrentCompanyId);
            vm.Code = NextCode;
            vm.Discount = false;
            vm.DateStart = DateTime.Now;
            vm.DateEnd = DateTime.Now.AddHours(1);
            NewCoupon.NewCoupon(vm, CurrentCompanyId, CurrentUserId, true);
            _CouponsRepository.Add(NewCoupon);
            _unitOfWork.Commit();

            return RedirectToAction("Detail",new {  NewCoupon.Id });


        _return:
            GetViewbags();
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.Create, Resource.Coupon);
            ViewBag.ActionMenuUrl = "/Catalog/Coupons/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var CouponData = _CouponsRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Used == false)
                                               .AsNoTracking()
                                               .FirstOrDefault(); 

            if (CouponData == null)
                return RedirectToAction("Index");

            var vm = new CouponVM(CouponData)
            {
                CodeEncode = _sqids.Encode(CouponData.Code)
            };


            GetViewbags();
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.Coupon);
            ViewBag.ActionMenuUrl = "/Catalog/Coupons/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(CouponVM vm)
        {
            if (!ModelState.IsValid)
                goto _return;

            var CouponData = _CouponsRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Used == false)
                                              .FirstOrDefault();

            if (CouponData == null)
                return RedirectToAction("Index");

            var companyData = _CompanyRepository.FindBy(a => a.Id == CurrentCompanyId)
                                                .AsNoTracking()
                                                .FirstOrDefault();

            decimal MaxCouponPercentage = companyData.CompanyConfigPOS.MaxCouponPercentage;
            decimal MaxCouponAmount = companyData.CompanyConfigPOS.MaxCouponAmount;

            if (vm.Percentage)
            {
                if (vm.AmountPercentage > MaxCouponPercentage)
                    ModelState.AddModelError("AmountPercentage", string.Format("{0} {1}%", Resource.MaxDecimalValue, (int)MaxCouponPercentage));
            }
            else
            {
                if (vm.Amount > MaxCouponAmount)
                    ModelState.AddModelError("Amount", string.Format("{0} {1}", Resource.MaxDecimalValue, MaxCouponAmount));
            }
            if (!ModelState.IsValid)
                goto _return;

            vm.DateStart = DateTime.Now;
            vm.DateEnd = DateTime.Now.AddHours(1);
            CouponData.NewCoupon(vm, CurrentCompanyId, CurrentUserId,false);
            
            _CouponsRepository.Edit(CouponData);
            _unitOfWork.Commit();
            return RedirectToAction("Detail", new { vm.Id });

        _return:
            GetViewbags();
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.Create, Resource.Coupon);
            ViewBag.ActionMenuUrl = "/Catalog/Coupons/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }

        public ActionResult Detail(int Id)
        {
            var CouponData = _CouponsRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Used == false)
                                              .AsNoTracking()
                                              .FirstOrDefault();

            if (CouponData == null)
                return RedirectToAction("Index");

            var vm = new CouponVM(CouponData)
            {
                CodeEncode = _sqidsEncoder.Encode(CouponData.Code).ToUpper()
            };


            GetViewbags();
            ViewBag.Action = "Detail";
            ViewBag.Title = string.Format("{0} {1}", Resource.Detail, Resource.Coupon);
            ViewBag.ActionMenuUrl = "/Catalog/Coupons/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Create", vm);
        }

        #region Ajax
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult DeletCoupon(int Id)
        {
            var CouponData = _CouponsRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Used == false)
                                             .FirstOrDefault();

            if (CouponData == null)
                return Json(0);
            _CouponsRepository.Delete(CouponData);
            _unitOfWork.Commit();
            return Json(1);

        }
        #endregion

        #region Private
        public void GetViewbags()
        {
            int? PlazaId = null, ZonaId = null, BranchOfficeId = null;
            if (User.IsInRole("POS_Vendedor") || User.IsInRole("CKT_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;
            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;


            ViewBag.UserCuponFinanciera= (User.IsInRole("Admin") || User.IsInRole("POS_CuponFinanciera"));
            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);
            ViewBag.Financials = _IComboBox.GetFinancial();
           ViewBag.PosType=(TypePOS) _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.POSType;
        }
        #endregion
    }
}