using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TravExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.TravExp
{
    public class Trav_TypeExpenseVM
    {
        public Trav_TypeExpenseVM() { }
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.TypeDep TypeDep { get; set; }
        public int TypeDepC { get; set; }
        public string TypeDepName { get; set; }
        public decimal RulesNational { get; set; }
        public decimal RulesForeign { get; set; }
        public string Comments { get; set; }


        public string Account { get; set; } 
        public int Cat_AccountId_FK { get; set; }
        public int? Cat_AccountNDId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public bool Active { get; set; }
        public bool Days { get; set; }

        public Trav_TypeExpenseVM(Trav_TypeExpense tp) 
        {
            this.Id = tp.Id;
            this.Code = tp.Code;
            this.Name = tp.Name;
            this.TypeDep = tp.TypeDep;
            this.TypeDepC = (int)tp.TypeDep;
            this.RulesNational = tp.RulesNational;
            this.RulesForeign = tp.RulesForeign;
            this.Comments = tp.Comments;
            this.Cat_AccountId_FK = tp.Cat_AccountId_FK;
            this.Cat_AccountNDId_FK = tp.Cat_AccountNDId_FK;
            this.Cat_CompanyId_FK = tp.Cat_CompanyId_FK;
            this.TypeDepName = tp.TypeDep.GetDisplayName();

            this.Account = tp.Account?.FullAccount;
            this.Active = tp.Active;
            this.Days = tp.Days;
        }   
    }
}