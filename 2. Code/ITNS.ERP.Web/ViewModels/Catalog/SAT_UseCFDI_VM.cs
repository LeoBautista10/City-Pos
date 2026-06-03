using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class SAT_UseCFDI_VM:GenericCatalogVM
    {
        public bool Fisica { get; set; }

        public bool Moral { get; set; }

        public SAT_UseCFDI_VM(Model.SAT_UseCFDI u)
        {
            this.Id = u.Id;
            this.Code = u.Code;
            this.Name = u.Description;
            this.Fisica = u.Fisica;
            this.Moral = u.Moral;
            this.Active = u.Active;
        }

        public SAT_UseCFDI_VM() { }
    }
}