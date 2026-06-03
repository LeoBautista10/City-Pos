using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web;
using System.IO;
using System.Transactions;
using System.Web.Routing;
using ITNS.ERP.Data.Extensions.Contract;
using Newtonsoft.Json;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.ViewModels.Service.Folios;
using System.Data.Entity;

namespace ITNS.ERP.Web.Areas.Service.Controllers
{
    public class AppoimentController : BaseController
    {
        #region Properties   
        private readonly IEntityBaseRepository<Model.Appoiment> _AppoimentRepository;
        private readonly IEntityBaseRepository<Model.Appoiment_Folios> _Appoiment_FoliosRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;

        #endregion

        #region Constructor 
        public AppoimentController(
            IEntityBaseRepository<Model.Appoiment> AppoimentRepository
          , IEntityBaseRepository<Model.Appoiment_Folios> Appoiment_FoliosRepository
          , INotificationServices NotificationServices, IComboBox IComboBox, IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            
            _AppoimentRepository = AppoimentRepository;
            _Appoiment_FoliosRepository = Appoiment_FoliosRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
        }
        #endregion

        #region Actions 
        public ActionResult Index()
        {
            ICollection<AppoimentVM> Result = new List<AppoimentVM>();
            try
            {
                var dato = _AppoimentRepository.FindBy(x=>x.CompanyId_Fk==CurrentCompanyId);

                foreach (var item in dato)
                    Result.Add(new AppoimentVM(item));
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Technical = _IComboBox.GetTechnicalForOffice(null, CurrentCompanyId);
            ViewBag.Status = _IComboBox.GetAppoimentStatus();
            ViewBag.GetCustomer = _IComboBox.GetCustomer(CurrentCompanyId,true);


            return View(Result);
        }

        [HttpPost]

        public ActionResult Index(DateTime DateStart, DateTime DateEnd,int? Technical, int? Status)
        {
            ICollection<AppoimentVM> Result = new List<AppoimentVM>();
            try
            {
                var dato = _AppoimentRepository.FindBy(x => x.CompanyId_Fk == CurrentCompanyId
                && x.Date >= DateStart
                && x.Date < DbFunctions.AddDays(DateEnd, 1)
                && (  Technical==null ||x.AssignedTechnicians.Any(z=>z.TechnicalId_Fk==Technical))
                && ( Status == null || x.AppoimentStatusId_Fk== Status)
                );

                foreach (var item in dato)
                    Result.Add(new AppoimentVM(item));
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Technical = _IComboBox.GetTechnicalForOffice(null, CurrentCompanyId);
            ViewBag.Status = _IComboBox.GetAppoimentStatus();
            ViewBag.GetCustomer = _IComboBox.GetCustomer(CurrentCompanyId, true);


            return View(Result);
        }
        #endregion

    }
}