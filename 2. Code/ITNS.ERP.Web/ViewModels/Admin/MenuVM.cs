using ITNS.ERP.Model;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class MenuVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Url { get; set; }
        public int? ParentId { get; set; }
        public int Order { get; set; }
        public bool Active { get; set; }
        public bool Selected { get; set; }
        public IEnumerable<MenuVM> Submenu { get; set; }
        public int SubmenuItemsCount { get; set; } = 0;


        public MenuVM(Menu m, int Language, IEnumerable<int> MenuNoParentIds, bool Option)
        {
            this.Id = m.Id;
            this.Icon = m.Icon;
            this.Url = m.Url;
            this.ParentId = m.ParentId;
            this.Order = m.Order;
            this.Active = m.Active;

            if (MenuNoParentIds.Contains(m.Id))
                this.Selected = true;

            switch (Language)
            {
                case 1:
                    this.Name = m.Es_mx;
                    break;
                case 2:
                    this.Name = m.En_us;
                    break;
                default:
                    this.Name = m.Es_mx;
                    break;
            }

            ICollection<MenuVM> Submenu = new List<MenuVM>();
            if (m.ChildrenMenu != null)
                foreach (var item in m.ChildrenMenu.Where(a => a.Active).OrderBy(a => a.Order))
                    Submenu.Add(new MenuVM(item, Language, MenuNoParentIds, true));
            this.Submenu = Submenu;
        }

        public MenuVM(Menu m, int Language, IEnumerable<int> UserMenuIds)
        {
            this.Id = m.Id;
            this.Icon = m.Icon;
            this.Url = m.Url;
            this.ParentId = m.ParentId;
            this.Order = m.Order;
            this.Active = m.Active;

            switch (Language)
            {
                case 1:
                    this.Name = m.Es_mx;
                    break;
                case 2:
                    this.Name = m.En_us;
                    break;
                default:
                    this.Name = m.Es_mx;
                    break;
            }

            ICollection<MenuVM> Submenu = new List<MenuVM>();
            if (m.ChildrenMenu != null)
                foreach (var item in m.ChildrenMenu.Where(a => UserMenuIds.Contains(a.Id) && a.Active).OrderBy(a => a.Order).OrderBy(a => a.Order))
                    Submenu.Add(new MenuVM(item, Language, UserMenuIds));
            this.Submenu = Submenu;
        }

        public MenuVM() {}
    }
}