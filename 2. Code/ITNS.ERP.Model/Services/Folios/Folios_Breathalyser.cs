using ITNS.ERP.Model.System.enums.Services;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Folios_Breathalyser:CommonTableTrackingWithId
    {
        public Folios_Breathalyser()
        {
            this.Folios_Log_Breathalysers = new HashSet<Folios_Log_Breathalyser>();
        }
        public int FolioId_FK { get; set; }
        public BreathalyzerStatus Status { get; set; }
        public string NoSerie { get; set; }
        public string Model { get; set; }
        public DateTime DischargeDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int WarehouseLotItemId_FK { get; set; }
        public string Comments { get; set; }
        public virtual Folios Folios { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual ICollection<Folios_Log_Breathalyser> Folios_Log_Breathalysers { get; set; }

    }
}
