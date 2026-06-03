using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Finance.CreditNotes;
using ITNS.ERP.Web.ViewModels.ProviderP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Finance
{
    public static class FinancialCreditNoteEntities
    {
        public static void NewCreditNoteReturn(this CFDI_Invoice C, FinancialCreditNoteVM vm, NCInvoiceItemsVM item, int UserId, int Folio, decimal ExchangeRate)
        {

            C.Folio = Folio;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            C.ExchangeRate = ExchangeRate;
            C.CAT_CreditNoteConceptId_FK = vm.CreditNoteConceptId.Value;
            C.Observations =  vm.Observations;
            C.Total = item.Equivalent.Value;
            C.ToPay = item.Equivalent.Value;
            C.IVA = vm.IVA == null || vm.ZeroRate ? 0: vm.IVA.Value;
            C.Cat_ValueTaxesId_FK = vm.TaxId; 

            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.Cat_SAT_WayToPayId_FK = vm.WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.PaymentMethodId.Value;
            C.Cat_SAT_UseCFDIId_FK = 2;

            C.Cat_SAT_TypeRelationId_FK = 1;
            C.Cat_SAT_TypeDocumentId_FK = 2;
            C.Cat_TypeInvoiceId_FK = 2;
            C.InvoiceStatusId_FK = 7;
            C.ZeroRate = vm.ZeroRate;
            C.ApplyToProvision = vm.ApplyToProvision;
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
                    IVA = vm.IVA == null || vm.ZeroRate ? 0 : vm.IVA.Value,
                    Observations = item.Observations,
                    Created_User = UserId,
                    Created_Date = DateTime.Now,
                    ZeroRate = vm.ZeroRate
                }
            };
            ;

            C.CFDI_InvoiceItem = items;

        }

        public static void NewCreditNoteReturn(this CFDI_Invoice C, FinancialCreditNoteVM vm, int UserId, int Folio, decimal ExchangeRate, int DefaultItemId)
        {

            C.Folio = Folio;
            C.Cat_CustomerId_FK = vm.CustomerId.Value;
            C.Cat_CurrencyId_FK = vm.CurrencyId.Value;
            C.ExchangeRate = ExchangeRate;
            C.CAT_CreditNoteConceptId_FK = vm.CreditNoteConceptId.Value;
            C.Observations = vm.Observations;
            C.IVA = vm.IVA == null || vm.ZeroRate ? 0 : vm.IVA.Value;
            C.Cat_ValueTaxesId_FK = vm.TaxId;

            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.Cat_SAT_WayToPayId_FK = vm.WayToPayId.Value;
            C.Cat_SAT_PaymentMethodId_FK = vm.PaymentMethodId.Value;
            C.Cat_SAT_UseCFDIId_FK = 2;

            C.Cat_SAT_TypeRelationId_FK = 1;
            C.Cat_SAT_TypeDocumentId_FK = 2;
            C.Cat_TypeInvoiceId_FK = 2;
            C.InvoiceStatusId_FK = 7;
            C.ZeroRate = vm.ZeroRate;

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();


            var Observations = vm.ItemsList.Select(a => a.Observations);
            string Observation = "";
            if (Observations.Any())
                Observation = string.Join(",", Observations);


            var item = new CFDI_InvoiceItem()
            {
                InvoiceId_FK = C.Id,
                Quantity = vm.ItemsList.Count(),
                UnitPrice = vm.ItemsList.First().Equivalent.Value,
                AverageCost = 1,
                Cat_ArticleId_FK = DefaultItemId,
                //Amount = item.Equivalent.Value,
                IVA = vm.IVA == null || vm.ZeroRate ? 0 : vm.IVA.Value,
                Observations = Observation,
                Created_User = UserId,
                Created_Date = DateTime.Now,
                ZeroRate = vm.ZeroRate
            };
            item.Amount = vm.ItemsList.First().Equivalent.Value*item.Quantity;

            items.Add(item);
            
            

            C.CFDI_InvoiceItem = items;


            C.Total = item.Amount;
            C.ToPay = C.Total;
        }
        public static void NewCreditNoteReturnAdvance(this CFDI_Invoice C, CFDI_Invoice vm, int UserId, int Folio)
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
            C.Cat_SAT_TypeRelationId_FK = 1;
            C.Cat_SAT_TypeDocumentId_FK = 2;
            C.Cat_TypeInvoiceId_FK = 2;
            C.InvoiceStatusId_FK = 7;
        }


        public static void NewCreditNoteReturnPP(this CFDI_Invoice C, Comprobante33 vm, NCInvoiceItemsVM item, Customer Cust, Currency Curr, int UserId)
        { 
            C.Folio = Convert.ToInt32(vm.Folio);
            C.Cat_CustomerId_FK = Cust.Id;
            C.Cat_CurrencyId_FK = Curr.Id;
            C.ExchangeRate = Convert.ToDecimal(vm.TipoCambio==null?"1":vm.TipoCambio);
            C.CAT_CreditNoteConceptId_FK = 1;
            C.Observations = "";
            C.Total = Convert.ToDecimal(vm.Total);
            C.ToPay = Convert.ToDecimal(vm.Total);
            if (vm.Impuestos.Traslados.Any(w => w.TipoFactor == "Tasa"))
                C.IVA = Convert.ToDecimal(vm.Impuestos.Traslados.Where(w => w.TipoFactor == "Tasa").FirstOrDefault().TasaOCuota);
            else
                C.IVA = 0;

            C.SubTotal = Convert.ToDecimal(vm.SubTotal);

            C.Created_Date = DateTime.Now;
            C.Created_User = UserId;
            C.Cat_SAT_WayToPayId_FK = Cust.Cat_SAT_WayToPayId_FK.Value;
            C.Cat_SAT_PaymentMethodId_FK = Cust.Cat_SAT_PaymentMethodId_FK.Value;
            C.Cat_SAT_UseCFDIId_FK = 2;
            C.Cat_SAT_TypeRelationId_FK = 1;
            C.Cat_SAT_TypeDocumentId_FK = 2;
            C.Cat_TypeInvoiceId_FK = 2;
            C.InvoiceStatusId_FK = 7;
            C.ZeroRate = C.IVA == 0 ? true : false;

            ICollection<CFDI_InvoiceItem> items = new List<CFDI_InvoiceItem>();

            items.Add(new CFDI_InvoiceItem()
            {
                InvoiceId_FK = C.Id,
                Quantity = 1,
                UnitPrice = item.Equivalent==null?1: item.Equivalent.Value,
                AverageCost = 1,
                Cat_ArticleId_FK = item.ArticleId,
                Amount = C.SubTotal,
                IVA = C.IVA ,
                Observations = item.Observations,
                Created_User = UserId,
                Created_Date = DateTime.Now,
                ZeroRate = C.IVA == 0 ? true : false
        }); 

            C.CFDI_InvoiceItem = items;

        }
    }
}