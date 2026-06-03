using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Sales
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
        
        public Sale_InvoiceToVM(Model.Sale_InvoiceTo _InvoiceTo) {

            this.SA_SaleId = _InvoiceTo.SA_SaleId_FK;
            this.RFC = _InvoiceTo.RFC;
            this.SAT_WayToPayId = _InvoiceTo.SAT_WayToPayId_FK;
            this.SAT_WayToPay = string.Format("{0}-{1}",_InvoiceTo?.SAT_WayToPay?.Code,_InvoiceTo?.SAT_WayToPay?.Name);

       

            if (_InvoiceTo.RFC.Trim()== "XAXX010101000" || _InvoiceTo.RFC.Trim()== "XEXX010101000") {

                this.SAT_PaymentMethodId = 1;//PUE-Pago en una sola exhibición
                this.PaymentMethod = "PUE-Pago en una sola exhibición";
                this.SAT_UseCfdiId = 23;//S01-Sin efectos fiscales.. ;
                this.UseCfdi = "S01-Sin efectos fiscales";


                this.SAT_TaxRegimeId = 12;//616-Sin obligaciones fiscales 
                this.Sat_TaxRegimen = "616-Sin obligaciones fiscales";
                this.LegalName = "PUBLICO EN GENERAL";

                this.Cat_CityId = _InvoiceTo.Sale.Company.Cat_CityId_FK;
                this.City = _InvoiceTo.Sale.Company.City.Name;
                this.Cat_StateId = _InvoiceTo.Sale.Company.City.Cat_StateId_FK;
                this.State = _InvoiceTo.Sale.Company.City.State.Name;
                this.Cat_CountryId = _InvoiceTo.Sale.Company.City.State.Cat_CountryId_FK;
                this.State = _InvoiceTo.Sale.Company.City.State.Country.Name;
                this.Colony = _InvoiceTo.Sale.Company.Colony;
                this.OutdoorNumber = _InvoiceTo.Sale.Company.OutdoorNumber;
                this.InteriorNumber = _InvoiceTo.Sale.Company.InteriorNumber;
                this.PostalCode = _InvoiceTo.Sale.Company.PostalCode;
                this.Street = _InvoiceTo.Sale.Company.Street;
                this.ReferenceStreet = _InvoiceTo.Sale.Company.ReferenceStreet;
                //this.RFC = _InvoiceTo.Sale.Company.RFC;
                
            }
            else
            {
                this.SAT_PaymentMethodId = _InvoiceTo.SAT_PaymentMethodId_FK;
                this.PaymentMethod = String.Format("{0}-{1}", _InvoiceTo?.SAT_PaymentMethod?.Code, _InvoiceTo?.SAT_PaymentMethod?.Name);
                this.SAT_UseCfdiId = _InvoiceTo.SAT_UseCfdiId_FK;
                this.UseCfdi = String.Format("{0}-{1}", _InvoiceTo?.SAT_UseCFDI?.Code, _InvoiceTo?.SAT_UseCFDI?.Description);
                
                this.SAT_TaxRegimeId = _InvoiceTo.SAT_TaxRegime_FK;
                this.Sat_TaxRegimen = String.Format("{0}-{1}", _InvoiceTo?.SAT_TaxRegime?.Code, _InvoiceTo?.SAT_TaxRegime);
                this.LegalName = _InvoiceTo.LegalName;
                this.Phone = _InvoiceTo.Phone;
                this.PostalCode = _InvoiceTo.PostalCode;
                this.Street = _InvoiceTo.Street;
                this.OutdoorNumber = _InvoiceTo.OutdoorNumber;
                this.InteriorNumber = _InvoiceTo.InteriorNumber;
                this.Colony = _InvoiceTo.Colony;
                this.Address4 = _InvoiceTo.Address4;
                this.City = _InvoiceTo.City;
                this.RFC = _InvoiceTo.RFC;

                this.Cat_CityId = _InvoiceTo.Cat_CityId_FK;
                this.State = _InvoiceTo.State;
                this.Cat_StateId = _InvoiceTo.CityM?.State?.Cat_CountryId_FK;
                this.State = _InvoiceTo.CityM?.State?.Name;
                this.Cat_CountryId = _InvoiceTo?.CityM?.State?.Cat_CountryId_FK;
                this.Cat_CountryId = this.Cat_CountryId ?? 1;
                this.Country = _InvoiceTo.CityM?.State?.Country?.Name;
            }
 
        }

        public Sale_InvoiceToVM(CustomerBillTo customerBillTo )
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

        public IDictionary<string, string> GetSale_InvoiceToNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.LegalName)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.SA_SaleId)] = Resource.Legend,
                [MemberInfoGetting.GetMemberName(() => this.Cat_CountryId)] = Resource.Country,
                [MemberInfoGetting.GetMemberName(() => this.Cat_StateId)] = Resource.State,
                [MemberInfoGetting.GetMemberName(() => this.Cat_CityId)] = Resource.City,
                [MemberInfoGetting.GetMemberName(() => this.Street)] = Resource.Street,
                [MemberInfoGetting.GetMemberName(() => this.OutdoorNumber)] = Resource.OutdoorNumber,
                [MemberInfoGetting.GetMemberName(() => this.InteriorNumber)] = Resource.InteriorNumber,
                [MemberInfoGetting.GetMemberName(() => this.ReferenceStreet)] = Resource.ReferenceStreet,
                [MemberInfoGetting.GetMemberName(() => this.Colony)] = Resource.Colony,
                [MemberInfoGetting.GetMemberName(() => this.PostalCode)] = Resource.ZipCode
            };

            return Dic;
        }
    }
}