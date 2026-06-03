namespace ITNS.ERP.Model
{
    public class MonthlyClosureInvoices : CommonTableTrackingWithId
    {
        public MonthlyClosureInvoices()
        {
        }

        public int Pln_MonthlyClosureId_FK { get; set; }
        public int Tb_CFDI_InvoiceId_FK { get; set; }
        public decimal StandardCost { get; set; }
        public decimal RealCost { get; set; }
        public decimal Difference { get; set; }


        public virtual MonthlyClosure MonthlyClosure { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
    }
}
