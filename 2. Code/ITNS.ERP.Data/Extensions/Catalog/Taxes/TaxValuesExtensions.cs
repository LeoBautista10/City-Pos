using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Taxes
{
   public static class TaxValuesExtensions
    {
        public static decimal? GetTaxValueById(this IEntityBaseRepository<Model.ValueTaxes> _ValueTaxesRepository, int Id)
        {
           return _ValueTaxesRepository.GetSingle(a => a.Id == Id)?.Value;

            
        }
    }
}
