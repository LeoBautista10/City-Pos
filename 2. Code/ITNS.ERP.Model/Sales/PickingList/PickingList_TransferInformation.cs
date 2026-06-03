using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PickingList_TransferInformation:CommonTableTracking
    {
        //esto es solo para autotransporte
        public PickingList_TransferInformation() { }
        public int PickingListId_FK { get; set; }
        public int? AutoTransporteId_FK { get; set; }
        public int? IdentificacionVehicularId_FK { get; set; }
        public int? SeguroId_FK { get; set; }
        public int? RemolqueId_FK { get; set; }
        public int? TiposFiguraTransporteId_FK { get; set; }

        public PickingList PickingList { get; set; }
        public virtual AutoTransporte AutoTransporte { get; set; }
        public virtual IdentificacionVehicular IdentificacionVehicular { get; set; }
        public virtual Seguros Seguros { get; set; }
        public virtual Remolques Remolques { get; set; }
        public virtual TiposFigura TiposFigura { get; set; }

    }
}
