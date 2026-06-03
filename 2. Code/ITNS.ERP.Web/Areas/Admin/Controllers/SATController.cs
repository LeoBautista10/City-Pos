using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class SATController : BaseController
    {
        // GET: Admin/SAT
        #region Propiedades SAT Repository's
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethod;
        private readonly IEntityBaseRepository<SAT_TypeDocument> _TypeDocumentRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _TypeRelationRepository;
        private readonly IEntityBaseRepository<SAT_UseCFDI> _UseCFDIRepository;
        private readonly IEntityBaseRepository<SAT_WayToPay> _WayToPayRepository;
        private readonly IComboBox _ComboBoxExtensiones;
        #endregion

        #region Constructor general para los SAT Repository's
        public SATController(
              IEntityBaseRepository <SAT_PaymentMethod> SAT_PaymentMethod
            , IComboBox ComboBoxExtensiones
            , IEntityBaseRepository<SAT_TypeDocument> TypeDocumentRepository
            , IEntityBaseRepository<SAT_TypeRelation> TypeRelationRepository
            , IEntityBaseRepository<SAT_UseCFDI> UseCFDIRpositry
            , IEntityBaseRepository<SAT_WayToPay> WayToPayRepository
            , IUnitOfWork _unitOfWork): base(_unitOfWork)
        {
            _SAT_PaymentMethod = SAT_PaymentMethod;
            _ComboBoxExtensiones = ComboBoxExtensiones;
            _TypeDocumentRepository = TypeDocumentRepository;
            _TypeRelationRepository = TypeRelationRepository;
            _UseCFDIRepository = UseCFDIRpositry;
            _WayToPayRepository = WayToPayRepository;
        }
        #endregion

        #region Acciones SAT_PaymentMethod

        public ActionResult Index_SAT_PaymentMethod()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var data = _SAT_PaymentMethod.GetAll();
                foreach (var item in data)
                {
                    lista.Add(new GenericCatalogVM(item));
                }
            }
            catch{}
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_PaymentMethod";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.MethodCreate = "Create_SAT_PaymentMethod";
            ViewBag.MethodEdit = "Edit_SAT_PaymentMethod";
            ViewBag.Title = Resource.SATPaymentMethod;

            return View("Index", lista);
        }

        public ActionResult Create_SAT_PaymentMethod()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATPaymentMethod;
            ViewBag.Action = "Create_SAT_PaymentMethod";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_PaymentMethod";
            ViewBag.ActionExit = "Index_SAT_PaymentMethod";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create_SAT_PaymentMethod(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATPaymentMethod;
            ViewBag.Action = "Create_SAT_PaymentMethod";
            try
            {
                if (_SAT_PaymentMethod.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    SAT_PaymentMethod newSATPaymentMethod = new SAT_PaymentMethod();
                    newSATPaymentMethod.UpdateSATPaymentMethod(Model, CurrentUserId, CurrentCompanyId, true);
                    _SAT_PaymentMethod.Add(newSATPaymentMethod);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_PaymentMethod");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Admin/SAT/Index_SAT_PaymentMethod";
            ViewBag.Group = _ComboBoxExtensiones.GetGroup(CurrentCompanyId, true);
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionExit = "Index_SAT_PaymentMethod";

            return View("Create", Model);
        }

        public ActionResult Edit_SAT_PaymentMethod(int Id)
        {
            var UpdateSATPaymentMethod = _SAT_PaymentMethod.GetAll().FirstOrDefault(a => a.Id == Id);
            if (UpdateSATPaymentMethod == null)
                return RedirectToAction("Index_SAT_PaymentMethod");

            GenericCatalogVM Model = new GenericCatalogVM(UpdateSATPaymentMethod);

            ViewBag.Title = Resource.Edit + " " + Resource.SATPaymentMethod + ": " + Model.Name;
            ViewBag.Action = "Edit_SAT_PaymentMethod";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_PaymentMethod";
            ViewBag.ActionExit = "Index_SAT_PaymentMethod";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit_SAT_PaymentMethod(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.SATPaymentMethod + ": " + Model.Name;
            ViewBag.ActionMenuUrl = "/Admin/AccountItemType/Index";
            ViewBag.Action = "Edit_SAT_PaymentMethod";

            try
            {
                var UpdateSATPaymentMethod = _SAT_PaymentMethod.GetSingle(a => a.Id == Model.Id);
                if (UpdateSATPaymentMethod == null)
                    return RedirectToAction("Index_SAT_PaymentMethod");

                if (ModelState.IsValid)
                {
                    UpdateSATPaymentMethod.UpdateSATPaymentMethod(Model, CurrentUserId, CurrentCompanyId, true);
                    _SAT_PaymentMethod.Edit(UpdateSATPaymentMethod);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_PaymentMethod");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_PaymentMethod";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionExit = "Index_SAT_PaymentMethod";

            return View("Create", Model);
        }
        #endregion


        #region Acciones SAT_TypeDocument
        public ActionResult Index_SAT_TypeDocument()
        {
            ICollection<GenericCatalogVM> list = new List<GenericCatalogVM>();
            try
            {
                var data = _TypeDocumentRepository.GetAll();
                foreach (var item in data)
                {
                    list.Add(new GenericCatalogVM(item));
                }
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_TypeDocument";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.MethodCreate = "Create_SAT_TypeDocument";
            ViewBag.MethodEdit = "Edit_SAT_TypeDocument";
            ViewBag.Title = Resource.SATTypeDocument;

            return View("Index", list);
        }

        public ActionResult Create_SAT_TypeDocument()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATTypeDocument;
            ViewBag.Action = "Create_SAT_TypeDocument";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_TypeDocument";
            ViewBag.ActionExit = "Index_SAT_TypeDocument";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create_SAT_TypeDocument(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATTypeDocument;
            ViewBag.Action = "Create_SAT_TypeDocument";
            try
            {
                if (_TypeDocumentRepository.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    SAT_TypeDocument newSATTypeDocument = new SAT_TypeDocument();
                    newSATTypeDocument.UpdateSAT_TypeDocument(Model, CurrentUserId, true);
                    _TypeDocumentRepository.Add(newSATTypeDocument);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_TypeDocument");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Admin/SAT/Index_SAT_TypeDocument";
            ViewBag.Group = _ComboBoxExtensiones.GetGroup(CurrentCompanyId, true);
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionExit = "Index_SAT_TypeDocument";

            return View("Create", Model);
        }

        public ActionResult Edit_SAT_TypeDocument(int Id)
        {
            var UpdateSAT_TypeDocument = _TypeDocumentRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (UpdateSAT_TypeDocument == null)
                return RedirectToAction("Index_SAT_TypeDocument");

            GenericCatalogVM Model = new GenericCatalogVM(UpdateSAT_TypeDocument);

            ViewBag.Title = Resource.Edit + " " + Resource.SATTypeDocument + ": " + Model.Name;
            ViewBag.Action = "Edit_SAT_TypeDocument";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_TypeDocument";
            ViewBag.ActionExit = "Index_SAT_TypeDocument";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit_SAT_TypeDocument(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.SATTypeDocument + ": " + Model.Name;
            ViewBag.ActionMenuUrl = "/Admin/AccountItemType/Index";
            ViewBag.Action = "Edit_SAT_TypeDocument";

            try
            {
                var UpdateSAT_typeDocument = _TypeDocumentRepository.GetSingle(a => a.Id == Model.Id);
                if (UpdateSAT_typeDocument == null)
                    return RedirectToAction("Index_SAT_TypeDocument");

                if (ModelState.IsValid)
                {
                    UpdateSAT_typeDocument.UpdateSAT_TypeDocument(Model, CurrentUserId, true);
                    _TypeDocumentRepository.Edit(UpdateSAT_typeDocument);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_TypeDocument");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_TypeDocument";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionExit = "Index_SAT_TypeDocument";

            return View("Create", Model);
        }
        #endregion


        #region Acciones SAT_TypeRelation
        public ActionResult Index_SAT_TypeRelation()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var data = _TypeRelationRepository.GetAll();
                foreach (var item in data)
                {
                    lista.Add(new GenericCatalogVM(item));
                }
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_TypeRelation";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.MethodCreate = "Create_SAT_TypeRelation";
            ViewBag.MethodEdit = "Edit_SAT_TypeRelation";
            ViewBag.Title = Resource.SATTypeRelation;

            return View("Index", lista);
        }

        public ActionResult Create_SAT_TypeRelation()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATTypeRelation;
            ViewBag.Action = "Create_SAT_TypeRelation";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_TypeRelation";
            ViewBag.ActionExit = "Index_SAT_TypeRelation";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create_SAT_TypeRelation(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATTypeRelation;
            ViewBag.Action = "Create_SAT_TypeRelation";
            try
            {
                if (_TypeRelationRepository.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    SAT_TypeRelation newSATTypeRelation = new SAT_TypeRelation();
                    newSATTypeRelation.UpdateSAT_TypeRelation(Model, CurrentUserId, true);
                    _TypeRelationRepository.Add(newSATTypeRelation);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_TypeRelation");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Admin/SAT/Index_SAT_TypeRelation";
            ViewBag.Group = _ComboBoxExtensiones.GetGroup(CurrentCompanyId, true);
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionExit = "Index_SAT_TypeRelation";

            return View("Create", Model);
        }

        public ActionResult Edit_SAT_TypeRelation(int Id)
        {
            var UpdateSAT_TypeRelation = _TypeRelationRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (UpdateSAT_TypeRelation == null)
                return RedirectToAction("Index_SAT_TypeRelation");

            GenericCatalogVM Model = new GenericCatalogVM(UpdateSAT_TypeRelation);

            ViewBag.Title = Resource.Edit + " " + Resource.SATTypeRelation + ": " + Model.Name;
            ViewBag.Action = "Edit_SAT_TypeRelation";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_WayToPay";
            ViewBag.ActionExit = "Index_SAT_TypeRelation";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit_SAT_TypeRelation(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.SATTypeRelation + ": " + Model.Name;
            ViewBag.ActionMenuUrl = "/Admin/AccountItemType/Index";
            ViewBag.Action = "Edit_SAT_TypeRelation";

            try
            {
                var UpdateSAT_TypeRelation = _TypeRelationRepository.GetSingle(a => a.Id == Model.Id);
                if (UpdateSAT_TypeRelation == null)
                    return RedirectToAction("Index_SAT_TypeRelation");

                if (ModelState.IsValid)
                {
                    UpdateSAT_TypeRelation.UpdateSAT_TypeRelation(Model, CurrentUserId, true);
                    _TypeRelationRepository.Edit(UpdateSAT_TypeRelation);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_TypeRelation");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_TypeRelation";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionExit = "Index_SAT_TypeRelation";

            return View("Create", Model);
        }
        #endregion

      
        #region Acciones SAT UseCFDI
        public ActionResult Index_SAT_UseCFDI()
        {
            ICollection<SAT_UseCFDI_VM> list = new List<SAT_UseCFDI_VM>();
            try
            {
                var data = _UseCFDIRepository.GetAll();
                foreach (var item in data)
                {
                    list.Add(new SAT_UseCFDI_VM(item));
                }
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_UseCFDI";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.MethodCreate = "Create_SAT_UseCFDI";
            ViewBag.MethodEdit = "Edit_SAT_UseCFDI";
            ViewBag.Title = Resource.SATUseCFDI;

            return View("Index", list);
        }

        public  ActionResult Create_SAT_UseCFDI()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATUseCFDI;
            ViewBag.Action = "Create_SAT_UseCFDI";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_UseCFDI";
            ViewBag.ActionExit = "Index_SAT_UseCFDI";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create_SAT_UseCFDI(SAT_UseCFDI_VM Model)
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATUseCFDI;
            ViewBag.Action = "Create_SAT_UseCFDI";

            try
            {
                if (_UseCFDIRepository.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    SAT_UseCFDI newSAT_UseCFDI = new SAT_UseCFDI();
                    newSAT_UseCFDI.UpdateSAT_UseCFDI(Model, CurrentUserId, true);
                    _UseCFDIRepository.Add(newSAT_UseCFDI);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_UseCFDI");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
          
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_UseCFDI";
            ViewBag.ActionExit = "Index_SAT_UseCFDI";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create", Model);
        }

        public ActionResult Edit_SAT_UseCFDI(int Id)
        {           
            var UpdateSAT_UseCFDI = _UseCFDIRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (UpdateSAT_UseCFDI == null)
                return RedirectToAction("Index_SAT_UseCFDI");

            SAT_UseCFDI_VM Model = new SAT_UseCFDI_VM(UpdateSAT_UseCFDI);

            ViewBag.Title = Resource.Edit + " " + Resource.SATUseCFDI + ": " + Model.Name;
            ViewBag.Action = "Edit_SAT_UseCFDI";

            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_UseCFDI";
            ViewBag.ActionExit = "Index_SAT_UseCFDI";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit_SAT_UseCFDI(SAT_UseCFDI_VM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.SATUseCFDI + ": " + Model.Name;
            ViewBag.ActionMenuUrl = "/Admin/AccountItemType/Index";
            ViewBag.Action = "Edit_SAT_UseCFDI";

            try
            {
                var UpdateSAT_UseCFDI = _UseCFDIRepository.GetSingle(a => a.Id == Model.Id);
                if (UpdateSAT_UseCFDI == null)
                    return RedirectToAction("Index_SAT_UseCFDI");

                if (ModelState.IsValid)
                {
                    UpdateSAT_UseCFDI.UpdateSAT_UseCFDI(Model, CurrentUserId, true);
                    _UseCFDIRepository.Edit(UpdateSAT_UseCFDI);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_UseCFDI");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_UseCFDI";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionExit = "Index_SAT_UseCFDI";

            return View("Create", Model);
        }
        #endregion

        
        #region Acciones SAT WayToPay
        public ActionResult Index_SAT_WayToPay()
        {
            ICollection<GenericCatalogVM> lista = new List<GenericCatalogVM>();
            try
            {
                var data = _WayToPayRepository.GetAll();
                foreach (var item in data)
                {
                    lista.Add(new GenericCatalogVM(item));
                }
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_WayToPay";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.MethodCreate = "Create_SAT_WayToPay";
            ViewBag.MethodEdit = "Edit_SAT_WayToPay";
            ViewBag.Title = Resource.SATWayToPay;

            return View("Index", lista);
        }

        public ActionResult Create_SAT_WayToPay()
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATWayToPay;
            ViewBag.Action = "Create_SAT_WayToPay";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_WayToPay";
            ViewBag.ActionExit = "Index_SAT_WayToPay";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Create_SAT_WayToPay(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Catalog + ":" + Resource.Add + " " + Resource.SATWayToPay;
            ViewBag.Action = "Create_SAT_WayToPay";
            try
            {
                if (_WayToPayRepository.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    SAT_WayToPay newSAT_WayToPay = new SAT_WayToPay();
                    newSAT_WayToPay.UpdateSAT_WayToPay(Model, CurrentUserId, true);
                    _WayToPayRepository.Add(newSAT_WayToPay);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_WayToPay");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Group = _ComboBoxExtensiones.GetGroup(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_WayToPay";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionExit = "Index_SAT_WayToPay";

            return View("Create", Model);
        }

        public ActionResult Edit_SAT_WayToPay(int Id)
        {
            var UpdateSAT_WaytoPay = _WayToPayRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (UpdateSAT_WaytoPay == null)
                return RedirectToAction("Index_SAT_WayToPay");

            GenericCatalogVM Model = new GenericCatalogVM(UpdateSAT_WaytoPay);

            ViewBag.Title = Resource.Edit + " " + Resource.SATWayToPay + ": " + Model.Name;
            ViewBag.Action = "Edit_SAT_WayToPay";
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_WayToPay";
            ViewBag.ActionExit = "Index_SAT_WayToPay";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit_SAT_WayToPay(GenericCatalogVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.SATWayToPay + ": " + Model.Name;
            ViewBag.ActionMenuUrl = "/Admin/AccountItemType/Index";
            ViewBag.Action = "Edit_SAT_WayToPay";

            try
            {
                var UpdateSAT_WayToPay = _WayToPayRepository.GetSingle(a => a.Id == Model.Id);
                if (UpdateSAT_WayToPay == null)
                    return RedirectToAction("Index_SAT_WayToPay");

                if (ModelState.IsValid)
                {
                    UpdateSAT_WayToPay.UpdateSAT_WayToPay(Model, CurrentUserId, true);
                    _WayToPayRepository.Edit(UpdateSAT_WayToPay);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index_SAT_WayToPay");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Admin/SAT/Index_SAT_WayToPay";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionExit = "Index_SAT_WayToPay";

            return View("Create", Model);
        }
        #endregion
    }
}