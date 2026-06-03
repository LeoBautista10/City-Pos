using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Production.ProductionData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Production.ProductionData
{
    public class ProductionDataVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public int? RQId { get; set; }
        public string RQ { get; set; }
        public int? SAId { get; set; }
        public string SA { get; set; }
        public int? ANPId { get; set; }
        public string ANP { get; set; }
        public string Project { get; set; }
        public int? ArticleId { get; set; }
        public string SArticle { get; set; }
        public int? MonthlyAmount { get; set; }
        public int? StandardPack { get; set; }
        public int? CustomerId { get; set; }
        public string Customer { get; set; }
        public string CustomerPartNumber { get; set; }
        public string Seller { get; set; }
        public DateTime Created_Date { get; set; }
        public DateTime? Modified_Date { get; set; }
        public string User_Created { get; set; }
        public int User_Created_Id { get; set; }
        public string User_Modified { get; set; }
        public int? User_Modified_Id { get; set; }
        public List<ProductionDataMachineVM> Machine { get; set; }
        public List<ProductionDataArticleVM> Article { get; set; }
        public List<ProductionDataHistoryVM> History { get; set; }
        public string ArticleCode { get; set; }
        public decimal? UnitCost { get; set; }
        public List<ProductionDataImagesVM> Lst_ProductionDataImage { get; set; }
        public string PathFiles { get; set; }


        public ProductionDataVM(Model.ProductionData pd)
        {
            this.Id = pd.Id;
            this.Folio = pd.Folio;
            this.RQId = pd.RequestQuotationd_FK;
            this.RQ = "N/A";
            //this.RQ = pd.RequestQuotation == null ? "N/A" : pd.RequestQuotation.Folio.ToString();
            this.SAId = pd.SampleApplicationId_FK;
            this.SA = "N/A";
            //this.SA = pd.SampleApplicationId_FK == null ? "N/A" : pd.SampleApplication.Folio.ToString();
            this.ANPId = pd.ANPId_FK;
            this.ANP = "N/A";
            //this.ANP = pd.ANPId_FK == null ? "N/A" : pd.ANP.Folio.ToString();
            this.Project = pd.Project;
            this.ArticleId = pd.Cat_ArticleId_FK;
            this.SArticle = string.Format("{0} | {1} | {2}", pd.Article.Code, pd.Article.Name, pd.Article.UnitOfMeasure.Code);
            this.MonthlyAmount = pd.MonthlyAmount;
            this.StandardPack = pd.StandardPack;
            this.CustomerId = pd.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} - {1}", pd.Customer.Code, pd.Customer.Name);
            this.CustomerPartNumber = pd.PartCustomer;
            this.Seller = pd.Seller;
            this.Created_Date = pd.Created_Date;
            this.User_Created = pd.User_Created.FullName;
            this.User_Created_Id = pd.User_Created.Id;

            if (pd.Modified_User != null)
            {
                this.Modified_Date = pd.Modified_Date;
                this.User_Modified = pd.User_Modified.FullName;
                this.User_Modified_Id = pd.User_Modified.Id;
            }

            List<ProductionDataMachineVM> Machine = new List<ProductionDataMachineVM>();
            if (pd.ProductionDataMachine != null)
                foreach (var item in pd.ProductionDataMachine)
                    Machine.Add(new ProductionDataMachineVM(item));
            this.Machine = Machine;

            List<ProductionDataArticleVM> Article = new List<ProductionDataArticleVM>();
            if (pd.ProductionDataArticle != null)
                foreach (var item in pd.ProductionDataArticle)
                    Article.Add(new ProductionDataArticleVM(item));
            this.Article = Article;

            List<ProductionDataHistoryVM> History = new List<ProductionDataHistoryVM>();
            if (pd.ProductionData_History != null)
                foreach (var item in pd.ProductionData_History)
                    History.Add(new ProductionDataHistoryVM(item));
            this.History = History;

            if(this.Machine!=null && Article != null)
            {
                decimal ManHoursCost = this.Machine.Sum(a => a.ManHourCost_Total.Value);
                decimal MachineHourCost = this.Machine.Sum(a => a.MachineHourCost_Total.Value);
                decimal ArticleTotal = this.Article.Sum(a => a.Total_Cost.Value);
                this.UnitCost = decimal.Round(((ManHoursCost + ManHoursCost + ArticleTotal) / this.MonthlyAmount.Value), 4);
                    
            }



            if (pd.ProductionDataImages != null)
            {
                List<ProductionDataImagesVM> ProductionImages = new List<ProductionDataImagesVM>();
                foreach (ProductionDataImages itemImage in pd.ProductionDataImages)
                    ProductionImages.Add(new ProductionDataImagesVM(itemImage));
                this.Lst_ProductionDataImage = ProductionImages;
            }

            
        }

        public ProductionDataVM(ProductionData_History pdh)
        {
            this.Id = pdh.Id;
            this.Folio = pdh.ProductionData.Folio;
            this.RQId = pdh.ProductionData.RequestQuotationd_FK;
            this.RQ = "N/A";
            //this.RQ = pdh.RequestQuotation == null ? "N/A" : pdh.RequestQuotation.Folio.ToString();
            this.SAId = pdh.ProductionData.SampleApplicationId_FK;
            this.SA = "N/A";
            //this.SA = pdh.SampleApplicationId_FK == null ? "N/A" : pdh.SampleApplication.Folio.ToString();
            this.ANPId = pdh.ProductionData.ANPId_FK;
            this.ANP = "N/A";
            //this.ANP = pdh.ANPId_FK == null ? "N/A" : pdh.ANP.Folio.ToString();
            this.Project = pdh.Project;
            this.ArticleId = pdh.ProductionData.Cat_ArticleId_FK;
            this.SArticle = string.Format("{0} | {1} | {2}", pdh.ProductionData.Article.Code, pdh.ProductionData.Article.Name, pdh.ProductionData.Article.UnitOfMeasure.Code);
            this.MonthlyAmount = pdh.MonthlyAmount;
            this.CustomerId = pdh.ProductionData.Cat_CustomerId_FK;
            this.Customer = string.Format("{0} - {1}", pdh.ProductionData.Customer.Code, pdh.ProductionData.Customer.Name);
            this.CustomerPartNumber = pdh.ProductionData.PartCustomer;
            this.Seller = pdh.Seller;
            this.Created_Date = pdh.Created_Date;
            this.User_Created = pdh.User_Created.FullName;

            if (pdh.Modified_User != null)
            {
                this.Modified_Date = pdh.Modified_Date;
                this.User_Modified = pdh.User_Modified.FullName;
            }

            List<ProductionDataMachineVM> Machine = new List<ProductionDataMachineVM>();
            if (pdh.ProductionData_HistoryMachine != null)
                foreach (var item in pdh.ProductionData_HistoryMachine)
                    Machine.Add(new ProductionDataMachineVM(item));
            this.Machine = Machine;

            List<ProductionDataArticleVM> Article = new List<ProductionDataArticleVM>();
            if (pdh.ProductionData_HistoryArticle != null)
                foreach (var item in pdh.ProductionData_HistoryArticle)
                    Article.Add(new ProductionDataArticleVM(item));
            this.Article = Article;
        }

        public ProductionDataVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ProductionDataVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetUtilities()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Project)] = Resource.Project,
                [MemberInfoGetting.GetMemberName(() => this.ArticleId)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.MonthlyAmount)] = Resource.MonthlyAmount,
                [MemberInfoGetting.GetMemberName(() => this.StandardPack)] = Resource.StandardPack,
                [MemberInfoGetting.GetMemberName(() => this.CustomerId)] = Resource.Customer,
                [MemberInfoGetting.GetMemberName(() => this.CustomerPartNumber)] = Resource.PartCustomer,
                [MemberInfoGetting.GetMemberName(() => this.Seller)] = Resource.Seller,
                [MemberInfoGetting.GetMemberName(() => this.Machine)] = Resource.Machine,
                [MemberInfoGetting.GetMemberName(() => this.Article)] = Resource.Article
            };

            return Dic;
        }
    }
}