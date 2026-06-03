using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ArticleImageVM
    {
        public int? Id { get; set; }
        public int? ArticleId { get; set; }
        public string NameFile { get; set; }
        public bool Active { get; set; }
        public string ImageUrl { get; set; }

        public ArticleImageVM(ArticleImage AI)
        {
            this.Id = AI.Id;
            this.ArticleId =AI.ArticleId_FK;
            this.NameFile =AI.NameFile;
            this.Active=AI.Active;
        }
        public ArticleImageVM()
        {

        }

    }
}