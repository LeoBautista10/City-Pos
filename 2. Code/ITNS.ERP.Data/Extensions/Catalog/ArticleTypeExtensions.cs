using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
   public static class ArticleTypeExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Type> paymentTermRepository, string Code, int? TypeId, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = paymentTermRepository.GetAll()
                .Any(a => a.Code == Code 
                && (TypeId == null || a.Id != TypeId)
                && a.Cat_CompanyId_FK == CompanyId);

            return _codeExists;

        }
    }
}
