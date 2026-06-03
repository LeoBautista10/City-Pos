using ITNS.ERP.Model.HeyBank;
using ITNS.ERP.Model.HeyBank.CAAS;
using ITNS.ERP.Model.HeyBank.DAAS;
using ITNS.ERP.Model.HeyBank.DATR;
using ITNS.ERP.Model.HeyBank.TAAS;
using ITNS.ERP.Model.HeyBank.VAAS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Helpers.HeyBank
{
    public static class HeyBankTransaccionesEntity
    {
        public static void AddDATRTransacciones(this HeyBankDATRTransacciones DATRTransacciones,
           string Referencia1,
           string Referencia2,
           string Referencia3,
           string Referencia4,
           bool Exitoso,
           int CurrentId,
           HeyBankTransaccionesDATR Tipo)
        {
            DATRTransacciones.Tipo = Tipo;
            DATRTransacciones.Fecha = DateTime.Now;
            DATRTransacciones.Exitoso = Exitoso;
            DATRTransacciones.Created_User = CurrentId;
            DATRTransacciones.Created_Date = DateTime.Now;
            DATRTransacciones.Referencia1 = Referencia1;
            DATRTransacciones.Referencia2 = Referencia2;
            DATRTransacciones.Referencia3 = Referencia3;
            DATRTransacciones.Referencia4 = Referencia4;
        }

        public static void AddTAASTransacciones(this HeyBankTAASTransacciones TAASTransacciones,
           string Referencia1,
           string Referencia2,
           string Referencia3,
           string Referencia4,
           bool Exitoso,
           int CurrentId,
           HeyBankTransaccionesTAAS Tipo)
        {
            TAASTransacciones.Tipo = Tipo;
            TAASTransacciones.Fecha = DateTime.Now;
            TAASTransacciones.Exitoso = Exitoso;
            TAASTransacciones.Created_User = CurrentId;
            TAASTransacciones.Created_Date = DateTime.Now;
            TAASTransacciones.Referencia1 = Referencia1;
            TAASTransacciones.Referencia2 = Referencia2;
            TAASTransacciones.Referencia3 = Referencia3;
            TAASTransacciones.Referencia4 = Referencia4;
        }
        public static void AddVAASTransacciones(this HeyBankVAASTransacciones VAASTransacciones,
           string Referencia1,
           string Referencia2,
           string Referencia3,
           string Referencia4,
           bool Exitoso,
           int CurrentId,
           HeyBankTransaccionesVAAS Tipo)
        {
            VAASTransacciones.Tipo = Tipo;
            VAASTransacciones.Fecha = DateTime.Now;
            VAASTransacciones.Exitoso = Exitoso;
            VAASTransacciones.Created_User = CurrentId;
            VAASTransacciones.Created_Date = DateTime.Now;
            VAASTransacciones.Referencia1 = Referencia1;
            VAASTransacciones.Referencia2 = Referencia2;
            VAASTransacciones.Referencia3 = Referencia3;
            VAASTransacciones.Referencia4 = Referencia4;
        }

        public static void AddDAASTransacciones(this HeyBankDAASTransacciones DAASTransacciones,
           string Referencia1,
           string Referencia2,
           string Referencia3,
           string Referencia4,
           bool Exitoso,
           int CurrentId,
           HeyBankTransaccionesDAAS Tipo)
        {
            DAASTransacciones.Tipo = Tipo;
            DAASTransacciones.Fecha = DateTime.Now;
            DAASTransacciones.Exitoso = Exitoso;
            DAASTransacciones.Created_User = CurrentId;
            DAASTransacciones.Created_Date = DateTime.Now;
            DAASTransacciones.Referencia1 = Referencia1;
            DAASTransacciones.Referencia2 = Referencia2;
            DAASTransacciones.Referencia3 = Referencia3;
            DAASTransacciones.Referencia4 = Referencia4;
        }

        public static void AddCAASTransacciones(this HeyBankCAASTransacciones CAASTransacciones,
           string Referencia1,
           string Referencia2,
           string Referencia3,
           string Referencia4,
           bool Exitoso,
           int CurrentId,
           HeyBankTransaccionesCAAS Tipo)
        {
            CAASTransacciones.Tipo = Tipo;
            CAASTransacciones.Fecha = DateTime.Now;
            CAASTransacciones.Exitoso = Exitoso;
            CAASTransacciones.Created_User = CurrentId;
            CAASTransacciones.Created_Date = DateTime.Now;
            CAASTransacciones.Referencia1 = Referencia1;
            CAASTransacciones.Referencia2 = Referencia2;
            CAASTransacciones.Referencia3 = Referencia3;
            CAASTransacciones.Referencia4 = Referencia4;
        }
    }
}
