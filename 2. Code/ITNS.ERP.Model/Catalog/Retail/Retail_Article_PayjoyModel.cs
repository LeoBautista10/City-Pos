using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Retail_Article_PayjoyModel
    {
        public int Id { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public int Cat_Retail_PayjoyModelId_FK { get; set; }
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }
           

        public virtual Article Article { get; set; }
        public virtual Retail_PayjoyModel Retail_PayjoyModel { get; set; }
        
    }
}
