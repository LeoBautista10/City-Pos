using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Services
{
    public static class TechnicalExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Technical> paymentTermRepository, int Code, int? TypeId, int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = paymentTermRepository.GetAll()
                .Any(a => a.UserId_Fk == Code
                && (TypeId == null || a.Id != TypeId)
                && a.CompanyId_FK == CompanyId);

            return _codeExists;
        }
    }
}
