using ITNS.ERP.Model;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Program
{
    public class ScheduleVM
    {
        public int Id { get; set; }
        public int HeadId { get; set; }
        public int SaleItemId { get; set; }
        public string Sale { get; set; }
        public string StringRequiredDate { get; set; }
        public string Planning { get; set; }
        public string Article { get; set; }
        public string Customer { get; set; }
        public decimal QtyPize { get; set; }
        public decimal Produced { get; set; }
        public bool? Suaje { get; set; }
        public bool? Drawing { get; set; }
        public bool? DailyEntry { get; set; }
        public string DWs { get; set; }
        public bool DWSupply { get; set; }
        public bool? Close { get; set; }
        
        //public List<FilesWithExtension> Lst_FilesWithExtension { get; set; }
        public ScheduleVM(PlanningMachine pm)
        {
            this.Id = pm.Id;
            this.HeadId = pm.Pln_PlanningHeadId_FK;
            //this.Index = pm.PlanningIndex;
            this.SaleItemId = pm.PlanningHead.SA_SaleItemId_FK;
            this.Sale = string.Format("{0}{1}-{2}"
                ,pm.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pm.PlanningHead.SaleItem.Sale.Folio
                ,pm.PlanningHead.SaleItem.Index
                );
            this.StringRequiredDate = pm.PlanningHead.SaleItem.RequiredDate.ToString("yyyy-MM-dd");
            this.Planning = string.Format("{0}{1}"
                ,pm.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                ,pm.PlanningHead.Folio
                );
            this.Article = string.Format("{0} | {1}", pm.PlanningHead.SaleItem.Article.Code, pm.PlanningHead.SaleItem.Article.Name);
            this.Customer = string.Format("{0} | {1}", pm.PlanningHead.SaleItem.Sale.Customer.Code, pm.PlanningHead.SaleItem.Sale.Customer.Name);
            this.QtyPize = pm.QtyPize;
            this.Suaje = pm.Suaje;
            this.Drawing = pm.Drawing;
            this.Close = pm.Close;

            if (pm.PlanningMachineRecord.Any())
            {
                this.Produced = pm.PlanningMachineRecord.Where(a => a.PlanningMachine.FinishedProduct == true).Sum(a => a.Quantity);
            }
            else
                this.Produced = 0;

            this.DWSupply = false;
            if (pm.PlanningHead.DocumentWarehouse != null)
            {
                foreach (var item in pm.PlanningHead.DocumentWarehouse)
                    this.DWs += string.Format("{0}{1}, ", item.Company.CompanyStartFolio.PrefixDocumentWarehouse, item.Folio);

                this.DWSupply = pm.PlanningHead.DocumentWarehouse.Any(a => a.Sys_DocumentWarehouseStatusId_FK == 2 || a.Sys_DocumentWarehouseStatusId_FK == 3);
            }

            //Si.Article.ProductionData.FirstOrDefault().Id
            //if (pm.PlanningHead.SaleItem.Article.ProductionData != null)
            //{
            //    var DataImages = pm.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataImages;
            //    if (DataImages != null)
            //    {
            //        List<FilesWithExtension> lst = new List<FilesWithExtension>();
            //        FilesWithExtension files;
            //        foreach (var img in DataImages)
            //        {
            //            files = new FilesWithExtension(img.NameFile);
            //            lst.Add(files);
            //        }
            //        this.Lst_FilesWithExtension = lst;

            //    }
            //}


        }

        public ScheduleVM() { }
    }
    //public class FilesWithExtension
    //{
    //    public string NameFile { get; set; }
    //    public string Extension { get; set; }
        

    //    public FilesWithExtension(string nameFile) 
    //    {
    //        this.NameFile = nameFile;
    //        //this.Extension = extension;

    //        FileInfo fi = new FileInfo(nameFile);
    //        this.Extension = fi.Extension;
            
    //    }
    //    public FilesWithExtension() { }
    //}
}