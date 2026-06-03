using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TravExp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.TravExp
{
    public class Trav_CardVM
    {
        public Trav_CardVM() { }
        public int? Id { get; set; }
        public string NoAccount { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; }

        public string Departament { get; set; }
        public int Cat_DepartamentId_FK { get; set; }

        public string User { get; set; }
        public int Admin_UserId_FK { get; set; }
        public string Manager { get; set; }
        public int Admin_ManagerUserId_FK { get; set; }

        public string Account { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public int? Cat_AccountDDId_FK { get; set; }
        public string AccountDD { get; set; }
        public int? Cat_AccountNDId_FK { get; set; }
        public string AccountND { get; set; }


        public int Cat_CompanyId_FK { get; set; }
        public ITNS.ERP.Model.System.enums.TravelExP.TypeDep TypeDep { get; set; }
        public int TypeDepC { get; set; }
        public string TypeDepName { get; set; }
        public bool Active { get; set; }

        public Trav_CardVM(Trav_Card tp)
        {
            this.Id = tp.Id;
            this.NoAccount = tp.NoAccount;
            this.Name = tp.Name;
            this.Comments = tp.Comments;

            this.Cat_DepartamentId_FK = tp.Cat_DepartamentId_FK;
            this.Departament = tp.Department.Name;

            this.Account = tp.Account?.FullAccount;
            this.Cat_AccountId_FK = tp.Cat_AccountId_FK;


            this.AccountDD = tp.AccountDD?.FullAccount;
            this.Cat_AccountDDId_FK = tp.Cat_AccountDDId_FK;


            this.AccountND = tp.AccountND?.FullAccount;
            this.Cat_AccountNDId_FK = tp.Cat_AccountNDId_FK;

            this.Cat_CompanyId_FK = tp.Cat_CompanyId_FK;

            this.TypeDepName = tp.TypeDep.GetDisplayName();
            this.TypeDep = tp.TypeDep;
            this.TypeDepC = (int)tp.TypeDep;

            this.User = tp.User.FullName;
            this.Admin_UserId_FK = tp.Admin_UserId_FK;

            this.Manager = tp.Manager.FullName;
            this.Admin_ManagerUserId_FK = tp.Admin_ManagerUserId_FK;
            this.Active = tp.Active;
        }
    }
}