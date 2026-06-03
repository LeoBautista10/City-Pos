using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Maintenances
{
    public class TechnicianVM
    {
        public int TechnicianId { get; set; } 
        public int MaintenanceTechnicianId { get; set; } 

        public string Name { get; set; }
        public bool Active { get; set; }
        public bool IsPrincipal { get; set; }
        public DateTime CreatedDate { get; set; }

        public TechnicianVM(MaintenanceTechnician M)
        {
            this.TechnicianId = M.TechnicianId_FK; 
            this.MaintenanceTechnicianId = M.Id; 


            this.Name = M.User?.FullName;
            this.Active = M.Active;
            this.IsPrincipal = M.IsPrincipal;
            this.CreatedDate = M.Created_Date;
        }

        public TechnicianVM() { }
    }
}