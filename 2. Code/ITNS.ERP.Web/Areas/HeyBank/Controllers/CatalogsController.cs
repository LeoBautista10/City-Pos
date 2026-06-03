using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.HeyBank.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.HeyBank.Controllers
{
    public class CatalogsController : BaseController
    {
        #region Properties
        private readonly IHeyBankService _HeyBankService;

        #endregion

        public CatalogsController(
              IHeyBankService HeyBankService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _HeyBankService = HeyBankService;

        }
        // GET: HeyBank/Catalogs
        public ActionResult Index()
        {
            var Catalogs = _HeyBankService.Catalogs_GetAll(CurrentUserId);
            if (!Catalogs.Succes)
            {
                Catalogs.data = new List<HeyBankCatalogVM>();
            }
            return View(Catalogs.data);
        }
        public ActionResult Detail(int CatalogId)
        {
            var WebHooksGetById = _HeyBankService.Catalogs_GetById(CatalogId, CurrentUserId);
            if (!WebHooksGetById.Succes)
            {
                return RedirectToAction("Index");
            }
            return View(WebHooksGetById.data);
        }

    }
}