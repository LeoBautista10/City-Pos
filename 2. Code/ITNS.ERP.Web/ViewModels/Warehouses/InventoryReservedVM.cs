using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class InventoryReservedVM
    {
        public string Folio { get; set; }
        public decimal Quantity { get; set; }
        public bool IsPOSTicket { get; set; } = false;
        public string Branch { get; set; }
        public bool showBranch { get; set; } = false;
        public string Customer { get; set; }
        public string OV { get; set; }
        public bool InEnglish { get; set; }


        public InventoryReservedVM(SA_POSItemsLot plil,bool IsPOSTicket)
        {
            this.Folio = string.Format("{0}{1}"
                , "POS"
                , plil.SA_POSItems.SA_POS.Folio
                );
            this.Quantity = plil.Quantity;
            this.IsPOSTicket = IsPOSTicket;
            this.Branch = plil.SA_POSItems.SA_POS.Warehouse.Name;
        }

        public InventoryReservedVM(PickingListItemLot plil)
        {
            
            this.Folio = string.Format("{0}{1}"
                ,plil.PickingListItem.PickingList.Sale.Company.CompanyStartFolio.PrefixPickingList
                ,plil.PickingListItem.PickingList.Folio
                );
            
                this.Customer = plil.PickingListItem.PickingList.Sale.Customer.Name;
                this.OV = string.Format("{0}{1}", plil.PickingListItem.PickingList.Sale.Company.CompanyStartFolio.PrefixSale, plil.PickingListItem.PickingList.Sale.Folio);
            
            this.Quantity = plil.Quantity;
        }
        public InventoryReservedVM(MassTransferItem plil, bool showBranch)
        {
            this.Folio = string.Format("{0}{1}"
                , plil.MassTransfer.Company.CompanyStartFolio.PrefixMassTransfer
                , plil.MassTransfer.Folio
                );
            this.Quantity = plil.Quantity;
            this.showBranch = showBranch;
            this.Branch = plil.MassTransfer.Warehouse_End.Name;
        }

        public InventoryReservedVM(DocumentWarehouseItemLot dwil)
        {
            this.Folio = string.Format("{0}{1}"
                ,dwil.DocumentWarehouseItem.DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                ,dwil.DocumentWarehouseItem.DocumentWarehouse.Folio
                );

            var Returned = dwil.ReturnDocumentWarehouseItem.Any() ? dwil.ReturnDocumentWarehouseItem.Sum(a => a.Quantity) : 0;
            this.Quantity = dwil.Quantity - Returned;
        }

        public InventoryReservedVM() { }
    }
}