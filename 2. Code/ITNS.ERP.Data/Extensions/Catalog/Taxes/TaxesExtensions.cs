using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class TaxesExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Taxes> _TaxesRepository, string Code, int? ID)
        {
            bool _codeExists = false;

            _codeExists = _TaxesRepository.GetAll()
                .Any(a => a.Code == Code  && (ID == null || a.Id != ID));

            return _codeExists;
        }

    }
}
