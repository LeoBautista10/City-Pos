using System;

namespace ITNS.ERP.Model
{
    public class ProviderLogistic
    {
        public ProviderLogistic()
        {

        }

        public int Cat_ProviderId_FK { get; set; }
        public int Cat_TypeLogisticId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }


        public virtual Provider Provider { get; set; }
        public virtual TypeLogistic TypeLogistic { get; set; }
    }
}
