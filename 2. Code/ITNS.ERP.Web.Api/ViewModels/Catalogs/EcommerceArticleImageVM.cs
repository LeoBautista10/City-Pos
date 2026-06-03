using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Catalogs
{
    public class EcommerceArticleImageVM
    {
        public int Id { get; set; }
        public string NameFile { get; set; }

        public EcommerceArticleImageVM() { }

        public EcommerceArticleImageVM(EcommerceArticleImage f)
        {
            this.Id = f.Id;
            this.NameFile = f.NameFile;
        }

    }
}