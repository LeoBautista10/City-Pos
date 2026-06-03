using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Admin
{
    public class UserVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string CellPhone { get; set; }
        public int Admin_User_TypeId_FK { get; set; }
        public int? WHS_WarehouseId_FK { get; set; }

       public int CompanyId { get; set; }
        public UserVM()
        {

        }
    }
}