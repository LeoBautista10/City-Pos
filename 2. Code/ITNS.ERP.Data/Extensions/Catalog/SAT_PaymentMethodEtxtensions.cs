using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ITNS.ERP.Data.Repositories;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class SAT_PaymentMethodEtxtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.SAT_PaymentMethod> paymentTermRepository, string Code, int? TypeId)
        {
            bool _codeExists = false;

            _codeExists = paymentTermRepository.GetAll()
                .Any(a => a.Code == Code && (TypeId == null || a.Id != TypeId));

            return _codeExists;
        }
    }
}
