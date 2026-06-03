using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Sales.POS;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class PayJoyAuditController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Model.SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<Model.SA_POSPayJoyAudit> _SA_POSPayJoyAuditRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IComboBox _IComboBox;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly IEntityBaseRepository<Model.Parameter> _ParameterRepository;

        #endregion

        #region Constructor
        public PayJoyAuditController(
            IEntityBaseRepository<Model.SA_POS> SA_POSRepository,
            IEntityBaseRepository<Model.Parameter> ParameterRepository,
             IEntityBaseRepository<Model.SA_POSPayJoyAudit> SA_POSPayJoyAuditRepository,
             IEntityBaseRepository<User> UserRepository,
            IComboBox ComboBoxExtensions,
            IComboBox IComboBox,
            Sqids.SqidsEncoder sqids,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _SA_POSRepository = SA_POSRepository;
            _IComboBox = IComboBox;
            _sqids = sqids;
            _ParameterRepository = ParameterRepository;
            _SA_POSPayJoyAuditRepository = SA_POSPayJoyAuditRepository;
            _UserRepository = UserRepository;
        }
        #endregion



        #region actions


        // GET: Sales/PayJoyAudit
        public ActionResult Index()
        {
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Sales/PayJoyAudit/Index";
            ViewBag.ActionMenuOperation = "Detail";

            bool UserAdmin = false;
            int? UserId = null;
            DateTime DateStart = DateTime.Now.Date;
            DateTime DateEnd = DateTime.Now.Date;
            List<POSVM> Lst_POS = new List<POSVM>();

            UserAdmin = (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin") || User.IsInRole("POS_MesaPajJoy"));

            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            _SA_POSRepository.GetPOs(DateStart, DateEnd, UserId, null, null, CurrentCompanyId, CurrentUserWarehouseId, null, User.IsInRole("POS_Supervisor"), CurrentUserPlazaId, null, null, null,null, User.IsInRole("Admin"))
                             .Where(x => 
                             //!x.Review && 
                             x.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy 
                            // && x.Status != POSStatus.Cancelado && x.Status != POSStatus.CapturandoDatosAuditoria
                             )
                             .ToList()
                           .ForEach(POS =>
                           {
                               var po = new POSVM(POS, false, false)
                               {
                                   Id_C = _sqids.Encode(POS.Id)
                               };
                               Lst_POS.Add(po);
                           });


            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, true);

            if (User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_MesaPajJoy") )
                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            else
            {
                if (User.IsInRole("POS_Coordinador"))
                    ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                else
                if (User.IsInRole("POS_Supervisor"))
                    ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                else
                    ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId).Where(a => a.Value == CurrentUserWarehouseId.ToString());

            }


            ViewBag.UserAdmin = UserAdmin;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
          
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio,int? StatusId)
        {
            GetViewBags();
            ViewBag.ActionMenuUrl = "/Sales/PayJoyAudit/Index";
            ViewBag.ActionMenuOperation = "Detail";


            List<POSVM> Lst_POS = new List<POSVM>();

            bool UserAdmin = false;
            int? UserId = null;
            int? ZoneId = null;

            if (User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_MesaPajJoy"))
                ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            else
            {
                if (User.IsInRole("POS_Coordinador"))
                {
                    ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, null, CurrentUserZoneId);
                    var UserPlza = _UserRepository.GetSingle(x => x.Id == CurrentUserId);
                    ZoneId = UserPlza.Cat_PlazaId_FK;
                }
                   
                else
                if (User.IsInRole("POS_Supervisor"))
                {
                    ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId);
                    var plaza = CurrentUserPlazaId;
                }

                else
                {
                    ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, CurrentUserPlazaId).Where(a => a.Value == CurrentUserWarehouseId.ToString());
                    BranchOfficeId = CurrentUserWarehouseId;
                }
                   

            }

            UserAdmin = (User.IsInRole("Admin") || User.IsInRole("POS_Admin") || User.IsInRole("POS_MesaPajJoy"));


            if (StatusId!=null && StatusId!=5)
            {
                PayJoyAuditoriaStatus StatusSearch = Status((int)StatusId);

                _SA_POSRepository.GetPOs(DateStart, DateEnd, UserId, CustomerId, RetailTypeSale, CurrentCompanyId, BranchOfficeId, Folio, User.IsInRole("POS_Supervisor"), CurrentUserPlazaId, null, null, null, ZoneId, UserAdmin)
              .Where(x =>
              //!x.Review &&
              x.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy
              && (x.Status==POSStatus.VentaCerrada || x.Status == POSStatus.VentaTerminada)


              && x.SA_POSPayJoyAudit.Any(s => s.Status == (PayJoyAuditoriaStatus)StatusId)
              )
                           .ToList()
                           .ForEach(POS =>
                           {
                               var po = new POSVM(POS, false, false)
                               {
                                   Id_C = _sqids.Encode(POS.Id)
                               };
                               Lst_POS.Add(po);
                           });
            }
            else if (StatusId==5)
            {
                _SA_POSRepository.GetPOs(DateStart, DateEnd, UserId, CustomerId, RetailTypeSale, CurrentCompanyId, BranchOfficeId, Folio, User.IsInRole("POS_Supervisor"), CurrentUserPlazaId, null, null, null, ZoneId, UserAdmin)
             .Where(x =>
             !x.Review &&
             x.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy
             && (x.Status == POSStatus.VentaCerrada || x.Status == POSStatus.VentaTerminada)
             )
                          .ToList()
                          .ForEach(POS =>
                          {
                              var po = new POSVM(POS, false, false)
                              {
                                  Id_C = _sqids.Encode(POS.Id)
                              };
                              Lst_POS.Add(po);
                          });
            }

            else
            {
                _SA_POSRepository.GetPOs(DateStart, DateEnd, UserId, CustomerId, RetailTypeSale, CurrentCompanyId, BranchOfficeId, Folio, User.IsInRole("POS_Supervisor"), CurrentUserPlazaId, null, null, null, ZoneId, UserAdmin)
              .Where(x =>
              //!x.Review &&
              x.RetailTypeSale.FinancialCompanyData == FinancialCompanies.PayJoy
              && (x.Status == POSStatus.VentaCerrada || x.Status == POSStatus.VentaTerminada)
              )
                           .ToList()
                           .ForEach(POS =>
                           {
                               var po = new POSVM(POS, false, false)
                               {
                                   Id_C = _sqids.Encode(POS.Id)
                               };
                               Lst_POS.Add(po);
                           });
            }

          

            UserAdmin = (User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin") || User.IsInRole("POS_MesaPajJoy"));

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.UserAdmin = UserAdmin;
           
            return View(Lst_POS);
        }


        #endregion

        #region ajax

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(int Id, int StatusId,string Comment)
        {
            try
            {
                var Data=_SA_POSRepository.GetSingle(x => x.Id == Id);
                if (Data == null)
                    return Json(3);


                Data.Review = true;
                Data.Modified_Date = DateTime.Now;
                Data.Modified_User = CurrentUserId;
                _unitOfWork.Commit();

                var POSPayJoyAuditVerifiy = _SA_POSPayJoyAuditRepository.GetSingle(x => x.SA_POSId_FK == Data.Id);
                if (POSPayJoyAuditVerifiy==null)
                {
                    SA_POSPayJoyAudit PYAudit = new SA_POSPayJoyAudit
                    {
                        SA_POSId_FK = Id,
                        Status = Status(StatusId),
                        Comment = Comment,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    };
                    _SA_POSPayJoyAuditRepository.Add(PYAudit);
                }
                else
                {
                    POSPayJoyAuditVerifiy.Status = Status(StatusId);
                    POSPayJoyAuditVerifiy.Comment = Comment;
                    POSPayJoyAuditVerifiy.Modified_User = CurrentUserId;
                    POSPayJoyAuditVerifiy.Modified_Date= DateTime.Now;
                    _SA_POSPayJoyAuditRepository.Edit(POSPayJoyAuditVerifiy);
                }

             
                _unitOfWork.Commit();

                return Json(1);

            }
            catch (Exception)
            {

                return Json(0);
            }
        }

      

        #endregion



        #region private



        private void GetViewBags()
        {
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, true);//
            int? plazaId = null;
            if (!(User.IsInRole("Admin") || User.IsInRole("POS_Gerente")))
                plazaId = CurrentUserPlazaId;

            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, plazaId);//
            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, true);//

            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Sales", "POS");

            ViewBag.Status = CbmStatus;//
            ViewBag.StatusFilter = CbmStatusFilter;
        }

        private PayJoyAuditoriaStatus Status(int Id)
        {
            PayJoyAuditoriaStatus status = PayJoyAuditoriaStatus.ErrorLot;

            switch (Id)
            {
                case 1:
                    status = PayJoyAuditoriaStatus.Autorizhed;
                    break;
                case 2:
                    status = PayJoyAuditoriaStatus.Rejected;
                    break;
                case 3:
                    status = PayJoyAuditoriaStatus.Pending;
                    break;
                case 4:
                    status = PayJoyAuditoriaStatus.AutomticDischarge;
                    break;
                default:
                    break;

            }
            return status;
        }



        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Authorized, Value = "1" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "2" };
                yield return new SelectListItem { Text = Resource.Pending2, Value = "3" };
                yield return new SelectListItem { Text = Resource.AutomaticDischarge, Value = "4" };
            }
        }
        private IEnumerable<SelectListItem> CbmStatusFilter
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Authorized, Value = "1" };
                yield return new SelectListItem { Text = Resource.Rejected, Value = "2" };
                yield return new SelectListItem { Text = Resource.Pending2, Value = "3" };
                yield return new SelectListItem { Text = Resource.AutomaticDischarge, Value = "4" };
                yield return new SelectListItem { Text = "Sin revisión", Value = "5" };
            }
        }


        #endregion

    }
}