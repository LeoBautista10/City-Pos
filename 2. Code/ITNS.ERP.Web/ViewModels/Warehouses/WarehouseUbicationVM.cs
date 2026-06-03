using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Warehouses;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class WarehouseUbicationVM
    {
        public WarehouseUbicationVM() { }
        public int Id  { get; set; }
        public int WHS_WarehouseId_FK { get; set; }
        public string Ubication_X { get; set; }
        public string Ubication_Y { get; set; }
        public string Ubication_Z { get; set; }
        public decimal Volume { get; set; }
        public decimal VolumeUse { get; set; }
        public bool In_use { get; set; }
        public bool New { get; set; }
        public WarehouseUbicationVM(Warehouse_Ubication wu)
        {
            this.Id = wu.Id;
            this.Ubication_X = wu.Ubication_X;
            this.Ubication_Y = wu.Ubication_Y;
            this.Ubication_Z = wu.Ubication_Z;
            this.Volume = wu.Volume;
            this.In_use = wu.In_use;
            this.VolumeUse = (decimal)(wu.Volume - wu.Warehouse_LotItem.Where(w => w.Finished == false).Sum(s => s.CurrentQuantity * s.Warehouse_Lot.WarehouseItem.Article.Volume));
            if (this.Volume == this.VolumeUse)
                this.In_use = false;
            else
                this.In_use = true;
        }
    }
}