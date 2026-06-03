using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class ClassificationValeExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.ClassificationVale> ClassificationValeRepository, string Code, int? TypeId, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = ClassificationValeRepository.GetAll()
                .Any(a => a.Code == Code
                && (TypeId == null || a.Id != TypeId)
                && a.Cat_CompanyId_FK == CompanyId);

            return _codeExists;
        }
    }
}
