using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class PurchaseOrderExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository
            ,IEntityBaseRepository<Company> _CompanyRepository
            ,int CompanyId
            )
        {
            int Folio = _PurchaseOrderRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && !a.PO_External).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.PurchaseOrder;
        }

        public static IQueryable<PurchaseOrder> GetPurchaseOrders(
            this IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? ProviderId
            ,int? CurrencyId
            ,int? GroupId
            ,int? StatusId
            ,int? users
            ,bool ocPropias
            ,int? UserId
            , int? PurchaseOrderId=null
            )
        {

            if (PurchaseOrderId != null)
                return _PurchaseOrderRepository.FindBy(a => a.Id == PurchaseOrderId && a.Cat_CompanyId_FK == CompanyId);


            if (ocPropias)
            {
                return _PurchaseOrderRepository
                .FindBy(a =>
                    (a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                    && a.Cat_CompanyId_FK == CompanyId
                    && (ProviderId == null || a.Cat_ProviderId_FK == ProviderId)
                    && (CurrencyId == null || a.Quotation.Cat_CurrencyId_FK == CurrencyId)
                    && (GroupId == null || a.Quotation.Cat_GroupId_FK == GroupId)
                    && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                    && (users == null || a.Quotation.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                    && (a.Created_User== UserId)
                ).OrderByDescending(a => a.Id);
            }

            return _PurchaseOrderRepository
                .FindBy(a => 
                    (a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                    && a.Cat_CompanyId_FK == CompanyId
                    && (ProviderId == null || a.Cat_ProviderId_FK == ProviderId)
                    && (CurrencyId == null || a.Quotation.Cat_CurrencyId_FK == CurrencyId)
                    && (GroupId == null || a.Quotation.Cat_GroupId_FK == GroupId)
                    && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                    && (users == null || a.Quotation.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                    &&(PurchaseOrderId==null || a.Id==PurchaseOrderId.Value)
                ).OrderByDescending(a => a.Id);
        }


        public static IQueryable<PurchaseOrder> GetPurchaseOrders_Ex(
            this IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int CompanyId
            , int? ProviderId
            , int? CurrencyId
            , int? GroupId
            , int? StatusId
            , bool? Closed
            , int? PurchaseOrderId = null
            )
        {
            if (PurchaseOrderId == null)
            {
                return _PurchaseOrderRepository
                    .FindBy(a =>
                        (a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1))  
                        && a.Cat_CompanyId_FK == CompanyId
                        && (ProviderId == null || a.Cat_ProviderId_FK == ProviderId)
                        && (CurrencyId == null || a.Quotation.Cat_CurrencyId_FK == CurrencyId)
                        && (GroupId == null || a.Quotation.Cat_GroupId_FK == GroupId)
                        && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                        && (Closed == null || a.PurchaseOrderExternal.SummaryClosedContracts.Any() == Closed)
                        && a.PO_External
                    ).OrderBy(a => a.Folio);
            }
            else
            {
                return _PurchaseOrderRepository
                    .FindBy(a =>
                        a.Id == PurchaseOrderId  
                        && a.Cat_CompanyId_FK == CompanyId
                        && (ProviderId == null || a.Cat_ProviderId_FK == ProviderId)
                        && (CurrencyId == null || a.Quotation.Cat_CurrencyId_FK == CurrencyId)
                        && (GroupId == null || a.Quotation.Cat_GroupId_FK == GroupId)
                        && (StatusId == null || a.Sys_PurchaseStatusId_FK == StatusId)
                        && (Closed == null || a.PurchaseOrderExternal.SummaryClosedContracts.Any() == Closed)
                        && a.PO_External
                    ).OrderBy(a => a.Folio);
            }
         
        }

    }
}
