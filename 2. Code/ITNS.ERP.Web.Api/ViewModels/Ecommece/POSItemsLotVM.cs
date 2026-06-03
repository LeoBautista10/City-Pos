using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class POSItemsLotVM
    {
        public int SA_POSItemsId { get; set; }
        public int WHS_LotItemId { get; set; }
        public decimal Quantity { get; set; }
        public string Serie { get; set; }
        public List<string> Lst_Series { get; set; }
        public decimal? SpecificCost { get; set; }
        public POSItemsLotVM(Model.SA_POSItemsLot lot)
        {
            this.SA_POSItemsId = lot.SA_POSItemsId_FK;
            this.WHS_LotItemId = lot.WHS_LotItemId_FK;
            this.Quantity = lot.Quantity;
            this.Serie = lot.Warehouse_LotItem?.NoSerie?.Trim();
            this.Lst_Series = new List<string>();
            if (!string.IsNullOrEmpty(this.Serie))
            {
                if (this.Serie.Contains(','))
                    this.Lst_Series = this.Serie.Split(',').ToList();
                else
                {
                    if (this.Serie.Contains(';'))
                        this.Lst_Series = this.Serie.Split(';').ToList();
                    else
                        this.Lst_Series.Add(this.Serie);

                }
            }
            this.SpecificCost = lot.SpecificCost;
        }
        public POSItemsLotVM() { }
    }
}