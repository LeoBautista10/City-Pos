using ITNS.ERP.Model.Credit;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.NC
{
    public static class CreDynamicCreditPoints
    {
        public static void UpdateCreDynamicCreditPoints(this List<Cre_DinamicoPuntosCreditos> DynamicCreditPoints,
            List<DynamicCreditPointsVM> DynamicCreditPointsVM, int UserId)
        {
            foreach (var entity in DynamicCreditPoints)
            {
                var vm = DynamicCreditPointsVM.FirstOrDefault(x => x.Id == entity.Id);
                if (vm != null)
                {
                    entity.Id = vm.Id;
                    entity.Cre_Dinamico_FK = vm.DinamicoId;

                    entity.Puntos = vm.Puntos.Value;


                    entity.Modified_User = UserId;
                    entity.Modified_Date = DateTime.Now;
                }
            }
        }
    }
}