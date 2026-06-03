using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SubGroup : CommonCat
    {
        public SubGroup()
        {
            this.Article = new HashSet<Article>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.ThirdGroup = new HashSet<ThirdGroup>();
            this.InventoryDifference = new HashSet<InventoryDifference>();
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.RetailTypeSaleSubGroup = new HashSet<RetailTypeSaleSubGroup>();
            this.PreInventoryScheduleGroup2 = new HashSet<PreInventoryScheduleGroup2>();
            this.RetailTypeSaleSubGroupDown = new HashSet<RetailTypeSaleSubGroupDown>();
            this.Kpi_EDR_Log = new HashSet<Kpi_EDR_Log>();
        }


        public int Cat_GroupId_FK { get; set; }
        public int? Cat_AccountId_FK { get; set; }
        public int? Cat_AccountExId_FK { get; set; }


        public bool Auditoria { get; set; }
        public bool Result { get; set; }
        public bool PreInventory { get; set; }
        public int? Cat_SysGroupDaysId_FK { get; set; }

        public virtual Company Company { get; set; }
        public virtual Group Group { get; set; }
        public virtual Account Account { get; set; }
        public virtual Account AccountEx { get; set; }
        public virtual GroupDays GroupDays { get; set; }
        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<ThirdGroup> ThirdGroup { get; set; }
        public virtual ICollection<InventoryDifference> InventoryDifference { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroup> RetailTypeSaleSubGroup { get; set; }
        public virtual ICollection<RetailTypeSaleSubGroupDown> RetailTypeSaleSubGroupDown { get; set; }
        public virtual ICollection<PreInventoryScheduleGroup2> PreInventoryScheduleGroup2 { get; set; }
        public virtual ICollection<Kpi_EDR_Log> Kpi_EDR_Log { get; set; }
    }
}