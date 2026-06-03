using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Credito
{
    public class dtoCreTemplateCredito
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
        public int? Created_User { get; set; }
        public DateTime? Created_Date { get; set; }
        public int? Modified_User { get; set; }
        public DateTime? Modified_Date { get; set; }

        public int? Enganche { get; set; }
        public int? Interes { get; set; }

        public int CompanyId_FK { get; set; }
        public Company Company { get; set; }

        public List<dtoCreTemplatePlazos> Plazos { get; set; }

        public dtoCreTemplateCredito()
        {
            this.Plazos = new List<dtoCreTemplatePlazos>();
        }

        public dtoCreTemplateCredito(CreTemplateCredito m)
        {
            this.Id = m.Id;
            this.Code = m.Code;
            this.Name = m.Name;
            this.Active = m.Active;
            this.Created_Date = m.Created_Date;
            this.Created_User = m.Created_User;
            this.Modified_Date = m.Modified_Date;
            this.Modified_User = m.Modified_User;
            this.Enganche = m.Enganche;
            this.Interes = m.Interes;
            this.CompanyId_FK = m.CompanyId_FK;
            this.Company = m.Company;
            this.Plazos = new List<dtoCreTemplatePlazos>();
        }


    }
}
