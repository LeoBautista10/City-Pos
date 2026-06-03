using System.Collections.Generic;

namespace ITNS.ERP.Model
{
  public  class ThirdGroup : CommonCat
    {
        public ThirdGroup()
        {
            this.Article = new HashSet<Article>();
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.RetailTypeSaleSubGroupTwo = new HashSet<RetailTypeSaleSubGroupTwo>();
            this.RetailTypeSaleSubGroupTwoDown = new HashSet<RetailTypeSaleSubGroupTwoDown>();
            this.Kpi_EDR_Log = new HashSet<Kpi_EDR_Log>();
        }


        public int Cat_SubGroupId_FK { get; set; } 
        public bool Auditoria { get; set; }
        public bool Result { get; set; }
        public bool PreInventory { get; set; }
        public int? Cat_SysGroupDaysId_FK { get; set; }

        public virtual Company Company { get; set; }
        public virtual SubGroup SubGroup { get; set; }
        public virtual GroupDays GroupDays { get; set; }
        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroupTwo> RetailTypeSaleSubGroupTwo { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroupTwoDown> RetailTypeSaleSubGroupTwoDown { get; set; }
        public virtual ICollection<Kpi_EDR_Log> Kpi_EDR_Log { get; set; }
    }
}