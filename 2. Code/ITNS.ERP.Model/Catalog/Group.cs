using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Group : CommonCat
    {
        public Group()
        {
            this.SubGroup = new HashSet<SubGroup>();
            this.Requisition = new HashSet<Requisition>();
            this.ProviderGroup = new HashSet<ProviderGroup>();
            this.Quotation = new HashSet<Quotation>();
            this.UserGroup = new HashSet<UserGroup>();
            this.Import = new HashSet<Import>();
            this.Tariff = new HashSet<Tariff>();
            this.InventoryDifference = new HashSet<InventoryDifference>();
            this.RetailTypeSaleGroupOne = new HashSet<RetailTypeSaleGroupOne>();
            this.RetailTypeSaleGroupOneDown = new HashSet<RetailTypeSaleGroupOneDown>();
            this.PreInventorySchedule = new HashSet<PreInventorySchedule>();
            this.AuditInventoryGroups = new HashSet<AuditInventoryGroups>();

        }

        public bool SuggestPriceOnRequest { get; set; }
        public bool Auditoria { get; set; }
        public bool Result { get; set; }
        public bool PreInventory { get; set; }
        public int? Cat_SysGroupDaysId_FK { get; set; }

        public virtual Company Company { get; set; }
        public virtual GroupDays GroupDays { get; set; }
        public virtual ICollection<SubGroup> SubGroup { get; set; }
        public virtual ICollection<Requisition> Requisition { get; set; }
        public virtual ICollection<ProviderGroup> ProviderGroup { get; set; }
        public virtual ICollection<Quotation> Quotation { get; set; }
        public virtual ICollection<UserGroup> UserGroup { get; set; }
        public virtual ICollection<Import> Import { get; set; }
        public virtual ICollection<Tariff> Tariff { get; set; }
        public virtual ICollection<InventoryDifference> InventoryDifference { get; set; }
        public virtual ICollection<RetailTypeSaleGroupOne> RetailTypeSaleGroupOne { get; set; }
        public virtual ICollection<RetailTypeSaleGroupOneDown> RetailTypeSaleGroupOneDown { get; set; }
        public virtual RetailDownPaymentPercentages RetailDownPaymentPercentages { get; set; }
        public virtual ICollection<PreInventorySchedule> PreInventorySchedule { get; set; }
        public virtual ICollection<AuditInventoryGroups> AuditInventoryGroups { get; set; }

    }
}
