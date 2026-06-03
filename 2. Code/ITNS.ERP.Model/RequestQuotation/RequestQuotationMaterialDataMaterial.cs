namespace ITNS.ERP.Model
{
    public class RequestQuotationMaterialDataMaterial : CommonTableTrackingWithId
    {
        public RequestQuotationMaterialDataMaterial() { }

        public int RequestQuotationId_FK { get; set; } 
        public string Material { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
    }
}
