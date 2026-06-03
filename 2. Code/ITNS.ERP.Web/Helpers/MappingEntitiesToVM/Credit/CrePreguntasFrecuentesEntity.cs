using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.Credit.AppMovil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class CrePreguntasFrecuentesEntity
    {
        public static void UpdateFAQs(this CrePreguntasFrecuentes FAQs,
             CrePreguntasFrecuentesVM FAQsVM, int UserId, bool New)
        {
            FAQs.Pregunta = FAQsVM.Pregunta;
            FAQs.Respuesta = FAQsVM.Respuesta;
            FAQs.ImgPath = FAQsVM.ImgPath;
            FAQs.Activo = FAQsVM.Activo;

            if (New)
            {
                FAQs.Created_User = UserId;
                FAQs.Created_Date = DateTime.Now;
            }
            else
            {
                FAQs.Modified_User = UserId;
                FAQs.Modified_Date = DateTime.Now;
            }
        }
    }
}