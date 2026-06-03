using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CreditCollectionExtensions
    {

        public static IQueryable<CreCredito> FilterBy(
            this IEntityBaseRepository<CreCredito> _CreCreditoRepository
            , int? CreditId
            , int? StatusId
            , string CustomerName = ""
            )
        {

            EstatusCredito _statusId = 0;
            if (StatusId != null)
            {
                _statusId = (EstatusCredito)Enum.ToObject(typeof(EstatusCredito), StatusId);
            }
            var items = _CreCreditoRepository
                    .FindBy(
                        a => (CreditId == null || a.Id == CreditId)
                        && (StatusId == null || a.Estatus == _statusId)
                    );
            if (!string.IsNullOrWhiteSpace(CustomerName))
            {
                items = items.Where(
                    a => a.Cliente.Nombre.Contains(CustomerName)
                    || a.Cliente.ApPaterno.Contains(CustomerName)
                    || a.Cliente.ApMaterno.Contains(CustomerName)
                );
            }

            return items;
        }

    }
}
