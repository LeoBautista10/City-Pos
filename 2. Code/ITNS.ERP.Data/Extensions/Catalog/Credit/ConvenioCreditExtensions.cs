using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Credit
{
    public static class ConvenioCreditExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Cre_Convenio> _Cre_ConvenioRepository, string Code, int? Id, int CompanyId)
        {

            return _Cre_ConvenioRepository.GetAll()
                  .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id));
        }
    }
}
