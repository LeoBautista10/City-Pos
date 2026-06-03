using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ArticleFileVM
    {
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public string NameFile { get; set; }

        public ArticleFileVM(ArticleFile AI)
        {
            this.Id = AI.Id;
            this.ArticleId = AI.ItemId_Fk;
            this.NameFile = AI.Name;
        }
        public ArticleFileVM()
        {

        }
    }
}