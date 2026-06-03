using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.FixedAssets
{
    public class FixedAssetsVM
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public int DepartmentId { get; set; }
        public string Department { get; set; }
        public string Name { get; set; }
        public string Serie { get; set; }
        public string LabelNumber { get; set; }
        public string Comments { get; set; }
        public string Location { get; set; }
        public string AssetManager { get; set; }
        public bool found { get; set; }

        public FixedAssetsVM()
        {
            
        }
    }
}