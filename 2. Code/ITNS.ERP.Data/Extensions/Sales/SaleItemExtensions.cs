using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Sales
{
    public static class SaleItemExtensions
    {
        public static IEnumerable<SaleItem> GetSaleItemsForPlanning(
            this IEntityBaseRepository<SaleItem> _SaleItemRepository
            ,int CompanyId
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int? CustomerId
            ,int? ArticleId
            )
        {
            var Result = _SaleItemRepository.FindBy(a =>
                a.Sale.Cat_CompanyId_FK == CompanyId
                && a.Produce == true
                && a.RequiredDate >= DateStart
                && a.RequiredDate < DbFunctions.AddDays(DateEnd, 1)
                && (CustomerId == null || a.Sale.Cat_CustomerId_FK == CustomerId)
                && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                );
            return Result;
        }

        public static IEnumerable<SaleItem> GetOrderTrackings(
            this IEntityBaseRepository<SaleItem> _SaleItemRepository,
            int CompanyId, 
            DateTime? DateStart, 
            DateTime? DateEnd,
            int? SaleOrder,
            int? PlanningId,
            int? PickingListId,
            int? InvoiceId,
            int? CustomerId,
            int? ArticleId
            )
        {
            return _SaleItemRepository.FindBy(a =>
            a.Sale.Cat_CompanyId_FK == CompanyId
            && (DateStart == null || a.Created_Date >= DateStart)
            && (DateEnd == null || a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
            && (SaleOrder == null || a.Sale.Folio == SaleOrder)
            && (PlanningId == null || a.PlanningHead.Where(b => b.Folio == PlanningId).Any())
            && (PickingListId == null || a.PickingListItem.Where(b => b.PickingList.Folio == PickingListId).Any())
            && (InvoiceId == null || a.CFDI_InvoiceItem.Where(b => b.Invoice.Folio == InvoiceId).Any())
            && (CustomerId == null || a.Sale.Customer.Id == CustomerId)
            && (ArticleId == null || a.Article.Id == ArticleId)
            );            
        }
    }
}
