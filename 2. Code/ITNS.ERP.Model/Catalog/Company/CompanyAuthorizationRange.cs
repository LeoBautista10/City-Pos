namespace ITNS.ERP.Model
{
    public class CompanyAuthorizationRange : CommonTableTracking
    {
        public CompanyAuthorizationRange()
        {
        }

        public int Cat_CompanyId_FK { get; set; }
        public decimal Start1 { get; set; }
        public decimal End1 { get; set; }
        public int Admin_UserId1_FK { get; set; }

        public decimal Start2 { get; set; }
        public decimal End2 { get; set; }
        public int Admin_UserId2_FK { get; set; }

        public decimal Start3 { get; set; }
        public decimal End3 { get; set; }
        public int Admin_UserId3_FK { get; set; }


        public virtual Company Company { get; set; }
        public virtual User User1 { get; set; }
        public virtual User User2 { get; set; }
        public virtual User User3 { get; set; }
    }
}
