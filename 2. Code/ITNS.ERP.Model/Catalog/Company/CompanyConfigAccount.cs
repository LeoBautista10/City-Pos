namespace ITNS.ERP.Model
{
    public class CompanyConfigAccount : CommonTableTracking
    {
        public CompanyConfigAccount()
        {
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Position1 { get; set; }
        public int Position2 { get; set; }
        public int Position3 { get; set; }
        public int Position4 { get; set; }

        public virtual Company Company { get; set; }
    }
}
