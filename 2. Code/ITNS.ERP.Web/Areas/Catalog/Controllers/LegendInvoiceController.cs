using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using ITNS.ERP.Web.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System.Text.RegularExpressions;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class LegendInvoiceController : BaseController
    {
        #region properties
        private readonly IEntityBaseRepository<LegendInvoice> _LegendInvoiceRepository;
        private readonly IEntityBaseRepository<User> _userRepository;

        #endregion

        #region constructor
        public LegendInvoiceController(IEntityBaseRepository<LegendInvoice> LegendInvoiceRepository
            , IEntityBaseRepository<User> userRepository
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _LegendInvoiceRepository = LegendInvoiceRepository;
            _userRepository = userRepository;
        }


        #endregion

        #region Actions
        // GET: 
        public ActionResult Index()
        {
            List<LegendInvoiceVM> vm = new List<LegendInvoiceVM>();
            try
            {
                foreach (var item in _LegendInvoiceRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId))
                    vm.Add(new LegendInvoiceVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo  Leyenda Factura ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch 
            {
            }
            ViewBag.ActionView = "/Catalog/LegendInvoice/Index";
            return View("Index",vm);
        }

        public ActionResult Create()
        {
            ViewBag.ActionView = "/Catalog/LegendInvoice/Index";
            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Legend);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LegendInvoiceVM vm)
        {
            try
            {


                if (vm != null)
                {
                    if (vm.TaxProvision != null && vm.TaxProvision.Trim().Length > 0)
                    {
                        Regex regex = new Regex("[A-Z]");
                        Match match = regex.Match(vm.TaxProvision);
                        if (!match.Success)
                            ModelState.AddModelError("TaxProvision", Resource.ErrorRegexLegents);
                    }
                }

                if (ModelState.IsValid)
                {
                    LegendInvoice NewLegend = new LegendInvoice();

                    NewLegend.UpdateLegentInvoice(vm, CurrentUserId, true, CurrentCompanyId);

                    _LegendInvoiceRepository.Add(NewLegend);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = string.Format("{0} {1}", Resource.Add, Resource.Legend);
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/LegendInvoice/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }


        public ActionResult Edit(int Id)
        {
            LegendInvoiceVM vm ;
            try
            {
                var data = _LegendInvoiceRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");

                vm = new LegendInvoiceVM(data);
            }

            catch 
            {
                return RedirectToAction("Index");
            }
            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Edit, Resource.Legend,vm.Name);
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/LegendInvoice/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create",vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LegendInvoiceVM vm)
        {
            
            try
            {
                var data = _LegendInvoiceRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

                if (data == null)
                    return RedirectToAction("Index");


                if (vm != null)
                {
                    if (vm.TaxProvision!=null && vm.TaxProvision.Trim().Length > 0)
                    {
                        Regex regex = new Regex("[A-Z]");
                        Match match = regex.Match(vm.TaxProvision);
                        if (!match.Success)
                            ModelState.AddModelError("TaxProvision", Resource.ErrorRegexLegents);
                    }
                }


                if (ModelState.IsValid)
                {
                    data.UpdateLegentInvoice(vm, CurrentUserId, false, CurrentCompanyId);
                    _LegendInvoiceRepository.Edit(data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }

            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = string.Format("{0} {1}: {2}", Resource.Edit, Resource.Legend, vm.Name);
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/LegendInvoice/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        #endregion

    }
}