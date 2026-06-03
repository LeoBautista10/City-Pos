using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class BuyerController : BaseController
    { 
        #region Propierties
        private readonly IEntityBaseRepository<Model.Buyers> _BuyersRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public BuyerController(IEntityBaseRepository<Model.Buyers> BuyersRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _BuyersRepository = BuyersRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<BuyersVM> list = new List<BuyersVM>();
            try
            {
                var Data = _BuyersRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);

                foreach (var item in Data)
                    list.Add(new BuyersVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo Comprador;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
             

            return View("Index", list);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Buyer + "/" + Resource.Logistic_Coor;
            ViewBag.Action = "Create"; 

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BuyersVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Buyer + "/" + Resource.Logistic_Coor;
            try

            {
                if (_BuyersRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Name", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Model.Buyers newBuyers = new Model.Buyers();
                    newBuyers.UpdateBuyer(vm, CurrentUserId, CurrentCompanyId, true);
                    _BuyersRepository.Add(newBuyers);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch(Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create"; 


            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {


            BuyersVM Model = new BuyersVM();

            try
            {
                var updateBuyersRepository = _BuyersRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateBuyersRepository == null)
                    return RedirectToAction("Index");

                Model = new BuyersVM(updateBuyersRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Buyer + "/" + Resource.Logistic_Coor + ": " + Model.Name;
            ViewBag.Action = "Edit"; 

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BuyersVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Buyer + "/" + Resource.Logistic_Coor + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateBuyersRepository = _BuyersRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateBuyersRepository == null)
                    return RedirectToAction("Index");

                if (_BuyersRepository.CodeExists(vm.Name, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);



                if (ModelState.IsValid)
                {
                    updateBuyersRepository.UpdateBuyer(vm, CurrentUserId, CurrentCompanyId, false);
                    _BuyersRepository.Edit(updateBuyersRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); } 

            return View("Create", vm);
        }
        #endregion
    }
}