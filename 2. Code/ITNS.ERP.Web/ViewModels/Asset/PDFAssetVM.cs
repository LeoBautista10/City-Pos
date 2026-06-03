using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Asset
{
    public class PDFAssetVM
    {

        //public string NameManager { get; set; }
        //public CompanyVM Company { get; set; }
        //public List<AssetVM> Items { get; set; }
        //public PDFAssetVM()
        //{

        //}
        //public PDFAssetVM(Model.AssetsManagers a)
        //{
        //    this.NameManager = a.Name;

        //    this.Company = new CompanyVM(a.Company);

        //    if (a.Assets != null)
        //    {
        //        List<AssetVM> List = new List<AssetVM>();
        //        foreach (var item in a.Assets)
        //        {
        //            List.Add(new AssetVM(item));
        //        }
        //        this.Items = List;
        //    }

        //}




        public CompanyVM Company { get; set; }
        public string NameCompany { get; set; }
        public string AssetManager { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Serie { get; set; }
        public int Id { get; set; }
        public string Location { get; set; }
        public string Comment { get; set; }


        public PDFAssetVM() { }


        public PDFAssetVM(Model.Assets a)
        {
            //this.Company = n
            this.Company=new  CompanyVM(a.Company);
            this.NameCompany = a.Company.LegalName;
            this.AssetManager = a.UserManager.Name;
            this.Name = a.Name;
            this.Label = a.LabelNumber;
            this.Serie = a.SerieNumber;
            this.Id = a.Id;
            this.Location = a.Location.Name;
            this.Comment = a.Comment;

        }


    }
}