using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.STP
{
    public static class CreSTPTransaccionesEntity
    {
        public static void AddSTPTransaccion(this Cre_STPTransacciones STPTransacciones,int CreditoId,string CuentaClave,int CurrentId, Cre_TransaccionesSTP Tipo)
        {
            STPTransacciones.Tipo = Tipo;
            STPTransacciones.Fecha = DateTime.Now;
            STPTransacciones.Referencia1 = CreditoId.ToString();
            STPTransacciones.Referencia2 = CuentaClave;
            STPTransacciones.Referencia3 = null;
            STPTransacciones.Referencia4 = null;
            STPTransacciones.Exitoso = true;
            STPTransacciones.Created_User = CurrentId;
            STPTransacciones.Created_Date = DateTime.Now;
        }
    }
}