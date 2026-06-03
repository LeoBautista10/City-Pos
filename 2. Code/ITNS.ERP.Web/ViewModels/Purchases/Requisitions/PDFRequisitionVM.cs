using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Purchases.Requisitions;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Requisitions
{
    public class PDFRequisitionVM
    {
        public string  PrefixFolio { get; set; }
        public string Usuario { get; set; }
        public DateTime Created_Date { get; set; }
        public string Localization_Requisition { get; set; }
        public string Department_Requisition { get; set; }
        public string Group { get; set; }
        public DateTime Required_Date { get; set; }
        public string Reference_Purchase { get; set; }
        public string Observations { get; set; }
        public List<PDFRequisitionItemVM> Items { get; set; }
        public int StatusId { get; set; }

        public CompanyVM _Company { get; set; }

        public PDFRequisitionVM(Model.Requisition r, string PrefixRequisition)
        {
            this.PrefixFolio = string.Format("{1}{0}", r.Folio, PrefixRequisition);
            this.Usuario = r.User_Created_User.FullName;
            this.Created_Date = r.Created_Date;
            this.StatusId = r.Sys_PurchaseStatusId_FK;
            this.Localization_Requisition = string.Format("{0} | {1}", r.Location.Code, r.Location.Name);
            this.Department_Requisition = string.Format("{0} | {1}", r.Department.Code, r.Department.Name);
            this.Group = string.Format("{0} | {1}", r.Group.Code,r.Group.Name);
            this.Required_Date = r.RequiredDate;
            //this.Reference_Purchase = r.OrderReference==true?Resource.Yes:Resource.No;
            if (r.OrderReference)
            {
                if (r.SA_SaleId_FK != null)
                {
                    this.Reference_Purchase = string.Format("{0}{1}"
                        , r.Sale.Company.CompanyStartFolio.PrefixSale
                        , r.Sale.Folio
                        );
                }

            }
            this.Reference_Purchase = this.Reference_Purchase == "" || this.Reference_Purchase == null? "N/A" : this.Reference_Purchase;

            this.Observations = r.Observations;
            this._Company = new CompanyVM(r.Company);

            List<PDFRequisitionItemVM> Item = new List<PDFRequisitionItemVM>();
            
                foreach (var item in r.RequisitionItem)
                    Item.Add(new PDFRequisitionItemVM(item));

            this.Items = Item;
        }

        public PDFRequisitionVM() { }
    }
}