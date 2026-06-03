using ITNS.ERP.Model.System.enums.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Service.Folios
{
    public class BreathalysersVM
    {
        public int? Id { get; set; }
        //public ReathalysersStatus Status { get; set; } = ReathalysersStatus.Recibido;
        public int Status { get; set; }
        public string NoSerie { get; set; }
        public string Model { get; set; }
        public DateTime? DischargeDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? WarehouseLotItemId { get; set; }
        public string Warehouse { get; set; }
        public string Comments { get; set; }
        public BreathalysersVM(Model.Folios_Breathalyser FB) {
            this.Id = FB.Id;
            this.Status =(int)FB.Status;
            this.NoSerie = FB.NoSerie;
            this.Model = FB.Model;
            this.DischargeDate = FB.DischargeDate;
            this.ReleaseDate = FB.ReleaseDate;
            this.WarehouseLotItemId = FB.WarehouseLotItemId_FK;
            this.Warehouse = FB.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code;
            this.Comments = FB.Comments;


        }
        public BreathalysersVM() { }
    }
}