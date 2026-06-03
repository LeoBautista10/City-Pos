using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class CreAppMsgToSendEntity
    {
        public static void UpdateToSend(this CreAppMsgToSend ToSend, CreCredito Credito,
            CreAppMsgPopup PopUp,string FullPathImg, int UserId, bool New)
        {
            ToSend.CreditoId_FK = Credito.Id;
            ToSend.NombreCliente = Credito.Cliente.NombreCompleto;
            ToSend.Telefono = Credito.Cliente.Telefono;
            ToSend.MensajeHeader = PopUp.MensajeHeader;
            ToSend.MensajeDetalle = PopUp.MensajeDetalle;
            ToSend.ImgPath = FullPathImg;
            ToSend.Estatus = AppMsgToSendEstatus.Pendiente;
            ToSend.FechaEntrega = null;

            if (New)
            {
                ToSend.Created_User = UserId;
                ToSend.Created_Date = DateTime.Now;
            }
            else
            {
                ToSend.Modified_User = UserId;
                ToSend.Modified_Date = DateTime.Now;
            }
        }

    }
}