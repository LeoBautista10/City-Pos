using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.ReceptionsManifiesto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Purchases.Receptions
{
    public class ReceptionItemBarcodeDataVM
    {
        public int? ReceptionItemId { get; set; }
       
        public string ItemBarCode { get; set; }
        public string ItemCode { get; set; }
        public DateTime? ProductionDate { get; set; }
        public decimal? Weight { get; set; }
        public string OtherData { get; set; }

        public ReceptionItemBarcodeDataVM(Model.ReceptionItem_DataLabel l) {
            this.ReceptionItemId = l.RE_ReceptioItemId_FK;
            this.Weight = l.Weight;
            this.ItemBarCode = l.ValueLabel;
            this.ItemCode = l.ReceptionItem.PurchaseOrderItem.Article.UPC;
            this.ProductionDate = l.ProductionDate;
        }
        public ReceptionItemBarcodeDataVM() { }

    }
}