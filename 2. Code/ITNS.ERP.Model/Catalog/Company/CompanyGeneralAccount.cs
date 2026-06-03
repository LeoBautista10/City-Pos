namespace ITNS.ERP.Model
{
    public class CompanyGeneralAccount : CommonTableTracking
    {
        public CompanyGeneralAccount()
        {
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Sys_GeneralAccountId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }


        public virtual Company Company { get; set; }
        public virtual GeneralAccount GeneralAccount { get; set; }
        public virtual Account Account { get; set; }

    }
}
