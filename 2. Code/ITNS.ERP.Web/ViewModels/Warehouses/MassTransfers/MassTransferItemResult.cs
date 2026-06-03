using ITNS.ERP.Model;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.MassTransfers
{
    public class MassTransferItemResult
    {
        public MassTransferItemResult() { }
        public string Name { get; set; }
        public decimal Existence { get; set; }
        public decimal Sale { get; set; }
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string Group { get; set; }
        public string Series { get; set; }
        public int LotFolio { get; set; }
        public int LotItemId { get; set; }
        public decimal Promedio { get; set; }
        public decimal Reorder { get; set; }
        public decimal MaxArt { get; set; }
        public decimal MaxArtCal { get; set; }
        public decimal Quantity { get; set; }
        public decimal SCurrentQuantity { get; set; }
        public int TPId { get; set; }
        public int BranchId { get; set; }
        public string TPName { get; set; }
        public List<int> Lst_LotItemId { get; set; }
    }

    public class MassTransferItemResultV2
    {
        public int WarehouseItemIdOrLotItemId { get; set; }//warehouse item id=lote, lotItemId=serie
        public string Name { get; set; }
        public decimal Existence { get; set; }
        
        public int ItemId { get; set; }
        public string Series { get; set; }
        public bool ItsASerial { get; set; }

       public MassTransferItemResultV2() { }
    }
}