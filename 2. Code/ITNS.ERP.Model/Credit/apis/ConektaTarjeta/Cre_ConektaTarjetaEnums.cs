using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.ConektaTarjeta
{
    public enum Cre_TransaccionesConektaTarjeta
    {
        SolicitudOrdenPagoTarjeta = 01,
        SolicitudOrdenPagoTarjetaExistente = 02,
        SolicitudCambioMetodoPagoDefault = 03,
        //SolicitarOrdenes = 03,

        //SolicitudUpdateDiasVigencia = 03,
        //SolicitudLinkPago = 04,
        //SolicitarClabeSPEI = 05,
        //SolicitarToken = 06,
        //SolicitarTransacciones = 07,


        //RecepcionCodigoPagoEfectivo = 21,
        RecepcionPagoTarjeta = 21,
        RecepcionPagoExpirado = 22,
        RecepcionPagoDeclinado = 23,
        RecepcionPagoEfectivo = 21,

        //EnviarLinkPagoEmail = 24,
        //CrearPlan = 25,
        //SubscribeToaPlan = 26,
        //CrearCliente = 26,
        //CrearClienteTokenizado = 27,
        //CrearOrdenPagoTarjeta = 28,
        //RecepcionLinkPago = 29
    }
}
