using ITNS.ERP.Model.Purchases;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Requisition : CommonTableTrackingWithId
    {
        public Requisition()
        {
            this.RequisitionItem = new HashSet<RequisitionItem>();
            this.RequisitionFile = new HashSet<RequisitionFile>();
        }

        public int Folio { get; set; }
        public int Sys_PurchaseStatusId_FK { get; set; }
        public DateTime RequiredDate { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int Cat_LocationId_FK { get; set; }
        public int Cat_DepartmentId_FK { get; set; }
        public int Cat_GroupId_FK { get; set; }
        public bool OrderReference { get; set; }
        public string Observations { get; set; }
        public int? Authorized_Admin_UserId_FK { get; set; }
        public DateTime? Authorized_Date { get; set; }
        public string Authorized_Comments { get; set; }
        public int? SA_SaleId_FK { get; set; }


        public virtual PurchaseStatus PurchaseStatus { get; set; }
        public virtual Company Company { get; set; }
        public virtual Location Location { get; set; }
        public virtual Department Department { get; set; }
        public virtual Group Group { get; set; }
        public virtual User User_Created_User { get; set; }
        public virtual User User_Authorized_User { get; set; }
        public virtual Sale Sale { get; set; }
        public virtual ICollection<RequisitionItem> RequisitionItem { get; set; }      
        public virtual ICollection<RequisitionFile> RequisitionFile { get; set; }
    }
}