using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels
{
    public class SaleOrderFolioVM
    {
        public int? Id { get; set; }
        public string Prefix { get; set; }
        public string Warehouse { get; set; }

        public SaleOrderFolioVM() { }

        public SaleOrderFolioVM(Model.Sale s)
        {
            this.Id = s.Id;
            this.Prefix = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixSale, s.Folio);
            this.Warehouse = string.Format("{0} | {1}", s.Warehouse.Code, s.Warehouse.Name);

        }
    }
}