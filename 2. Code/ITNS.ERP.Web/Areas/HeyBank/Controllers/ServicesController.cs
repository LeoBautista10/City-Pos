using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.HeyBank.Controllers
{
    public class ServicesController : BaseController
    {
        public ServicesController(IUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        // GET: HeyBank/Services
        public ActionResult Index()
        {
            return View();
        }
    }
}