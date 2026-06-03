using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.BuroCredito
{
    public static class CreBuroCreditoTransaccionesEntity
    {
        public static void AddBuroCreditoTransaccion(this Cre_BuroCreditoTransacciones BuroTransacciones, int Referencia1, string Referencia2,
            string Referencia3,string Referencia4,bool Exitoso, Cre_TransaccionesBuroCredito Tipo, int CurrentId)
        {
            BuroTransacciones.Tipo = Tipo;
            BuroTransacciones.Fecha = DateTime.Now;
            BuroTransacciones.Referencia1 = Referencia1.ToString();
            BuroTransacciones.Referencia2 = Referencia2;
            BuroTransacciones.Referencia3 = Referencia3;
            BuroTransacciones.Referencia4 = Referencia4;
            BuroTransacciones.Exitoso = Exitoso;
            BuroTransacciones.Created_User = CurrentId;
            BuroTransacciones.Created_Date = DateTime.Now;
        }
    }
}
