using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using System.Web;
using ITNS.ERP.Data.Extensions;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    [Authorize (Roles="Admin")]
    public class HistoryController : BaseController
    {

        public HistoryController (IUnitOfWork unitOfWork) : base(unitOfWork) { }

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Detail(string Id = "") {
            Helpers.Credit.CreditKardexVM vm = null;
            if (!string.IsNullOrEmpty(Id))
            {
                int CreditId = Convert.ToInt32(Id);
                vm = Helpers.Credit.CreditKardex.History(CreditId);
            }
            return View(vm);
        }

    }
}