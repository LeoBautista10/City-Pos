using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Contract;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels
{
    public class FilesVM
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public List<string> ObservationsFiles { get; set; }


        public FilesVM(QuotationFile ri)
        {
            this.Id = ri.Id;
            this.FileName = ri.Name;
        }

        public FilesVM() { }
    }
}