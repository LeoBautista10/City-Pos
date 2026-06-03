using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.KPIS
{
    public static class KPISExtensions
    {
        public static IEnumerable<KPIS_Parameters> GetKPIS_Year(
            this IEntityBaseRepository<KPIS_Parameters> _CustomerRequestRepository,
            DateTime DateStart, 
            DateTime DateEnd,
            int? AreaId,
            int CompanyId
            )
        {
            //Areas
            /*
             1-venta
             2-compra
             3-finanzas
             4-produccion
             5-procesos
             6-almacen
             */
            return _CustomerRequestRepository
                .FindBy(
                       a => a.Year >= DateStart.Year
                    && a.Year < DbFunctions.AddYears(DateEnd, 1).Value.Year
                    && (AreaId == null ||a.Indicators.KPIS_AreasId_FK==AreaId)
                    && a.Cat_CompanyId_FK == CompanyId
                    && a.Indicators.Active
                ).Include(a => a.KPIS_ParametersItems);
        }

    }
}
