using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Finance
{ 
    public static class PPInvoiceExtensions
    {
        public static IEnumerable<PPInvoice> GetInvoiceForUser(
            this IEntityBaseRepository<PPInvoice> _InvoiceRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int? CompanyId
            , int? CustomerId
            , int? UserId
            , int? CurrencyId
            , bool Admin
            )
        {

            var Result = _InvoiceRepository.FindBy(
                                                    a => a.Created_Date >= DateStart
                                                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) && 
                                                        a.PP_InvoiceStatusID_FK != 9
                                                        //&& (CompanyId == null || a.Sale.Cat_CompanyId_FK == CompanyId)
                                                        //&& (CustomerId == null || a.Sale.Cat_CustomerId_FK == CustomerId) 
                                                        ).OrderByDescending(a => a.Created_Date);

            return Result;
        }

        public static IEnumerable<PPInvoice> GetInvoiceForCurrency(
             this IEntityBaseRepository<PPInvoice> _InvoiceRepository
             , int? CompanyId  
             , int? CurrencyId
             , List<int> InvoiceStatusID
             , int? ProviderId
             )
        { 
            var Result = _InvoiceRepository
                .FindBy(a =>
                     (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                      (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId) &&
                      (ProviderId == null || a.Cat_ProviderId_FK == ProviderId) &&
                      InvoiceStatusID.Contains(a.PP_InvoiceStatusID_FK) &&
                      a.PP_InvoiceStatusID_FK != 9
                    ).OrderByDescending(a => a.Created_Date);

            return Result;
        }
    }
}
