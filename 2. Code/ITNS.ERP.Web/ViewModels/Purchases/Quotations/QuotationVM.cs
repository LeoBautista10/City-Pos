using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Purchases.Quotations
{
    public class QuotationVM
    {
        public int Id { get; set; }
        public string Created_User { get; set; }
        public DateTime Created_Date { get; set; }
        public int Folio { get; set; }
        public string Name { get; set; }
        public int StatusId { get; set; }
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string Observations { get; set; }
        public IEnumerable<int> RequisitionIds { get; set; }
        public IEnumerable<int> RequisitionItemIds { get; set; }
        public IEnumerable<int> ProvidersIds { get; set; }

        public string FoliosRequisitions { get; set; }
        public string DetailRequisition { get; set; }
        public string DetailProvieder { get; set; }
        public IEnumerable<FilesVM> File { get; set; }
        public IEnumerable<RequisitionItemVM> RequisitionItem { get; set; }

        public QuotationVM(Quotation q)
        {
            
            this.Id = q.Id;
            this.Folio = q.Folio;
            this.Name = q.Name;
            this.StatusId = q.Sys_PurchaseStatusId_FK;
            this.GroupId = q.Cat_GroupId_FK;
            this.Group = string.Format("{0} | {1}", q.Group.Code, q.Group.Name);
            this.CurrencyId = q.Cat_GroupId_FK;
            this.Currency = string.Format("{0} | {1}", q.Group.Code, q.Group.Name);
            this.ExpirationDate = q.ExpirationDate;
            this.Observations = q.Observations;
            this.Created_User = q.User.FullName;
            this.Created_Date = q.Created_Date;

            var Requesition = q.RequisitionItem.GroupBy(a => new
            {
                a.Requisition.Folio
                ,a.Requisition.Department.Code
                ,a.Requisition.Department.Name
            });

            foreach (var item in Requesition)
            {
                this.DetailRequisition += string.Format("({0} - {1} | {2}), ", item.Key.Folio, item.Key.Code, item.Key.Name);
                this.FoliosRequisitions += string.Format("{0}, ", item.Key.Folio);
            }
                

            foreach (var item in q.QuotationProvider)
                this.DetailProvieder += string.Format("({0} | {1}), ", item.Provider.Code, item.Provider.Name);

            ICollection<FilesVM> File = new List<FilesVM>();
            foreach (var item in q.QuotationFile)
                File.Add(new FilesVM(item));
            this.File = File;

            ICollection<RequisitionItemVM> RequisitionItem = new List<RequisitionItemVM>();
            if (q.RequisitionItem != null)
                foreach (var item in q.RequisitionItem)
                    RequisitionItem.Add(new RequisitionItemVM(item));
            this.RequisitionItem = RequisitionItem;
        }

        public QuotationVM() { }
    }
}