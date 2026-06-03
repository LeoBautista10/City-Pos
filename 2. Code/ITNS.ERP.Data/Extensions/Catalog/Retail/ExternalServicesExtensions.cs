using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Retail
{
   public static class ExternalServicesExtensions
    {
        public static Model.CellPhoneMinutes ExternalSKU(
            this IEntityBaseRepository<Model.CellPhoneMinutes> _CellPhoneMinutesRepository,
            bool? TAE, string Sku, bool Active, int CompanyId
            )
        {

          return  _CellPhoneMinutesRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId && 
                                                          (TAE==null || a.TAE == TAE) && 
                                                          a.Sku == Sku && 
                                                          a.Active == Active);

        }
    }
}
