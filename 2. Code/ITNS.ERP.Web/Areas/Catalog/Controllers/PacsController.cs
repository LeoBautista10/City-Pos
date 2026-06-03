using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class PacsController : BaseController
    {

        #region Propierties
        private readonly IEntityBaseRepository<Model.ConfigPACS> _ConfigPacsRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public PacsController(IEntityBaseRepository<Model.ConfigPACS> ConfigPacsRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ConfigPacsRepository = ConfigPacsRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            List<ConfigPACsVM> LstData = new List<ConfigPACsVM>();
            try
            {
                var PacsData = _ConfigPacsRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                                    .AsNoTracking()
                                                    .ToList();

                foreach (var item in PacsData)
                    LstData.Add(new ConfigPACsVM(item));

            }
            catch (Exception)
            {

            }
            //ViewBag.ActionMenuUrl = "Catalog/Pacs/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            return View(LstData);
        }

        public ActionResult Create()
        {

            ViewBag.Action = "Create";
            ViewBag.Pacs = PACs();
            //ViewBag.ActionMenuUrl = "Catalog/Pacs/Index";
            //ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = string.Format("{0} PAC", Resource.Create);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ConfigPACsVM vm)
        {
            try
            {
              
                    if (ModelState.IsValid)
                    {
                        Model.ConfigPACS newConfigPac = new Model.ConfigPACS();
                        newConfigPac.UpdatePAcs(vm, CurrentUserId, CurrentCompanyId, true);
                        _ConfigPacsRepository.Add(newConfigPac);
                        _unitOfWork.Commit();

                        return RedirectToAction("Index");
                    }
                
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} PAC", Resource.Create);
            //ViewBag.ActionMenuUrl = "Catalog/Pacs/Index";
            //ViewBag.ActionMenuOperation = "Write";
            ViewBag.Pacs = PACs();
            return View(vm);
        }
    
        
        public ActionResult Edit(int Id)
        {
            ConfigPACsVM vm = new ConfigPACsVM();
            try
            {
                var DataPac = _ConfigPacsRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataPac == null)
                    return RedirectToAction("Index");

                vm = new ConfigPACsVM(DataPac);
            }
            catch (Exception)
            {

                
            }
            ViewBag.Action = "Edit";

            //ViewBag.ActionMenuUrl = "Catalog/Pacs/Index";
            //ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Title = string.Format("{0} PAC", Resource.Edit);
            ViewBag.Pacs = PACs();
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ConfigPACsVM vm)
        {
           
            try
            {
                var DataPac = _ConfigPacsRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (ModelState.IsValid)
                {
                    DataPac.UpdatePAcs(vm, CurrentUserId, CurrentCompanyId, false);
                    _ConfigPacsRepository.Edit(DataPac);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

            }
            catch (Exception)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Action = "Edit";
            ViewBag.Title = string.Format("{0} PAC", Resource.Edit);
            ViewBag.Pacs = PACs();
            //ViewBag.ActionMenuUrl = "Catalog/Pacs/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }
        #endregion
        /*
        // GET: Catalog/Pacs
        public ActionResult Index()
        {
            return View();
        }*/

        #region Private
        private IEnumerable<SelectListItem> PACs()
        {



            List<SelectListItem> lst_pacs = new List<SelectListItem>();

            foreach (PacTimbrado item in Enum.GetValues(typeof(PacTimbrado)))
            {
                lst_pacs.Add(new SelectListItem
                {
                    Value = ((int)item).ToString(),
                    Text = item.ToString()

                });
            }

            return lst_pacs;
        
        }

        #endregion
    }
}