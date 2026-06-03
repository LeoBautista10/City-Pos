using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.Comisiones
{
    public class InvoiceVM
    {
        public string FechaCreacion { get; set; }
        public int ConvenioId { get; set; }
        public string Convenio { get; set; }
        public int SocioId { get; set; }
        public string Socio { get; set; }
        public bool Revisado { get; set; }

        public string FechaRevision { get; set; }
        public string UserAutorizaRevision{ get; set; }

        public CreEstatusFacturacion  EstatusFacturacion { get; set; }
        public InvoiceVM() { }
    }
    public class InvoiceDTO
    {
        public DateTime Created_Date { get; set; }

        public int ConvenioId { get; set; }
        public string Convenio { get; set; }

        public int SocioId{ get; set; }
        public string Socio { get; set; }

        public bool Revisado { get; set; }
        public DateTime? FechaRevision { get; set; }

        public string UserAutorizaName { get; set; }
        public string UserAutorizaLastName { get; set; }

        public CreFacturacionEstatus? EstatusFacturacion { get; set; }
        public bool Cancelada { get; set; }
        public InvoiceDTO() { }

    }
}