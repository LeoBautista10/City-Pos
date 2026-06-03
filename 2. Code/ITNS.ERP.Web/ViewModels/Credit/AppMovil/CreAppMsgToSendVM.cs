using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit.AppMovil
{
    public class CreAppMsgToSendVM
    {
        public int Id { get; set; }
        public string MensajeHeader { get; set; }
        public int CreditoId_FK { get; set; }
        public string NombreCliente { get; set; }
        public string Telefono { get; set; }
        public AppMsgToSendEstatus Estatus { get; set; }
        public string FechaCreacion { get; set; }
        public string FechaEntrega { get; set; }
        public CreAppMsgToSendVM(){ }
        public CreAppMsgToSendVM(CreAppMsgToSend ToSend)
        {
            this.Id = ToSend.Id;
            this.MensajeHeader = ToSend.MensajeHeader;
            this.CreditoId_FK = ToSend.CreditoId_FK;
            this.NombreCliente = ToSend.NombreCliente;
            this.Telefono = ToSend.Telefono;
            this.Estatus = ToSend.Estatus;
            this.FechaCreacion = Utilities.DateFormatViews(ToSend.Created_Date);
            this.FechaEntrega = ToSend.FechaEntrega.HasValue ?Utilities.DateFormatViews(ToSend.FechaEntrega.Value): string.Empty;

        }
    }
}