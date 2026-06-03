using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingListItemManifiestoVM
    {
        public int? PickingListItemId { get; set; }
        public int? Index { get; set; }
        public int? ItemId { get; set; } 
        public string Item { get; set; }
        public decimal? BultosCajas { get; set; }
        public decimal? KgBrutos { get; set; }
        public decimal? KgNetos { get; set; }
        public decimal?  PesoTarima { get; set; }
        public decimal? KGPromedioCaja { get; set; }
        public List<string>OC_Origin { get; set; }
        public PickingListItemManifiestoVM() { }
        public PickingListItemManifiestoVM(Model.PickingListItemManifiesto m) {
            this.Index = m.NumberPallet;
            this.PickingListItemId = m.Pil_PickingListItemId_FK;
            this.ItemId = m.CatArticle_ItemId_FK;
            this.Item = m.Article.Name;
            this.BultosCajas = m.NumberBox;
            this.KgBrutos = m.GrossWeight;
            this.KgNetos = m.NetWeight;
            this.PesoTarima = m.PalletWeight;
            this.KGPromedioCaja = m.BoxAverangeWeight;

            if (m.PickingListItemLot != null)
            {
                this.OC_Origin=new List<string>();
                foreach(var Lot in m.PickingListItemLot.AsParallel())
                {
                    var LotItemOriginal = Utilities.GetLotItemParent(Lot.Warehouse_LotItem);

              

                    if (LotItemOriginal != null && LotItemOriginal.ReceptionItem.Count>0)
                        OC_Origin.Add(LotItemOriginal.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio.ToString());
                    
                }
                

            }
           

        }


    }
}