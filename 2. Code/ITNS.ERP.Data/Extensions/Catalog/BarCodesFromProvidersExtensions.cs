using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
   public static class BarCodesFromProvidersExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<BarCodesFromProviders> _BarCodesFromProvidersRepository, int CompanyId, string Code, int? ArticleId)
        {
            

           return _BarCodesFromProvidersRepository.Any(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && a.Code == Code
                    && (ArticleId == null || a.Id != ArticleId)
                );

            
        }

    }
}
