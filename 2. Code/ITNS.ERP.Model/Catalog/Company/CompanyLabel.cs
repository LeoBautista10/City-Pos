using System.Collections.Generic;

namespace ITNS.ERP.Model
{
   public class CompanyLabel : CommonTableTrackingWithId
    {
        public CompanyLabel()
        {
        }

        public int Cat_CompanyId_FK { get; set; }
        
        public string ArticleLabel1ES { get; set; }

        public string ArticleLabel2ES { get; set; }

        public string ArticleLabel3ES { get; set; }

        public string ArticleLabel4ES { get; set; }

        public string ArticleLabel5ES { get; set; }

        public string ArticleLabel6ES { get; set; }

        public string ArticleLabel7ES { get; set; }
        public string ArticleLabel8ES { get; set; }
        public string ArticleLabel9ES { get; set; }
        public string ArticleLabel10ES { get; set; }
        public string ArticleLabel11ES { get; set; }
        public string ArticleLabel12ES { get; set; }
        public string ArticleLabel13ES { get; set; }
        public string ArticleLabel14ES { get; set; }
        public string ArticleLabel15ES { get; set; }
        public string ArticleLabel16ES { get; set; }
        public string ArticleLabel17ES { get; set; }

        ///  labeles para assets
        public string ArticleLabel18ES { get; set; }
        public string ArticleLabel19ES { get; set; }
        public string ArticleLabel20ES { get; set; }
        public string ArticleLabel21ES { get; set; }
        public string ArticleLabel22ES { get; set; }
        public string ArticleLabel23ES { get; set; }



        public string ArticleLabel1EN { get; set; }

        public string ArticleLabel2EN { get; set; }

        public string ArticleLabel3EN { get; set; }

        public string ArticleLabel4EN { get; set; }

        public string ArticleLabel5EN { get; set; }

        public string ArticleLabel6EN { get; set; }

        public string ArticleLabel7EN { get; set; }
        public string ArticleLabel8EN { get; set; }
        public string ArticleLabel9EN { get; set; }
        public string ArticleLabel10EN { get; set; }
        public string ArticleLabel11EN { get; set; }
        public string ArticleLabel12EN { get; set; }
        public string ArticleLabel13EN { get; set; }
        public string ArticleLabel14EN { get; set; }
        public string ArticleLabel15EN { get; set; }
        public string ArticleLabel16EN { get; set; }
        public string ArticleLabel17EN { get; set; }

        ///  labeles para assets

        public string ArticleLabel18EN { get; set; }
        public string ArticleLabel19EN { get; set; }
        public string ArticleLabel20EN { get; set; }
        public string ArticleLabel21EN { get; set; }
        public string ArticleLabel22EN { get; set; }
        public string ArticleLabel23EN { get; set; }



        public virtual Company Company { get; set; }
    }
}
