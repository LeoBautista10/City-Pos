using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.TravExp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TravExp
{
    public static class TravExpensesMap
    {
        public static void UpdateTrav_TypeExpense(this Trav_TypeExpense mi, Trav_TypeExpenseVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.Code = vm.Code;
            mi.Name = vm.Name;
            mi.TypeDep = (Model.System.enums.TravelExP.TypeDep)vm.TypeDepC;
            mi.RulesNational = vm.RulesNational;
            mi.RulesForeign = vm.RulesForeign;
            mi.Comments = vm.Comments;
            mi.Cat_AccountId_FK = vm.Cat_AccountId_FK;
            mi.Cat_AccountNDId_FK = vm.Cat_AccountNDId_FK;
            mi.Cat_CompanyId_FK = CompanyId;
            mi.Active = vm.Active;
            mi.Days = vm.Days;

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
        public static void UpdateTrav_Card(this Trav_Card mi, Trav_CardVM vm, int UserId, int CompanyId, bool Create)
        {

            mi.NoAccount = vm.NoAccount;
            mi.Name = vm.Name;
            mi.TypeDep = (Model.System.enums.TravelExP.TypeDep)vm.TypeDepC;
            mi.Cat_DepartamentId_FK = vm.Cat_DepartamentId_FK;
            mi.Admin_UserId_FK = vm.Admin_UserId_FK;
            mi.Admin_ManagerUserId_FK = vm.Admin_ManagerUserId_FK;
            mi.Comments = vm.Comments;
            mi.Cat_AccountId_FK = vm.Cat_AccountId_FK;
            mi.Cat_AccountDDId_FK = vm.Cat_AccountDDId_FK;
            mi.Cat_AccountNDId_FK = vm.Cat_AccountNDId_FK;
            mi.Cat_CompanyId_FK = CompanyId;
            mi.Active = vm.Active;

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

    public static class TravExpensesExtensions
    {
        public static bool CodeExists(this IEntityBaseRepository<Trav_TypeExpense> _Trav_TypeExpenseRepository, string Code, int? CurrencyId)
        {
            bool _codeExists = false;

            _codeExists = _Trav_TypeExpenseRepository.GetAll()
                .Any(a => a.Code == Code && (CurrencyId == null || a.Id != CurrencyId) );

            return _codeExists;
        }
        public static bool CodeExists(this IEntityBaseRepository<Trav_Card> _Trav_CardRepository, string NoAccount, int? CurrencyId)
        {
            bool _codeExists = false;

            _codeExists = _Trav_CardRepository.GetAll()
                .Any(a => a.NoAccount == NoAccount && (CurrencyId == null || a.Id != CurrencyId));

            return _codeExists;
        }
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType()
                              .GetMember(value.ToString())
                              .FirstOrDefault();

            if (member != null)
            {
                var display = member.GetCustomAttribute<DisplayAttribute>();
                if (display != null)
                    return display.GetName(); 
            }

            return value.ToString();
        }
    }
}