using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class WarehouseRolesInChargeVM
    {
        public int? Id { get; set; }
        public int? WHS_WarehouseId { get; set; }
        public int? Sys_RoleId { get; set; }
        public string Rol { get; set; }

        public WarehouseRolesInChargeVM(Model.WarehouseRolesInCharge r)
        {
            this.Id = r.Id;
            this.WHS_WarehouseId = r.WHS_WarehouseId_FK;
            this.Sys_RoleId = r.Sys_RoleId_FK;
            this.Rol = r.Roles?.Name;
        }
        public WarehouseRolesInChargeVM()
        {

        }
    }
}