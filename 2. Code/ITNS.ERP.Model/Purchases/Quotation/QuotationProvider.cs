namespace ITNS.ERP.Model
{
    public class QuotationProvider : CommonTableTracking
    {
        public QuotationProvider()
        {
        }

        public int? Qtn_QuotationId_FK { get; set; }
        public int Cat_ProviderId_FK { get; set; }

        public virtual Quotation Quotation { get; set; }
        public virtual Provider Provider { get; set; }
    }
}