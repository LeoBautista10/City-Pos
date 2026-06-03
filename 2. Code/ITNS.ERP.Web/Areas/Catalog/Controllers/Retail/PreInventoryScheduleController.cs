using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog.POS;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.POS
{
    public class PreInventoryScheduleController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<PreInventorySchedule> _PreInventoryScheduleRepository;
        private readonly IEntityBaseRepository<PreInventoryScheduleGroup2> _PreInventoryScheduleGroup2Repository;
        protected readonly IComboBox _IComboBox;

        #endregion
        #region Constructor

        public PreInventoryScheduleController(
            IEntityBaseRepository<PreInventorySchedule> PreInventoryScheduleRepository,
             IEntityBaseRepository<PreInventoryScheduleGroup2> PreInventoryScheduleGroup2Repository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _PreInventoryScheduleRepository = PreInventoryScheduleRepository;
            _PreInventoryScheduleGroup2Repository = PreInventoryScheduleGroup2Repository;
            _IComboBox = IComboBox;
        }

        #endregion

        #region actions

        // GET: Catalog/PreInventorySchedule
        public ActionResult Index()
        {
            ICollection<PreInventoryScheduleVM> lista = new List<PreInventoryScheduleVM>();
            try
            {
                var dato = _PreInventoryScheduleRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in dato)
                    lista.Add(new PreInventoryScheduleVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo PreInventoryScheduleVM;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionMenuUrl = "/Catalog/PreInventorySchedule/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lista);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Add + " " + Resource.PreinvetoryShedule;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/PreInventorySchedule/Index";
            ViewBag.ActionMenuOperation = "Write";

            GetViewBags();

            return View("Create");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [CustomActionFilter]
        public ActionResult Create(PreInventoryScheduleVM Model)
        {
            ViewBag.Title = Resource.Add + " " + Resource.PreinvetoryShedule;
            ViewBag.Action = "Create";
            try
            {


                if (ModelState.IsValid)
                {
                    PreInventorySchedule newPreInventorySchedule = new PreInventorySchedule
                    {
                        Day = (DayOfWeek)Model.Day,
                        Cat_GroupId_Fk = (int)Model.Cat_GroupId,
                        Created_User = CurrentUserId,
                        Created_Date = DateTime.Now,
                        Cat_CompanyId_FK = CurrentCompanyId,
                        Active = Model.Active
                    };
                    _PreInventoryScheduleRepository.Add(newPreInventorySchedule);
                    if (Model.IdsGroup2 != null)
                    {
                        foreach (var item in Model.IdsGroup2)
                        {
                            PreInventoryScheduleGroup2 newPreInventoryScheduleGroup2 = new PreInventoryScheduleGroup2
                            {
                                Cat_PreInventoryScheduleId_Fk = newPreInventorySchedule.Id,
                                Cat_SubGroupId_Fk = item,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };
                            _PreInventoryScheduleGroup2Repository.Add(newPreInventoryScheduleGroup2);
                        }
                    }




                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
                throw;
            }

            ViewBag.ActionMenuUrl = "/Catalog/PreInventorySchedule/Index";
            ViewBag.ActionMenuOperation = "Write";
            GetViewBags();
            return View("Create", Model);
        }

        public ActionResult Edit(int Id)
        {
            var PreInventoryScheduleRepository = _PreInventoryScheduleRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (PreInventoryScheduleRepository == null)
                return RedirectToAction("Index");

            PreInventoryScheduleVM Model = new PreInventoryScheduleVM(PreInventoryScheduleRepository);

            ViewBag.Title = Resource.Edit + " " + Resource.PreinvetoryShedule;
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/PreInventorySchedule/Index";
            ViewBag.ActionMenuOperation = "Edit";
            GetViewBags();
            return View("Create", Model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Edit(PreInventoryScheduleVM Model)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.PreinvetoryShedule;
            ViewBag.Action = "Edit";

            try
            {
                var PreInventoryScheduleRepository = _PreInventoryScheduleRepository.GetSingle(a => a.Id == Model.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (PreInventoryScheduleRepository == null)
                    return RedirectToAction("Index");



                if (ModelState.IsValid)
                {

                    _PreInventoryScheduleGroup2Repository.DeleteWhere(a => a.Cat_PreInventoryScheduleId_Fk == PreInventoryScheduleRepository.Id);

                    PreInventoryScheduleRepository.Day = (DayOfWeek)Model.Day;
                    PreInventoryScheduleRepository.Cat_GroupId_Fk = (int)Model.Cat_GroupId;
                    PreInventoryScheduleRepository.Active = Model.Active;
                    PreInventoryScheduleRepository.Modified_Date = DateTime.Now;
                    PreInventoryScheduleRepository.Modified_User = CurrentUserId;


                    _PreInventoryScheduleRepository.Edit(PreInventoryScheduleRepository);

                    if (Model.IdsGroup2 != null)
                    {
                        foreach (var item in Model.IdsGroup2)
                        {
                            PreInventoryScheduleGroup2 newPreInventoryScheduleGroup2 = new PreInventoryScheduleGroup2
                            {
                                Cat_PreInventoryScheduleId_Fk = PreInventoryScheduleRepository.Id,
                                Cat_SubGroupId_Fk = item,
                                Created_User = CurrentUserId,
                                Created_Date = DateTime.Now
                            };
                            _PreInventoryScheduleGroup2Repository.Add(newPreInventoryScheduleGroup2);
                        }
                    }

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Catalog/PreInventorySchedule/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        #endregion


        #region private

        private void GetViewBags()
        {
            var cultureInfo = new CultureInfo("es-ES");

            ViewBag.Days = Enum.GetValues(typeof(DayOfWeek))
                               .Cast<DayOfWeek>()
                               .Select(day => new SelectListItem
                               {
                                   Value = ((int)day).ToString(),
                                   Text = cultureInfo.DateTimeFormat.GetDayName(day)
                               })
                               .ToList();

            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
        }




        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }


        #endregion


    }
}