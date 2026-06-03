using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Production.Planning
{
    public class PlanningMaterialVM
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public string ArticleCodeName { get; set; }
        public decimal MonthlyAmount { get; set; }
        public decimal QtyPize { get; set; }

        public PlanningMaterialVM()
        { }

        public PlanningMaterialVM(ProductionDataArticle PD)
        {
            this.Id = PD.Id;
            this.ArticleId = PD.Car_ArticleId_FK;
            this.ArticleCodeName = string.Format("{0}|{1}", PD.Article.Code, PD.Article.Name.Replace(@"""", @"\""").Replace("'", "\'"));
            this.MonthlyAmount = PD.Quantity;

        }

        public PlanningMaterialVM(PlanningMaterial m)
        {
            this.Id = m.Id;
            this.ArticleId = m.Cat_ArticleId_FK;
            this.ArticleCodeName = string.Format("{0}|{1}", m.Article.Code, m.Article.Name.Replace(@"""", @"\""").Replace("'", "\'"));
            this.QtyPize = m.QtyPize; 
        }
    }
}