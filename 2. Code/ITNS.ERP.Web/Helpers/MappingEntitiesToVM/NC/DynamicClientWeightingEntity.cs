using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.NC
{
    public static class DynamicClientWeightingEntity
    {
        public static void UpdateDynamicClientWeighting(this List<Cre_DinamicoPonderacionCliente> DynamicClientWeighting,
       List<DynamicClientWeightingVM> DynamicClientWeightingVM, int UserId)
        {
            foreach (var entity in DynamicClientWeighting)
            {
                var vm = DynamicClientWeightingVM.FirstOrDefault(x => x.Id == entity.Id);
                if (vm != null)
                {
                    entity.Id = vm.Id;
                    //entity.Cre_Dinamico_FK = vm.DinamicoId;
                    entity.Ponderacion = vm.Ponderacion.Value;

                    entity.Modified_User = UserId;
                    entity.Modified_Date = DateTime.Now;
                }
            }
        }
    }
}