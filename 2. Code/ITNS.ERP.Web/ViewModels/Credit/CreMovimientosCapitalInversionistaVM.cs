using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreMovimientosCapitalInversionistaVM
    {
        public string NombreConvenio { get; set; }
        public string NombreInversionista { get; set; }
        public string TipoMovimiento { get; set; }
        public string OrigenMovimiento { get; set; }
        public string Monto { get; set; }
        public string Descripcion { get; set; }
        public string CreatedDate {get;set;}

        public CreMovimientosCapitalInversionistaVM(CreMovimientosCapitalInversionista MovimientosCapitalInversionista)
        {
            this.NombreConvenio = MovimientosCapitalInversionista.Cre_Convenio.Name;
            this.NombreInversionista = MovimientosCapitalInversionista.Cre_Inversionista.Name;
            this.TipoMovimiento = MovimientosCapitalInversionista.TipoMovimiento.ToString();
            this.OrigenMovimiento = MovimientosCapitalInversionista.OrigenMovimiento.ToString();
            this.Monto = MovimientosCapitalInversionista.Monto.ToString("C");
            this.Descripcion = MovimientosCapitalInversionista.Descripcion;
            this.CreatedDate = Utilities.DateFormatViews(MovimientosCapitalInversionista.Created_Date);
        }
    }
}