using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class CreMovimientosCapitalConvenioEntity
    {
        public static void AddMovimientosCapitalInversionistaConvenio(this CreMovimientosCapitalInversionista MovimientosInversionistasConvenio,
        int ConvenioId,
        int InversionistaId,
        TipoMovimientoConvenio TipoMovimientoConvenio,
        OrigenMovimientoConvenio OrigenMovimientoConvenio,
        decimal Monto,
        string Descripcion,
        int UserId)
        {
            MovimientosInversionistasConvenio.Cre_ConvenioId_FK = ConvenioId;
            MovimientosInversionistasConvenio.Cre_InversionistaId_FK = InversionistaId;
            MovimientosInversionistasConvenio.TipoMovimiento = TipoMovimientoConvenio;
            MovimientosInversionistasConvenio.OrigenMovimiento = OrigenMovimientoConvenio;
            MovimientosInversionistasConvenio.Monto = Monto;
            MovimientosInversionistasConvenio.Descripcion = Descripcion;

            MovimientosInversionistasConvenio.Created_Date = DateTime.Now;
            MovimientosInversionistasConvenio.Created_User = UserId;
        }
    }
}