using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class CreMovimientosCapitalConvenioVM
    {
        public string ConvenioNombre{ get; set; }
        public string TipoMovimiento { get; set; }
        public string OrigenMovimiento { get; set; }
        public decimal Monto { get; set; }
        public string CreateDate { get; set; }
        public CreMovimientosCapitalConvenioVM(CreMovimientosCapitalConvenio MovimientosCapitalConvenio)
        {
            this.ConvenioNombre = MovimientosCapitalConvenio.Cre_Convenio.Name;
            this.TipoMovimiento = MovimientosCapitalConvenio.TipoMovimiento.ToString();
            this.OrigenMovimiento = MovimientosCapitalConvenio.OrigenMovimiento.ToString();
            this.Monto = MovimientosCapitalConvenio.Monto;
            this.CreateDate = Utilities.DateFormatViews(MovimientosCapitalConvenio.Created_Date);
        }
    }
}