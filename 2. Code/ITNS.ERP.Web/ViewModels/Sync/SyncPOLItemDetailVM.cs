using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class SyncPOLItemDetailVM
    {
        public string Account { get; set; }
        public string AccountCode { get; set; }
        public decimal Charge { get; set; }
        public decimal Payment { get; set; }

        public SyncPOLItemDetailVM(SyncPOLDetail spd)
        {
            this.Account = spd.DETCTANOMBRE;
            this.AccountCode = spd.DETCTACODIGO;
            this.Charge = spd.CargoAbono;
            this.Payment = spd.CargoAbono;
        }

        public SyncPOLItemDetailVM() { }
    }
}