using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
  public class Logistic_Destiny : CommonTableTrackingWithId
    {
        public Logistic_Destiny() 
        {
            this.Logistic_DesTrans = new HashSet<Logistic_DesTrans>();
            this.Logistic_DesPik = new HashSet<Logistic_DesPik>();
            this.Logistic_DesOV = new HashSet<Logistic_DesOV>();
        }

        public int Log_LogisticId_FK { get; set; }
        public int? WHS_WarehouseId_FK { get; set; }

        public bool IsWarehouse { get; set; }
        #region Destino
        public int? DES_CityId_FK { get; set; }
        public string DES_Street { get; set; }
        public string DES_OutdoorNumber { get; set; }
        public string DES_InteriorNumber { get; set; }
        public string DES_ReferenceStreet { get; set; }
        public string DES_Colony { get; set; }
        public string DES_PostalCode { get; set; }
        public string DES_FullAddres
        {
            get
            {
                if (this.DES_City != null)
                {
                    return string.Format("{0} {1} {2}, {3} {4} {5}, C.P. {6}", this.DES_Street, this.DES_OutdoorNumber, this.DES_Colony, this.DES_City.Name, this.DES_City.State.Name, this.DES_City.State.Country.Name, this.DES_PostalCode);
                }
                else return "";
            }
        }
        #endregion
        public virtual City DES_City { get; set; }
        public virtual Logistic Logistic { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual ICollection<Logistic_DesPik> Logistic_DesPik { get; set; }
        public virtual ICollection<Logistic_DesTrans> Logistic_DesTrans { get; set; }
        public virtual ICollection<Logistic_DesOV> Logistic_DesOV { get; set; }
    }
}
