using ITNS.ERP.Controllers;
using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using static ITNS.ERP.Services.Credit.Services.ExecuteScrptSQLService;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class AuditoriaController : BaseController
    {
        #region Properties
        private readonly IExecuteScrptSQLService _ExecuteScrptSQLService;
        private readonly IEntityBaseRepository<CreAuditoriaScripts> _CreAuditoriaScriptsRepository;
        private readonly INotificationServices _NotificationServices;

        #endregion

        #region Constructor
        public AuditoriaController(
              IExecuteScrptSQLService ExecuteScrptSQLService
            , IEntityBaseRepository<CreAuditoriaScripts> CreAuditoriaScriptsRepository
            , INotificationServices NotificationServices
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _NotificationServices = NotificationServices;
            _CreAuditoriaScriptsRepository = CreAuditoriaScriptsRepository;
            _ExecuteScrptSQLService = ExecuteScrptSQLService;
        }
        #endregion

        #region Actions
        // GET: Credit/Auditoria
        public ActionResult Index(bool? Successfull = null)
        {
            ViewBag.Successfull = Successfull;

            var AuditoriaData = _CreAuditoriaScriptsRepository
                .GetAll()
                .OrderByDescending(x=>x.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreAuditoriaVM(x));


            return View(AuditoriaData);
        }

        public ActionResult Create()
        {
            ViewBag.Title =  Resource.Add + " " +"Script" +" "+ Resource.Audit;
            ViewBag.Action = "Create";
            CreAuditoriaVM AuditoriaVM = new CreAuditoriaVM() { Create = true};
            ViewBag.Campos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), AuditoriaVM.Campos);

            return View("Create", AuditoriaVM);
        }
        public ActionResult Consultation()
        {
            ViewBag.Title = Resource.Add + " " + "Script" + " " + Resource.Audit;
            ViewBag.Action = "Consultation";
            CreAuditoriaVM AuditoriaVM = new CreAuditoriaVM() { Create = true };

            ViewBag.Campos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), AuditoriaVM.Campos);
            return View("Consultation", AuditoriaVM);
        }
        [HttpPost]
        public ActionResult Create(CreAuditoriaVM AuditoriaVM)
        {
            ViewBag.Title = Resource.Add + " " + "Script" + " " + Resource.Audit;
            ViewBag.Action = "Create";

            AuditoriaVM.ListaCampos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), AuditoriaVM.Campos).ToList();

            try
            {
                if (ModelState.IsValid)
                {
                    CreAuditoriaScripts Auditoria = new CreAuditoriaScripts()
                    {
                        NombreScript = AuditoriaVM.NameScript,
                        NombreTabla = AuditoriaVM.NameTable,
                        TipoScriptAuditoria = AuditoriaVM.TypeScript,
                        ScriptSQL = AuditoriaVM.ScriptSQL,
                        Campos = AuditoriaVM.Campos?.Any() == true ? string.Join(",", AuditoriaVM.Campos) : null,

                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                    };

                    _CreAuditoriaScriptsRepository.Add(Auditoria);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            AuditoriaVM.ListaCampos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), AuditoriaVM.Campos).ToList();

            return View("Create", AuditoriaVM);
        }

        public ActionResult Edit(int Id)
        {

            ViewBag.Title = Resource.Edit + " " + "Script" + " " + Resource.Audit;
            CreAuditoriaVM Model = new CreAuditoriaVM();

            try
            {
                var updateAuditoriaRepository = _CreAuditoriaScriptsRepository.GetSingle(x => x.Id == Id );
                if (updateAuditoriaRepository == null)
                    return RedirectToAction("Index");

                Model = new CreAuditoriaVM(updateAuditoriaRepository);

            }
            catch
            {
                return RedirectToAction("Index");
            }

            Model.ListaCampos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), Model.Campos).ToList();

            ViewBag.Action = "Edit";
            return View("Create", Model);
        }

        [HttpPost]
        public ActionResult Edit(CreAuditoriaVM AuditoriaVM)
        {
            ViewBag.Title = Resource.Edit + " " + "Script" + " " + Resource.Audit;
            ViewBag.Action = "Edit";

            try
            {
                var updateAuditoriaRepository = _CreAuditoriaScriptsRepository.GetSingle(a => a.Id == AuditoriaVM.Id);
                if (updateAuditoriaRepository == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    updateAuditoriaRepository.NombreScript = AuditoriaVM.NameScript;
                    updateAuditoriaRepository.NombreTabla = AuditoriaVM.NameTable;
                    updateAuditoriaRepository.TipoScriptAuditoria = AuditoriaVM.TypeScript;
                    updateAuditoriaRepository.ScriptSQL = AuditoriaVM.ScriptSQL;
                    updateAuditoriaRepository.Campos = AuditoriaVM.Campos?.Any() == true ? string.Join(",", AuditoriaVM.Campos) : null;

                    updateAuditoriaRepository.Modified_User = CurrentUserId;
                    updateAuditoriaRepository.Modified_Date = DateTime.Now;

                    _CreAuditoriaScriptsRepository.Edit(updateAuditoriaRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            AuditoriaVM.ListaCampos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), AuditoriaVM.Campos).ToList();

            return View("Create", AuditoriaVM);
        }

        [HttpPost]
        public ActionResult Execute(CreAuditoriaVM AuditoriaVM)
        {
            ViewBag.Title = AuditoriaVM.Create ? Resource.Add + " " + "Script" + " " + Resource.Audit:
                Resource.Edit + " " + "Script" + " " + Resource.Audit;

            string ResultExecute = null;
            ViewBag.Action = AuditoriaVM.Create ? "Create" : "Edit";

            try
            {
                if (ModelState.IsValid)
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        if (AuditoriaVM.Campos ==null || AuditoriaVM.Campos.Count() == 0)
                        {
                            ResultExecute = _ExecuteScrptSQLService.ExecuteCreScript(
                                _context,
                                AuditoriaVM.TypeScript,
                                AuditoriaVM.ScriptSQL,
                                AuditoriaVM.NameScript,
                                AuditoriaVM.NameTable
                                );
                        }
                        else
                        {
                            ResultExecute = _ExecuteScrptSQLService.ExecuteCreScript(
                                 _context,
                                 AuditoriaVM.TypeScript,
                                 AuditoriaVM.ScriptSQL,
                                 AuditoriaVM.NameScript,
                                 AuditoriaVM.NameTable,
                                 string.Join(",", AuditoriaVM.Campos)
                                 );
                        }
                    }
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            AuditoriaVM.ListaCampos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), AuditoriaVM.Campos).ToList();

            ViewBag.Execute = ResultExecute;
            return View("Create", AuditoriaVM);
        }

        [HttpPost]
        public ActionResult ExecuteA(CreAuditoriaVM AuditoriaVM)
        {
            ViewBag.Title = Resource.Consultation;

            string ResultExecute = null;
            ViewBag.Action = "Consultation";

            try
            {
                if (ModelState.IsValid)
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        if (AuditoriaVM.Campos == null || AuditoriaVM.Campos.Count() == 0)
                        {
                            ResultExecute = _ExecuteScrptSQLService.ExecuteCreScript(
                                _context,
                                AuditoriaVM.TypeScript,
                                AuditoriaVM.ScriptSQL,
                                AuditoriaVM.NameScript,
                                AuditoriaVM.NameTable);
                        }
                        else
                        {
                            ResultExecute = _ExecuteScrptSQLService.ExecuteCreScript(
                                _context,
                                AuditoriaVM.TypeScript,
                                AuditoriaVM.ScriptSQL,
                                AuditoriaVM.NameScript,
                                AuditoriaVM.NameTable,
                                string.Join(",", AuditoriaVM.Campos));
                        }


                    }
                }
            }
            catch (Exception ex) { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Campos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), AuditoriaVM.Campos);

            ViewBag.Execute = ResultExecute;
            return View("Consultation", AuditoriaVM);
        }

        public ActionResult Delete(int Id)
        {
            try
            {
                var deleteAuditoriaRepository = _CreAuditoriaScriptsRepository.GetSingle(x => x.Id == Id);
                if (deleteAuditoriaRepository == null)
                    return RedirectToAction("Index");

                _CreAuditoriaScriptsRepository.Delete(deleteAuditoriaRepository);
                _unitOfWork.Commit();
            }
            catch
            {
                return RedirectToAction("Index");
            }


            return RedirectToAction("Index");
        }

        public ActionResult SendExcel()
        {
            bool? Successfull = false;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var DataTable = _ExecuteScrptSQLService.ProcessExecuteCreScrptSQL(_context);

                    if (DataTable == null)
                        Successfull = false;

                    var excelFileName = string.Format("AuditoriaResultados_{0}.xlsx", DateTime.Now.ToString("yyyyMMdd"));
                    var fileBytes = Utilities.DataTableToExcel(DataTable, excelFileName, true);

                    using (var stream = new MemoryStream(fileBytes))
                    {
                        var attachment = new Attachment(stream, excelFileName);


                        var SendEmailsAuditoria = _context.CreParametros.FirstOrDefault(x => x.Nombre == "SendEmailsAuditoria" && x.Categoria == "EmailAuditoria").Valor;
                        if (SendEmailsAuditoria == null)
                            Successfull = false;

                        List<string> to = new List<string>();

                        if (!string.IsNullOrEmpty(SendEmailsAuditoria))
                        {
                            to = SendEmailsAuditoria.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                                            .Select(x => x.Trim())
                                                            .ToList();
                        }
                        Successfull = _NotificationServices.SendCreditServices(to, "Resultados de Auditoría", "Adjunto Excel Credito-Auditoría", new List<Attachment> { attachment });
                    }
                }



            }
            catch
            {

            }

            return RedirectToAction("Index", new { Successfull });
        }

        private void CargarViewBagCampos(List<string> seleccionados)
        {
            ViewBag.Campos = Utilities.GetCatalogSelectList(new ScriptSQL2VM(), seleccionados);
        }


        #endregion
    }
}