using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Finance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class LaborAndIndiractCostsEntities
    {
        public static void SetData(this LaborAndIndirectCosts m, LaborAndIndirectCostsVM vm, int UserID, bool Create)
        {
            m.Cat_MachineId_FK = vm.Cat_MachineId_FK;
            m.MachineHourCost = vm.MachineHourCost;
            m.ManHourCost = vm.ManHourCost;

            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
            else
            {
                m.Modified_User = UserID;
                m.Modified_Date = DateTime.Now;
            }
        }

        public static void SetData(this LaborAndIndirectCosts m, MachineVM vm, int UserID, bool Create)
        {
            m.Cat_MachineId_FK = vm.Id;
            m.MachineHourCost = vm.MachineHourCost;
            m.ManHourCost = vm.ManHourCost;
            m.Modified_User = UserID;
            m.Modified_Date = DateTime.Now;
            if (Create)
            {
                m.Created_User = UserID;
                m.Created_Date = DateTime.Now;
            }
        }
    }
}