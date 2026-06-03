using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.ViewModels.Asset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Helpers
{
    public static class UserEntities
    {
        public static void UpdateUser(this User mi, RegisterViewModel vm, int UserId, bool Create)
        {
            mi.Name = vm.Name;
            mi.LastName = vm.LastName;
            mi.UserName = vm.UserName;
            mi.Locked = vm.Locked;
            mi.Admin_User_TypeId_FK = 1;
            mi.Email = vm.Email;
            mi.PhoneNumber = vm.Phone;
            mi.CellPhone = vm.CellPhone;
            mi.WHS_WarehouseId_FK = vm.Id;
          


            //UserName = vm.UserName
            //            , Email = vm.Email
            //            , Name = vm.Name
            //            , LastName = vm.LastName
            //            , PhoneNumber = vm.Phone
            //            , CellPhone = vm.CellPhone
            //            , Admin_User_TypeId_FK = (User.IsInRole("Admin") ? vm.UserTypeId.Value : 1)
            //            ,Created_User = CurrentUserId
            //            ,Created_Date = DateTime.Now
            //            ,LockoutEnabled = vm.Locked
            //            ,WHS_WarehouseId_FK = vm.WarehouseId.Value



            if (Create)
            {
                mi.Created_User = UserId;
                mi.Created_Date = DateTime.Now;
            }
            else
            {
                mi.Modified_User = UserId;
                mi.Modified_Date = DateTime.Now;
            }
        }
    }
}