using ITNS.ERP.Model.Catalog;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SampleApplication : CommonTableTrackingWithId
    {
        public SampleApplication()
        {
            this.SampleApplicationMaterial = new HashSet<SampleApplicationMaterial>();
            this.SampleApplicationProcesses = new HashSet<SampleApplicationProcess>();
            this.SampleApplicationLog = new HashSet<SampleApplicationLog>();
            this.SampleApplicationFile = new HashSet<SampleApplicationFile>();
            //this.ANPProyects = new HashSet<ANPProject>();
            this.ProductionData = new HashSet<ProductionData>();
            this.ProductionDataHistory = new HashSet<ProductionData_History>();
            this.ANP = new HashSet<ANP>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int? RequestQuotationId_FK { get; set; }
        public DateTime DateApplication { get; set; }
        public DateTime DateRequired { get; set; }
        public int TypeRequestId_FK { get; set; }
        public bool Tooling { get; set; }
        public int StatusId_FK { get; set; }
        public string ObservationsQuality { get; set; }
        public bool? ANPStatus { get; set; }
        public string FolioRelease { get; set; }

        public virtual RequestQuotation RequestQuotation { get; set; }
        public virtual TypeRequest TypeRequest { get; set; }
        public virtual SampleApplicationStatus Status { get; set; }
        //public virtual ICollection<ANPProject> ANPProyects { get; set; }
        public virtual SampleApplicationTooling SampleApplicationTooling { get; set; }
        public virtual SampleApplicationEngineer SampleApplicationEnginner { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<SampleApplicationMaterial> SampleApplicationMaterial { get; set; }
        public virtual ICollection<SampleApplicationProcess> SampleApplicationProcesses { get; set; }
        public virtual ICollection<SampleApplicationLog> SampleApplicationLog { get; set; }
        public virtual ICollection<SampleApplicationFile> SampleApplicationFile { get; set; }
        public virtual ICollection<ProductionData> ProductionData { get; set; }
        public virtual ICollection<ProductionData_History> ProductionDataHistory { get; set; }
        public virtual ICollection<ANP> ANP { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
    }
}
