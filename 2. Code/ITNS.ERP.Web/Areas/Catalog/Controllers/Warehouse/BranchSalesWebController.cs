using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class BranchSalesWebController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<BranchSalesWeb> _BranchSalesWebRepository;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public BranchSalesWebController(
            IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<BranchSalesWeb> BranchSalesWebRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _WarehouseRepository = WarehouseRepository;
            _BranchSalesWebRepository = BranchSalesWebRepository;
            _IComboBox = IComboBox;
        }
        #endregion

        // GET: Catalog/BranchSalesWeb
        public ActionResult Index()
        {






            var Result = _BranchSalesWebRepository.GetAll()
                 .Include(a => a.Warehouse)
                 .Include(a=>a.Warehouse.City)
                 .Include(a => a.Warehouse.City.State)
                 .AsNoTracking()
                 .ToList().Select(item=> new BranchSalesWebVM(item));

            ViewBag.Branchs = _IComboBox.GetWarehouseBytypeBranch(CurrentCompanyId, true,null,null,"");
            return View(Result);
        }

        #region ajax 


        [HttpPost]
        public ActionResult SaveBranchOffice(List<int> BranchOfficeId)
        {
           var ExistsIds= _BranchSalesWebRepository.FindBy(a => BranchOfficeId.Contains(a.Cat_WarehouseId_FK))
                                                .Select(a=>a.Cat_WarehouseId_FK)
                                                .ToList();


            try
            {

               var BranchsIdToSave= BranchOfficeId.Except(ExistsIds);

                if (BranchsIdToSave.Count() > 0)
                {
                    var BranchsToSave = BranchsIdToSave.Select(a => new BranchSalesWeb()
                    {
                        Cat_WarehouseId_FK = a,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,

                    });

                    _BranchSalesWebRepository.AddRange(BranchsToSave);
                    _unitOfWork.Commit();
                }

                return Json(new { success = true });

            }
            catch
            {
                return Json(new { success = false });
            }
        }
        [HttpPost]
        public ActionResult DeleteBranchOffice(int Id)
        {
            try
            {
                var branchSalesWeb = _BranchSalesWebRepository.FindBy(x => x.Id == Id).FirstOrDefault();
                if (branchSalesWeb != null)
                {
                    _BranchSalesWebRepository.Delete(branchSalesWeb);
                    _unitOfWork.Commit();
                    return Json(new { success = true });
                }
                return Json(new { success = false });
            }
            catch
            {
                return Json(new { success = false });
            }
        }

        #endregion
    }
}