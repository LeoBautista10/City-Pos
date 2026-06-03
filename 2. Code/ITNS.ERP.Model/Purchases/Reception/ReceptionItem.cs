using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ReceptionItem : CommonTableTrackingWithId
    {
        public ReceptionItem()
        {
            this.Assets = new HashSet<Assets>();
            this.ReceptionItemItems = new HashSet<ReceptionItemItems>();
            this.ReceptionFile = new HashSet<ReceptionFile>();
            this.ReceptionItemManifiesto = new HashSet<ReceptionItemManifiesto>();
            this.ReceptionItem_DataLabel = new HashSet<ReceptionItem_DataLabel>();
        }

        public int RE_ReceptionId_FK { get; set; }
        public int PO_PurchaseOrderItemId_FK { get; set; }
        public int? WHS_WarehouseLotItemId_FK { get; set; }
        public decimal Delivered { get; set; }
        public decimal ToDeliver { get; set; }
        public decimal ToReceive { get; set; }
        public string Observations { get; set; }
        public string NoSerialized { get; set; }
        public int? UnitOfMeasureConversionId_FK { get; set; }
        public decimal? ReceivedInCurrentUnitOfMeasure { get; set; }
        public decimal? Return { get; set; }//solo funciona para REA o empresas que no manejen NC por dev(Proveedor)
        public DateTime? DateReturn { get; set; }//solo funciona para REA o empresas que no manejen NC por dev(Proveedor)
        public bool Hidden { get; set; }
        public decimal? SurplusQuantity { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? PackingDate { get; set; }
        public int? QtyCases { get; set; }

        public virtual Reception Reception { get; set; }
        public virtual PurchaseOrderItem PurchaseOrderItem { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual UnitOfMeasureConversion UnitOfMeasureConversion { get; set; }
        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<ReceptionItemItems> ReceptionItemItems { get; set; }
        public virtual ICollection<ReceptionFile> ReceptionFile { get; set; }
        public virtual ICollection<ReceptionItemManifiesto> ReceptionItemManifiesto { get; set; }
        public virtual ICollection<ReceptionItem_DataLabel> ReceptionItem_DataLabel { get; set; }
    }
}