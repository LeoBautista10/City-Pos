using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class StateExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<State> StateRepository, string Code, int? StateID, int? CountryID)
        {
            bool _codeExists = false;

            _codeExists = StateRepository.GetAll()
                .Any(a => a.Code == Code && a.Cat_CountryId_FK == CountryID && (StateID == null || a.Id != StateID));

            return _codeExists;
        }
    }
}
