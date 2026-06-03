using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class PaymentTermExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<PaymentTerms> paymentTermRepository, string Code, int? paymentTermID,int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = paymentTermRepository.GetAll()
                            .Any(a => a.Code == Code && a.Cat_CompanyId_FK == CompanyId &&
                            (
                                paymentTermID == null || a.Id != paymentTermID
                            ));

            return _codeExists;
        }
    }
}
