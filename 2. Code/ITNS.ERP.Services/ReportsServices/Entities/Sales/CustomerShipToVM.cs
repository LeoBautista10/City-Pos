using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Sales
{
    public class CustomerShipToVM
    {
        public int? Id { get; set; }
        public int? Cat_CustomerId { get; set; }
        public string Name { get; set; }
        public int? Cat_CountryId { get; set; }
        public string Country { get; set; }
        public int? Cat_StateId { get; set; }
        public string State { get; set; }
        public int? Cat_CityId { get; set; }
        public string City { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string FullAddres { get; set; }
        public string Phones { get; set; }
        public bool Active { get; set; }

        public string RFC { get; set; }
        public string IMMEX { get; set; }
        public int? TypeOperationId { get; set; }
        public string TypeOperation { get; set; }
        public int? LegendInvoiceId { get; set; }
        public string LegendInvoice { get; set; }

        public string Code { get; set; }
        public int? Index { get; set; }

        public string NumRegIdTrib { get; set; }
        public int? SellerCenterId { get; set; }
        public string SellerCenter { get; set; }

        public CustomerShipToVM(CustomerShipTo cst)
        {
            this.Id = cst.Id;
            this.Name = cst.Name;
            this.Cat_CustomerId = cst.Cat_CustomerId_FK;
            this.Cat_CountryId = cst.City?.State?.Cat_CountryId_FK;
            this.Country = cst.City?.State?.Country?.Name;
            this.Cat_StateId = cst.City?.Cat_StateId_FK;
            this.State = cst.City?.State?.Name;
            this.Cat_CityId = cst.Cat_CityId_FK;
            this.City = cst.City?.Name;

            this.Colony = cst.Colony;
            this.Street = cst.Street;
            this.ReferenceStreet = cst.ReferenceStreet;
            this.OutdoorNumber = cst.OutdoorNumber;
            this.InteriorNumber = cst.InteriorNumber;
            this.ReferenceStreet = cst.ReferenceStreet;
            this.PostalCode = cst.PostalCode;
            this.Phones = cst.PhoneNumber;
            this.FullAddres = cst.FullAddres;
            this.Active = cst.Active;
            this.TypeOperationId = cst.TypeOperationId;
            if (cst.CustomsRegime != null)
                this.TypeOperation = string.Format("{0} | {1}", cst.CustomsRegime.Code, cst.CustomsRegime.Name);

            this.IMMEX = cst.CodeImmex;
            this.RFC = cst.TAxId;
            this.LegendInvoiceId = cst.Cat_LegentInvoiceId_FK;
            this.LegendInvoice = cst.LegendInvoice != null ? cst.LegendInvoice.Description : " ";
            this.SellerCenterId = cst.SellerCenterId_FK;


        }

        public CustomerShipToVM() { }
    }
}
