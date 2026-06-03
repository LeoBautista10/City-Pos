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
    public class ContractController : BaseController
    {

        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;

        public ContractController(IUnitOfWork unitOfWork
            ,IEntityBaseRepository<CreCredito> CreCreditoRepository
            ,IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            ) : base(unitOfWork) 
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Detail(string Id = "") {
            if(!string.IsNullOrEmpty(Id))
            {
                int CreditoId;
                if (Int32.TryParse(Id, out CreditoId))
                {
                    string Path = "/Files/" + CurrentCompanyId + "/Credit/" + Id + "/ContratoEquipo" + CreditoId.ToString("D8") + ".pdf";
                    if (System.IO.File.Exists(Server.MapPath(Path)))
                    {
                        return File(Server.MapPath(Path), "application/pdf");
                    }
                }
            }
            return View("NotFound");
        }

        public ActionResult NotFound()
        {
            return View();
        }

        



    }
}