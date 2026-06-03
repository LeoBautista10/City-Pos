using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class CreDynamicEntity
    {
        public static void UpdateCreDynamic(this Cre_Dinamico Dynamic, DynamicVM DynamicVM,int UserId)
        {
            Dynamic.Id = DynamicVM.Id;
            Dynamic.Cre_ConvenioId_FK = DynamicVM.ConvenioId;
            Dynamic.Cre_SocioId_FK = DynamicVM.SocioId;
            Dynamic.PonderacionCliente = DynamicVM.PonderacionCliente.Value;
            Dynamic.PonderacionCredito = DynamicVM.PonderacionCredito.Value;
            Dynamic.PonderacionRenovacion = DynamicVM.PonderacionRenovacion.Value;
            Dynamic.DiasRestraso = DynamicVM.DiasRetraso;

            Dynamic.Modified_User = UserId;
            Dynamic.Modified_Date = DateTime.Now;
        }
    }
}