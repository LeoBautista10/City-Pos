using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static ITNS.ERP.Web.Helpers.Utilities;
//using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Admin
{
    public class RegisterViewModel : IValidatableObject
    {
        public int? Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string CellPhone { get; set; }
        public bool Locked { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public int? WarehouseId { get; set; }
        public IEnumerable<int> CompanyIds { get; set; }
        public string Companies { get; set; }
        public IEnumerable<int> RoleIds { get; set; }
        public string Roles { get; set; }
        public string FullName { get; set; }
        public string Warehouse { get; set; }
        public IEnumerable<int> UserInCharge { get; set; }
        public int? UserTypeId { get; set; }
        public bool IsSystemUser { get; set; }
        public IEnumerable<int> GroupIds { get; set; }
        public string Groups { get; set; }
        public int? Cat_PlazaId_FK { get; set; }
        public string Plaza { get; set; }
        public int? Cat_ZoneId_FK { get; set; }
        public string ZOne { get; set; }
        public string CURP { get; set; }
        public string JsonFinancial { get; set; }
        public int FinancialId { get; set; }
        public string FinancialCrencial { get; set; }

        public DateTime Created_Date { get; set; }
        public DateTime? Modified_Date { get; set; }

        public bool FromClone { get; set; } = false;
        //public bool TwoFactorEnabled { get; set; }
        public int? Cre_ConvenioId { get; set; }
        public int? Cre_SocioId { get; set; }
        public bool Credit { get; set; }
        public string SalesClerkId { get; set; }
        public bool LockedCellPhone { get; set; }
        public string NoEmployee { get; set; }
        public bool UserBranch { get; set; }
        public RegisterViewModel(User u)
        {
            this.NoEmployee = u.NoEmployee;
            this.LockedCellPhone = u.LockedCellPhone;
            this.Id = u.Id;
            this.Name = u.Name;
            this.UserName = u.UserName;
            this.LastName = u.LastName;
            this.Locked = u.Locked;
            //this.TwoFactorEnabled = u.TwoFactorEnabled;
            this.Email = u.Email;
            this.CellPhone = u.CellPhone;
            this.Phone = u.PhoneNumber;
            this.FullName = u.FullName;
            this.WarehouseId = u.WHS_WarehouseId_FK;
            this.CURP = u.CURP;
            this.Cat_PlazaId_FK = u.Cat_PlazaId_FK;
            this.Cat_ZoneId_FK = u.Cat_ZoneId_FK; 

            ICollection<int> RoleIds = new List<int>();
            if (u.UserRole != null)
                foreach (var item in u.UserRole)
                    RoleIds.Add(item.Admin_RoleId_FK);
                    
            this.RoleIds = RoleIds;

            ICollection<int> CompanyIds = new List<int>();
            if (u.UserCompanyStructure != null)
            {
                foreach (var item in u.UserCompanyStructure)
                    CompanyIds.Add(item.Cat_CompanyStructureId_FK);

                var Companies = u.UserCompanyStructure.Select(a => a.CompanyStructure.Company.Name).Distinct();
                this.Companies = string.Join(",", Companies);
                //foreach (var item in Companies)
                //    this.Companies += item + ", ";
            }
                   
            this.CompanyIds = CompanyIds;

            ICollection<int> UserInChargeIds = new List<int>();
            if (u.UserInCharge_Parent!=null)
            {
                foreach (var item in u.UserInCharge_Parent)
                    UserInChargeIds.Add(item.UserChildId_Fk);

            }
            this.UserInCharge = UserInChargeIds;

            ICollection<int> GroupsIds = new List<int>();
            if (u.UserGroup != null)
            {
                foreach (var item in u.UserGroup)
                {
                    GroupsIds.Add(item.Tb_Cat_GroupId_FK);
                }
            }
            this.GroupIds = GroupsIds;
            this.IsSystemUser = (u.Admin_User_TypeId_FK == 4);
            this.UserTypeId = u.Admin_User_TypeId_FK;

            this.Warehouse =  u.Warehouse?.Name;
            this.Cre_ConvenioId = u.Warehouse?.Cat_Cre_ConvenioId_FK;
            this.Cre_SocioId = u.Warehouse?.Cre_SocioId_FK;
            this.SalesClerkId = u.SalesClerkId;
            this.UserBranch = u.UserBranch;
        }


        public RegisterViewModel(User u, bool Index)
        {
            this.Id = u.Id;
            this.Name = u.Name;
            this.UserName = u.UserName;
            this.LastName = u.LastName;
            this.Locked = u.Locked;
            this.Email = u.Email;
            this.CellPhone = u.CellPhone;
            this.Phone = u.PhoneNumber;
            this.FullName = u.FullName;
            this.WarehouseId = u.WHS_WarehouseId_FK;
            this.CURP = u.CURP;

           var userCias=  u.UserCompanyStructure.Select(a => a.CompanyStructure.Company.Name).ToList().Distinct();

            this.Companies = string.Join(",", userCias);


            //ICollection<int> CompanyIds = new List<int>();
            //if (u.UserCompanyStructure != null)
            //{
            //    foreach (var item in u.UserCompanyStructure)
            //        CompanyIds.Add(item.Cat_CompanyStructureId_FK);

            //    var Companies = u.UserCompanyStructure.GroupBy(a => a.CompanyStructure.Company.Name).Select(a => a.Key);
            //    foreach (var item in Companies)
            //        this.Companies += item + ", ";
            //}

            //this.CompanyIds = CompanyIds;

            //ICollection<int> UserInChargeIds = new List<int>();
            //if (u.UserInCharge_Parent != null)
            //{
            //    foreach (var item in u.UserInCharge_Parent)
            //        UserInChargeIds.Add(item.UserChildId_Fk);

            //}
            //this.UserInCharge = UserInChargeIds;

            //ICollection<int> GroupsIds = new List<int>();
            //if (u.UserGroup != null)
            //{
            //    foreach (var item in u.UserGroup)
            //    {
            //        GroupsIds.Add(item.Tb_Cat_GroupId_FK);
            //    }
            //}
            //this.GroupIds = GroupsIds;
            this.IsSystemUser = (u.Admin_User_TypeId_FK == 4);
            this.UserTypeId = u.Admin_User_TypeId_FK;

            this.Warehouse = u.WHS_WarehouseId_FK != null ? u.Warehouse.Name : "";
            this.UserBranch = u.UserBranch;

            
            this.Created_Date = u.Created_Date;
            this.Modified_Date = u.Modified_Date;
        }
        public RegisterViewModel() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new RegisterViewModelValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }



         public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.UserName)] = Resource.UserName,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.Email)] = Resource.Email,
                [MemberInfoGetting.GetMemberName(() => this.LastName)] = Resource.LastName,
                [MemberInfoGetting.GetMemberName(() => this.Phone)] = Resource.Phone,
                [MemberInfoGetting.GetMemberName(() => this.CellPhone)] = Resource.CellPhone,
                [MemberInfoGetting.GetMemberName(() => this.CURP)] = Resource.CURP,
                [MemberInfoGetting.GetMemberName(() => this.UserTypeId)] = Resource.User,

                [MemberInfoGetting.GetMemberName(() => this.Cat_PlazaId_FK)] = Resource.Plaza,
                [MemberInfoGetting.GetMemberName(() => this.Plaza)] = Resource.Plaza,
                [MemberInfoGetting.GetMemberName(() => this.Cat_ZoneId_FK)] = Resource.Zone,
                [MemberInfoGetting.GetMemberName(() => this.ZOne)] = Resource.Zone,
                [MemberInfoGetting.GetMemberName(() => this.WarehouseId)] = Resource.Warehouse,
                [MemberInfoGetting.GetMemberName(() => this.CompanyIds)] = Resource.Company,
                [MemberInfoGetting.GetMemberName(() => this.RoleIds)] = Resource.Role,


            };

            return Dic;
        }



    }

 

    public class LoginViewModel : IValidatableObject
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool KeepMeSignedIn { get; set; }
        public string navigator_userAgent { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new LoginViewModelValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }

    public class TwoFactor : IValidatableObject
    {

        public string ReturnUrl { get; set; }
        public string TwoFactorCode { get; set; }
        public bool RememberBrowser { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new TwoFactorValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }


    public class ChangePasswordViewModel : IValidatableObject
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ChangePasswordViewModelValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}