using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Retail_DownPRangeFinancialModels : CommonTableTrackingWithId
    {
        public int Cat_Retail_DownPRangeFinancialId_FK { get; set; }
        public int Cat_ModelId_FK { get; set; }

        public virtual Retail_DownPRangeFinancial Retail_DownPRangeFinancial { get; set; }
        public virtual Classification_2 Model { get; set; }


    }
}
