using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Contract
{
    public static class Contract_Extensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Contract> paymentTermRepository, string Code, int? TypeId, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = paymentTermRepository.GetAll()
                .Any(a => a.NoContract == Code
                && (TypeId == null || a.Id != TypeId)
                && a.Companyd_FK == CompanyId);

            return _codeExists;
        }
    }
}
