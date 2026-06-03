using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model.HeyBank.TAAS;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Configuration.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Configuration.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Create;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Queries;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.WebHooks.Update;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.HeyBank.DATR.Parameters;
using ITNS.ERP.Web.ViewModels.HeyBank;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.HeyBank.Controllers
{
    public class TAASController : BaseController
    {
        #region Properties
        private readonly IHeyBankService _HeyBankService;
        private readonly IEntityBaseRepository<HeyBankTAASConfig> _HeyBankTAASConfigRepository;

        #endregion
        public TAASController(
              IEntityBaseRepository<HeyBankTAASConfig> HeyBankTAASConfigRepository
            , IHeyBankService HeyBankService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _HeyBankTAASConfigRepository = HeyBankTAASConfigRepository;
            _HeyBankService = HeyBankService;
        }
        // GET: HeyBank/TAAS
        public ActionResult Modules()
        {
            return View();
        }

        #region WebHook
        public ActionResult WebHook()
        {
            var WebHooksGetAll = _HeyBankService.TAAS_WebHooks_GetAll(CurrentUserId);
            if (!WebHooksGetAll.Succes)
            {
                WebHooksGetAll.data = new List<GetWebHookVM>();
            }
            return View(WebHooksGetAll.data);
        }
        public ActionResult WebHookDetail(int WebHookId)
        {
            ViewBag.Title = $"TAAS - WebHook {Resource.Detail}";
            ViewBag.Service = "TAAS";

            var WebHooksGetById = _HeyBankService.TAAS_WebHooks_GetById(WebHookId, CurrentUserId);
            if (!WebHooksGetById.Succes)
            {
                return RedirectToAction("WebHook");
            }
            return View(WebHooksGetById.data);
        }


        public ActionResult WebHookCreate()
        {
            ViewBag.EventList = _HeyBankService.TAAS_WebHooks_Events(CurrentUserId).data.Select(x => new SelectListItem
            {
                Text = x.description,
                Value = x.id.ToString()
            }).ToList();

            ViewBag.Title = $"TAAS - WebHook {Resource.Create}";
            ViewBag.Action = "Create";

            return View(new CreateWebHookApiKey());
        }
        [HttpPost]
        public ActionResult WebHookCreate(CreateWebHookApiKey WebHook, List<int> eventsIds)
        {
            ViewBag.Title = $"TAAS - WebHook {Resource.Create}";

            ViewBag.EventList = _HeyBankService.TAAS_WebHooks_Events(CurrentUserId).data.Select(x => new SelectListItem
            {
                Text = x.description,
                Value = x.id.ToString()
            }).ToList();

            if (eventsIds == null || !eventsIds.Any())
            {
                ModelState.AddModelError("eventsIds", "Debe seleccionar al menos un evento.");
                return View(WebHook);
            }


            try
            {
                if (ModelState.IsValid)
                {

                    WebHook.events = eventsIds.Select(e => new EventVM { id = e }).ToList();


                    var Create = _HeyBankService.TAAS_Webhook_Create(WebHook, CurrentUserId);
                    if (Create.Succes)
                        return RedirectToAction("WebHook");

                    ModelState.AddModelError("", Create.message);

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }




            return View(WebHook);
        }

        public ActionResult WebHookEdit(int WebHookId)
        {
            ViewBag.WebHookId = WebHookId;
            ViewBag.Title = $"TAAS - WebHook {Resource.Edit}";
            ViewBag.Service = "TAAS";
            ViewBag.Action = "Edit";

            var GetWebHook = _HeyBankService.TAAS_WebHooks_GetById(WebHookId, CurrentUserId);
            if (GetWebHook.Succes)
            {
                return View(new UpdateWebHookApiKeyVM()
                {
                    authenticationType = GetWebHook.data.authenticationType,
                    authorizationUrl = GetWebHook.data.authorizationUrl,
                    notificationUrl = GetWebHook.data.notificationUrl,
                });
            }
            return View(new UpdateWebHookApiKeyVM());
        }
        [HttpPost]
        public ActionResult WebHookEdit(UpdateWebHookApiKeyVM WebHook, int WebHookId)
        {
            ViewBag.WebHookId = WebHookId;
            ViewBag.Service = "TAAS";
            ViewBag.Title = $"TAAS - WebHook {Resource.Edit}";
            try
            {
                if (ModelState.IsValid)
                {

                    var Create = _HeyBankService.TAAS_Webhook_Update(WebHookId, WebHook, CurrentUserId);
                    if (Create.Succes)
                        return RedirectToAction("WebHook");

                    ModelState.AddModelError("", Create.message);

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }




            return View(WebHook);
        }

        [HttpPost]
        public ActionResult WebHookDelete(int Id)
        {
            JsonResultVM result = new JsonResultVM();

            var WebhookDelete = _HeyBankService.TAAS_Webhook_Delete(Id, CurrentUserId);
            if (!WebhookDelete.Succes)
            {
                result.Estatus = false;
                result.Error = WebhookDelete.message;
                return Json(result);
            }

            result.Estatus = true;
            result.Error = "";

            return Json(result);
        }
        #endregion

        #region Configuration
        public ActionResult Configuration()
        {
            var ConfigurationGetAll = _HeyBankService.TAAS_Configuration_GetAll(CurrentUserId);
            if (!ConfigurationGetAll.Succes)
            {
                ConfigurationGetAll.data = new List<HeyBankConfigurationsGetAllVM>();
            }
            return View(ConfigurationGetAll.data);
        }
        public ActionResult ConfigurationCreate()
        {
            ViewBag.Title = $"TAAS - {Resource.ConfigurationData} {Resource.Create}";
            ViewBag.Action = "Create";

            return View(new HeyBankConfigurationsCreateVM());
        }
        [HttpPost]
        public ActionResult ConfigurationCreate(HeyBankConfigurationsCreateVM Configurations)
        {
            ViewBag.Title = $"TAAS - {Resource.ConfigurationData} {Resource.Create}";

            try
            {
                if (ModelState.IsValid)
                {

                    var Create = _HeyBankService.TAAS_Configuration_Create(Configurations, CurrentUserId);
                    if (Create.Succes)
                        return RedirectToAction("Configuration");

                    ModelState.AddModelError("", Create.message);

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            return View(Configurations);
        }
        [HttpPost]
        public ActionResult ConfigurationDelete(int Id)
        {
            JsonResultVM result = new JsonResultVM();

            var ConfigurationDelete = _HeyBankService.TAAS_Configuration_Delete(Id, CurrentUserId);
            if (!ConfigurationDelete.Succes)
            {
                result.Estatus = false;
                result.Error = ConfigurationDelete.message;
                return Json(result);
            }

            result.Estatus = true;
            result.Error = "";

            return Json(result);
        }
        #endregion

        #region Parameters
        public ActionResult Parameters()
        {
            ViewBag.Service = "TAAS";

            var Parameters = _HeyBankTAASConfigRepository.GetAll()
                .AsNoTracking()
                .ToList()
                .Select(x => new ParametersVM(x));

            return View(Parameters);
        }
        public ActionResult ParametersCreate()
        {
            ViewBag.Title = $"TAAS - {Resource.Parameters} {Resource.Create}";
            ViewBag.Action = "ParametersCreate";

            return View(new ParametersVM());
        }
        [HttpPost]
        public ActionResult ParametersCreate(ParametersVM Parameter)
        {
            ViewBag.Title = $"TAAS - {Resource.Parameters} {Resource.Create}";
            ViewBag.Action = "ParametersCreate";


            try
            {
                if (ModelState.IsValid)
                {
                    HeyBankTAASConfig TAASConfig = new HeyBankTAASConfig();
                    TAASConfig.NewParameters(Parameter, true, CurrentUserId);

                    _HeyBankTAASConfigRepository.Add(TAASConfig);
                    _unitOfWork.Commit();
                    return RedirectToAction("Parameters");

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            return View(new ParametersVM());
        }

        public ActionResult ParametersEdit(int ParameterId)
        {
            ViewBag.Title = $"TAAS - {Resource.Parameters} {Resource.Edit}";
            ViewBag.Action = "ParametersEdit";

            var Parameter = new ParametersVM(_HeyBankTAASConfigRepository.GetSingle(x => x.Id == ParameterId));
            if (Parameter.Encrypt)
                Parameter.Valor = EncryptionService.Decrypt(Parameter.Valor);

            return View("ParametersCreate", Parameter);
        }
        [HttpPost]
        public ActionResult ParametersEdit(ParametersVM Parameter)
        {
            ViewBag.Title = $"TAAS - {Resource.Parameters} {Resource.Edit}";
            ViewBag.Action = "ParametersEdit";

            try
            {
                var UpdateParameter = _HeyBankTAASConfigRepository.GetSingle(x => x.Id == Parameter.Id);

                if (ModelState.IsValid)
                {
                    UpdateParameter.NewParameters(Parameter, false, CurrentUserId);

                    _HeyBankTAASConfigRepository.Edit(UpdateParameter);
                    _unitOfWork.Commit();
                    return RedirectToAction("Parameters");

                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            return View(new ParametersVM());
        }

        [HttpPost]
        public ActionResult ParametersDelete(int Id)
        {
            JsonResultVM result = new JsonResultVM();

            try
            {
                var ParametersDelete = _HeyBankTAASConfigRepository.GetSingle(x => x.Id == Id);
                _HeyBankTAASConfigRepository.Delete(ParametersDelete);
                _unitOfWork.Commit();

                result.Estatus = true;
                result.Error = "";

                return Json(result);
            }
            catch (System.Exception)
            {
                result.Estatus = false;
                result.Error = Resource.AnUnexpectedError;
                return Json(result);
            }

        }
        #endregion

    }
}