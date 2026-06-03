using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class ApiKeyExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<ApiKey> _ApiKeyRepository, string Code, int? ItemId)
        {
            bool _codeExists = false;
            _codeExists = _ApiKeyRepository.GetAll()
                .Any(a =>
                    a.Key == Code
                    && (ItemId == null || a.Id != ItemId)
                );

            return _codeExists;
        }
    }
}
