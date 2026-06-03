using System;

namespace ITNS.ERP.Model
{
    public class ProviderGroup
    {
        public ProviderGroup()
        {

        }

        public int Cat_ProviderId_FK { get; set; }
        public int Cat_GroupId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual Provider Provider { get; set; }
        public virtual Group Group { get; set; }
    }
}
