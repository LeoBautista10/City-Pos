using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.KPIS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.KPIS
{
    public static class KPISEntities
    {
        public static void NewKPIS(KPIS_Parameters m, KPIS_ParametersVM vm, bool New, int UserId, int companyId)
        {
            if (New)
            {
                m.Cat_CompanyId_FK = companyId;
                m.Year = DateTime.Now.Year;
                m.Cat_IndicatorId_FK = vm.Cat_IndicatorId.Value;
                ////7///m.Indicators.KPIS_AreasId_FK = vm.AreaId.Value;
                m.Created_Date = DateTime.Now;
                m.Created_User = UserId;
            }
            else
            {
                m.Modified_Date = DateTime.Now;
                m.Modified_User = UserId;
            }

            ICollection<KPIS_ParametersItems> Items = new List<KPIS_ParametersItems>();
            

            
             
            

            

        }
    }
}