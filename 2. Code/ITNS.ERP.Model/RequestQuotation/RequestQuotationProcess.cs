namespace ITNS.ERP.Model
{
    public class RequestQuotationProcess : CommonTableTracking
    {
        public RequestQuotationProcess()
        {   
        }

        public int RequestQuotationId_FK { get; set; }
        public bool ProcessType { get; set; }
        public bool ToolingType { get; set; }
        public bool Tolerance { get; set; }
        public bool CompleteDraw { get; set; }
        public bool RecivedSample { get; set; }
        public bool MeasurementEquip { get; set; }
        public int Cavities { get; set; }
        public decimal PiecesPerPresentation { get; set; }
        public string Observation { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
    }
}
