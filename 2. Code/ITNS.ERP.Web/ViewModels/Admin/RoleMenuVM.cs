using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class RoleMenuVM
    {
        public int RoleId { get; set; }
        public int MenuId { get; set; }
        public string Menu { get; set; }
        public bool Write { get; set; }
        public bool Edit { get; set; }
        public bool Detail { get; set; }


        public RoleMenuVM(RoleMenu rm, int Language)
        {
            this.RoleId = rm.Admin_RoleId_FK;
            this.MenuId = rm.Admin_MenuId_FK;

            switch (Language)
            {
                case 1:
                    if (rm.Menu != null) {
                        if (rm.Menu.ParentMenu != null)
                        {
                            if (rm.Menu.ParentMenu.ParentMenu != null)
                                this.Menu = string.Format("{0} -> {1} -> {2}", rm.Menu.ParentMenu.ParentMenu.Es_mx, rm.Menu.ParentMenu.Es_mx, rm.Menu.Es_mx);
                            else
                                this.Menu = string.Format("{0} -> {1}", rm.Menu.ParentMenu.Es_mx, rm.Menu.Es_mx);
                        }
                        else
                            this.Menu = rm.Menu.Es_mx;
                    }
                    break;
                case 2:
                    if (rm.Menu != null) {
                        if (rm.Menu.ParentMenu != null)
                        {
                            if (rm.Menu.ParentMenu.ParentMenu != null)
                                this.Menu = string.Format("{0} -> {1} -> {2}", rm.Menu.ParentMenu.ParentMenu.En_us, rm.Menu.ParentMenu.En_us, rm.Menu.En_us);
                            else
                                this.Menu = string.Format("{0} -> {1}", rm.Menu.ParentMenu.En_us, rm.Menu.En_us);
                        }
                        else
                            this.Menu = rm.Menu.En_us;
                    }
                    break;
                default:
                    if (rm.Menu != null) {
                        if (rm.Menu.ParentMenu != null)
                        {
                            if (rm.Menu.ParentMenu.ParentMenu != null)
                                this.Menu = string.Format("{0} -> {1} -> {2}", rm.Menu.ParentMenu.ParentMenu.Es_mx, rm.Menu.ParentMenu.Es_mx, rm.Menu.Es_mx);
                            else
                                this.Menu = string.Format("{0} -> {1}", rm.Menu.ParentMenu.Es_mx, rm.Menu.Es_mx);
                        }
                        else
                            this.Menu = rm.Menu.Es_mx;
                    }
                    break;
            }

            this.Write = rm.Write;
            this.Edit = rm.Edit;
            this.Detail = rm.Detail;
        }

        public RoleMenuVM() { }
    }
}