using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Sales
{
    public class Sale_InvoiceToVM
    {
        public int SA_SaleId { get; set; }
        public string Folio { get; set; }
        public string RFC { get; set; }
        public int? SAT_PaymentMethodId { get; set; }
        public string PaymentMethod { get; set; }
        public int? SAT_UseCfdiId { get; set; }
        public string UseCfdi { get; set; }
        public int? SAT_WayToPayId { get; set; }
        public string SAT_WayToPay { get; set; }
        public string LegalName { get; set; }
        public string Phone { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }//falta agregar db
        public string Colony { get; set; }
        public string Address4 { get; set; }

        public string PostalCode { get; set; }
        public string City { get; set; }
        public int? Cat_CityId { get; set; }
        public string State { get; set; }
        public int? Cat_StateId { get; set; }
        public string Country { get; set; }
        public int? Cat_CountryId { get; set; }
        public string ReferenceStreet { get; set; }
        public int? SAT_TaxRegimeId { get; set; }
        public string Sat_TaxRegimen { get; set; }

        public Sale_InvoiceToVM(CustomerBillTo customerBillTo)
        {
            //this.SA_SaleId = _InvoiceTo.SA_SaleId_FK;
            this.RFC = customerBillTo.Customer.RFC;
            this.SAT_WayToPayId = customerBillTo.Customer.Cat_SAT_WayToPayId_FK;
            this.SAT_WayToPay = String.Format("{0}-{1}", customerBillTo?.Customer.SAT_WayToPay?.Code, customerBillTo?.Customer.SAT_WayToPay?.Name);
            this.SAT_PaymentMethodId = customerBillTo.Customer.Cat_SAT_PaymentMethodId_FK;
            this.PaymentMethod = String.Format("{0}-{1}", customerBillTo?.Customer.SAT_PaymentMethod?.Code, customerBillTo?.Customer.SAT_PaymentMethod?.Name);
            this.SAT_UseCfdiId = customerBillTo.Customer.Cat_SAT_UseCFDIId_FK;
            this.UseCfdi = String.Format("{0}-{1}", customerBillTo?.Customer.SAT_UseCFDI?.Code, customerBillTo?.Customer.SAT_UseCFDI?.Description);

            this.SAT_TaxRegimeId = customerBillTo.Customer.SAT_TaxRegime_FK;
            this.Sat_TaxRegimen = String.Format("{0}-{1}", customerBillTo?.Customer.SAT_TaxRegime?.Code, customerBillTo?.Customer.SAT_TaxRegime?.Name);
            this.LegalName = customerBillTo.LegalName;

            this.PostalCode = customerBillTo.PostalCode;
            this.Street = customerBillTo.Street;
            this.ReferenceStreet = customerBillTo.ReferenceStreet;
            this.OutdoorNumber = customerBillTo.OutdoorNumber;
            this.InteriorNumber = customerBillTo.InteriorNumber;
            this.Colony = customerBillTo.Colony;
            this.Phone = customerBillTo.Customer.PhoneNumber;

            this.Cat_CityId = customerBillTo.Cat_CityId_FK;
            this.City = customerBillTo.City.Name;

            this.Cat_StateId = customerBillTo.City?.State?.Cat_CountryId_FK;
            this.State = customerBillTo.City?.State?.Name;
            this.Cat_CountryId = customerBillTo.City?.State?.Cat_CountryId_FK;
            this.Cat_CountryId = this.Cat_CountryId ?? 1;
            this.Country = customerBillTo.City?.State?.Country?.Name;


        }
        public Sale_InvoiceToVM() { }
    }
}
