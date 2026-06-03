using ITNS.ERP.Web.Validations.Finance;
using ITNS.ERP.Web.Validations.Sales;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.PickingList;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace ITNS.ERP.Web.ViewModels.Finance.CancellationInvoice
{
    public class CancellationInvoiceVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public string FolioNomenclature { get; set; }
        public int? SA_SaleId { get; set; }
        public int? Pil_PickingListId { get; set; }
        public bool? FromSalePicking { get; set; }
        public bool? StatusPayment { get; set; }
        public int? Cat_CurrencyId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public decimal? Total { get; set; }
        public decimal? Paid { get; set; }
        public decimal? ToPay { get; set; }
        public string Observations { get; set; }
        public bool? StatusReturn { get; set; }
        public int? Cat_SAT_WayToPayId { get; set; }
        public int? Cat_SAT_PaymentMethodId { get; set; }
        public int? Cat_SAT_UseCFDIId { get; set; }
        public bool? SendMailUser { get; set; }
        public bool? SendMailCustomer { get; set; }
        public string User { get; set; }
        public DateTime Date { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public int? ShipTo { get; set; }
        public string ShipTos { get; set; }
        public List<InvoiceItemVM> Lst_items { get; set; }
        public int? PickingListId { get; set; }

        public decimal AmounMNX { get; set; }
        public decimal AmountUSD { get; set; }

        public DateTime DateInvoice { get; set; }

        public CompanyVM _Company { get; set; }

        public string UUID { get; set; }

        public int? InvoiceId { get; set; }


        //public CancellationInvoiceVM(Model.Invoice i,string PrefixInvoice, string PrefixPicking,decimal IVA)
        //{
        //    this.Id = i.Id;
        //    this.User = i.User.FullName;
        //    this.Date = i.Created_Date;

        //    this.FolioNomenclature = string.Format("{0} | {1}", PrefixInvoice, i.Folio);
        //    this.CustomerId = i.InvoiceItem.Select(a => a.PickingList.Sale.Cat_CustomerId_FK).FirstOrDefault();
        //    this.Cat_CurrencyId = i.Cat_CurrencyId_FK;
        //    this.Cat_SAT_PaymentMethodId = i.Cat_SAT_PaymentMethodId_FK;
        //    this.Cat_SAT_WayToPayId = i.Cat_SAT_WayToPayId_FK;
        //    this.Observations = i.Observations;
        //    this.UUID = i.UUID;

        //    this.ShipTos = i.InvoiceItem.Select(a => a.PickingList.Sale.CustomerShipTo.Name).FirstOrDefault();
            

        //    if (i.InvoiceItem != null)
        //    {
        //        List<InvoiceItemVM> Lst = new List<InvoiceItemVM>();
        //        foreach (var item in i.InvoiceItem)
        //            Lst.Add(new InvoiceItemVM(item,PrefixPicking,IVA));

        //        this.Lst_items = Lst;
        //    }

        //}

        //public CancellationInvoiceVM(Model.Invoice I,string PrefixInv,decimal USD,decimal MNX) {
        //    this.Id = I.Id;
        //    this.FolioNomenclature = string.Format("{0}{1}",PrefixInv,I.Folio);
        //    this.User = I.User.FullName;
        //    this.Date = I.Created_Date;
        //    this.UUID = I.UUID;

        //    this.Customer = string.Format("{0} | {1}", I.InvoiceItem.Select(a => a.PickingList.Sale.Customer.Code).FirstOrDefault(),
        //        I.InvoiceItem.Select(a => a.PickingList.Sale.Customer.Name).FirstOrDefault());

        //    this.AmounMNX = (I.Total * I.Currency.ExchangeRate) / MNX;
        //    this.AmountUSD = (I.Total * I.Currency.ExchangeRate) / USD;

        //    if (I.InvoiceItem != null)
        //    {
        //        List<InvoiceItemVM> lst = new List<InvoiceItemVM>();
        //        foreach (var item in I.InvoiceItem)
        //            lst.Add(new InvoiceItemVM(item));

        //        this.Lst_items = lst;
        //    }


        //}
        //public CancellationInvoiceVM(Model.PickingList l, string PrefixPIL,decimal IVA)
        //{

        //    this.PickingListId = l.Id;
        //    this.FolioNomenclature = string.Format("{0} | {1}", PrefixPIL, l.Folio);


        //    if (l.PickingListItem != null)
        //    {
        //        List<InvoiceItemVM> lst = new List<InvoiceItemVM>();

        //        foreach (var item in l.PickingListItem)
        //            lst.Add(new InvoiceItemVM(item, PrefixPIL,IVA));

        //        this.Lst_items = lst;
        //    }

        //}
        public CancellationInvoiceVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new CancelInvoiceVMvalidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

    }
}