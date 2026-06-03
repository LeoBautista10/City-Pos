using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{

    public enum Cre_TransaccionesBird
    {
        SolicitarDataContact = 01,
        SolicitarCodigoSMS =02,
        SolicitarValidarCodeSMS = 03,
        SolicitarValidateText = 04,

        SendEstadoCuenta = 21,
        SendPublicidad = 22,
        SendMessage = 23,
        SendCreditAuthorize = 24,
        SendCreditExpired = 25,
        SendRecordatorioPago = 26,
        SendRecordatorioPagoSMS = 27,
        SendCreditExpiredSMS = 28,
        SendPaymentReceipt = 29,
        SendMessageCustomInform = 30,
        SendDiscountCode = 31,
        SendTicketPDF = 32,


    }
}
