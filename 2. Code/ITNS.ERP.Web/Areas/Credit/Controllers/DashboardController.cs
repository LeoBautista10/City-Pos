using ITNS.ERP.Controllers;
using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.SqlServer;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class DashboardController : BaseController
    {


        public DashboardController(IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
        }
        // GET: Credit/Dashboard

        public ActionResult Index()
        {
            return View();
        }


    }
}