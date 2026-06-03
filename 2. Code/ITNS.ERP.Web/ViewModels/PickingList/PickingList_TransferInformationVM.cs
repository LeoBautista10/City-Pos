using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.PickingList
{
    public class PickingList_TransferInformationVM
    {
        public int PickingListId { get; set; }
        public int? AutoTransporteId { get; set; }
        public int? IdentificacionVehicularId { get; set; }
        public int? SeguroId { get; set; }
        public int? RemolqueId{ get; set; }
        public int? TiposFiguraTransporteId { get; set; }

        //public PickingList_TransferInformationVM(Model.PickingList_TransferInformation pt) {
        //    this.PickingListId = pt.PickingListId_FK;
        //    this.AutoTransporteId = pt.AutoTransporteId_FK;
        //    this.IdentificacionVehicularId= pt.IdentificacionVehicularId_FK;
        //    this.SeguroId = pt.SeguroId_FK;
        //    this.RemolqueId = pt.RemolqueId_FK;
        //    this.TiposFiguraTransporteId = pt.TiposFiguraTransporteId_FK;
        //}
        public PickingList_TransferInformationVM() { }
    }
}