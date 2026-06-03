using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Sales
{
    public static class InvoicesExtensions
    {
        public static IEnumerable<CFDI_Invoice> GetInvoices(
            this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int? CustomerId
            ,int CompanyId
            ,int? ApplicantId
            ,int? CurrencyId
             ,IEnumerable<int> StatusId
            , int? SellerId
            , int? WarehouseId
            , int? Folio
            , string UUID
            )
        {

            if (StatusId == null || StatusId.Count()==0)
                StatusId = new List<int>();

            if (Folio != null || !string.IsNullOrEmpty(UUID))
                return _CustomerInvoice.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                    (Folio == null || a.Folio == Folio) &&
                                                    (UUID == null || a.UUID == UUID))
                                        .Include(a => a.InvoiceRelationAP.Select(s => s.Invoice_NC));


            return _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && (ApplicantId == null || a.Created_User == ApplicantId)
                                                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                                                &&(SellerId==null || a.CFDI_InvoiceItem.Any(b=>b.PickingListItem.SaleItem.Sale.SellerId_FK==SellerId)) //a.Customer.Admin_UserManagerId_FK==SellerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 1
                                                && a.Cat_SAT_TypeRelationId_FK == 6
                                                && a.Cat_TypeInvoiceId_FK == 1
                                                && (WarehouseId==null || a.WHS_WarehouseId_FK==WarehouseId)
                                                &&(StatusId.Count()==0 || StatusId.Contains(a.InvoiceStatusId_FK))
                                                && ((a.Folio >= 1000 && (a.FromPortalC==false || a.FromPortalC==null)) || a.FromPortalC==true)
                                                    ).OrderByDescending(a => a.Folio).Include(a => a.InvoiceRelationAP.Select(s => s.Invoice_NC)).AsNoTracking();
            
        }

        public static IEnumerable<CFDI_InvoiceItem> GetInvoicesReport(
            this IEntityBaseRepository<CFDI_InvoiceItem> _CustomerInvoice
            ,int CompanyId
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int? CustomerId
            ,int? ArticleId
            ,int? CurrencyId
            ,int? ApplicantId
            ,int? ConsignedToId
            ,int? TypeInvoiceId
            )
        {
             
            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null ||a.Invoice.Cat_CustomerId_FK == CustomerId)
                                                && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                                                && (CurrencyId == null || a.Invoice.Cat_CurrencyId_FK == CurrencyId)
                                                && (ApplicantId == null || a.Invoice.Created_User == ApplicantId)
                                                && (ConsignedToId==null || (a.Invoice.Cat_CustomerShipToId_FK == ConsignedToId || a.PickingListItem.SaleItem.Sale.Cat_CustomerShipToId_FK == ConsignedToId))
                                                && (TypeInvoiceId == null || a.Invoice.Cat_TypeInvoiceId_FK == TypeInvoiceId)
                                                && a.Invoice.Cat_CompanyId_FK == CompanyId
                                                && a.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                                                && (a.Invoice.InvoiceStatusId_FK != 9 && a.Invoice.InvoiceStatusId_FK != 10)
                                                ).OrderByDescending(a => a.Invoice.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_InvoiceItem> GetInvoicesReportNC(
         this IEntityBaseRepository<CFDI_InvoiceItem> _CustomerInvoice
         ,int CompanyId
         ,DateTime DateStart
         ,DateTime DateEnd
         ,int? CustomerId
         ,int? ArticleId
         ,int? CurrencyId
         ,int? ApplicantId
         ,int? ConsignedToId
         ,int? TypeInvoiceId
         )
        {

            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                                                && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                                                && (CurrencyId == null || a.Invoice.Cat_CurrencyId_FK == CurrencyId)
                                                && (ApplicantId == null || a.Invoice.Created_User == ApplicantId)
                                                && (ConsignedToId == null || (a.Invoice.Cat_CustomerShipToId_FK == ConsignedToId || a.PickingListItem.SaleItem.Sale.Cat_CustomerShipToId_FK == ConsignedToId))
                                                && (TypeInvoiceId == null || a.Invoice.Cat_TypeInvoiceId_FK == TypeInvoiceId)
                                                && (a.Invoice.InvoiceStatusId_FK != 9 && a.Invoice.InvoiceStatusId_FK != 10)
                                                && a.Invoice.Cat_CompanyId_FK == CompanyId
                                                && a.Invoice.Cat_SAT_TypeDocumentId_FK == 2 
                                                && a.Invoice.Total>0 ///se agrega esta validacion por que marca error en los reportes
                                                )
                                                .OrderByDescending(a => a.Invoice.Folio);
            return Result;
        }


        public static IEnumerable<CFDI_InvoiceItem> GetInvoicesReportForArticle(
         this IEntityBaseRepository<CFDI_InvoiceItem> _CustomerInvoice
         , int CompanyId
         , DateTime DateStart
         , DateTime DateEnd
         , int? CustomerId
         , int? ArticleId
         , int? CurrencyId
         , int? ApplicantId
         , int? ConsignedToId
         , int? TypeInvoiceId
         , int? Foreign
        , int? PO_PurchaseOrderId=null
         )
        {

            bool? Foreign1 = null;

            switch (Foreign)
            {
                case 1: Foreign1 = false; break;
                case 2: Foreign1 = true; break;
                case 3: Foreign1 = null; break;
            }
             
            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                                                && a.Invoice.Total != 0
                                                && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                                                && (CurrencyId == null || a.Invoice.Cat_CurrencyId_FK == CurrencyId)
                                                && (ApplicantId == null || a.Invoice.Created_User == ApplicantId)
                                                && (ConsignedToId == null || (a.Invoice.Cat_CustomerShipToId_FK == ConsignedToId || a.PickingListItem.SaleItem.Sale.Cat_CustomerShipToId_FK == ConsignedToId))
                                                && (TypeInvoiceId == null || a.Invoice.Cat_TypeInvoiceId_FK == TypeInvoiceId)
                                                && (Foreign1 == null || a.Invoice.Customer.Foreign == Foreign1)
                                                && a.Invoice.Cat_CompanyId_FK == CompanyId
                                                && a.Invoice.Cat_SAT_TypeDocumentId_FK == 1
                                                && a.Invoice.Cat_TypeInvoiceId_FK != 4
                                                && a.Invoice.Cat_TypeInvoiceId_FK != 8
                                                && (PO_PurchaseOrderId==null|| a.PickingListItem.PickingListItemLot.Any(b=>b.Warehouse_LotItem.ReceptionItem.Any(c=>c.PurchaseOrderItem.PO_PurchaseOrderId_FK== PO_PurchaseOrderId)))
                                                && (a.Invoice.InvoiceStatusId_FK != 9 && a.Invoice.InvoiceStatusId_FK != 10)
                                                && (a.Invoice.Folio>=a.Invoice.Company.CompanyStartFolio.Invoice) 
                                                ).OrderByDescending(a => a.Invoice.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_InvoiceItem> GetInvoicesReportNCReportForArticle(
         this IEntityBaseRepository<CFDI_InvoiceItem> _CustomerInvoice
         ,int CompanyId
         ,DateTime DateStart
         ,DateTime DateEnd
         ,int? CustomerId
         ,int? ArticleId
         ,int? CurrencyId
         ,int? ApplicantId
         ,int? ConsignedToId
         ,int? TypeInvoiceId
         ,int? Foreign
         ,int? PO_PurchaseOrderId = null
         )
        {

            bool? Foreign1 = null;

            switch (Foreign)
            {
                case 1: Foreign1 = false; break;
                case 2: Foreign1 = true; break;
                case 3: Foreign1 = null; break;
            }



            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && a.Invoice.Total!=0
                                                && (CustomerId == null || a.Invoice.Cat_CustomerId_FK == CustomerId)
                                                && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                                                && (CurrencyId == null || a.Invoice.Cat_CurrencyId_FK == CurrencyId)
                                                && (ApplicantId == null || a.Invoice.Created_User == ApplicantId)
                                                && (ConsignedToId == null || (a.Invoice.Cat_CustomerShipToId_FK == ConsignedToId || a.PickingListItem.SaleItem.Sale.Cat_CustomerShipToId_FK == ConsignedToId))
                                                && (TypeInvoiceId == null || a.Invoice.Cat_TypeInvoiceId_FK == TypeInvoiceId)
                                                && (Foreign1==null || a.Invoice.Customer.Foreign==Foreign1)
                                                && (a.Invoice.InvoiceStatusId_FK != 9 && a.Invoice.InvoiceStatusId_FK != 10)
                                                && a.Invoice.Cat_CompanyId_FK == CompanyId
                                                && a.Invoice.Cat_SAT_TypeDocumentId_FK == 2
                                                && (PO_PurchaseOrderId == null || a.PickingListItem.PickingListItemLot.Any(b => b.Warehouse_LotItem.ReceptionItem.Any(c => c.PurchaseOrderItem.PO_PurchaseOrderId_FK == PO_PurchaseOrderId)))
                                                && (a.Invoice.Folio >= a.Invoice.Company.CompanyStartFolio.Invoice)
                                                )
                                                .Include(a=>a.Invoice.InvoiceRelationAP)
                                                .OrderByDescending(a => a.Invoice.Folio);
            return Result;
        }

         
        public static IEnumerable<CFDI_Invoice> GetPayments(
            this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int? CustomerId
            ,int CompanyId
            ,int? ApplicantId
            ,int? CurrencyId
            ,IEnumerable<int> StatusId
            )
        {


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && (ApplicantId == null || a.Created_User == ApplicantId)
                                                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.UUID != null
                                                && a.UUID != ""
                                                && a.Cat_TypeInvoiceId_FK == 6 && a.Cat_SAT_TypeDocumentId_FK==4
                                                    ).OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoices(
       this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
       , DateTime DateStart
       , DateTime DateEnd
       , int? CustomerId
       , int CompanyId
       , int? ApplicantId
       , int? CurrencyId
        , List<int> StatusId
       , int? SellerId
       , int SAT_TypeDocumentId
       , int? TypeInvoiceId
       )
        {
            //TypeInvoiceId
            //1 Ingres
            //2 Egreso
            //3 Traslado
            //5 Pago
            //7 Nomina

            if (StatusId == null)
                StatusId = new List<int>();

            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && (ApplicantId == null || a.Created_User == ApplicantId)
                                                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                                                && (SellerId == null || a.CFDI_InvoiceItem.Any(b => b.PickingListItem.SaleItem.Sale.SellerId_FK == SellerId)) //a.Customer.Admin_UserManagerId_FK==SellerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                //&& a.Cat_SAT_TypeRelationId_FK == 6
                                                && a.Cat_SAT_TypeDocumentId_FK == SAT_TypeDocumentId
                                                &&(StatusId.Count()==0|| StatusId.Contains(a.InvoiceStatusId_FK))
                                                &&(TypeInvoiceId==null || a.Cat_TypeInvoiceId_FK==TypeInvoiceId)
                                                && ((a.Folio >= 1000 && (a.FromPortalC == false || a.FromPortalC == null)) || a.FromPortalC == true)
                                                    )
                                                .OrderByDescending(a => a.Folio)
                                                .Include(a => a.InvoiceRelationAP.Select(s => s.Invoice_NC));
            return Result;
        }

        #region Dashboard
        public static IEnumerable<CFDI_Invoice> GetInvoicesReportForDashboard(
                 this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
                 , int CompanyId
                 , DateTime DateStart
                 , DateTime DateEnd
                 )
        {



            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 1
                                                && a.Cat_TypeInvoiceId_FK != 4
                                                && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10))
                                                .Include(i => i.Customer.CustomerShipTo)
                                                .Include(i => i.CFDI_InvoiceItem.Select(s => s.SaleItem))
                                                .Include(i => i.CFDI_InvoiceItem.Select(s => s.PickingListItem)) 
                                                .OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoicesReportNCReportForDashboard(
         this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
                     , int CompanyId
                     , DateTime DateStart
                     , DateTime DateEnd  )
        {

            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 2)
                                                .Include(i=> i.Customer.CustomerShipTo)
                                                .Include(i=> i.CFDI_InvoiceItem.Select(s=> s.SaleItem))
                                                .Include(i => i.CFDI_InvoiceItem.Select(s => s.PickingListItem))
                                                .Include(i => i.InvoiceRelationNC.Select(s1 => s1.Invoice_AP.CFDI_InvoiceItem.Select(s2 => s2.PickingListItem.PickingListItemLot)))
                                                .OrderByDescending(a => a.Folio);
            return Result;
        }

        public static decimal GetInvoicesReportAnualForDashboard(
                this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
             , int CompanyId
             , DateTime DateStart
             , DateTime DateEnd)
        {

            var Result = _CustomerInvoice.FindBy(a => (a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                                            && a.Cat_CompanyId_FK == CompanyId
                                            && a.Cat_SAT_TypeDocumentId_FK == 1
                                            && a.Cat_TypeInvoiceId_FK != 4
                                            && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)).Sum(s => s.SubTotal * s.ExchangeRate) -
                                             _CustomerInvoice.FindBy(
                                                a => (a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                                                && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 2).Sum(s => s.SubTotal * s.ExchangeRate);
            return Result;
        }
        public static decimal GetInvoicesReportAnualQTYForDashboard(
        this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
     , int CompanyId
     , DateTime DateStart
     , DateTime DateEnd)
        {

            var Result = _CustomerInvoice.FindBy(a => (a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                                            && a.Cat_CompanyId_FK == CompanyId
                                            && a.Cat_SAT_TypeDocumentId_FK == 1
                                            && a.Cat_TypeInvoiceId_FK != 4
                                            && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)).Sum(s => s.CFDI_InvoiceItem.Sum(s1 => s1.Quantity)) -
                                             _CustomerInvoice.FindBy(
                                                a => (a.Created_Date >= DateStart && a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                                                && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 2).Sum(s => s.CFDI_InvoiceItem.Sum(s1=> s1.Quantity));
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoicesReportForArticle_ReportFAce(
  this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
  , int CompanyId
  , DateTime DateStart
  , DateTime DateEnd
  , int? CustomerId
  , int? ArticleId
  , int? CurrencyId
  , int? ApplicantId
  , int? ConsignedToId
  , int? TypeInvoiceId
  , int Foreign
  , int? InvoiceId
  , int? PO_PurchaseOrderId 
  )
        {

            bool? Foreign1 = null;

            switch (Foreign)
            {
                case 1: Foreign1 = false; break;
                case 2: Foreign1 = true; break;
                case 3: Foreign1 = null; break;
            }


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId) 
                                                && (ArticleId == null || a.CFDI_InvoiceItem.Any(b=>b.Cat_ArticleId_FK == ArticleId))
                                                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                                                && (ApplicantId == null || a.Created_User == ApplicantId)
                                                && (TypeInvoiceId == null || a.Cat_TypeInvoiceId_FK == TypeInvoiceId)
                                                && (Foreign1 == null || a.Customer.Foreign == Foreign1)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 1 
                                                && a.Cat_TypeInvoiceId_FK != 4
                                                && a.Cat_TypeInvoiceId_FK != 8 
                                                && (InvoiceId==null || a.Id==InvoiceId.Value)
                                                && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                && (a.Folio >= a.Company.CompanyStartFolio.Invoice)
                                                ).Include(a => a.InvoiceRelationNC)
                                                  .OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoicesReportForArticle_ReportFAceNC(
this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
, int CompanyId
, DateTime DateStart
, DateTime DateEnd
, int? CustomerId
, int? ArticleId
, int? CurrencyId
, int? ApplicantId
, int? ConsignedToId
, int? TypeInvoiceId
, int Foreign
, int? InvoiceId
, int? PO_PurchaseOrderId
)
        {

            bool? Foreign1 = null;

            switch (Foreign)
            {
                case 1: Foreign1 = false; break;
                case 2: Foreign1 = true; break;
                case 3: Foreign1 = null; break;
            }


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && (ArticleId == null || a.CFDI_InvoiceItem.Any(b => b.Cat_ArticleId_FK == ArticleId))
                                                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                                                && (ApplicantId == null || a.Created_User == ApplicantId)
                                                && (TypeInvoiceId == null || a.Cat_TypeInvoiceId_FK == TypeInvoiceId)
                                                && (Foreign1 == null || a.Customer.Foreign == Foreign1)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && (a.Cat_TypeInvoiceId_FK == 2 || a.Cat_TypeInvoiceId_FK == 3)
                                                && (InvoiceId == null || a.Id == InvoiceId.Value)
                                                && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                                && (a.Folio >= a.Company.CompanyStartFolio.Invoice)
                                                ).Include(a => a.InvoiceRelationNC)
                                                  .OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoicesReportForArticle_ReportFAcePO(
  this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
, IEntityBaseRepository<PurchaseOrder> _PurchaseOrder
, int? PO_PurchaseOrderId
)
        {
  
            var ResultPO = _PurchaseOrder.GetAll().Where(a => a.Id == PO_PurchaseOrderId).FirstOrDefault();

            List<int> WitemId = new List<int>();
            foreach (var recpitem in ResultPO.Reception.SelectMany(s => s.ReceptionItem.Select(s2 => s2.Warehouse_LotItem)))
            {
                Warehouse_LotItem WL = recpitem;
                WitemId.Add(WL.Warehouse_Lot.Lot); 
            }

            var Result = _CustomerInvoice.FindBy(
                                       a =>  
                                          a.Cat_SAT_TypeDocumentId_FK == 1  
                                       && a.Cat_TypeInvoiceId_FK != 4
                                       && a.Cat_TypeInvoiceId_FK != 8 
                                       && (a.InvoiceStatusId_FK != 9 && a.InvoiceStatusId_FK != 10)
                                       && (a.Folio >= a.Company.CompanyStartFolio.Invoice)
                                       &&  
                                       a.CFDI_InvoiceItem
                                       .Any(a2=> a2.PickingListItem.PickingListItemLot
                                       .Any(b => WitemId.Contains(b.Warehouse_LotItem.Warehouse_Lot.Lot)))
                                       ).Include(a => a.InvoiceRelationNC)
                                         .OrderByDescending(a => a.Folio);
            return Result; 
        }
        #endregion
    }
}
