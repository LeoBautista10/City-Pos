using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance;
using ITNS.ERP.Web.ViewModels.Finance.ExchangeCoverage;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class ExchangeCoverageController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<ExchangeCoverage> _ExchangeCoverageRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<PurchaseOrderExternal> _PurchaseOrderExternalRepository;
        protected readonly IComboBox _IComboBox;
        

        #endregion

        #region Constructor 
        public ExchangeCoverageController(
            IEntityBaseRepository<ExchangeCoverage> ExchangeCoverageRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<PurchaseOrderExternal> PurchaseOrderExternalRepository
            , IComboBox IComboBox
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {

            _CurrencyRepository = CurrencyRepository;
            _IComboBox = IComboBox;
            _ExchangeCoverageRepository = ExchangeCoverageRepository;
            _PurchaseOrderExternalRepository = PurchaseOrderExternalRepository;

        }
        #endregion

        #region Actions
        // GET: Finance/ExchangeCoverage
        public ActionResult Index()
        {
            List<ExchangeCoverageVM> lst = new List<ExchangeCoverageVM>();            
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            try
            {
                
                
                var data = _ExchangeCoverageRepository.GetExchangeCoverage(DateStart, DateEnd, CurrentCompanyId, 3, null);
                                  
                foreach (var item in data)
                    lst.Add(new ExchangeCoverageVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Exchange Coverage;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

                ViewBag.PO = cmbPOAsinged(lst.Select(a => a.POs));
            }
            catch
            {
            }
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Active = 3;
            return View(lst);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int Active, int? POAsinged)
        {
            List<ExchangeCoverageVM> lst = new List<ExchangeCoverageVM>();            
            try
            {
                var data = _ExchangeCoverageRepository.GetExchangeCoverage(DateStart, DateEnd, CurrentCompanyId, Active, POAsinged);


                foreach (var item in data)
                    lst.Add(new ExchangeCoverageVM(item));

                ViewBag.PO = cmbPOAsinged(lst.Select(a => a.POs));
                
            }
            catch
            {
            }
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Active = Active;
            return View(lst);
        }


        public ActionResult Create()
        { 
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.ExchangeCoverage);
            return View();
        }

        [ValidateAntiForgeryToken] 
        [HttpPost]
        public ActionResult Create(ExchangeCoverageVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    vm.CompanyId = CurrentCompanyId;
                    vm.Folio =_ExchangeCoverageRepository.NextFolio( CurrentCompanyId);

                    ExchangeCoverage exchangeCoverage = new ExchangeCoverage();
                    exchangeCoverage.NewExchangeCoverage(vm, CurrentUserId, true);
                    _ExchangeCoverageRepository.Add(exchangeCoverage);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");

                }
            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.ExchangeCoverage);
            return View(vm);
        }

        public ActionResult Edit (int id)
        {
            ExchangeCoverageVM vm=new ExchangeCoverageVM();
            try
            {
                var data = _ExchangeCoverageRepository.FindBy(a => a.Id == id).Include(a=>a.Currency).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new ExchangeCoverageVM(data);
            }
            catch (Exception)
            {

                
            }

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.ExchangeCoverage);
            return View("Create",vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ExchangeCoverageVM vm)
        {
            var data = _ExchangeCoverageRepository.GetSingle(a => a.Id == vm.Id);

            if (data == null)
                return RedirectToAction("Index");

            if (ModelState.IsValid)
            {
                data.NewExchangeCoverage(vm, CurrentUserId, false);

                if (vm.POs.Count() > 0)
                {
                    if (data.PurchaseOrderExternal != null)
                    {
                        foreach(var item in data.PurchaseOrderExternal)
                            if (!vm.POs.Any(a => a.Id == item.Id))
                                item.ExchangeCoverageId_FK = null;
                                
                            
                        
                        
                    }
                }



                _ExchangeCoverageRepository.Edit(data);


                
                _unitOfWork.Commit();

                return RedirectToAction("Index");
                    
            }

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.ExchangeCoverage);
            return View("Create", vm);
        }

        
        #endregion

        #region Ajax

        public ActionResult GetPOs(DateTime DateStart, DateTime DateEnd)
        {
            List<PurchaseOrderExternalVM> pos = new List<PurchaseOrderExternalVM>();
            try
            {
          

                var data = _PurchaseOrderExternalRepository.FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Active
                    && a.ExchangeCoverageId_FK == null
                  );

                if (data == null)
                    return Json(1);

                foreach (var item in data)
                    pos.Add(new PurchaseOrderExternalVM(item));

                return Json(pos);
                //return Json(pos.Select(a=>new {a.Id,a.Folio, a.ContractDate, a.Used }));
                //return PartialView("pvTbody_pos", pos);


            }
            catch 
            {

                return Json(0);
            }
        }

        public ActionResult AddPosExchangeCoverage(int ExchangeCoverageId, string json_Pos)
        {

            try
            {

                var data = _ExchangeCoverageRepository.GetSingle(a => a.Id == ExchangeCoverageId && a.Active);
                if (data == null)
                    return Json(1);


                List<PurchaseOrderExternalVM> pos = new List<PurchaseOrderExternalVM>();
                pos = JsonConvert.DeserializeObject<List<PurchaseOrderExternalVM>>(json_Pos);


                if (pos == null || pos.Count == 0)
                    return Json(1);

                foreach(var Po in pos)
                {
                    var dataPO = _PurchaseOrderExternalRepository.GetSingle(a => a.Id == Po.Id && a.Active);
                    if (dataPO == null)
                        continue;

                    dataPO.ExchangeCoverageId_FK = ExchangeCoverageId;
                    _PurchaseOrderExternalRepository.Edit(dataPO);
                    _unitOfWork.Commit();

                }
                return Json(2);
            }
            catch 
            {
                return Json(0);
            }


            

        }
        #endregion

        #region Private
        
        private IEnumerable<SelectListItem> cmbPOAsinged(IEnumerable<List<PurchaseOrderExternalVM>> POs)
        {
            if (POs != null)
            {
                foreach (var item in POs)
                {
                    foreach(var po in item)
                    {
                        yield return new SelectListItem
                        {
                            Text =po.Folio.ToString() 
                            ,
                            Value =po.Id.ToString()
                        };
                    }
                }
            }            
        }

        private IEnumerable<SelectListItem> cmbActive()
        {

            yield return new SelectListItem { Text = Resource.Active, Value = true.ToString() };
            yield return new SelectListItem { Text = Resource.Inactive , Value = false.ToString() };

        }



        #endregion

    }
}