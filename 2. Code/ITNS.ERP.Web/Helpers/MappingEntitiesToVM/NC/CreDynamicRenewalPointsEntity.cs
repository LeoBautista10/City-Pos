using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.NC
{
    public static class CreDynamicRenewalPointsEntity
    {
        public static void UpdateCreDynamicRenewalPoints(this List<Cre_DinamicoPuntosRenovacion> DynamicBenefits,
         List<DynamicRenewalPointsVM> DynamicBenefitsVM, int UserId)
        {
            foreach (var entity in DynamicBenefits)
            {
                var vm = DynamicBenefitsVM.FirstOrDefault(x => x.Id == entity.Id);
                if (vm != null)
                {
                    entity.Id = vm.Id;
                    entity.Cre_Dinamico_FK = vm.DinamicoId;
                    entity.Valor = vm.Valor.Value;
                    entity.Puntos = vm.Puntos.Value;


                    entity.Modified_User = UserId;
                    entity.Modified_Date = DateTime.Now;
                }
            }
        }
    }
}