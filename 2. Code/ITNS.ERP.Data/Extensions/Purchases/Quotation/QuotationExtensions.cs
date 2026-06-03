using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class QuotationExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<Quotation> _QuotationRepository
            ,IEntityBaseRepository<Company> _CompanyRepository
            ,int CompanyId
            ,bool Direct
            )
        {
            int Folio = _QuotationRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && a.Direct == Direct).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
            {
                if (Direct)
                    return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.DirectQuotation;
                else
                    return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.Quotation;
            }
        }

        public static IQueryable<Quotation> GetQuotations(
            this IEntityBaseRepository<Quotation> _QuotationRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? ProviderId
            ,int? CurrencyId
            ,int? GroupId
            ,int? StatusId
            ,bool? Direct
            ,int? users
            )
        {
            return _QuotationRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Cat_CompanyId_FK == CompanyId
                    && (ProviderId == null || a.QuotationProvider.Any(b => b.Cat_ProviderId_FK == ProviderId))
                    && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                    && (GroupId == null || a.Cat_GroupId_FK == GroupId)
                    && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                    && (users == null || a.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                    && a.Direct == Direct
                )
                .OrderByDescending(a => a.Folio);
        }
    }
}
