using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.Credit.AppMovil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class CreAppMsgPopupEntity
    {
        public static void UpdatePopup(this CreAppMsgPopup Popup, CreAppMsgPopupVM vm, AppMsgPopupFiltro? Filtro , int UserId, bool New)
        {
            Popup.MensajeHeader = vm.MensajeHeader;
            Popup.MensajeDetalle = vm.MensajeDetalle;
            Popup.ImgPath = vm.ImgPath;
            Popup.Telefono = vm.Telefono;
            Popup.CreditoId_FK = vm.CreditoId_FK;
            Popup.Filtro = Filtro;
            Popup.Activo = vm.Activo;

            if (New)
            {
                Popup.Created_User = UserId;
                Popup.Created_Date = DateTime.Now;
            }
            else
            {
                Popup.Modified_User = UserId;
                Popup.Modified_Date = DateTime.Now;
            }
        }

    }
}