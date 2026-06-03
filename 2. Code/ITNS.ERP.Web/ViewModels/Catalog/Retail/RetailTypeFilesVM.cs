using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class RetailTypeFilesVM : GenericCatalogVM
    {
        public List<int> ListExtnsions { get; set; }
        public RetailTypeFilesVM(RetailTypeFiles RF)
        {
            this.Id = RF.Id;
            this.Code = RF.Code;
            this.Name = RF.Name;
            this.Active = RF.Active;
            this.ListExtnsions = RF.RetailTypeFilesExtensions.Select(a => a.FileExtensionsId_FK).ToList();

           
        }
        public RetailTypeFilesVM() { }
    }
}