using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Cre_Notificaciones : CommonTableTrackingWithId
    {
        public int Cat_CompanyId_FK { get; set; }
        public bool Active { get; set; }
        public decimal DiasVencidos { get; set; }
        public bool Email { get; set; }
        public bool Push { get; set; }
        public bool SMS { get; set; }
        public bool WhatsApp { get; set; }
        public string TemplateEmail { get; set; }
        public string TemplatePush { get; set; }
        public string TemplateSMS { get; set; }
        public string TemplateWhatsApp { get; set; }


        public virtual Company Company { get; set; }

    }
}