using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog.Credit
{
    public class ConvenioCreditVM : GenericCatalogVM
    {
        public ConvenioCreditVM() { }


        public ConvenioCreditVM(Cre_Convenio cc)
        {
            this.Id = cc.Id;
            this.Code = cc.Code;
            this.Name = cc.Name;
            this.Description = cc.Description;
            this.Active = cc.Active;

        }
    }
}