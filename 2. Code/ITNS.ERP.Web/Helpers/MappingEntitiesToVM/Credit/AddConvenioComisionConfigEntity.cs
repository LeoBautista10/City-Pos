using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit
{
    public static class AddConvenioComisionConfigEntity
    {
        public static void AddCreContratosConvenios(this CreConvenioComisionConfig ComisionConfig, 
            CreConvenioComisionConfigCreateVM ComisionConfigVM, 
            bool Create,
            int UserId)
        {
            ComisionConfig.Id = ComisionConfigVM.Id;

            ComisionConfig.Cre_ConvenioId_FK = ComisionConfigVM.ConvenioId;
            ComisionConfig.TipoOperacion = ComisionConfigVM.TipoOperacion;
            ComisionConfig.TipoEvento = ComisionConfigVM.TipoEvento;
            ComisionConfig.TipoMonto = ComisionConfigVM.TipoMonto;
            ComisionConfig.Descripcion = ComisionConfigVM.Descripcion;
            ComisionConfig.Monto = ComisionConfigVM.Monto;
            ComisionConfig.Activo = ComisionConfigVM.Activo;
            ComisionConfig.Cre_SocioId_FK = ComisionConfigVM.SocioId;

            if (Create)
            {
                ComisionConfig.Created_Date = DateTime.Now;
                ComisionConfig.Created_User = UserId;
            }
            else
            {
                ComisionConfig.Modified_Date = DateTime.Now;
                ComisionConfig.Modified_User = UserId;
            }
        }


    }
}