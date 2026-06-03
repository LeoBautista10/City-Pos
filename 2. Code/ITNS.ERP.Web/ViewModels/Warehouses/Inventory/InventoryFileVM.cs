using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.ViewModels.Sales.Closed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels
{
    public class InventoryFileVM
    {
        public InventoryFileVM() { }

        public int Id { get; set; }
        public string Name { get; set; }
        public bool PDF { get; set; }
        public bool IMAGEN { get; set; }
        public string URL { get; set; }
        public string CreateDate { get; set; }
        public InventoryFileVM(InventoryFile b)
        {
            this.Id = b.Id;
            this.Name = b.Name;
            this.IMAGEN = Name == "" ? false : (Name.ToLower().Contains(".jpg") || Name.ToLower().Contains(".png") || Name.ToLower().Contains(".jpeg")) ? true : false;
            this.PDF = Name == "" ? false : Name.ToLower().Contains(".pdf") ? true : false;
            this.URL = "~/Files/" + b.Inventory.Warehouse.Cat_CompanyId_FK + "/" + "InventoryAudit" + "/" + b.Inventory.Id + "/" + b.Name;
            this.CreateDate = b.Created_Date.ToString();
        }
    }
}