using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class CFDI_InvoiceItemExtensions
    {
        public static IQueryable<CFDI_InvoiceItem> GetCFDI_InvoiceItemsForCostSale(
            this IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? CustomerId
            ,int? ArticleId
            ,int? InvoiceFolio
            ,bool? Foreign
            ,int? Sale
            ,int? SellerId
            )
        {
            return _CFDI_InvoiceItemRepository
                .FindBy(a =>
                    a.Invoice.Cat_CompanyId_FK == CompanyId
                    && a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                    && a.Invoice.Cat_TypeInvoiceId_FK == 1
                    //&& a.SA_SaleItemId_FK != null
                    //&& a.Pil_PickingItemId_FK != null
                    && a.Invoice.InvoiceStatusId_FK != 9
                    && a.Invoice.InvoiceStatusId_FK != 10
                    && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (InvoiceFolio == null || a.Invoice.Folio == InvoiceFolio)
                    && (Foreign == null || a.Invoice.Customer.Foreign == Foreign)
                    && (Sale == null || a.SaleItem.Sale.Folio == Sale)
                    &&(SellerId==null || a.SaleItem.Sale.SellerId_FK==SellerId)
                    &&a.Invoice.Folio>=1000
                )
                .OrderBy(a => a.Invoice.Folio);
        }

        public static IQueryable<CFDI_InvoiceItem> GetCFDI_InvoiceItemsNCForCostSale(
            this IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? CustomerId
            ,int? ArticleId
            ,int? InvoiceFolio
            ,bool? Foreign
            , int? SellerId
            )
        {
            return _CFDI_InvoiceItemRepository
                .FindBy(a =>
                    a.Invoice.Cat_CompanyId_FK == CompanyId
                    && a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Invoice.Cat_SAT_TypeDocumentId_FK == 2
                    && a.Invoice.Cat_TypeInvoiceId_FK == 3
                    //&& a.SA_SaleItemId_FK != null
                    //&& a.Pil_PickingItemId_FK != null
                    && a.Invoice.InvoiceStatusId_FK != 9
                    && a.Invoice.InvoiceStatusId_FK != 10
                    && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (InvoiceFolio == null || a.Invoice.Folio == InvoiceFolio)
                    && (Foreign == null || a.Invoice.Customer.Foreign == Foreign)
                    &&(SellerId==null || a.SaleItem.Sale.SellerId_FK==SellerId)
                )
                .Include(a => a.Invoice.InvoiceRelationNC.Select(b => b.Invoice_AP.CFDI_InvoiceItem.Select(c => c.SaleItem)))
                .OrderBy(a => a.Invoice.Folio);
        }

        #region Full
        public static IQueryable<CFDI_InvoiceItem> GetCFDI_InvoiceItemsForCostSaleFull(
    this IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository
    , DateTime DateStart
    , DateTime DateEnd
    , int CompanyId
    , int? CustomerId
    , int? ArticleId
    , int? InvoiceFolio
    , bool? Foreign
    , int? Sale
    , int? SellerId
    , int? WarehouseId 
    )
        {
            return _CFDI_InvoiceItemRepository
                .FindBy(a =>
                    a.Invoice.Cat_CompanyId_FK == CompanyId
                    && a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                    && (a.Invoice.Cat_TypeInvoiceId_FK == 1 || a.Invoice.Cat_TypeInvoiceId_FK ==5)
                    && (WarehouseId == null || a.Invoice.WHS_WarehouseId_FK == WarehouseId.Value || a.SaleItem.Sale.WHS_WarehouseId_FK == WarehouseId.Value)
                    && a.Invoice.InvoiceStatusId_FK != 9
                    && a.Invoice.InvoiceStatusId_FK != 10
                    && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (InvoiceFolio == null || a.Invoice.Folio == InvoiceFolio)
                    && (Foreign == null || a.Invoice.Customer.Foreign == Foreign)
                    && (Sale == null || a.SaleItem.Sale.Folio == Sale)
                    && (SellerId == null || a.SaleItem.Sale.SellerId_FK == SellerId || a.Invoice.Cat_SellerId_FK == SellerId)
                    && a.Invoice.Folio > 1000
                )
                .OrderBy(a => a.Invoice.Folio);
        }

        public static IQueryable<CFDI_InvoiceItem> GetCFDI_InvoiceItemsNCForCostSaleFull(
            this IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int CompanyId
            , int? CustomerId
            , int? ArticleId
            , int? InvoiceFolio
            , bool? Foreign
            , int? SellerId
            , int? WarehouseId
            )
        {
            return _CFDI_InvoiceItemRepository
                .FindBy(a =>
                    a.Invoice.Cat_CompanyId_FK == CompanyId
                    && a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Invoice.Cat_SAT_TypeDocumentId_FK == 2
                    && a.Invoice.Cat_TypeInvoiceId_FK == 3 
                    && a.Invoice.InvoiceStatusId_FK != 9
                    && a.Invoice.InvoiceStatusId_FK != 10
                    && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (InvoiceFolio == null || a.Invoice.Folio == InvoiceFolio)
                    && (Foreign == null || a.Invoice.Customer.Foreign == Foreign)
                    && (SellerId == null || a.SaleItem.Sale.SellerId_FK == SellerId)
                )
                .Include(a => a.Invoice.InvoiceRelationNC.Select(b => b.Invoice_AP.CFDI_InvoiceItem.Select(c => c.SaleItem)))
                .OrderBy(a => a.Invoice.Folio);
        }
        #endregion


        public static IQueryable<CFDI_InvoiceItem> GetCFDI_InvoiceItemsForMayoreo(
        this IEntityBaseRepository<CFDI_InvoiceItem> _CFDI_InvoiceItemRepository
        , DateTime DateStart, DateTime DateEnd, int? RetailTypeSale, int? BranchOfficeId, int? CustomerId, string Folio, int? Group, int? SubgroupId, int? Group3Id,
       int? PlazaId, int CompanyId, int? ZonaId, int? Divisionid) 
        {
            return _CFDI_InvoiceItemRepository
                .FindBy(a =>
                    a.Invoice.Cat_CompanyId_FK == CompanyId
                    && a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                    && a.Invoice.Cat_TypeInvoiceId_FK == 1 
                    && a.Pil_PickingItemId_FK != null
                    && a.Invoice.InvoiceStatusId_FK != 9
                    && a.Invoice.InvoiceStatusId_FK != 10
                    && a.Article.SubGroup.Group.Result == true
                    && (Folio == "" || a.Invoice.Folio+"" == Folio)
                    && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                    && (Group == null || a.Article.SubGroup.Cat_GroupId_FK == Group)
                    && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (PlazaId == null || a.Invoice.Warehouse.Cat_PlazaId_FK == PlazaId)
                    && (ZonaId == null || a.Invoice.Warehouse.Cat_ZoneId_FK == ZonaId)
                    && (Divisionid == null || a.Invoice.Warehouse.Cat_DivisionId_FK == Divisionid) 
                    && (BranchOfficeId == null || a.SaleItem.Sale.WHS_WarehouseId_FK == BranchOfficeId)
                    && RetailTypeSale == null 
                    && a.Invoice.Folio > 1000
                )
                .OrderBy(a => a.Invoice.Folio);
        }

    }
}
