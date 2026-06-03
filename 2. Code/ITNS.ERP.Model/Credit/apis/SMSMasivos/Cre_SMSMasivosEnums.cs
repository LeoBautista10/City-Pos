using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{

    public enum Cre_SMSMasivosEnums
    {
        SolicitudCodigoSMS = 01,
        SolicitudValidarCodigo =02,
        SolicitarCreditos =03,
        SolicitarReportdeEntrega = 04,
        SolicitarAgendas =05,
        SolicitarContactosPorAgenda = 05,
        SolicitudCodigoSMSOTP = 06,
        SolicitudValidarCodigoOTP = 07,
        SolicitudResetCodigoOTP = 08,


        SendCreditoExpirado = 21,
        SendRecordatorioPago=22,
        SendCustomMessage=23, 
        SendCustomVoiceMessage = 24,
        CreateAgenda =25,
        AgendaChangeName = 26,
        DeleteAgenda =27,
        AgregarContacto = 28,
        DeleteContact = 29,

    }
}
