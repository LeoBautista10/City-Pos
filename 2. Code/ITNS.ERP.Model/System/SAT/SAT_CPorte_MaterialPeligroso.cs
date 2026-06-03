using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_MaterialPeligroso: CommonTableTrackingWithId
    {
        public SAT_CPorte_MaterialPeligroso() 
        {
            this.CFDI_InvoiceTransferInformation_Goods = new HashSet<CFDI_InvoiceTransferInformation_Goods>();
            this.Article = new HashSet<Article>();
        }

        public string Code { get; set; }
        public string Description { get; set; }
        public string Clase_Division { get; set; }
        public string PeligroSecundario { get; set; }//codigos
        public string TechnicalName { get; set; }//codigos
        public bool Active { get; set; }

        public virtual ICollection<CFDI_InvoiceTransferInformation_Goods> CFDI_InvoiceTransferInformation_Goods { get; set; }
        public virtual ICollection<Article> Article { get; set; }
    }
}
