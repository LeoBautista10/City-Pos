using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreConvenioVM
    {
        public string NombreConvenio { get; set; }
        public bool Activo { get; set; }
        public string CapitalTotalConvenio { get; set; }
        public string CapitalDisponibleConvenio { get; set; }
        public string CapitalConvenioFraude { get; set; }
        public string CapitalConvenioEnCreditos { get; set; }

        public CreConvenioVM(Cre_Convenio Convenio)
        {
            this.NombreConvenio = Convenio.Name;
            this.Activo = Convenio.Active;
            this.CapitalTotalConvenio = Convenio.CapitalTotalConvenio?.ToString("C") ?? "$0.00";
            this.CapitalDisponibleConvenio = Convenio.CapitalDisponibleConvenio?.ToString("C") ?? "$0.00";
            this.CapitalConvenioFraude = Convenio.CapitalConvenioFraude?.ToString("C") ?? "$0.00";
            this.CapitalConvenioEnCreditos = Convenio.CapitalConvenioEnCreditos?.ToString("C") ?? "$0.00";
        }

    }
}