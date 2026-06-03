using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog
{
    public static class Cre_NotificationsExtensions
    {
        public static bool DayExists(this IEntityBaseRepository<Model.Cre_Notificaciones> CreNotRepository, decimal day, int? Id,int CompanyId)
        {
            bool _codeExists = false;

            _codeExists = CreNotRepository.GetAll()
                .Any(a => a.DiasVencidos == day
                && (Id==null   || a.Id!=Id)
                && a.Cat_CompanyId_FK == CompanyId);


            return _codeExists;
        }
    }
}
