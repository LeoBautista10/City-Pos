using iTextSharp.text;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Admin;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Web.Helpers;
using Utilities = ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class NotificationTemplateController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        #endregion

        #region Constructor
        public NotificationTemplateController(
            IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Admin/NotificationTemplate/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<NotificationTemplateVM> result = new List<NotificationTemplateVM>();
            try
            {
                foreach (var item in _NotificationTemplateRepository.GetAll())
                    result.Add(new NotificationTemplateVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Notification;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Admin/NotificationTemplate/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.New + " " + Resource.NotificationTemplate;
            ViewBag.Action = "Create";

            return View("NotificationTemplate");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(NotificationTemplateVM vm, HttpPostedFileBase SpanishUpload, HttpPostedFileBase EnglishUpload)
        {
            try
            {
                if (_NotificationTemplateRepository.NotificationTemplateExists(vm.Template))
                    ModelState.AddModelError("Template", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    if (SpanishUpload != null)
                        vm.SpanishLegend = SpanishUpload.FileName;

                    if (EnglishUpload != null)
                        vm.EnglishLegend = EnglishUpload.FileName;

                    NotificationTemplate NewNotificationTemplate = new NotificationTemplate();
                    NewNotificationTemplate.UpdateNotificationTemplate(vm, CurrentUserId, true);

                    #region UploadLegends
                    if (SpanishUpload != null)
                    {
                        string PathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "MailLegends", NewNotificationTemplate.Id.ToString());
                        Directory.CreateDirectory(PathString);

                        string FIleName = Path.GetFileName(SpanishUpload.FileName);
                        string PshycalPath = Path.Combine(PathString, FIleName);
                        SpanishUpload.SaveAs(PshycalPath);
                    }

                    if (EnglishUpload != null)
                    {
                        string PathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "MailLegends", NewNotificationTemplate.Id.ToString());
                        Directory.CreateDirectory(PathString);

                        string FIleName = Path.GetFileName(EnglishUpload.FileName);
                        string PshycalPath = Path.Combine(PathString, FIleName);
                        EnglishUpload.SaveAs(PshycalPath);
                    }
                    #endregion

                    _NotificationTemplateRepository.Add(NewNotificationTemplate);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Admin/NotificationTemplate/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.New + " " + Resource.NotificationTemplate;
            ViewBag.Action = "Create";

            return View("NotificationTemplate", vm);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Admin/NotificationTemplate/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var UpdateNotificationTemplate = _NotificationTemplateRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                if (UpdateNotificationTemplate == null)
                    return RedirectToAction("Index");

                NotificationTemplateVM NotificationTemplate = new NotificationTemplateVM(UpdateNotificationTemplate);

                ViewBag.Title = Resource.Edit + " " + Resource.NotificationTemplate + ": " + NotificationTemplate.Template;
                ViewBag.Action = "Edit";

                return View("NotificationTemplate", NotificationTemplate);
            }
            catch { return RedirectToAction("Index"); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(NotificationTemplateVM vm, HttpPostedFileBase SpanishUpload, HttpPostedFileBase EnglishUpload)
        {
            try
            {
                var UpdateNotificationTemplate = _NotificationTemplateRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (UpdateNotificationTemplate == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    if (SpanishUpload != null)
                        vm.SpanishLegend = SpanishUpload.FileName;
                    else if(UpdateNotificationTemplate.SpanishLegend != null && UpdateNotificationTemplate.SpanishLegend != "")
                    {
                        vm.SpanishLegend = UpdateNotificationTemplate.SpanishLegend;
                    }

                    if (EnglishUpload != null)
                        vm.EnglishLegend = EnglishUpload.FileName;
                    else if(UpdateNotificationTemplate.EnglishLegend != null && UpdateNotificationTemplate.EnglishLegend != "")
                    {
                        vm.EnglishLegend = UpdateNotificationTemplate.EnglishLegend;
                    }

                    UpdateNotificationTemplate.UpdateNotificationTemplate(vm, CurrentUserId, true);

                    #region UploadLegends
                    if (SpanishUpload != null)
                    {
                        string PathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "MailLegends", UpdateNotificationTemplate.Id.ToString());
                        Directory.CreateDirectory(PathString);

                        string FIleName = Path.GetFileName(SpanishUpload.FileName);
                        string PshycalPath = Path.Combine(PathString, FIleName);
                        SpanishUpload.SaveAs(PshycalPath);
                    }

                    if(EnglishUpload != null)
                    {
                        string PathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "MailLegends", UpdateNotificationTemplate.Id.ToString());
                        Directory.CreateDirectory(PathString);

                        string FIleName = Path.GetFileName(EnglishUpload.FileName);
                        string PshycalPath = Path.Combine(PathString, FIleName);
                        EnglishUpload.SaveAs(PshycalPath);
                    }
                    #endregion

                    _NotificationTemplateRepository.Edit(UpdateNotificationTemplate);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Admin/NotificationTemplate/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.NotificationTemplate + ": " + vm.Template;
            ViewBag.Action = "Edit";

            return View("NotificationTemplate", vm);
        }

        public ActionResult Detail(int Id)
        {
            ViewBag.ActionMenuUrl = "/Admin/NotificationTemplate/Index";
            ViewBag.ActionMenuOperation = "Detail";

            try
            {
                var UpdateNotificationTemplate = _NotificationTemplateRepository.GetAll().FirstOrDefault(a => a.Id == Id);
                if (UpdateNotificationTemplate == null)
                    return RedirectToAction("Index");

                NotificationTemplateVM NotificationTemplate = new NotificationTemplateVM(UpdateNotificationTemplate);

                ViewBag.Title = Resource.Detail + " " + Resource.NotificationTemplate + ": " + NotificationTemplate.Template;
                ViewBag.Action = "Detail";

                return View("NotificationTemplate", NotificationTemplate);
            }
            catch { return RedirectToAction("Index"); }
        }

        public FileResult DownloadSpanish(int Id)
        {
            var file = _NotificationTemplateRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            string PathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "MailLegends", Id.ToString());

            string FullPath = Path.Combine(PathString, file.SpanishLegend);

            byte[] fileBytes = System.IO.File.ReadAllBytes(FullPath);
            string fileName = file.SpanishLegend;
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }

        public FileResult DownloadEnglish(int Id)
        {
            var file = _NotificationTemplateRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            string PathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "MailLegends", Id.ToString());

            string FullPath = Path.Combine(PathString, file.EnglishLegend);

            byte[] fileBytes = System.IO.File.ReadAllBytes(FullPath);
            string fileName = file.EnglishLegend;
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        #endregion
    }
}