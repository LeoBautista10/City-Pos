using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class PolicyItemVM
    {

        public int Id { get; set; }
        public string Account { get; set; } 
        public string AccountWithDescription { get; set; }
        public decimal Ammount { get; set; }
        public decimal Ammount1 { get; set; }
        public decimal Ammount2 { get; set; }
        public string Concept { get; set; }
        public string UUID { get; set; }
        public int MovementType { get; set; }
        public decimal Percent { get; set; }
        public string Reference { get; set; }

        public PolicyItemVM(PolicyItem m)
        {
            this.Account = m.Account;
            this.Ammount = m.Ammount;
            this.Ammount1 = m.MovementType == 1 ? m.Ammount : m.Ammount1;
            this.Ammount2 = m.MovementType == 2? m.Ammount: m.Ammount2;
            this.Concept = m.Concept;
            this.Reference = m.DETREFERENCIA;
            this.UUID = m.DETUUID;
            this.MovementType = m.MovementType;
        }
        public PolicyItemVM(SyncPOLDetail m, bool Clone)
        {
            this.Id = m.Id;
            this.Account = m.DETCTACODIGO;
            this.Ammount = m.DETIMPORTE;
            this.Ammount1 = m.CargoAbono == 1 ? m.DETIMPORTE : 0;
            this.Ammount2 = m.CargoAbono == 2 ? m.DETIMPORTE : 0;
            this.Concept = "";
            this.AccountWithDescription = m.DETCTACODIGO;
            this.Reference = m.DETREFERENCIA;
            this.UUID = m.DETUUID;
            this.MovementType = m.CargoAbono;
        }
        public PolicyItemVM(PolicyItemVM m) {
            this.Account = m.Account;
            this.AccountWithDescription = m.AccountWithDescription;
            this.Ammount = m.Ammount;
            this.Ammount1 = m.Ammount1;
            this.Ammount2 = m.Ammount2;
            this.Concept = m.Concept;
            this.Reference = m.Reference;
            this.MovementType = m.MovementType; 
        }
        public PolicyItemVM(SyncPOLDetail m)
        {
            this.Id = m.Id;
            this.Account = m.DETCTACODIGO;
            this.Ammount = m.DETIMPORTE;
            this.Ammount1 = m.CargoAbono == 1 ? m.DETIMPORTE : 0;
            this.Ammount2 = m.CargoAbono == 2 ? m.DETIMPORTE : 0;
            this.Concept = m.DETCONCEPTO;
            this.AccountWithDescription = m.DETCTACODIGO;
            this.Reference = m.DETREFERENCIA;
            this.MovementType = m.CargoAbono;
            this.UUID = m.DETUUID;
        }

        public PolicyItemVM() { }

    }
}