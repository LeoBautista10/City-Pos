using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.Entities
{
    class NewMaintancesOrder
    {
        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        [NotificationEmailField("ReqDate")]
        public string ReqDate { get; set; }

        [NotificationEmailField("Priority")]
        public string Priority { get; set; }

        [NotificationEmailField("TypeMaintances")]
        public string TypeMaintances { get; set; }

        [NotificationEmailField("Machine")]
        public string Machine { get; set; }

        [NotificationEmailField("Description")]
        public string Description { get; set; }
        
        [NotificationEmailField("Techs")]
        public string Techs { get; set; }

        [NotificationEmailField("Status")]
        public string Status { get; set; }

        [NotificationEmailField("evaluation")]
        public string evaluation { get; set; }


        public NewMaintancesOrder() { }

        public NewMaintancesOrder(Maintenance m) 
        {
            this.Folio = string.Format("{0}{1}", m.Company.CompanyStartFolio.PrefixMaintenance, m.Folio);
            this.ReqDate = m.MaintenanceDate.ToString("dd/MM/yyyy");
            this.Priority = m.Priority?.Name;
            this.TypeMaintances = m.TypeMaintenance.Name;
            this.Machine = m.Machine.Name;
            this.Description = m.Description;
            this.Status = m.MaintenanceStatus.Name;

            if (m.MaintenanceTechnician != null)
            {
                this.Techs = string.Join(", ", m.MaintenanceTechnician
                    .Where(t => t.User != null)
                    .Select(t =>
                    {
                        if (!t.Active)
                            return $"{t.User.FullName} (Inactivo)";

                        if (t.IsPrincipal)
                            return $"{t.User.FullName} (Principal)";

                        return t.User.FullName;
                    }));
            }
            switch (m.Sys_MaintenanceStatusId_FK)

            {
                case 11:
                    this.evaluation = string.Format("{0}", Resource.Approved);
                        break;
                case 12:
                    this.evaluation = string.Format("{0}", Resource.Rejected);
                    break;
                default:
                    this.evaluation = "";
                    break;


            }

        }
    }
}
