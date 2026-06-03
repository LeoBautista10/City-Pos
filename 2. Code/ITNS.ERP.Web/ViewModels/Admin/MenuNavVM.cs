using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class MenuNavVM
    {
        public string Label { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
        public int Id { get; set; }

        public MenuNavVM() {}
    }
}