using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.ConvenioeInversionistas
{
    public static class CreMovimientosCapitalConvenioEntity
    {
        public static void AddMovimientosCapitalConvenio(this CreMovimientosCapitalConvenio MovimientosCapitalConvenio, 
            int ConvenioId, 
            TipoMovimientoConvenio TipoMovimientoConvenio,
            OrigenMovimientoConvenio OrigenMovimientoConvenio,
            decimal Monto,
            int UserId)
        {
            MovimientosCapitalConvenio.Cre_ConvenioId_FK = ConvenioId;
            MovimientosCapitalConvenio.TipoMovimiento = TipoMovimientoConvenio;
            MovimientosCapitalConvenio.OrigenMovimiento = OrigenMovimientoConvenio;
            MovimientosCapitalConvenio.Monto = Monto;

            MovimientosCapitalConvenio.Created_Date = DateTime.Now;
            MovimientosCapitalConvenio.Created_User = UserId;
        }
    }
}
