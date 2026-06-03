using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Controllers;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    
    public class CurrencyController : BaseController
    {
        #region properties
        private readonly IEntityBaseRepository<Currency> _currencyRepository;
        private readonly IEntityBaseRepository<User> _userRepository;
        private readonly IEntityBaseRepository<ExchangeRateHistoric> _exchangeratehistoricRepository;
        private readonly IComboBox _ComboBox;
        #endregion

        #region constructor
        public CurrencyController(IEntityBaseRepository<Currency> currencyRepository
            , IEntityBaseRepository<User> userRepository
            , IEntityBaseRepository<ExchangeRateHistoric> exchangeratehistoricRepository
            , IComboBox ComboBox
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _currencyRepository = currencyRepository;
            _userRepository = userRepository;
            _exchangeratehistoricRepository = exchangeratehistoricRepository;
            _ComboBox = ComboBox;
        }


        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Currency/Index";

            ICollection<CurrencyVM> result = new List<CurrencyVM>();
            try
            {
                foreach (var item in _currencyRepository.GetAll())
                {
                    var currency = new CurrencyVM(item);

                    if (item.Modified_User!=null)
                        currency.UpdatedBy = _userRepository.GetSingle(a => a.Id == item.Modified_User).Name;
                    
                    result.Add(currency);
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo  Moneda ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/Currency/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }
        

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Currency/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Currency;
            ViewBag.Action = "Create";

            return View("Currency");
        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CurrencyVM vm)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Currency/Index";
            ViewBag.ActionMenuOperation = "Write";
            try
            {
                if(_currencyRepository.CodeExists(vm.Code,null))
                    ModelState.AddModelError("Code", Resource.CodeExists);
                
                if (ModelState.IsValid)
                {
                    Currency newCurrency = new Currency();

                    newCurrency.UpdateCurrency(vm, CurrentUserId, true);
                    _currencyRepository.Add(newCurrency);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Currency;
            ViewBag.Action = "Create";

            return View("Currency", vm);
        }

        public ActionResult Edit(int Id)
        {
            var _Currency = _currencyRepository.GetSingle(a => a.Id == Id);

            if (_Currency == null)
                return RedirectToAction("Index");

            CurrencyVM vm = new CurrencyVM(_Currency);
            if (_Currency.Modified_User != null)
                vm.UpdatedBy = _userRepository.GetSingle(a => a.Id == _Currency.Modified_User).Name;


            ViewBag.Title = Resource.Edit + " " + Resource.Currency + ": " + vm.Name;
            ViewBag.Action = "Edit";

            return View("Currency", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CurrencyVM vm)
        {
            try
            {
                var updateCurrency = _currencyRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                
                if(updateCurrency==null)
                    return RedirectToAction("Index");
                
                if(_currencyRepository.CodeExists(vm.Code,vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateCurrency.UpdateCurrency(vm, CurrentUserId, false);

                    if (updateCurrency.ExchangeRateHistoric.Any(a => a.Created_Date == DateTime.Now.Date))
                    {
                        updateCurrency.ExchangeRateHistoric.Where(a => a.Created_Date == DateTime.Now.Date).FirstOrDefault().ExchangeRate = updateCurrency.ExchangeRate;
                    }
                    _currencyRepository.Edit(updateCurrency);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Currency + ": " + vm.Name;
            ViewBag.Action = "Edit";
            return View("Currency", vm);
        }

        public ActionResult HistoricalCurrency()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.BtnNew = true;
                ViewBag.BTnEdit = true;
            }
            else
            {
                ViewBag.BtnNew = false;
                ViewBag.BTnEdit = false;
            }
            ViewBag.ActionMenuUrl = "/Catalog/Currency/HistoricalCurrency";
            ICollection<HistoricalCurrencyVM> Result = new List<HistoricalCurrencyVM>();

            try
            {
                DateTime today = DateTime.Today;
                DateTime DateStart = new DateTime(today.Year, today.Month, 1);
                DateTime DateEnd = DateStart.AddMonths(1).AddDays(1);
                //.AddDays(-1)

                var Data = _exchangeratehistoricRepository.FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 2)
                    ).OrderByDescending(a => a.Created_Date);

                //foreach (var item in Data)
                //    Result.Add(new HistoricalCurrencyVM(item));
                foreach (var item in Data)
                {
                    var HistoricalCurrency = new HistoricalCurrencyVM(item);
                    if (item.Modified_User != null)
                        HistoricalCurrency.nameUser = _userRepository.GetSingle(a => a.Id == item.Modified_User).Name;
                    Result.Add(HistoricalCurrency);
                    //Result.Add(new HistoricalCurrencyVM(item));
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Currency = _ComboBox.GetCurrency(true);
            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HistoricalCurrency(DateTime DateStart, DateTime DateEnd, int? CurrencyId)
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.BtnNew = true;
                ViewBag.BTnEdit = true;
            }
            else
            {
                ViewBag.BtnNew = false;
                ViewBag.BTnEdit = false;
            }
            ViewBag.ActionMenuUrl = "/Catalog/Currency/HistoricalCurrency";
            ICollection<HistoricalCurrencyVM> Result = new List<HistoricalCurrencyVM>();
            try
            {
                var Data = _exchangeratehistoricRepository.FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (CurrencyId == null || a.CurrencyId_FK == CurrencyId)
                    ).OrderByDescending(a => a.Created_Date);
                foreach (var item in Data)
                {
                    var HistoricalCurrency = new HistoricalCurrencyVM(item);
                    if (item.Modified_User != null)
                        HistoricalCurrency.nameUser = _userRepository.GetSingle(a => a.Id == item.Modified_User).Name;
                        Result.Add(HistoricalCurrency);
                        //Result.Add(new HistoricalCurrencyVM(item));
                }
                   
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Currency = _ComboBox.GetCurrency(true);
            return View(Result);
        }
        
        public ActionResult CreateExchangerate()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Currency/HistoricalCurrency";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ExchangeRate;
            ViewBag.Currency = _ComboBox.GetCurrency(true);
            ViewBag.BTnEdit = false;
            ViewBag.Action = "CreateExchangerate";
            
            return View();
        }
        [HttpPost]
        public ActionResult CreateExchangerate(HistoricalCurrencyVM vm)
        {
            try
            {

                if (_exchangeratehistoricRepository.ExchangeRateHistoricExists(vm.CurrencyId,vm.CurrencyDate))
                    ModelState.AddModelError("CurrencyId", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ExchangeRateHistoric newExchangeRateHistoric = new ExchangeRateHistoric();
                    newExchangeRateHistoric.CurrencyId_FK = vm.CurrencyId;
                    newExchangeRateHistoric.ExchangeRate = vm.ExchangeRate;
                    newExchangeRateHistoric.Created_Date = vm.CurrencyDate;
                    newExchangeRateHistoric.Created_User = CurrentUserId;
                    newExchangeRateHistoric.Modified_Date = DateTime.Now;
                    _exchangeratehistoricRepository.Add(newExchangeRateHistoric);
                    _unitOfWork.Commit();
                    return RedirectToAction("HistoricalCurrency");
                }
            }
            catch (Exception )
            {}
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ExchangeRate;
            ViewBag.BTnEdit = false;
            ViewBag.Currency = _ComboBox.GetCurrency(true);
            ViewBag.Action = "CreateExchangerate";
            return View();
        }
        public ActionResult EditExchangerate(int Id)
        {
            HistoricalCurrencyVM vm = new HistoricalCurrencyVM();

            try
            {
                var Exchangerate = _exchangeratehistoricRepository.GetSingle(a => a.Id == Id);
                if (Exchangerate == null)
                    return RedirectToAction("HistoricalCurrency");
                vm = new HistoricalCurrencyVM(Exchangerate);
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Edit + " " + Resource.ExchangeRate;
            ViewBag.Currency = _ComboBox.GetCurrency(true);
            ViewBag.BTnEdit = true;
            ViewBag.Action = "EditExchangerate";
            return View("CreateExchangerate", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditExchangerate(HistoricalCurrencyVM vm)
        {

            try
            {

                var Exchangerate = _exchangeratehistoricRepository.GetSingle(a => a.Id == vm.Id);
                if (Exchangerate == null)
                    return RedirectToAction("HistoricalCurrency");
                if (vm.CurrencyId != Exchangerate.CurrencyId_FK)
                    ModelState.AddModelError("CurrencyId", Resource.CannotChangeTheOriginalValue);
                if (vm.CurrencyDate != Exchangerate.Created_Date)
                    ModelState.AddModelError("CurrencyDate", Resource.CannotChangeTheOriginalValue);
                //vm = new HistoricalCurrencyVM(Exchangerate);
                if (ModelState.IsValid)
                {
                    Exchangerate.ExchangeRate = vm.ExchangeRate;
                    Exchangerate.Modified_User = CurrentUserId;
                    Exchangerate.Modified_Date = DateTime.Now;
                    _exchangeratehistoricRepository.Edit(Exchangerate);
                    _unitOfWork.Commit();
                    return RedirectToAction("HistoricalCurrency");
                }

            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Edit + " " + Resource.ExchangeRate;
            ViewBag.Currency = _ComboBox.GetCurrency(true);
            ViewBag.BTnEdit = true;
            ViewBag.Action = "EditExchangerate";
            return View("CreateExchangerate", vm);
        }
        #endregion
    }
}