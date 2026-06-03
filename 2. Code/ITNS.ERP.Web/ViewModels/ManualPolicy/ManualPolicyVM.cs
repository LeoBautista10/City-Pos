using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class ManualPolicyVM
    {
        public int Id { get; set; }
        public string Concept { get; set; }
        public decimal Ammount { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int Cat_PolicyType_Id_FK { get; set; }
        public int Sys_PolicyProcessTypeId_FK { get; set; }
        public string CompanyDescription { get; set; }
        public string PolicyTypeDescription { get; set; }
        public string PolicyProcessTypeDescription { get; set; }
        public DateTime Created_Date { get; set; }

        public ManualPolicyVM(ManualPolicy m)
        {
            this.Id = m.Id;
            this.Ammount = m.Ammount;
            this.CompanyDescription = m.Company.Name;
            this.Concept = m.Concept;
            this.PolicyProcessTypeDescription = m.PolicyProcessType.Description;
            this.PolicyTypeDescription = m.PolicyType.Description;
            this.Cat_CompanyId_FK = m.Cat_CompanyId_FK;
            this.Cat_PolicyType_Id_FK = m.Cat_PolicyType_Id_FK;
            this.Sys_PolicyProcessTypeId_FK = m.Sys_PolicyProcessTypeId_FK;
            this.Created_Date = m.Created_Date;
        }

        public ManualPolicyVM() { }

    }
}