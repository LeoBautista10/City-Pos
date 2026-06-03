using ITNS.ERP.Model;

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    public class PurchaseOrderVM 
    {
        public string Folio { get; set; }
        public DateTime Fecha { get; set; }
        public string NombreProveedor { get; set; }
        
        public PurchaseOrderVM(PurchaseOrder po)
        {




            this.Folio = string.Format("{0}{1}", po.Company.CompanyStartFolio.PrefixPurchaseOrder, po.Folio);
            this.Fecha = po.Created_Date;
            this.NombreProveedor = string.Format("{0}", po.Provider.Name);
           
            
        }
        public PurchaseOrderVM() { }



    }
}
