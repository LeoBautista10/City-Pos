using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Maintenances
{
    public class MaintenanceFileVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string UserCreated { get; set; }
        public DateTime DateCreated { get; set; }
        public string Status { get; set; }

        public MaintenanceFileVM(MaintenanceFile mf)
        {
            this.Id = mf.Id;
            this.Name = string.Format("{0}", mf.Name);
            this.UserCreated = mf.User.FullName;
            this.DateCreated = mf.Created_Date;
            var relation = mf.MaintenanceLogFile.FirstOrDefault();
            if (relation != null && relation.MaintenanceLog != null)
            {
                this.Status = relation.MaintenanceLog.MaintenanceStatus.Name;
            }
        }

        public MaintenanceFileVM() { }
    }
}