using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Production.Record;
using System;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Production
{
    public static class RecordEntities
    {
        public static void UpdateDailyEntry(this PlanningMachineRecord pmr, DailyEntryVM deVM, int UserId, int Day, bool Create)
        {
            if (Create)
            {
                pmr.Pln_PlanningMachineId_FK = deVM.Id;
                pmr.Day = Day;

                pmr.Created_User = UserId;
                pmr.Created_Date = DateTime.Now;
            }
            else
            {
                pmr.LastQuantity = pmr.Quantity;
                pmr.LastDefective = pmr.Defective;
                pmr.LastHours = pmr.Hours;

                pmr.Modified_User = UserId;
                pmr.Modified_Date = DateTime.Now;
            }

            pmr.Quantity = deVM.Amount.Value;
            pmr.Defective = deVM.Defective == null ? 0 : deVM.Defective.Value;
            pmr.Hours = deVM.Hours.Value;
            pmr.Observations = deVM.Observations;
        }

        public static void CreateDailyEntry(this PlanningMachineRecordExtras pmre, int MachineId, int ReasonId, int Year, int Week, int Day, decimal Hours, string Observation, int UserId)
        {
            pmre.Cat_MachineId_FK = MachineId;
            pmre.Cat_ReasonId_FK = ReasonId;
            pmre.Year = Year;
            pmre.Week = Week;
            pmre.Day = Day;
            pmre.Hours = Hours;
            pmre.Observations = Observation;

            pmre.Created_User = UserId;
            pmre.Created_Date = DateTime.Now;
        }

        public static void AddPlanningFinishedProduct(this PlanningFinishedProduct pfp, FinishedMaterialVM vm, int Folio, int LotItemId, int UserId)
        {
            pfp.Folio = Folio;
            pfp.Pln_PlanningHeadId_FK = vm.PlanningHeadId.Value;
            pfp.WHS_WarehouseLotItemId_FK = LotItemId;
            pfp.Quantity = vm.Quantity.Value;
            pfp.StandardPack = 1;// vm.StandardPack.Value;
            pfp.Observations = vm.Observation;
            pfp.Authorize = null;
            pfp.Close = false;

            pfp.Created_User = UserId;
            pfp.Created_Date = DateTime.Now;
        }

        public static void AuthorizePlanningFinishedProduct(this PlanningFinishedProduct pfp, bool Authorize, string Observations, int UserId)
        {
            pfp.Authorize = Authorize;
            pfp.Admin_User_AuthorizeId_FK = UserId;
            pfp.AuthorizeObservations = Observations;

            pfp.Modified_User = UserId;
            pfp.Modified_Date = DateTime.Now;
        }
    }
}