using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Service.Controllers
{
    public class ReportsController : BaseController
    {

        #region Properties          
        private readonly IEntityBaseRepository<Model.Folios> _FoliosRepository;
        protected readonly IComboBox _IComboBox;
        

        #endregion

        #region Constructor 
        public ReportsController(IEntityBaseRepository<Model.Folios> FoliosRepository
          , IComboBox IComboBox, IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _FoliosRepository = FoliosRepository;
            _IComboBox = IComboBox;
           


        }
        #endregion

        // GET: Service/Reports
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult BreathalyserGralLog()
        {
            ICollection<FoliosVM> Result = new List<FoliosVM>();
            try
            {
                DateTime DateStart = DateTime.Now.AddDays(-120);
                DateTime DateEnd = DateTime.Now;
                ViewBag.DateStart = DateStart;
                ViewBag.DateEnd = DateEnd;

                var FoliosData = _FoliosRepository.GetFoliosBreathalyzers(DateStart, DateEnd, CurrentCompanyId, null, null, null, null);
                foreach (var item in FoliosData)
                    Result.Add(new FoliosVM(item, CurrentUserId));
            }
            catch (Exception)
            {

                
            }
            ViewBag.FoliosStatus = _IComboBox.GetFoliosStatus();
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View(Result);
            
        }

        [HttpPost]
        public ActionResult BreathalyserGralLog(DateTime DateStart, DateTime DateEnd, int? Folio, string Serie, int? FoliosStatus,int? CustomerId)
        {
            ICollection<FoliosVM> Result = new List<FoliosVM>();
            try
            {

                var FolioData = _FoliosRepository.GetFoliosBreathalyzers(DateStart, DateEnd, CurrentCompanyId, Folio, FoliosStatus, Serie, CustomerId);
                
                foreach (var item in FolioData)
                    Result.Add(new FoliosVM(item));
            }
            catch { }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.FoliosStatus = _IComboBox.GetFoliosStatus();
            
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true);
            return View(Result);
        }

    }
}