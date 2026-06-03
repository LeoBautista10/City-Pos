namespace ITNS.ERP.Model
{
    public class SampleApplicationEngineer : CommonTableTrackingWithId
    {
        public SampleApplicationEngineer() { }

        public int SampleApplicationId_FK { get; set; }
        public string ProductNumber { get; set; }
        public int NumberOfPieces { get; set; }
        public string TypeTappet { get; set; }
        public bool FullSelected { get; set; }
        public int? MachineId_FK { get; set; }
        public int PresentationId_FK { get; set; }
        public int ArrangementId_FK { get; set; }
        public int PackagingId_FK { get; set; }
        public string Observation { get; set; }
        public bool Returned { get; set; }
        public string SpecialRequirements { get; set; }


        public virtual SampleApplication SampleApplication { get; set; }
        public virtual Machine Machine { get; set; }
        public virtual RQ_Presentation Presentation { get; set; }
        public virtual RQ_Arrangement Arrangement { get; set; }
        public virtual RQ_Packaging Packaging { get; set; }
    }
}
