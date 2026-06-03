using System;
using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class BranchSalesWebVM
    {
        public int Id { get; set; }
        public int Warehouse { get; set; }
        public string BranchOffice { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public BranchSalesWebVM(BranchSalesWeb s)
        {
            this.Id = s.Id;
            this.Warehouse = s.Cat_WarehouseId_FK;
            this.BranchOffice =string.Format("{0} | {1}", s.Warehouse.Code,s.Warehouse.Name);
            this.City = s.Warehouse.City.Name;
            this.State = s.Warehouse.City.State.Name;
        }


    }
}