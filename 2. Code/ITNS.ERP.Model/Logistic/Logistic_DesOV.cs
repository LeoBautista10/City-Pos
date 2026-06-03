 
namespace ITNS.ERP.Model
{
    public class Logistic_DesOV : CommonTableTrackingWithId
    {
        public Logistic_DesOV()
        { }

        public int Logistic_DestinyId_FK { get; set; }
        public int SA_SaleId_FK { get; set; }
        public virtual Sale Sale { get; set; }
        public virtual Logistic_Destiny Logistic_Destiny { get; set; }
    }
}