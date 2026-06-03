using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Finance
{
    public static class FinancialCreditNoteExtensions
    {

        public static int NextFolio(this IEntityBaseRepository<CFDI_Invoice> _FinancialCreditNoteRepository,IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        { 
            var CurrentFolioFinnance = _FinancialCreditNoteRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolioFinnance == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).Invoice; 
            else
                return CurrentFolioFinnance + 1;
        } 

        public static IEnumerable<CFDI_Invoice> GetCreditNote(
               this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
               , DateTime DateStart
               , DateTime DateEnd
               , int? CustomerId
               , int CompanyId
            , int? SellerId
               )
        {


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 2
                                                && a.Cat_SAT_TypeRelationId_FK== 1
                                                &&(SellerId==null || a.InvoiceRelationNC.Any(b=>b.Invoice_AP.CFDI_InvoiceItem.Any(c=>c.SaleItem.Sale.SellerId_FK==SellerId)))
                                                ).OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoicesCN(
                     this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
                     , DateTime DateStart
                     , DateTime DateEnd
                     , int? CustomerId
                     , int CompanyId
                     )
        {


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK== CustomerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)
                                                && a.Cat_SAT_TypeDocumentId_FK == 1
                                                && (a.Cat_TypeInvoiceId_FK== 1 || a.Cat_TypeInvoiceId_FK == 5)
                                                ).OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoicesCN(
               this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
               , DateTime DateStart
               , DateTime DateEnd
               , int? CustomerId
               , int CompanyId
               , int? CurrencyId
                , List<int> TypeInvoice
            , string Folio=""
         
               )
        {

            if (!string.IsNullOrEmpty(Folio))
            {
                return _CustomerInvoice.FindBy(a => a.Folio + "" == Folio &&
                                             a.Cat_CompanyId_FK == CompanyId &&
                                            (CustomerId == null || a.Cat_CustomerId_FK == CustomerId) &&
                                            (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId) &&
                                            (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6 || a.InvoiceStatusId_FK == 5) &&
                                              TypeInvoice.Contains(a.Cat_TypeInvoiceId_FK.Value));
            }


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                                                //&& (Folio == null || a.Folio+"" == Folio)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6 || a.InvoiceStatusId_FK == 5)
                                                && TypeInvoice.Contains(a.Cat_TypeInvoiceId_FK.Value)
                                          
                                                ).OrderByDescending(a => a.Folio);
            return Result;
        
         
        }

        public static IEnumerable<CFDI_Invoice> GetCreditNoteDev(
       this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
       , DateTime DateStart
       , DateTime DateEnd
       , int? CustomerId
       , int CompanyId
       , int?SellerId
       )
        {


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 2
                                                && a.Cat_SAT_TypeRelationId_FK == 3
                                                && (SellerId==null || a.InvoiceRelationNC.Any(b=>b.Invoice_AP.CFDI_InvoiceItem.Any(c=>c.SaleItem.Sale.SellerId_FK==SellerId)))
                                                ).Include(a=> a.InvoiceRelationNC.Select(s=>s.Invoice_OR)).Include(a=>a.Sale.SaleItem)
                                                .Include(a => a.InvoiceRelationNC.Select(s => s.Invoice_AP)
                                                ).OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoice(
                    this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
                    , DateTime DateStart
                    , DateTime DateEnd
                    , int? CustomerId
                    , int CompanyId
                    , int? ApplicantId
                    , int? CurrencyId 
                    , IEnumerable<int> StatusId 
                    )
                            {


                                var Result = _CustomerInvoice.FindBy(
                                                                    a => a.Created_Date >= DateStart
                                                                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                                    && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                                    && (ApplicantId == null || a.Created_User == ApplicantId)
                                                                    && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId) 
                                                                    && a.Cat_CompanyId_FK == CompanyId
                                                                    && a.Cat_SAT_TypeDocumentId_FK == 1
                                                                    && a.Cat_SAT_TypeRelationId_FK == 6
                                                                    && a.Cat_TypeInvoiceId_FK ==1
                                                                    && a.Folio >= 1000
                                                                    && !a.InvoiceRelationAP.Any(b =>
                                                                             b.Created_Date.Year == a.Created_Date.Year
                                                                            && b.Created_Date.Month == a.Created_Date.Month
                                                                            
                                                                        )

                                                                        ).OrderByDescending(a => a.Folio);
                                return Result;
                            }

        public static IEnumerable<CFDI_Invoice> GetInvoiceCancel(
             this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
             , DateTime DateStart
             , DateTime DateEnd
             , int? CustomerId
             , int CompanyId
             )
        {


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 1
                                                && a.Cat_SAT_TypeRelationId_FK == 6
                                                && (a.InvoiceStatusId_FK ==1 || a.InvoiceStatusId_FK==2 || a.InvoiceStatusId_FK == 3)
                                                && !a.InvoiceRelationOR.Any(s=> s.Invoice_NC != null)
                                                ).OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoiceManual(
                this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice
                , DateTime DateStart
                , DateTime DateEnd
                , int? CustomerId
                , int CompanyId
                , int? TypeInvoiceId
            , int? Status
                )
        {


            var Result = _CustomerInvoice.FindBy(
                                                a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                                                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && (TypeInvoiceId == null || a.Cat_TypeInvoiceId_FK == TypeInvoiceId)
                                                && (Status == null || a.InvoiceStatusId_FK == Status)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 1
                                                && a.Cat_SAT_TypeRelationId_FK == 6
                                                && (a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK== 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                //&& a.CFDI_InvoiceItem.Any(s=> s.Article.ArticleTypeProduct.Select(ta=> ta.Sys_TypeProductId_FK).Contains(4))
                                                ).Include(a => a.InvoiceRelationAP.Select(s=>s.Invoice_NC))
                                                .Include(a => a.InvoiceInvoicesRelatedAP.Select(s => s.Invoice_OR))
                                                .Include(a => a.InvoiceInvoicesRelatedOR.Select(s => s.Invoice_AP))
                                                .OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoiceAdvance(
        this IEntityBaseRepository<CFDI_Invoice> _Invoice 
        , int? CustomerId
        , int CompanyId
        )
        {


            var Result = _Invoice.FindBy( a=> (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 1
                                                && a.Cat_SAT_TypeRelationId_FK == 6 
                                                && a.Cat_TypeInvoiceId_FK == 4 
                                                && (a.InvoiceRelationOR
                                                    .Where(w => w.Invoice_NC.InvoiceStatusId_FK != 9).Count() ==0 ||
                                                    a.InvoiceRelationOR
                                                    .Where(w => w.Invoice_NC.InvoiceStatusId_FK != 9)
                                                    .Sum(s => s.Amount) < a.Total )
                                                ).Include(i=> i.InvoiceRelationOR.Select(s=> s.Invoice_NC.CFDI_InvoiceItem))
                                                .Include(i => i.InvoiceRelationAP.Select(s => s.Invoice_NC.CFDI_InvoiceItem))
                                                .OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoiceCreditNoteClient(
                this IEntityBaseRepository<CFDI_Invoice> _Invoice
                , int? CustomerId
                , int CompanyId )
        {  
            var Result = _Invoice.FindBy(a => (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                               && a.Cat_CompanyId_FK == CompanyId
                                               && a.Cat_SAT_TypeDocumentId_FK == 2
                                               && a.Cat_SAT_TypeRelationId_FK == 1
                                               && a.Cat_TypeInvoiceId_FK == 2
                                               && a.InvoiceStatusId_FK == 1
                                               //&& a.ToPay > 0
                                               && a.InvoiceRelationOR.Count == 0
                                               && a.InvoiceRelationAP.Count == 0 )
                                               .OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetInvoicePendding(
            this IEntityBaseRepository<CFDI_Invoice> _CustomerInvoice 
            , int? CustomerId
            , int CompanyId )
        {
             
            var Result = _CustomerInvoice.FindBy(
                                                a => (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                                                && a.Cat_CompanyId_FK == CompanyId
                                                && a.Cat_SAT_TypeDocumentId_FK == 1
                                                && a.Cat_SAT_TypeRelationId_FK == 6
                                                && a.Cat_TypeInvoiceId_FK == 1
                                                && a.InvoiceStatusId_FK==1
                                                ).OrderByDescending(a => a.Folio);
            return Result;
        }

        public static IEnumerable<CFDI_Invoice> GetProfitAndLost(
            this IEntityBaseRepository<CFDI_Invoice> _ProfitLostRepository
            , DateTime DateStart
            , DateTime DateEnd
            , int? CustomerId
            , int? InvoiceFolio)
        {
            var Result = _ProfitLostRepository.FindBy(
                a => a.Created_Date >= DateStart
                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                && (InvoiceFolio == null || a.Folio == InvoiceFolio)
                && a.Cat_CurrencyId_FK == 2
                && (a.InvoiceStatusId_FK == 5 || a.InvoiceStatusId_FK == 6)
                );

            return Result;
        }
    }
}
