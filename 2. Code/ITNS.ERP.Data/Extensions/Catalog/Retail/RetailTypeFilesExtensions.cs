using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Retail
{
   public static class RetailTypeFilesExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<RetailTypeFiles> _RetailTypeFilesRepository, string Code, int? Id, int CompanyId)
        {
            return _RetailTypeFilesRepository.FindBy(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId && (Id == null || a.Id != Id)).Any();
        }
    }
}
