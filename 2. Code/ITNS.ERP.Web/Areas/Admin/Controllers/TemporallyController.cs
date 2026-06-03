using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class TemporallyController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<PlanningClose> _PlanningCloseRepository;
        private readonly IEntityBaseRepository<PlanningClose_Machine> _PlanningClose_MachineRepository;
        private readonly IEntityBaseRepository<PlanningClose_Material> _PlanningClose_MaterialRepository;
        private readonly IEntityBaseRepository<PlanningMachineRecord> _PlanningMachineRecordRepository;
        #endregion

        #region Constructor 
        public TemporallyController(
             IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            ,IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<PlanningClose> PlanningCloseRepository
            ,IEntityBaseRepository<PlanningClose_Machine> PlanningClose_MachineRepository
            ,IEntityBaseRepository<PlanningClose_Material> PlanningClose_MaterialRepository
            ,IEntityBaseRepository<PlanningMachineRecord> PlanningMachineRecordRepository
            ,IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _PlanningCloseRepository = PlanningCloseRepository;
            _PlanningClose_MachineRepository = PlanningClose_MachineRepository;
            _PlanningClose_MaterialRepository = PlanningClose_MaterialRepository;
            _PlanningMachineRecordRepository = PlanningMachineRecordRepository;
        }
        #endregion

        #region Actions

        public ActionResult AddCI()
        {
            try
            {
                var CI = _Warehouse_LotItemRepository.FindBy(a =>
                    a.WHS_WarehouseLotItem_ParentId_FK == null
                    && !a.ReceptionItem.Any()
                    && !a.PlanningFinishedProduct.Any()
                );

                DateTime Date = new DateTime(2019, 2, 4);

                foreach (var item in CI)
                {
                    Warehouse_Historical NewHistorical = new Warehouse_Historical()
                    {
                        WHS_WarehouseLotItemId_FK = item.Id
                        ,Sys_HistoricalTypeMovementId_FK = 12
                        ,OperationId = 0
                        ,Folio = 0
                        ,Initial = 0
                        ,Movement = item.Quantity
                        ,Balance = item.Quantity
                        ,GeneralInitial = 0
                        ,GeneralBalance = 0 
                        ,Ubication = item.Warehouse_Ubication == null ? "" : (item.Warehouse_Ubication.Ubication_X + item.Warehouse_Ubication.Ubication_Y + item.Warehouse_Ubication.Ubication_Z)
                        ,CurrentAverageCost = item.Warehouse_Lot.WarehouseItem.Article.AverageCost
                        ,NewAverageCost = item.Warehouse_Lot.WarehouseItem.Article.AverageCost
                        ,Created_User = 1
                        ,Created_Date = Date
                    };

                    _Warehouse_HistoricalRepository.Add(NewHistorical);
                    Date = Date.AddSeconds(1);
                }

                _unitOfWork.Commit();

                return RedirectToAction("Index", "Home", new { Area = "" });

            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View("Errors");
        }

        public ActionResult UpdateHitorical()
        {
            try
            {
                var Historicals = _Warehouse_HistoricalRepository.GetAll().OrderBy(a => a.Created_Date);
                var Groups = Historicals.GroupBy(a => a.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK);

                foreach (var item in Groups)
                {
                    var Group = Historicals.Where(a => a.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK == item.Key).OrderBy(a => a.Created_Date);
                    decimal CurrentQuantity = 0;
                    decimal AverageCost = Group.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;
                    foreach (var Historical in Group)
                    {
                        Historical.CurrentAverageCost = AverageCost;
                        Historical.NewAverageCost = AverageCost;
                        Historical.GeneralInitial = CurrentQuantity;

                        CurrentQuantity += Historical.Movement;

                        Historical.GeneralBalance = CurrentQuantity;
                    }
                }

                _unitOfWork.Commit();

                return RedirectToAction("Index", "Home", new { Area = "" });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
            }

            return View("Errors");
        }

        public ActionResult CorreccionCierreMaquina()
        {
            try
            {
                _PlanningClose_MachineRepository.DeleteWhere(a => a.Pln_PlanninCloseId_FK < 1142);

                foreach (var item in _PlanningCloseRepository.FindBy(a => a.Id < 1142))
                {
                    foreach (var Record in _PlanningMachineRecordRepository.FindBy(a => a.PlanningMachine.Pln_PlanningHeadId_FK == item.Pln_PlanningHeadId_FK))
                    {
                        PlanningClose_Machine _Machine = new PlanningClose_Machine()
                        {
                            Pln_PlanninCloseId_FK = item.Id
                            ,Cat_MachineId_FK = Record.PlanningMachine.Cat_MachineId_FK
                            ,Quantity = Record.Quantity
                            ,Defective = Record.Defective
                            ,Hours = Record.Hours
                            ,Year = Record.PlanningMachine.PlanningWeek.Year
                            ,Week = Record.PlanningMachine.PlanningWeek.Week
                            ,Day = Record.Day
                            ,MachineHourCost = Record.Hours
                            ,MachineCost = Record.PlanningMachine.Machine.LaborAndIndirectCosts == null ? 1 : Record.PlanningMachine.Machine.LaborAndIndirectCosts.MachineHourCost
                            ,ManHourCost = Record.Hours
                            ,ManCost = Record.PlanningMachine.Machine.LaborAndIndirectCosts == null ? 1 : Record.PlanningMachine.Machine.LaborAndIndirectCosts.ManHourCost
                            ,Created_User = CurrentUserId
                            ,Created_Date = DateTime.Now
                        };

                        _PlanningClose_MachineRepository.Add(_Machine);
                    }
                }

                _unitOfWork.Commit();

                return RedirectToAction("Index", "Home", new { Area = "" });
            }
            catch (DbEntityValidationException z)
            {
                foreach (var eve in z.EntityValidationErrors)
                {
                    Console.WriteLine("Entity of type \"{0}\" in state \"{1}\" has the following validation errors:",
                        eve.Entry.Entity.GetType().Name, eve.Entry.State);
                    foreach (var ve in eve.ValidationErrors)
                    {
                        Console.WriteLine("- Property: \"{0}\", Error: \"{1}\"",
                            ve.PropertyName, ve.ErrorMessage);
                    }
                }
            }

            return RedirectToAction("Index", "Home", new { Area = "" });
        }

        #endregion
    }
}