using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class RequestQuotationExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<RequestQuotation> _RequisitionRepository
            ,int CompanyId
            )
        {
            return _RequisitionRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max() + 1;
        }


        public static int NextVersion(
            this IEntityBaseRepository<RequestQuotation> _RequisitionRepository
            , int CompanyId, int? ParentId
            )
        {
            return (int)_RequisitionRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && a.ParentId_Fk==ParentId).Select(a => a.Version).DefaultIfEmpty(1).Max() + 1;
        }

        public static IQueryable<RequestQuotation> GetRequestQuotations(
            this IEntityBaseRepository<RequestQuotation> _RequestQuotationRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? Department
            )
        {
            #region Department
            ICollection<int> Status = new List<int>();

            switch (Department)
            {
                case 1:
                    Status.Add(1);
                    Status.Add(10);
                    Status.Add(11);
                    Status.Add(12);
                    break;
                case 2:
                    Status.Add(2);
                    Status.Add(3);
                    break;
                case 3:
                    Status.Add(4);
                    Status.Add(5);
                    break;
                case 4:
                    Status.Add(6);
                    Status.Add(7);
                    break;
                case 5:
                    Status.Add(8);
                    Status.Add(9);
                    break;
            }
            #endregion

            return _RequestQuotationRepository
                    .FindBy(a => a.DateApplication >= DateStart
                        && a.DateApplication < DbFunctions.AddDays(DateEnd, 1)
                        && a.Cat_CompanyId_FK == CompanyId
                        && (Status.Count() == 0 || Status.Contains(a.Sys_RequestQuotationStatusId_FK))
                    )
                    .OrderByDescending(a => a.Folio);
        }
    }
}
