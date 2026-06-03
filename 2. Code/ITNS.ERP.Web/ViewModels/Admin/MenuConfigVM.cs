using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class MenuConfigVM
    {
        public int? Id { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
        public int? ParentId { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; }
        public string Name { get; set; }

        public IEnumerable<MenuConfigVM> Submenu { get; set; }


        public MenuConfigVM(Menu m)
        {
            this.Id = m.Id;
            this.Icon = m.Icon;
            this.Url = m.Url;
            this.ParentId = m.ParentId;
            this.Order = m.Order;
            this.Active = m.Active;
            this.Name = m.Es_mx;
        }



        public MenuConfigVM() { }
    }
}