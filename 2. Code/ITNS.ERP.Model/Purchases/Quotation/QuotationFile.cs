namespace ITNS.ERP.Model
{
    public class QuotationFile : CommonTableTrackingWithId
    {
        public QuotationFile()
        {
        }

        public int? Qtn_QuotationId_FK { get; set; }
        public string Name { get; set; }

        public virtual Quotation Quotation { get; set; }
    }
}