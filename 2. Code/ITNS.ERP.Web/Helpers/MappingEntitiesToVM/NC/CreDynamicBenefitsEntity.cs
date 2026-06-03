using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.NC
{
    public static class CreDynamicBenefitsEntity
    {
        public static void UpdateCreDynamicBenefits(this List<Cre_DinamicoBeneficios> DynamicBenefits, 
            List<DynamicBenefitsVM> DynamicBenefitsVM, int UserId)
        {
            foreach (var entity in DynamicBenefits)
            {
                var vm = DynamicBenefitsVM.FirstOrDefault(x => x.Id == entity.Id);
                if (vm != null)
                {
                    entity.Id  = vm.Id;
                    entity.Cre_Dinamico_FK = vm.DinamicoId;
                    entity.Valor = vm.Valor.Value;
                    entity.Enganche = vm.Enganche.Value;
                    entity.Intereses = vm.Intereses.Value;

                    entity.Modified_User = UserId;
                    entity.Modified_Date = DateTime.Now;
                }
            }
        }
    }
}