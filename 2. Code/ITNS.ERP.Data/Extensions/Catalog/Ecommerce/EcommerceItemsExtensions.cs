using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class EcommerceItemsExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Ecommerce_Cat_Article> _ArticleRepository, int CompanyId, string Code, int? ArticleId)
        {
            bool _codeExists = false;

            _codeExists = _ArticleRepository.GetAll()
                .Any(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && a.Code == Code
                    && (ArticleId == null || a.Id != ArticleId)
                );

            return _codeExists;
        }
    }
}
