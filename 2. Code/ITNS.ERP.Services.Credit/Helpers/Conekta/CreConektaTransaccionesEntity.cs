using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.Conekta
{
    public static class CreConektaTransaccionesEntity
    {
        public static void AddConektaTransacciones(this Cre_ConektaTransacciones Conekta, string Referencia1,string Referencia2,
            string Referencia3,string Referencia4,bool Exitoso, Cre_TransaccionesConekta Tipo, int UserId)
        {
            Conekta.Tipo = Tipo;
            Conekta.Fecha = DateTime.Now;
            Conekta.Referencia1 = Referencia1;
            Conekta.Referencia2 = Referencia2;
            Conekta.Referencia3 = Referencia3;
            Conekta.Referencia4 = Referencia4;
            Conekta.Exitoso = Exitoso;
            Conekta.Created_User = UserId;
            Conekta.Created_Date = DateTime.Now;
        }
    }

}
