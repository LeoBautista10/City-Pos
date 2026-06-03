using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CreditQueryExtensions
    {

        public static IQueryable<CreCredito> FilterBy (
            this IEntityBaseRepository<CreCredito> _CreCreditoRepository
            , int? CreditNumber
            , List<int> StatusId
            , string CustomerName = ""
            ,DateTime? DateStart = null
            , DateTime? DateEnd = null)
        {

            int? _CreditNumber = null;
            List<int>_StatusId = new List<int>(); _StatusId.Add(0);

            if (CreditNumber != null)
            {
                _CreditNumber = CreditNumber;
                return _CreCreditoRepository.All.Where(
                            a => a.Id == _CreditNumber
                        );
            }
            if (StatusId != null)
            {
                _StatusId = StatusId;
                return _CreCreditoRepository.FindBy(
                    a => _StatusId.Contains((int)a.Estatus) &&
                         (!DateStart.HasValue || DbFunctions.TruncateTime(a.Created_Date) >= DateStart) &&
                         (!DateEnd.HasValue || DbFunctions.TruncateTime(a.Created_Date) <= DateEnd)
                );


            }

            if (!string.IsNullOrWhiteSpace(CustomerName))
            {

                return _CreCreditoRepository.All.Where(
                        a => a.Cliente.Nombre.Contains(CustomerName)
                        || a.Cliente.ApPaterno.Contains(CustomerName)
                        || a.Cliente.ApMaterno.Contains(CustomerName)
                    );
            }

            return null;
        }
    }
}
