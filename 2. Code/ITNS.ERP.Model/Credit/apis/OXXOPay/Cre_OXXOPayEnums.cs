using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.OXXOPay
{
    public enum Cre_TipoTransaccionesOXXOPay
    {
        SolicitudReferenciaOXXO = 01,
        SolicitudReferenciaOXXOExistente = 02,

        CreateWebHook = 21,
        GetWebHook = 22,
        UpdateWebHook = 23,


        AprobarPagos = 101,
        RecibirOrdenPago =102,


    }
    public enum Cre_EstatusTransaccionesOXXOPay
    {
        PagoAplicado = 01,
        Duplicado = 02,
        ReferenciaExpirada = 03,
        Exitosa = 04,
        NoExitosa = 05,
        Nueva = 06

    }
    public enum Cre_ActivoTransaccionesOXXOPay
    {
        Activo = 01,
        Terminado = 02,

    }

}
