using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Catalog.Customer
{
    public static class CustomerTagsExtensions
    {

        public static IQueryable<RetailCustomerTags> GetCustomerTags(
            this IEntityBaseRepository<RetailCustomerTags> _RetailCustomerTagsRepository
            , int CompanyId
             , DateTime DateStart
            , DateTime DateEnd
            , string Tag
            , bool? IsTelcel
            )
        {



            if (!string.IsNullOrEmpty(Tag) && !string.IsNullOrWhiteSpace(Tag))
                return _RetailCustomerTagsRepository.FindBy(a => a.Tag == Tag && (IsTelcel == null || a.IsTelcel == IsTelcel));


            return _RetailCustomerTagsRepository
                .FindBy(a =>
                             a.Customer.Cat_CompanyId_FK == CompanyId &&
                             a.Created_Date >= DateStart &&
                             a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                            (IsTelcel == null || a.IsTelcel == IsTelcel)
                          );



        }
    }
}
