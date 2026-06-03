using ITNS.ERP.Model.System.enums.Catalogs;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CustomerShipTo : CommonTableTrackingWithId
    {
        public CustomerShipTo()
        {
            this.Sale = new HashSet<Sale>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
        }


        public int Cat_CustomerId_FK { get; set; }
        public string Name { get; set; }
        public int? Cat_CityId_FK { get; set; }

        public string Txt_Country { get; set; }
        public string Txt_State { get; set; }
        public string Txt_City { get; set; }

        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public bool Active { get; set; }
        public int? TypeOperationId { get; set; }
        public string CodeImmex { get; set; }
        public string TAxId { get; set; }
        public int? Cat_LegentInvoiceId_FK { get; set; }
        
        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City?.Name, this.City?.State.Abbreviated, this.PostalCode);
            }
        }
        public string CustomerEmailId { get; set; }
        public int? SellerCenterId_FK { get; set; }
        public string F_SC_City { get; set; }
        public string F_SC_State { get; set; }
        
        public PlaceShipto? PlaceShipto { get; set; }

        public virtual Customer Customer { get; set; }
        public virtual City City { get; set; }
        public virtual CustomsRegime CustomsRegime { get; set; }
        public virtual LegendInvoice LegendInvoice { get; set; }
        public virtual ExternalConnection ExternalConnection { get; set; }
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
    }
}
