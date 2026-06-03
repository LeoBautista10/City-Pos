using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Warehouse_LotItem : CommonTableTrackingWithId
    {
        public Warehouse_LotItem()
        {
            this.Warehouse_LotItem_Children = new HashSet<Warehouse_LotItem>();
            this.InventoryItem_Original = new HashSet<InventoryItem>();
            this.InventoryItem_Parent = new HashSet<InventoryItem>();
            this.InventoryCount = new HashSet<InventoryCount>();
            this.Warehouse_Historical = new HashSet<Warehouse_Historical>();
            this.PickingListItemLot = new HashSet<PickingListItemLot>();
            this.ReceptionItem = new HashSet<ReceptionItem>();
            this.Adjust = new HashSet<Adjust>();
            this.Transfer_Start = new HashSet<Transfer>();
            this.Transfer_End = new HashSet<Transfer>();
            this.DocumentWarehouseItemLot = new HashSet<DocumentWarehouseItemLot>();
            this.PlanningFinishedProduct = new HashSet<PlanningFinishedProduct>();
            this.ConvertMP_Start = new HashSet<ConvertMP>();
            this.ConvertMP_End = new HashSet<ConvertMP>();
            this.Warehouse_Thicknesses = new HashSet<Warehouse_Thicknesses>();
            this.PPInvoice_ReturnItemLot = new HashSet<PPInvoice_ReturnItemLot>();
            this.MassTransferItem_Start = new HashSet<MassTransferItem>();
            this.MassTransferItem_End = new HashSet<MassTransferItem>();
            this.ConsolidatedItem = new HashSet<ConsolidatedItem>();
            this.TransformationMaterialItemLot = new HashSet<TransformationMaterialItemLot>();
            this.Contract_Series = new HashSet<Contract_Series>();
            this.PackingBox_WarehouseItem = new HashSet<PackingBox_WarehouseItem>();
            this.Folios_Breathalyser = new HashSet<Folios_Breathalyser>();
            this.SA_POSItemsLot = new HashSet<SA_POSItemsLot>();
            this.CFDI_CreditNoteExtraInfo = new HashSet<CFDI_CreditNoteExtraInfo>();
        }

        public int WHS_WarehouseLotId_FK { get; set; }
        public int Folio { get; set; }
        public int? WHS_WarehouseLotItem_ParentId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal CurrentQuantity { get; set; }
        public string Shelf { get; set; }
        public bool Finished { get; set; }
        public bool? Consolidated { get; set; }
        public string Serial { get; set; }
        public DateTime? ExpireDate { get; set; }
        public DateTime? PackingDate { get; set; }
        public int? Warehouse_UbicationId_FK { get; set; }
        public string NoSerie { get; set; }
        public decimal? BoxAverangeWeight { get; set; }
        public string ArticleCode
        {
            get
            {
                return this.Warehouse_Lot.WarehouseItem.Article.Code;
            }
        }
        public string ArticleName
        {
            get
            {
                return this.Warehouse_Lot.WarehouseItem.Article.Name;
            }
        }
        public string ArticleFullName
        {
            get
            {
                return string.Format("{0}-{1}-{2}-{3}-{4}-{5}",
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Code,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Name,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Classification_2?.Name,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Description,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name,
                                                                    this.NoSerie
                                                                    );
            }
        }

        public string ArticleFullNamePDF
        {
            get
            {
                return string.Format("{0}-{1}-{2}-{3}-{4}",
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Code,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Name,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Classification_2?.Name,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Description,
                                                                    this.Warehouse_Lot.WarehouseItem.Article.Cat_Brand?.Name
                                                                    );
            }
        }

        public virtual Warehouse_Ubication Warehouse_Ubication { get; set; }
        public virtual Warehouse_Lot Warehouse_Lot { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem_Parent { get; set; }
        public virtual Warehouse_Reserved Warehouse_Reserved { get; set; }
        public virtual ICollection<Warehouse_LotItem> Warehouse_LotItem_Children { get; set; }
        public virtual ICollection<InventoryItem> InventoryItem_Original { get; set; }
        public virtual ICollection<InventoryItem> InventoryItem_Parent { get; set; }
        public virtual ICollection<InventoryCount> InventoryCount { get; set; }
        public virtual ICollection<Warehouse_Historical> Warehouse_Historical { get; set; }
        public virtual ICollection<PickingListItemLot> PickingListItemLot { get; set; }
        public virtual ICollection<ReceptionItem> ReceptionItem { get; set; }
        public virtual ICollection<Adjust> Adjust { get; set; }
        public virtual ICollection<Transfer> Transfer_Start { get; set; }
        public virtual ICollection<Transfer> Transfer_End { get; set; }
        public virtual ICollection<ConvertMP> ConvertMP_Start { get; set; }
        public virtual ICollection<ConvertMP> ConvertMP_End { get; set; }
        public virtual ICollection<DocumentWarehouseItemLot> DocumentWarehouseItemLot { get; set; }
        public virtual ICollection<PlanningFinishedProduct> PlanningFinishedProduct { get; set; }
        public virtual ICollection<Warehouse_Thicknesses> Warehouse_Thicknesses { get; set; }
        public virtual ICollection<PPInvoice_ReturnItemLot> PPInvoice_ReturnItemLot { get; set; }
        public virtual ICollection<MassTransferItem> MassTransferItem_Start { get; set; }
        public virtual ICollection<MassTransferItem> MassTransferItem_End { get; set; }
        public virtual ICollection<ConsolidatedItem> ConsolidatedItem { get; set; }
        public virtual ICollection<TransformationMaterialItemLot> TransformationMaterialItemLot { get; set; }
        public virtual ICollection<Contract_Series> Contract_Series { get; set; }
        public virtual ICollection<PackingBox_WarehouseItem> PackingBox_WarehouseItem { get; set; }
        public virtual ICollection<Folios_Breathalyser> Folios_Breathalyser { get; set; }
        public virtual ICollection<SA_POSItemsLot> SA_POSItemsLot { get; set; }
        public virtual ICollection<CFDI_CreditNoteExtraInfo> CFDI_CreditNoteExtraInfo { get; set; }
    }
}
