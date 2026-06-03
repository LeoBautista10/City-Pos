using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class AdminEntities
    {
        public static void UpdateUser(this User u, RegisterViewModel vm, int UpdateUserId, int UserId)
        {
            u.Name = vm.Name;
            u.LastName = vm.LastName;
            ///u.Locked = vm.Locked;
            u.Email = vm.Email;
            u.PhoneNumber = vm.Phone;
            u.CellPhone = vm.CellPhone;
            u.WHS_WarehouseId_FK = vm.WarehouseId.Value;
            u.CURP = vm.CURP;
            u.Cat_PlazaId_FK = vm.Cat_PlazaId_FK;
            u.Cat_ZoneId_FK = vm.Cat_ZoneId_FK;
            u.SalesClerkId = vm.SalesClerkId;
            u.LockedCellPhone = vm.LockedCellPhone;
            u.NoEmployee = vm.NoEmployee;
            u.UserBranch = vm.UserBranch;
            
            ICollection<UserRole> Roles = new List<UserRole>();
            if (vm.RoleIds != null)
            {
                foreach (var r in vm.RoleIds)
                {
                    Roles.Add(new UserRole()
                    {
                        Admin_RoleId_FK = r,
                        Admin_UserId_FK = UpdateUserId
                    });
                }
            }
            u.UserRole = Roles;

            ICollection<UserCompanyStructure> CompanyStructures = new List<UserCompanyStructure>();
            if (vm.CompanyIds != null)
            {
                foreach (var i in vm.CompanyIds)
                {
                    CompanyStructures.Add(new UserCompanyStructure()
                    {
                        Admin_UserId_FK = UpdateUserId,
                        Cat_CompanyStructureId_FK = i,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    });
                }
            }
            u.UserCompanyStructure = CompanyStructures;


            ICollection<UserInCharge> _UserInCharge = new List<UserInCharge>();
            if (vm.UserInCharge != null)
            {
                foreach (var i in vm.UserInCharge)
                {
                    _UserInCharge.Add(new UserInCharge()
                    {
                        UserParentId_FK = u.Id,
                        UserChildId_Fk = i,

                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    });
                }
            }
            u.UserInCharge_Parent = _UserInCharge;
            
            ICollection<UserGroup> userGroup = new List<UserGroup>();
            if (vm.GroupIds!=null)
            {
                foreach (var j in vm.GroupIds)
                {
                    userGroup.Add(new UserGroup()
                    { 
                        Admin_UserId_FK= UpdateUserId,
                        Tb_Cat_GroupId_FK=j,
                        Created_User = UserId,
                        Created_Date = DateTime.Now
                    });
                }
            }
            u.UserGroup = userGroup;
            u.Modified_User = UserId;
            u.Modified_Date = DateTime.Now;
        }

        public static void UpdateRoles(this Roles r, RolesVM vm)
        {
            
            if (!r.System)
            {
                r.Name = vm.Name;
                
                if (vm.System)
                    r.CompanyId_FK = null;
                else
                    r.CompanyId_FK = vm.CompanyId;
                r.System = vm.System;
            }
            r.Observation = vm.Observation;

        }

        public static void AddRoleMenu(this RoleMenu r, int RoleId, int MenuId, int UserId)
        {
            r.Admin_RoleId_FK = RoleId;
            r.Admin_MenuId_FK = MenuId;

            r.Write = false;
            r.Edit = false;
            r.Detail = false;

            r.Created_User = UserId;
            r.Created_Date = DateTime.Now;

        }

        public static void ConfigRoleMenu(this RoleMenu r, RoleMenuVM vm)
        {
            r.Write = vm.Write;
            r.Edit = vm.Edit;
            r.Detail = vm.Detail;
        }

        public static void UpdateParameter(this Parameter p, ParameterVM vm, int UserId, bool Create)
        {
            p.Value = vm.Value;

            if (Create)
            {
                p.Encrypt = vm.Encrypt;
                p.Category = vm.Category;
                p.Name = vm.Name;
                p.Description = vm.Description;
                p.Created_User = UserId;
                p.Created_Date = DateTime.Now;
            }
            else
            {
                p.Description = vm.Description;
                p.Modified_User = UserId;
                p.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateNotificationTemplate(this NotificationTemplate nt, NotificationTemplateVM ntVM, int UserID, bool Create)
        {
            nt.Body = ntVM.Body;
            nt.Description = ntVM.Description;
            nt.Subject = ntVM.Subject;
            nt.SpanishLegend = ntVM.SpanishLegend;
            nt.EnglishLegend = ntVM.EnglishLegend;

            if (Create)
            {
                nt.TemplateName = ntVM.Template;
                nt.Created_User = UserID;
                nt.Created_Date = DateTime.Now;
            }
            else
            {
                nt.Modified_User = UserID;
                nt.Modified_Date = DateTime.Now;
            }
        }

        public static void UpdateVideoTutorials(this VideoTutorials vt, VideoTutorialsVM vm, int UserId, bool Create)
        {
            vt.Code = vm.Code;
            vt.Name = vm.Name;
            vt.Description = vm.Description;
            vt.Active = vm.Active;
            //vt.NameFile = vm.NameFile;
            vt.Order = vm.Order;

            if (Create)
            {
                vt.ParentId = vm.ParentId;
                vt.Created_Date = DateTime.Now;
                vt.Created_User = UserId;
            }
            else
            {
                vt.Modified_User = UserId;
                vt.Modified_Date = DateTime.Now;
            }
        }
    }
}