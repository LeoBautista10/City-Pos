using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Production.Program;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Production
{
    public static class PlanningEntities
    {
        public static void ClosePlanning(this PlanningClose pc, CloseProgrammingVM vm, int UserId)
        {
            pc.Pln_PlanningHeadId_FK = vm.HeadId;
            pc.Quantity = vm.Produced;
            pc.TotalMaterial = vm.Material.Sum(a => a.Subtotal);
            pc.TotalMachine = vm.Machine.Sum(a => a.MachineCost);
            pc.TotalMan = vm.Machine.Sum(a => a.ManCost);
            pc.Total = vm.Machine.Sum(a => a.MachineCost) + vm.Machine.Sum(a => a.ManCost) + vm.Material.Sum(a => a.Subtotal);
            pc.UnitCost = pc.Total / vm.Produced;

            #region Machine
            ICollection<PlanningClose_Machine> Machines = new List<PlanningClose_Machine>();
            if (vm.Machine != null)
            {
                foreach (var item in vm.Machine)
                {
                    Machines.Add(new PlanningClose_Machine()
                    {
                        Pln_PlanninCloseId_FK = pc.Id
                        ,Cat_MachineId_FK = item.MachineId
                        ,Quantity = item.Quantity
                        ,Defective = item.Defective
                        ,Hours = item.Hours
                        ,Year = item.Year
                        ,Week = item.Week
                        ,Day = item.Day
                        ,MachineHourCost = item.MachineHourCost
                        ,MachineCost = item.MachineCost
                        ,ManHourCost = item.ManHourCost
                        ,ManCost = item.ManCost
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                }
            }
            pc.PlanningClose_Machine = Machines;
            #endregion

            #region Material
            ICollection<PlanningClose_Material> Materials = new List<PlanningClose_Material>();
            if (vm.Material != null)
            {
                foreach (var item in vm.Material)
                {
                    Materials.Add(new PlanningClose_Material()
                    {
                        Pln_PlanninCloseId_FK = pc.Id
                        ,DcW_DocumentWarehouseItemLotId_FK = item.DocumentWarehouseItemLotId
                        ,Delivered = item.Delivered
                        ,Returned = item.Returned
                        ,Used = item.Used
                        ,AverageCost = item.AverageCost
                        ,Subtotal = item.Subtotal
                        ,Created_User = UserId
                        ,Created_Date = DateTime.Now
                    });
                }
            }
            pc.PlanningClose_Material = Materials;
            #endregion

            pc.Created_User = UserId;
            pc.Created_Date = DateTime.Now;
        }

        public static void ClosePlanningMachine(this PlanningMachine pm, int UserId)
        {
            pm.Close = true;
            pm.Created_User = UserId;
            pm.Created_Date = DateTime.Now;
        }

        public static void ClosePlanningFinishedProduct(this PlanningFinishedProduct pfp, int UserId)
        {
            pfp.Close = true;
            pfp.Created_User = UserId;
            pfp.Created_Date = DateTime.Now;
        }

        public static void AddPlanningHead(this PlanningHead ph, SaleItem si, int Folio, int CompanyId, int UserId)
        {
            ph.Cat_CompanyId_FK = CompanyId;
            ph.Folio = Folio;
            ph.SA_SaleItemId_FK = si.Id;
            ph.Production = true;
            ph.ReceptionMaterial = true;
            ph.QtyPize = 1;

            ph.Created_User = UserId;
            ph.Created_Date = DateTime.Now;
        }
    }
}