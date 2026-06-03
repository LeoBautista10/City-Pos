using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.ConektaEfectivo
{
    public static class Cre_ConektaEfectivoTransaccionesEntity
    {
        public static void AddTransacciones(this Cre_ConektaEfectivoTransacciones Transacciones, string Referencia1, string Referencia2,
            string Referencia3, string Referencia4, bool Exitoso, Cre_TransaccionesConektaEfectivo Tipo, int UserId,int?CreditoId = null, decimal? Monto = null)
        {
            Transacciones.Tipo = Tipo;
            Transacciones.Fecha = DateTime.Now;
            Transacciones.Referencia1 = Referencia1;
            Transacciones.Referencia2 = Referencia2;
            Transacciones.Referencia3 = Referencia3;
            Transacciones.Referencia4 = Referencia4;
            Transacciones.Exitoso = Exitoso;
            Transacciones.CreditoId_FK = CreditoId;
            Transacciones.Monto = Monto;
            Transacciones.Created_User = UserId;
            Transacciones.Created_Date = DateTime.Now;
        }
    }
}
