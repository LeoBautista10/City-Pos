using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.NC
{
    public static class DynamicClientPointsEntity
    {
        public static void UpdateDynamicClientPoints(this List<Cre_DinamicoPuntosCliente> DynamicClientPoints,
            List<DynamicClientPointsVM> DynamicClientPointsVM, int UserId)
        {
            foreach (var entity in DynamicClientPoints)
            {
                var vm = DynamicClientPointsVM.FirstOrDefault(x => x.Id == entity.Id);
                if (vm != null)
                {
                    entity.Id = vm.Id;
                    entity.Valor = vm.Valor;
                    entity.Puntos = vm.Puntos.Value;

                    entity.Modified_User = UserId;
                    entity.Modified_Date = DateTime.Now;
                }
            }
        }
    }
}