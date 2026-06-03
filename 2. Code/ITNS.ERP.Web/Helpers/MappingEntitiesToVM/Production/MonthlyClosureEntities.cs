using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Production.MonthlyClosings;
using System;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Production
{
    public static class MonthlyClosureEntities
    {
        public static void AddMonthlyClosure(this MonthlyClosure mc, MonthlyClosureVM vm, int UserId, int CompanyId, bool Create)
        {
            if (Create)
            {
                mc.Cat_CompanyId_FK = CompanyId;
                mc.Year = vm.Year;
                mc.Month = vm.Month;
                mc.TotalPlanning = vm.TotalPlanning;
                mc.StandardTotalMaterial = Math.Round(vm.StandardTotalMaterial, 2);
                mc.StandardTotalMachine = Math.Round(vm.StandardTotalMachine, 2);
                mc.StandardTotalMan = Math.Round(vm.StandardTotalMan, 2);
                mc.StandardTotal = Math.Round(vm.StandardTotal, 2);
                mc.Closed = false;

                mc.Created_User = UserId;
                mc.Created_Date = DateTime.Now;
            }
            else
            {
                mc.Modified_User = UserId;
                mc.Modified_Date = DateTime.Now;
            }

            mc.RealTotalMaterial = Math.Round(vm.RealTotalMaterial.Value, 2);
            mc.RealTotalMachine = Math.Round(vm.RealTotalMachine.Value, 2);
            mc.RealTotalMan = Math.Round(vm.RealTotalMan.Value, 2);
            mc.RealTotal = mc.RealTotalMaterial + mc.RealTotalMachine + mc.RealTotalMan;

            mc.ExtraTotalMaterial = mc.RealTotalMaterial - mc.StandardTotalMaterial;
            mc.ExtraTotalMachine = mc.RealTotalMachine - mc.StandardTotalMachine;
            mc.ExtraTotalMan = mc.RealTotalMan - mc.StandardTotalMan;
            mc.ExtraTotal = mc.ExtraTotalMaterial + mc.ExtraTotalMachine + mc.ExtraTotalMan;
        }

        public static void CloseMonthlyClosure(this MonthlyClosure mc, DateTime PolicyDate, int UserId)
        {
            mc.PolicyDate = PolicyDate;
            mc.Closed = true;

            mc.Modified_User = UserId;
            mc.Modified_Date = DateTime.Now;
        }
    }
}