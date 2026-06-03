using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit;
using ITNS.ERP.Web.ViewModels.Credit.AppMovil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class AppMovilController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreAppMsgPopup> _CreAppMsgPopupRepository;
        private readonly IEntityBaseRepository<CreAppMsgToSend> _CreAppMsgToSendRepository;
        private readonly IEntityBaseRepository<CrePreguntasFrecuentes> _CrePreguntasFrecuentesRepository;
        private readonly IEntityBaseRepository<CreAppLog> _CreAppLogRepository;


        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;

        #endregion

        #region Constructor 
        public AppMovilController(
              IEntityBaseRepository<CreAppMsgPopup> CreAppMsgPopupRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreAppMsgToSend> CreAppMsgToSendRepository
            , IEntityBaseRepository<CrePreguntasFrecuentes> CrePreguntasFrecuentesRepository
            , IEntityBaseRepository<CreAppLog> CreAppLogRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreClienteRepository = CreClienteRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreAppMsgPopupRepository = CreAppMsgPopupRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreAppMsgToSendRepository = CreAppMsgToSendRepository;
            _CrePreguntasFrecuentesRepository = CrePreguntasFrecuentesRepository;
            _CreAppLogRepository = CreAppLogRepository;
        }
        #endregion

        #region Actions

        #region PopUp
        public ActionResult PopUp(bool? Update = null)
        {
            ViewBag.Update = Update;
            var PopUp = _CreAppMsgPopupRepository
               .GetAll()
               .AsNoTracking()
               .ToList()
               .Select(x => new CreAppMsgPopupVM(x));

            ViewBag.ActionMenuUrl = "/Credit/AppMovil/PopUp";
            ViewBag.ActionMenuOperation = "Detail";

            return View(PopUp);
        }

        public ActionResult PopUpCreate()
        {
            ViewBag.Title = $"{Resource.New}: {Resource.MessageSettings}";

            ViewBag.ActionView = "/Credit/AppMovil/PopUp/Create";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "PopUpCreate";

            return View(new CreAppMsgPopupVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult PopUpCreate(CreAppMsgPopupVM PopUp)
        {

            try
            {
                if (PopUp.CreditoId_FK != null)
                {
                    bool Existe = CreditoExiste(PopUp.CreditoId_FK.Value);
                    if (!Existe)
                        ModelState.AddModelError("CreditoId_FK", $"{Resource.Credit} {Resource.NotFound}");
                }
                if (PopUp.Telefono != null)
                {
                    bool Existe = TelefonoExiste(PopUp.Telefono);
                    if (!Existe)
                        ModelState.AddModelError("Telefono", $"{Resource.Phone} {Resource.NotFound}");
                }
                if (ModelState.IsValid)
                {
                    PopUp.ImgPath = GenerarNombreImg(PopUp.MimeType);

                    CreAppMsgPopup NewPopUp = new CreAppMsgPopup();
                    NewPopUp.UpdatePopup(PopUp, (AppMsgPopupFiltro?)PopUp.Filtro, CurrentUserId, true);
                    _CreAppMsgPopupRepository.Add(NewPopUp);
                    _unitOfWork.Commit();

                    SaveImgPopUp(PopUp.ImagenBase64, PopUp.ImgPath);


                    return RedirectToAction("PopUpEdit", new { PopUpId = NewPopUp.Id, New = true });
                }
            }
            catch (Exception EX)
            {

            }

            ViewBag.Title = $"{Resource.New}: {Resource.PopUp}";

            ViewBag.ActionView = "/Credit/AppMovil/PopUp/Create";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "PopUpCreate";

            return View(PopUp);
        }
        [HttpPost]
        public ActionResult PopUpSend(CreAppMsgPopupVM PopUpVM)
        {
            try
            {
                ViewBag.New = false;
                var PopUp = _CreAppMsgPopupRepository.GetSingle(x => x.Id == PopUpVM.Id);
                if (PopUp == null)
                    return Json(0);


                if (PopUpVM.Telefono == null && PopUpVM.CreditoId_FK == null && PopUpVM.Filtro == null)
                    return Json(1);

                string FullPathImg = GetUrlImgPopUp(PopUp.ImgPath, CurrentCompanyId);

                if (PopUpVM.Filtro != null)
                {
                    var TypeFiltro = (AppMsgPopupFiltro)PopUpVM.Filtro;
                    var Creditos = _CreCreditoRepository.FindBy(x =>
                        TypeFiltro == AppMsgPopupFiltro.Ambos &&
                            (x.Estatus == EstatusCredito.ActivoEnTiempo || x.Estatus == EstatusCredito.ActivoRetraso)
                        || TypeFiltro == AppMsgPopupFiltro.Activos &&
                            x.Estatus == EstatusCredito.ActivoEnTiempo
                        || TypeFiltro == AppMsgPopupFiltro.Retraso &&
                            x.Estatus == EstatusCredito.ActivoRetraso
                    ).ToList();
                    if (Creditos == null)
                        return Json(4);

                    List<CreAppMsgToSend> ToSendList = new List<CreAppMsgToSend>();

                    foreach (var credito in Creditos)
                    {
                        var toSend = new CreAppMsgToSend();
                        toSend.UpdateToSend(credito, PopUp, FullPathImg, CurrentUserId, true);

                        ToSendList.Add(toSend);
                    }

                    _CreAppMsgToSendRepository.AddRange(ToSendList);
                };

                if (PopUpVM.CreditoId_FK != null)
                {
                    var Credito = _CreCreditoRepository
                        .GetSingle(x => x.Id == PopUpVM.CreditoId_FK
                        && (x.Estatus == EstatusCredito.ActivoEnTiempo
                        || x.Estatus == EstatusCredito.ActivoRetraso));

                    if (Credito == null)
                        return Json(2);

                    CreAppMsgToSend ToSend = new CreAppMsgToSend();
                    ToSend.UpdateToSend(Credito, PopUp, FullPathImg, CurrentUserId, true);

                    _CreAppMsgToSendRepository.Add(ToSend);
                }

                if (PopUpVM.Telefono != null)
                {
                    var Credito = _CreCreditoRepository
                        .GetSingle(x => x.Cliente.Telefono == PopUpVM.Telefono
                        && (x.Estatus == EstatusCredito.ActivoEnTiempo
                        || x.Estatus == EstatusCredito.ActivoRetraso));


                    if (Credito == null)
                        return Json(3);

                    CreAppMsgToSend ToSend = new CreAppMsgToSend();
                    ToSend.UpdateToSend(Credito, PopUp, FullPathImg, CurrentUserId, true);

                    _CreAppMsgToSendRepository.Add(ToSend);
                }

                _unitOfWork.Commit();
                return Json(10);
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public ActionResult PopUpEdit(int PopUpId, bool? New = null)
        {
            ViewBag.New = New;
            var PopUp = new CreAppMsgPopupVM(_CreAppMsgPopupRepository.GetSingle(x => x.Id == PopUpId));
            ViewBag.UrlImg = GetUrlImgPopUp(PopUp.ImgPath, CurrentCompanyId);
            ViewBag.Title = $"{Resource.Edit}: {Resource.MessageSettings}";
            ViewBag.ActionView = "/Credit/AppMovil/PopUp/Edit";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "PopUpEdit";

            return View("PopUpCreate", PopUp);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult PopUpEdit(CreAppMsgPopupVM PopUpVM)
        {
            var PopUp = _CreAppMsgPopupRepository.GetSingle(x => x.Id == PopUpVM.Id);

            try
            {
                bool UpdateImg = true;

                if (PopUpVM.CreditoId_FK != null)
                {
                    bool Existe = CreditoExiste(PopUpVM.CreditoId_FK.Value);
                    if (!Existe)
                        ModelState.AddModelError("CreditoId_FK", $"{Resource.Credit} {Resource.NotFound}");
                }
                if (PopUpVM.Telefono != null)
                {
                    bool Existe = TelefonoExiste(PopUpVM.Telefono);
                    if (!Existe)
                        ModelState.AddModelError("Telefono", $"{Resource.Phone} {Resource.NotFound}");
                }

                if (PopUp.ImgPath != null && PopUpVM.ImagenBase64 == null)
                {
                    ModelState["ImagenBase64"]?.Errors.Clear();
                    UpdateImg = false;
                }
                if (ModelState.IsValid)
                {
                    var NombreImg = PopUp.ImgPath.Split('.')[0];

                    PopUpVM.ImgPath = PopUp.ImgPath;
                    if (UpdateImg)
                        PopUpVM.ImgPath = $"{NombreImg}.{PopUpVM.MimeType.Split('/').Last()}";


                    PopUp.UpdatePopup(PopUpVM, (AppMsgPopupFiltro?)PopUpVM.Filtro, CurrentUserId, false);
                    _CreAppMsgPopupRepository.Edit(PopUp);
                    _unitOfWork.Commit();

                    if (UpdateImg)
                        SaveImgPopUp(PopUpVM.ImagenBase64, PopUpVM.ImgPath);

                    return RedirectToAction("PopUp", new { Update = true });
                }
            }
            catch (Exception EX)
            {

            }

            ViewBag.Title = $"{Resource.New}: {Resource.PopUp}";
            ViewBag.UrlImg = GetUrlImgPopUp(PopUp.ImgPath, CurrentCompanyId);
            ViewBag.ActionView = "/Credit/AppMovil/PopUp/Edit";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "PopUpEdit";

            return View("PopUpCreate", PopUpVM);
        }
        #endregion

        #region ShippingStatus
        public ActionResult ShippingStatus()
        {

            ViewBag.ShippingStatus = Utilities.GetEnumSelectList<AppMsgToSendEstatus>();
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            var Shippings = _CreAppMsgToSendRepository
               .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date)
               .AsNoTracking()
               .OrderByDescending(x => x.Created_Date)
               .ToList()
               .Select(x => new CreAppMsgToSendVM(x));

            ViewBag.ActionMenuUrl = "/Credit/AppMovil/ShippingStatus";
            ViewBag.ActionMenuOperation = "Detail";

            return View(Shippings);
        }
        [HttpPost]
        public ActionResult ShippingStatus(DateTime DateStart, DateTime DateEnd, AppMsgToSendEstatus? SendStatusId)
        {
            ViewBag.ShippingStatus = Utilities.GetEnumSelectList<AppMsgToSendEstatus>();
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            var Shippings = _CreAppMsgToSendRepository
               .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                && (!SendStatusId.HasValue || x.Estatus == SendStatusId))
               .AsNoTracking()
               .OrderByDescending(x => x.Created_Date)
               .ToList()
               .Select(x => new CreAppMsgToSendVM(x));

            ViewBag.ActionMenuUrl = "/Credit/AppMovil/ShippingStatus";
            ViewBag.ActionMenuOperation = "Detail";

            return View(Shippings);
        }
        [HttpPost]
        public ActionResult ShippingStatusDelete(List<int> selectedItems, bool selectAllChecked, DateTime DateStart, DateTime DateEnd, AppMsgToSendEstatus? SendStatusI)
        {

            try
            {
                if (selectedItems == null || !selectedItems.Any())
                    return Json(1);

                if (selectAllChecked)
                {
                    _CreAppMsgToSendRepository.DeleteWhere(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                        && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date);
                }
                else
                {
                    _CreAppMsgToSendRepository.DeleteWhere(x => selectedItems.Contains(x.Id));
                }
                _unitOfWork.Commit();

                return Json(10);
            }
            catch (Exception EX)
            {
                throw;

            }
        }

        #endregion

        #region FAQs
        public ActionResult FAQs()
        {
            var FAQs = _CrePreguntasFrecuentesRepository
               .GetAll()
               .AsNoTracking()
               .ToList()
               .Select(x => new CrePreguntasFrecuentesVM(x));

            ViewBag.ActionMenuUrl = "/Credit/AppMovil/FAQs";
            ViewBag.ActionMenuOperation = "Detail";

            return View(FAQs);
        }

        public ActionResult FAQsCreate()
        {
            ViewBag.Title = $"{Resource.New}: {Resource.Question} {Resource.Frequent}";

            ViewBag.ActionView = "/Credit/AppMovil/FAQs/Create";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "FAQsCreate";

            return View(new CrePreguntasFrecuentesVM());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult FAQsCreate(CrePreguntasFrecuentesVM FAQs)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    FAQs.ImgPath = GenerarNombreImg(FAQs.MimeType);

                    CrePreguntasFrecuentes NewFAQs = new CrePreguntasFrecuentes();
                    NewFAQs.UpdateFAQs(FAQs, CurrentUserId, true);
                    _CrePreguntasFrecuentesRepository.Add(NewFAQs);
                    _unitOfWork.Commit();

                    SaveImgFAQs(FAQs.ImagenBase64, FAQs.ImgPath);


                    return RedirectToAction("FAQs");
                }
            }
            catch (Exception EX)
            {

            }

            ViewBag.Title = $"{Resource.New}: {Resource.Question} {Resource.Frequent}";

            ViewBag.ActionView = "/Credit/AppMovil/FAQs/Create";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "FAQsCreate";

            return View(FAQs);
        }

        public ActionResult FAQsEdit(int FAQsId)
        {
            var FAQs = new CrePreguntasFrecuentesVM(_CrePreguntasFrecuentesRepository.GetSingle(x => x.Id == FAQsId));
            ViewBag.UrlImg = GetUrlImgFAQs(FAQs.ImgPath, CurrentCompanyId);
            ViewBag.Title = $"{Resource.Edit}: {Resource.Question} {Resource.Frequent}";
            ViewBag.ActionView = "/Credit/AppMovil/FAQs/Edit";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "FAQsEdit";

            return View("FAQsCreate", FAQs);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult FAQsEdit(CrePreguntasFrecuentesVM FAQsVM)
        {
            var FAQs = _CrePreguntasFrecuentesRepository.GetSingle(x => x.Id == FAQsVM.Id);

            try
            {
                bool UpdateImg = true;


                if (FAQs.ImgPath != null && FAQsVM.ImagenBase64 == null)
                {
                    ModelState["ImagenBase64"]?.Errors.Clear();
                    UpdateImg = false;
                }
                if (ModelState.IsValid)
                {
                    var NombreImg = FAQs.ImgPath.Split('.')[0];

                    FAQsVM.ImgPath = FAQs.ImgPath;
                    if (UpdateImg)
                        FAQsVM.ImgPath = $"{NombreImg}.{FAQsVM.MimeType.Split('/').Last()}";


                    FAQs.UpdateFAQs(FAQsVM,CurrentUserId, false);
                    _CrePreguntasFrecuentesRepository.Edit(FAQs);
                    _unitOfWork.Commit();

                    if (UpdateImg)
                        SaveImgFAQs(FAQsVM.ImagenBase64, FAQsVM.ImgPath);

                    return RedirectToAction("FAQs");
                }
            }
            catch (Exception EX)
            {

            }

            ViewBag.Title = $"{Resource.Edit}: {Resource.Question} {Resource.Frequent}";
            ViewBag.UrlImg = GetUrlImgFAQs(FAQs.ImgPath, CurrentCompanyId);
            ViewBag.ActionView = "/Credit/AppMovil/FAQs/Edit";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "FAQsEdit";

            return View("FAQsCreate", FAQsVM);
        }
        #endregion

        #region C_Stores
        public ActionResult C_Stores()
        {
            var ImgCStores = _CreParametrosRepository.GetSingle(x => x.Nombre == "UrlImgAppCStores" && x.Categoria == "RutaArchivos");
            ViewBag.UrlImg = ImgCStores.Valor;
            ViewBag.Title = $"{Resource.Store}s {Resource.Agreement}";

            ViewBag.ActionView = "/Credit/AppMovil/C_Stores";
            ViewBag.ActionMenuOperation = "Detail";

            return View(new CreAppMovilCStoresVM());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult C_Stores(CreAppMovilCStoresVM CStores)
        {
            var ImgCStores = _CreParametrosRepository.GetSingle(x => x.Nombre == "UrlImgAppCStores" && x.Categoria == "RutaArchivos");

            try
            {
                bool UpdateImg = true;

                if (CStores.ImagenBase64 == null)
                    UpdateImg = false;

                if (UpdateImg)
                {
                    string UltimoSegmento = ImgCStores.Valor.Split('/').Last();
                    string NombreImg = GenerarNombreImg(CStores.MimeType, UltimoSegmento.Split('.')[0]);
                    SaveImgCstores(CStores.ImagenBase64, NombreImg);
                    ImgCStores.Valor = $"{GetUrlImgCStore(NombreImg, CurrentCompanyId)}?v={DateTime.Now.Ticks}";
                    _CreParametrosRepository.Edit(ImgCStores);
                    _unitOfWork.Commit();
                    return RedirectToAction("C_Stores");
                }
            }
            catch (Exception EX)
            {

            }

            ViewBag.Title = $"{Resource.Store}s {Resource.Agreement}";
            ViewBag.UrlImg = ImgCStores.Valor;
            ViewBag.ActionView = "/Credit/AppMovil/C_Stores";
            ViewBag.ActionMenuOperation = "Detail";

            return View(CStores);
        }
        #endregion

        #region AppLog

        public ActionResult AppLog()
        {
            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.ListAppLogTipo = Utilities.GetEnumSelectList<AppLogTipo>();

            var AppLogs = _CreAppLogRepository
               .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date)
               .AsNoTracking()
               .OrderByDescending(x => x.Created_Date)
               .ToList()
               .Select(x => new CreAppLogVM(x));


            ViewBag.ActionMenuUrl = "/Credit/AppMovil/AppLog";
            return View(AppLogs);
        }
        [HttpPost]
        public ActionResult AppLog(DateTime DateStart, DateTime DateEnd, AppLogTipo? AppLogType)
        {
            ViewBag.ListAppLogTipo = Utilities.GetEnumSelectList<AppLogTipo>();
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            var AppLogs = _CreAppLogRepository
               .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                && (!AppLogType.HasValue || x.Tipo == AppLogType.Value))
               .AsNoTracking()
               .OrderByDescending(x => x.Created_Date)
               .ToList()
               .Select(x => new CreAppLogVM(x));


            ViewBag.ActionMenuUrl = "/Credit/AppMovil/AppLog";
            return View(AppLogs);
        }

        public ActionResult GetExcelReportAppLog(DateTime DateStart, DateTime DateEnd, AppLogTipo? AppLogType)
        {
            var AppLogs = _CreAppLogRepository
               .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                && (!AppLogType.HasValue || x.Tipo == AppLogType.Value))
               .AsNoTracking()
               .OrderByDescending(x => x.Created_Date)
               .ToList()
               .Select(x => new CreAppLogVM(x));

            DataTable dt = new DataTable();


            dt.Columns.Add(Resource.Date, typeof(DateTime));
            dt.Columns.Add(string.Format("{0} {1}", Resource.Type, "Acceso", typeof(string)));
            dt.Columns.Add(Resource.CellPhone, typeof(string));
            dt.Columns.Add(string.Format("{0} {1}", Resource.Number, Resource.Credit, typeof(int)));

            for (int i = 0; i < dt.Columns.Count; i++)
                dt.Columns[i].AllowDBNull = true;

            foreach (var item in AppLogs)
            {
                dt.Rows.Add(
                    item.Fecha,
                    Utilities.GetDisplayName(item.Tipo),
                    item.Telefono,
                    item.CreditoId_FK
                    );
            }

            string fileName = string.Format("{0}_{1}_{2}", "AppLog", DateStart.ToString("yyyy_MM_dd"), DateEnd.ToString("yyyy_MM_dd"));
            var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

            if (fileBytes == null)
                return Content("No file name provided");
            else
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
        }


        #endregion

        #endregion

        #region Privates
        private bool CreditoExiste(int creditoId)
        {
            try
            {
                return _CreCreditoRepository.GetSingle(x => x.Id == creditoId) != null;
            }
            catch
            {
                return false;
            }
        }
        private bool TelefonoExiste(string Telefono)
        {
            try
            {
                return _CreClienteRepository.GetSingle(x => x.Telefono == Telefono) != null;
            }
            catch
            {
                return false;
            }
        }

        public string AppPopUpFolder(int CompanyId)
        {
            string result = _CreParametrosRepository.GetSingle(x=>x.Nombre == "RutaArchivosAppPopUp" && x.Categoria == "RutaArchivos").Valor;
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string AppFAQsFolder(int CompanyId)
        {
            string result = _CreParametrosRepository.GetSingle(x => x.Nombre == "RutaArchivosAppFAQs" && x.Categoria == "RutaArchivos").Valor;
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string AppCStoresFolder(int CompanyId)
        {
            string result = _CreParametrosRepository.GetSingle(x => x.Nombre == "RutaArchivosAppCStores" && x.Categoria == "RutaArchivos").Valor;
            result = result.Replace("[CompanyId]", CompanyId.ToString());
            result = result.Replace("~", "");
            return result;
        }
        public string GenerarNombreImg(string mimeType, string NomImg = null)
        {
            string extension = mimeType.Split('/').LastOrDefault() ?? "bin";

            string nombreArchivo = string.IsNullOrWhiteSpace(NomImg)
                ? $"{Guid.NewGuid()}.{extension}"
                : $"{NomImg}.{extension}";

            return nombreArchivo;
        }

        private void SaveImgPopUp(string ImagenBase64,string NameImg)
        {
            byte[] imageBytes = Convert.FromBase64String(ImagenBase64);
            string Folder = AppPopUpFolder(CurrentCompanyId);
            Directory.CreateDirectory(Server.MapPath(Folder));
            string FilePath = Folder + "/" + NameImg;
            string fullPath = Server.MapPath(FilePath);
            System.IO.File.WriteAllBytes(fullPath, imageBytes);

        }
        private void SaveImgFAQs(string ImagenBase64, string NameImg)
        {
            byte[] imageBytes = Convert.FromBase64String(ImagenBase64);
            string Folder = AppFAQsFolder(CurrentCompanyId);
            Directory.CreateDirectory(Server.MapPath(Folder));
            string FilePath = Folder + "/" + NameImg;
            string fullPath = Server.MapPath(FilePath);
            System.IO.File.WriteAllBytes(fullPath, imageBytes);

        }
        private void SaveImgCstores(string ImagenBase64, string NameImg)
        {
            byte[] imageBytes = Convert.FromBase64String(ImagenBase64);
            string Folder = AppCStoresFolder(CurrentCompanyId);
            Directory.CreateDirectory(Server.MapPath(Folder));
            string FilePath = Folder + "/" + NameImg;
            string fullPath = Server.MapPath(FilePath);
            System.IO.File.WriteAllBytes(fullPath, imageBytes);

        }
        private string GetUrlImgPopUp(string PathImg,int CompanyId)
        {
            try
            {
                string WebBaseAddress = _CreParametrosRepository.GetSingle(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web").Valor;
                string RutaArchivosAppPopUp = _CreParametrosRepository
                    .GetSingle(x => x.Nombre == "RutaArchivosAppPopUp" && x.Categoria == "RutaArchivos").Valor
                    .Replace("~", "")
                    .Replace("[CompanyId]", CompanyId.ToString());

                return WebBaseAddress + RutaArchivosAppPopUp+"/"+ PathImg;
            }
            catch (Exception)
            {

                return null;
            }
        }
        private string GetUrlImgFAQs(string PathImg, int CompanyId)
        {
            try
            {
                string WebBaseAddress = _CreParametrosRepository.GetSingle(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web").Valor;
                string RutaArchivosAppPopUp = _CreParametrosRepository
                    .GetSingle(x => x.Nombre == "RutaArchivosAppFAQs" && x.Categoria == "RutaArchivos").Valor
                    .Replace("~", "")
                    .Replace("[CompanyId]", CompanyId.ToString());

                return WebBaseAddress + RutaArchivosAppPopUp + "/" + PathImg;
            }
            catch (Exception)
            {

                return null;
            }
        }
        private string GetUrlImgCStore(string PathImg, int CompanyId)
        {
            try
            {
                string WebBaseAddress = _CreParametrosRepository.GetSingle(x => x.Nombre == "WebBaseAddress" && x.Categoria == "Web").Valor;
                string RutaArchivosAppCStores = _CreParametrosRepository
                    .GetSingle(x => x.Nombre == "RutaArchivosAppCStores" && x.Categoria == "RutaArchivos").Valor
                    .Replace("~", "")
                    .Replace("[CompanyId]", CompanyId.ToString());

                return WebBaseAddress + RutaArchivosAppCStores + "/" + PathImg;
            }
            catch (Exception)
            {

                return null;
            }
        }


        #endregion
    }
}