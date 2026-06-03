using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Logistic : CommonTableTrackingWithId
    {
        public Logistic()
        {
            this.Logistic_Files = new HashSet<Logistic_File>();
            this.Logistic_Destiny= new HashSet<Logistic_Destiny>();
            this.LogisticLog = new HashSet<LogisticLog>();
        }

        public int Cat_TypeLogisticId_FK { get; set; }
        public int PO_PurchaseOrderId_FK { get; set; }
        public int Sys_StatusId_FK { get; set; }
        public int? Cat_CargoShip_CId_FK { get; set; }
        public bool Week { get; set; }
        public DateTime? ETD_WS { get; set; } 
        public DateTime? ETD { get; set; }
        public int? Cat_CargoShip_DId_FK { get; set; }
        public bool ETAWeek { get; set; }
        public DateTime? ETA_WS { get; set; }
        public DateTime? ETA { get; set; }
        public int? Cat_NavieraId_FK { get; set; }
        public DateTime? ATD { get; set; } 
        public DateTime? ATA { get; set; }

        public string Container { get; set; }
        public string BL { get; set; }
        public string Booking { get; set; }
        public string seal_numbers { get; set; }
        public string Comments { get; set; }

        public bool National_Terr { get; set; }
        public int? Cat_ProviderId_FK { get; set; }
        public string Destiny { get; set; }
        public decimal Cost { get; set; }
        public int?  UserManager_Id_FK { get; set; }
        public int? Cat_BuyerId_FK { get; set; }
        public DateTime? Date_Delivery { get; set; }
        public DateTime? Date_DeliveryReal { get; set; }

        #region Origen
        public int? OR_WarehouseId_FK { get; set; }
        public int? OR_CityId_FK { get; set; }
        public string OR_Street { get; set; }
        public string OR_OutdoorNumber { get; set; }
        public string OR_InteriorNumber { get; set; }
        public string OR_ReferenceStreet { get; set; }
        public string OR_Colony { get; set; }
        public string OR_PostalCode { get; set; }
        public string OR_FullAddres
        {
            get
            {
                if (this.OR_City != null)
                {
                    return string.Format("{0} {1} {2}, {3} {4} {5}, {6}", this.OR_Street, this.OR_OutdoorNumber, this.OR_Colony, this.OR_City.Name, this.OR_City.State.Name, this.OR_City.State.Country.Name , this.OR_PostalCode);
                }
                else
                    return "";
            }
        }
        #endregion 
         
        public decimal? Qyt_Box { get; set; }
        public decimal? DistancyKM { get; set; }
        public decimal? Custody { get; set; }
        public string  UM_SAT { get; set; }

        public bool ProblemIMP { get; set; }
        public string CommentProblemIMP { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual Logistic_Status Logistic_Status { get; set; }
        public virtual CargoShip CargoShip_C { get; set; }
        public virtual CargoShip CargoShip_D { get; set; }
        public virtual Naviera Naviera { get; set; }
        public virtual TypeLogistic TypeLogistic { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual User UserManager { get; set; }
        public virtual Buyers Buyers { get; set; }
        public virtual Warehouse WarehouseOR { get; set; }
        public virtual ICollection<Logistic_File> Logistic_Files { get; set; }
        public virtual ICollection<Logistic_Destiny> Logistic_Destiny { get; set; }
        public virtual ICollection<LogisticLog> LogisticLog { get; set; }
        public virtual City OR_City { get; set; } 
    }
}
