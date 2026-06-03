using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Production.Program;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Production.Record
{
    public class DailyEntryVM : ScheduleVM
    {
        public int Day { get; set; }
        public int? Amount { get; set; }
        public int? Defective { get; set; }
        public decimal? Hours { get; set; }
        public string Observations { get; set; }

        public List<FilesWithExtension> Lst_FilesWithExtension { get; set; }


        public DailyEntryVM(PlanningMachineRecord pmr)
        {
            this.Id = pmr.PlanningMachine.Id;
            this.HeadId = pmr.PlanningMachine.Pln_PlanningHeadId_FK;
            this.Planning = string.Format("{0}{1}"
                ,pmr.PlanningMachine.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                ,pmr.PlanningMachine.PlanningHead.Folio
                );
            this.SaleItemId = pmr.PlanningMachine.PlanningHead.SA_SaleItemId_FK;
            this.Sale = string.Format("{0}{1}-{2}"
                ,pmr.PlanningMachine.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pmr.PlanningMachine.PlanningHead.SaleItem.Sale.Folio
                ,pmr.PlanningMachine.PlanningHead.SaleItem.Index
                );
            this.StringRequiredDate = pmr.PlanningMachine.PlanningHead.SaleItem.RequiredDate.ToString("yyyy-MM-dd");
            this.Customer = string.Format("{0} | {1}"
                ,pmr.PlanningMachine.PlanningHead.SaleItem.Sale.Customer.Code
                ,pmr.PlanningMachine.PlanningHead.SaleItem.Sale.Customer.Name
                );
            this.Article = string.Format("{0} | {1}"
                ,pmr.PlanningMachine.PlanningHead.SaleItem.Article.Code
                ,pmr.PlanningMachine.PlanningHead.SaleItem.Article.Name
                );
            this.QtyPize = pmr.PlanningMachine.QtyPize;
            this.Suaje = pmr.PlanningMachine.Suaje;
            this.Drawing = pmr.PlanningMachine.Drawing;
            this.Day = pmr.Day;
            this.Amount = pmr.Quantity;
            this.Defective = pmr.Defective;
            this.Hours = pmr.Hours;
            this.Observations = pmr.Observations;


            if (pmr.PlanningMachine.PlanningHead.SaleItem.Article.ProductionData != null)
            {
                var DataImages = pmr.PlanningMachine.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataImages;
                if (DataImages != null)
                {
                    List<FilesWithExtension> lst = new List<FilesWithExtension>();

                    foreach (var img in DataImages)    
                        lst.Add(new FilesWithExtension(img.NameFile, img.ProductionDataId_FK,img.Active));
                    
                    this.Lst_FilesWithExtension = lst;

                }
            }
        }

        public DailyEntryVM(PlanningMachine pm)
        {
            this.Id = pm.Id;
            this.HeadId = pm.Pln_PlanningHeadId_FK;
            this.Planning = string.Format("{0}{1}"
                ,pm.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                ,pm.PlanningHead.Folio
                );
            this.SaleItemId = pm.PlanningHead.SA_SaleItemId_FK;
            this.Sale = string.Format("{0}{1}-{2}"
                ,pm.PlanningHead.SaleItem.Sale.Company.CompanyStartFolio.PrefixSale
                ,pm.PlanningHead.SaleItem.Sale.Folio
                ,pm.PlanningHead.SaleItem.Index
                );
            this.StringRequiredDate = pm.PlanningHead.SaleItem.RequiredDate.ToString("yyyy-MM-dd");
            this.Customer = string.Format("{0} | {1}"
                ,pm.PlanningHead.SaleItem.Sale.Customer.Code
                ,pm.PlanningHead.SaleItem.Sale.Customer.Name
                );
            this.Article = string.Format("{0} | {1}"
                ,pm.PlanningHead.SaleItem.Article.Code
                ,pm.PlanningHead.SaleItem.Article.Name
                );
            this.QtyPize = pm.QtyPize;
            this.Suaje = pm.Suaje;
            this.Drawing = pm.Drawing;

            if (pm.PlanningHead.SaleItem.Article.ProductionData != null)
            {
                var DataImages = pm.PlanningHead.SaleItem.Article.ProductionData.FirstOrDefault().ProductionDataImages;
                if (DataImages != null)
                {
                    List<FilesWithExtension> lst = new List<FilesWithExtension>();
                    foreach (var img in DataImages)
                        lst.Add(new FilesWithExtension(img.NameFile, img.ProductionDataId_FK,img.Active));
                    
                    this.Lst_FilesWithExtension = lst;

                }
            }
        }

        public DailyEntryVM() { }
    }

    public class FilesWithExtension
    {
        public string NameFile { get; set; }
        public string Extension { get; set; }
        public bool Active { get; set; }
        public int DataProductionId { get; set; }

        public FilesWithExtension(string nameFile,int  DataProductionId,bool active )
        {
            this.NameFile = nameFile;
            this.Extension =new FileInfo(nameFile).Extension;
            this.DataProductionId = DataProductionId;
            this.Active = active;
        }
        public FilesWithExtension() { }
    }
}