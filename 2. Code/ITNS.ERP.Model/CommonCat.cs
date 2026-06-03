namespace ITNS.ERP.Model
{
    public class CommonCat : CommonTableTrackingWithId
    {
        public int Cat_CompanyId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
    }
}
