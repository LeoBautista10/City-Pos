using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class PriorityExtensions
    {
        public static bool Exists(this IEntityBaseRepository<Priority> _PriorityRepository, string name, int level, int? itemId)
        {
            return _PriorityRepository.GetAll()
                .Any(a =>
                    (a.Name == name || a.Level == level) &&
                    (itemId == null || a.Id != itemId)
                );
        }
    }
}
