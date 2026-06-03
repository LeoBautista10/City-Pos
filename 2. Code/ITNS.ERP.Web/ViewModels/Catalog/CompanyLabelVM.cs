using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyLabelVM
    {
        public CompanyLabelVM() { }
        public string ArticleLabel1ES { get; set; }

        public string ArticleLabel2ES { get; set; }

        public string ArticleLabel3ES { get; set; }

        public string ArticleLabel4ES { get; set; }

        public string ArticleLabel5ES { get; set; }

        public string ArticleLabel6ES { get; set; }

        public string ArticleLabel7ES { get; set; }



        public string ArticleLabel1EN { get; set; }

        public string ArticleLabel2EN { get; set; }

        public string ArticleLabel3EN { get; set; }

        public string ArticleLabel4EN { get; set; }

        public string ArticleLabel5EN { get; set; }

        public string ArticleLabel6EN { get; set; }

        public string ArticleLabel7EN { get; set; }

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
        public string ArticleLabel18ES { get; set; }
        public string ArticleLabel19ES { get; set; }
        public string ArticleLabel20ES { get; set; }
        public string ArticleLabel21ES { get; set; }
        public string ArticleLabel22ES { get; set; }
        public string ArticleLabel23ES { get; set; }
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
        public string ArticleLabel18EN { get; set; }
        public string ArticleLabel19EN { get; set; }
        public string ArticleLabel20EN { get; set; }
        public string ArticleLabel21EN { get; set; }
        public string ArticleLabel22EN { get; set; }
        public string ArticleLabel23EN { get; set; }

        public CompanyLabelVM(CompanyLabel c) 
        {
            this.ArticleLabel1ES = c.ArticleLabel1ES;
            this.ArticleLabel2ES = c.ArticleLabel2ES;
            this.ArticleLabel3ES = c.ArticleLabel3ES;
            this.ArticleLabel4ES = c.ArticleLabel4ES;
            this.ArticleLabel5ES = c.ArticleLabel5ES;
            this.ArticleLabel6ES = c.ArticleLabel6ES;
            this.ArticleLabel7ES = c.ArticleLabel7ES;

            this.ArticleLabel1EN = c.ArticleLabel1EN;
            this.ArticleLabel2EN = c.ArticleLabel2EN;
            this.ArticleLabel3EN = c.ArticleLabel3EN;
            this.ArticleLabel4EN = c.ArticleLabel4EN;
            this.ArticleLabel5EN = c.ArticleLabel5EN;
            this.ArticleLabel6EN = c.ArticleLabel6EN;
            this.ArticleLabel7EN = c.ArticleLabel7EN;


            this.ArticleLabel8ES = c.ArticleLabel8ES;
            this.ArticleLabel9ES = c.ArticleLabel9ES;
            this.ArticleLabel10ES = c.ArticleLabel10ES;
            this.ArticleLabel11ES = c.ArticleLabel11ES;
            this.ArticleLabel12ES = c.ArticleLabel12ES;
            this.ArticleLabel13ES = c.ArticleLabel13ES;
            this.ArticleLabel14ES = c.ArticleLabel14ES;
            this.ArticleLabel15ES = c.ArticleLabel15ES;
            this.ArticleLabel16ES = c.ArticleLabel16ES;
            this.ArticleLabel17ES = c.ArticleLabel17ES;
            this.ArticleLabel18ES = c.ArticleLabel18ES;
            this.ArticleLabel19ES = c.ArticleLabel19ES;
            this.ArticleLabel20ES = c.ArticleLabel20ES;
            this.ArticleLabel21ES = c.ArticleLabel21ES;
            this.ArticleLabel22ES = c.ArticleLabel22ES;
            this.ArticleLabel23ES = c.ArticleLabel23ES;

            this.ArticleLabel8EN = c.ArticleLabel8EN;
            this.ArticleLabel9EN = c.ArticleLabel9EN;
            this.ArticleLabel10EN = c.ArticleLabel10EN;
            this.ArticleLabel11EN = c.ArticleLabel11EN;
            this.ArticleLabel12EN = c.ArticleLabel12EN;
            this.ArticleLabel13EN = c.ArticleLabel13EN;
            this.ArticleLabel14EN = c.ArticleLabel14EN;
            this.ArticleLabel15EN = c.ArticleLabel15EN;
            this.ArticleLabel16EN = c.ArticleLabel16EN;
            this.ArticleLabel17EN = c.ArticleLabel17EN;
            this.ArticleLabel18EN = c.ArticleLabel18EN;
            this.ArticleLabel19EN = c.ArticleLabel19EN;
            this.ArticleLabel20EN = c.ArticleLabel20EN;
            this.ArticleLabel21EN = c.ArticleLabel21EN;
            this.ArticleLabel22EN = c.ArticleLabel22EN;
            this.ArticleLabel23EN = c.ArticleLabel23EN;
        }
    }
}