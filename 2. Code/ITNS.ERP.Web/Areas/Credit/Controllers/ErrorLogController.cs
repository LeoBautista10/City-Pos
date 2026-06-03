using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Web.ViewModels.ErrorLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ErrorLogController : BaseController
    {

        private readonly IEntityBaseRepository<Model.ErrorLog> _ErrorLogRepository;

        public ErrorLogController(
            IUnitOfWork unitOfWork,
            IEntityBaseRepository<Model.ErrorLog> ErrorLogRepository
        ) : base(unitOfWork)
        {
            _ErrorLogRepository = ErrorLogRepository;
        }

        [Authorize(Roles = "Admin")]
        public ActionResult Index(string Id)
        {
            var dt = DateTime.Now;
            List<ErrorLogVM> vm = new List<ErrorLogVM>();
            foreach (var err in _ErrorLogRepository.GetAll().OrderByDescending(a => a.Created_Date))
            {
                vm.Add(new ErrorLogVM(err));
            }
            return View(vm);
        }
    }
}