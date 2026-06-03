using ITNS.ERP.Model;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels.Sync
{
    public class PolicyProcessAccountVM
    {

        public int Sys_PolicyProcessTypeId_FK { get; set; }   //  Proceso padre
        public int Cat_AccountId_FK { get; set; }   //  Cuenta Contable
        public int MovementType { get; set; }   // Cargo (1), Abono (2)
        public string MovementTypeDescription { get; set; }   // Cargo (1), Abono (2)

        public PolicyProcessAccountVM(PolicyProcessAccount m)
        {
            this.Sys_PolicyProcessTypeId_FK = m.Sys_PolicyProcessTypeId_FK;
            this.Cat_AccountId_FK = m.Cat_AccountId_FK;
            this.MovementType = m.MovementType;
            this.MovementTypeDescription = m.MovementType == 1 ? "Cargo" : "Abono";
        }


        public PolicyProcessAccountVM() { }

    }
}