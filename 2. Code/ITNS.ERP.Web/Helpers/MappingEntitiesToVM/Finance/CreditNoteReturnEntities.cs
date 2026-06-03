using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class CreditNoteReturnEntities
    {
        public static void NewCreditNoteReturn(this CFDI_Invoice C, CreditNoteReturnVM vm, int UserId, bool ExtraInfoLFI=false)
        {
            C.Folio = vm.Folio;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            C.ExchangeRate = vm.ExchangeRate.Value;
            C.CAT_CreditNoteConceptId_FK = vm.CreditNoteConceptId;
            C.Observations =  vm.Observations; 
            C.IVA = vm.IVA == null || vm.ZeroRate==true ? 0 : vm.IVA.Value; 
           
            C.Cat_SAT_WayToPayId_FK = vm.WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.PaymentMethodId.Value;
            C.Cat_SAT_UseCFDIId_FK = 2;
            C.Cat_SAT_TypeRelationId_FK = 3;
            C.Cat_SAT_TypeDocumentId_FK = 2;
            C.InvoiceStatusId_FK = 1;
            C.Cat_TypeInvoiceId_FK = 3;
            C.ZeroRate = vm.ZeroRate!=null && vm.ZeroRate.Value;

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();

            if (vm.ListItems != null)
            {
                foreach (var item in vm.ListItems.Where(s => s.Amount > 0))
                {
                    var NewItem=new CFDI_InvoiceItem()
                    {
                        Quantity = item.Amount.Value,
                        Amount = item.Amount.Value * item.UnitPrice.Value,
                        AverageCost = item.AverageCost,
                        UnitPrice = item.UnitPrice.Value,
                        Observations = item.Comments,
                        Cat_ArticleId_FK = item.ArticleId,
                        IVA = C.IVA == 0 || C.ZeroRate == true ? 0 : item.IVA,
                        Created_User = UserId,
                        Created_Date = DateTime.Now,
                        ZeroRate = C.ZeroRate
                    };
                    if (ExtraInfoLFI)
                    {
                        NewItem.Quantity = item.TotalKG ?? 0;
                        NewItem.Amount = item.TotalKG.Value * item.UnitPrice.Value;
                        NewItem.CFDI_CreditNoteExtraInfo = new CFDI_CreditNoteExtraInfo()
                        {
                            AvgWeight = item.AverageKgPerBox ?? 0,
                            TotalCases =(int)(item.Amount??0),
                             CFDI_InvoiceItemId_FK=NewItem.Id,


                        };
                    }

                    items.Add(NewItem);

                }
                C.CFDI_InvoiceItem = items;

            }

            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
        }

        public static void NewCreditNoteReturn(this CFDI_Invoice C, CFDI_Invoice vm, int UserId, int Folio)
        {
            C.Folio = Folio;
            C.Cat_CustomerId_FK = vm.Cat_CustomerId_FK;
            C.Cat_CurrencyId_FK = vm.Cat_CurrencyId_FK;
            C.ExchangeRate = vm.ExchangeRate;
            C.CAT_CreditNoteConceptId_FK = vm.CAT_CreditNoteConceptId_FK;
            C.Observations = vm.Observations;
            C.IVA = C.IVA;
            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.Cat_SAT_WayToPayId_FK = vm.Cat_SAT_WayToPayId_FK;
            C.Cat_SAT_PaymentMethodId_FK = vm.Cat_SAT_PaymentMethodId_FK;
            C.Cat_SAT_UseCFDIId_FK = 2;
            C.Cat_SAT_TypeRelationId_FK = 3;
            C.Cat_SAT_TypeDocumentId_FK = 2;
            C.InvoiceStatusId_FK = 1;
            C.Cat_TypeInvoiceId_FK = 3;

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();

            if (vm.CFDI_InvoiceItem != null)
            {
                foreach (var item in vm.CFDI_InvoiceItem)
                {
                    items.Add(new CFDI_InvoiceItem()
                    {
                        Quantity = item.Quantity,
                        Amount = item.Amount ,
                        AverageCost = item.AverageCost,
                        UnitPrice = item.UnitPrice,
                        Observations = item.Observations,
                        Cat_ArticleId_FK = item.Cat_ArticleId_FK,
                        IVA = item.IVA,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    });

                }
                C.CFDI_InvoiceItem = items;
            }
        }


        public static void NewCreditNoteReturnDiscount(this CFDI_Invoice C, CreditNoteReturnVM vm, NCInvoiceItemsVM item, int UserId, int Folio)
        {

            C.Folio = Folio;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            C.ExchangeRate = vm.ExchangeRate.Value;
            C.CAT_CreditNoteConceptId_FK = vm.CreditNoteConceptId.Value;
            C.Observations = vm.Observations;
            C.Total = item.Equivalent.Value;
            C.ToPay = item.Equivalent.Value;
            C.IVA = vm.IVA == null || vm.ZeroRate == true ? 0 : vm.IVA.Value;

            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.Cat_SAT_WayToPayId_FK = vm.WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.PaymentMethodId.Value;
            C.Cat_SAT_UseCFDIId_FK = 2;

            C.Cat_SAT_TypeRelationId_FK = 1;
            C.Cat_SAT_TypeDocumentId_FK = 2;
            C.Cat_TypeInvoiceId_FK = 2;
            C.InvoiceStatusId_FK = 7;
            C.ZeroRate = vm.ZeroRate != null && vm.ZeroRate.Value;

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>
            {
                new CFDI_InvoiceItem()
                {
                    InvoiceId_FK = C.Id,
                    Quantity = 1,
                    UnitPrice = item.Equivalent.Value,
                    AverageCost = 1,
                    Cat_ArticleId_FK = item.ArticleId,
                    Amount = item.Equivalent.Value,
                    IVA =  vm.IVA == null || vm.ZeroRate == true ? 0 : vm.IVA.Value,
                    Observations = item.Observations,
                    Created_User = UserId,
                    Created_Date = DateTime.Now,
                    ZeroRate = vm.ZeroRate != null && vm.ZeroRate.Value
                }
            };
            ;

            C.CFDI_InvoiceItem = items;

        }
    }
}