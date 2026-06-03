namespace ITNS.ERP.Model
{
    public class CustomerBillTo : CommonTableTracking
    {
        public int Cat_CustomerId_FK { get; set; }
        public string LegalName { get; set; }
        public int? Cat_CityId_FK { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Abbreviated, this.PostalCode);
            }
        }

        public virtual  Customer Customer { get; set; }
        public virtual City City { get; set; }
    }
}
