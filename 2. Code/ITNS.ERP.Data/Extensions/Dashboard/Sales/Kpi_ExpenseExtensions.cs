using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Dashboard.Sales
{
    public static class Kpi_ExpenseExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Model.Kpi_Expense> Kpi_ExpenseRepository, int Year, int Month)
        {
            bool _codeExists = false;

            _codeExists = Kpi_ExpenseRepository.GetAll()
                .Any(a => a.Year == Year && a.Month==Month
                );

            return _codeExists;
        }
    }
}
