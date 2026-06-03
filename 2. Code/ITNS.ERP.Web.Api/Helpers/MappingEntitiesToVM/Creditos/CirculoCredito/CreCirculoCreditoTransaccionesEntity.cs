using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.CirculoCredito
{
    public static class CreCirculoCreditoTransaccionesEntity
    {
        public static void AddCirculoCreditoTransaccion(this Cre_CirculoCreditoTransacciones BuroTransacciones, int Referencia1, string Referencia2,string Referencia3,string Referencia4, int CurrentId)
        {
            BuroTransacciones.Tipo = ((int)CreTransaccionesCirculoCredito.SolicitarScore);
            BuroTransacciones.Fecha = DateTime.Now;
            BuroTransacciones.Referencia1 = Referencia1.ToString();
            BuroTransacciones.Referencia2 = Referencia2;
            BuroTransacciones.Referencia3 = Referencia3;
            BuroTransacciones.Referencia4 = Referencia4;
            BuroTransacciones.Exitoso = true;
            BuroTransacciones.Created_User = CurrentId;
            BuroTransacciones.Created_Date = DateTime.Now;
        }
    }
    public enum CreTransaccionesCirculoCredito
    {
        SolicitarScore =1,
    }
}