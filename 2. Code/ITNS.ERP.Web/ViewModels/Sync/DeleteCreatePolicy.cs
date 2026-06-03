using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class DeleteCreatePolicy
    {
        public int FacturaId { get; set; }
        public int FolioFactura { get; set;}
        public int PolizaId { get; set; }
        public int FolioPoliza { get; set; }
        public decimal Total { get; set; }
        public int Status { get; set; }
        public DateTime Fecha { get; set; }

        public DeleteCreatePolicy(DeleteCreatePolicy p, int Status) {
            this.FacturaId = p.FacturaId;
            this.FolioFactura = p.FolioFactura;
            this.PolizaId = p.PolizaId;
            this.FolioPoliza = p.FolioPoliza;
            this.Total = p.Total;
            this.Status=Status;
            this.Fecha = p.Fecha;
        }

        public DeleteCreatePolicy() { }
    }
}