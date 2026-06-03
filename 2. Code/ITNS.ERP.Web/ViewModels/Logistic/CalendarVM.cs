using ITNS.ERP.Model.System.enums.Sales.Logistic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Logistic
{
    public class CalendarVM
    {
        public CalendarVM()
        { }
        public int id { get; set; }
        public int idSale { get; set; }
        public string title { get; set; }
        public string color { get; set; }
        public string className { get; set; }
        public string description { get; set; }
        public DateTime start { get; set; }
        public DateTime end { get; set; }
        public bool allDay { get; set; } 
        public int groupId { get; set; }

        public string Date { get; set; }
        public bool ProblemIMP { get; set; }
        public bool PLoad { get; set; }
        public int PLoadFull { get; set; }
        public int LoadC { get; set; }
        public string Available { get; set; }
        public string titleSale { get; set; }
        public int? Status { get; set; }
        public string ArticleItems { get; set; }
        public CalendarVM(Model.Logistic C, bool ETA)
        {
            this.PLoad = false;
            this.id = C.Id;
            this.ProblemIMP = C.ProblemIMP;
            if (C.PurchaseOrder.PurchaseOrderExternal_INC == null)
            {
                this.title =  C.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder + C.PurchaseOrder.Folio
                + " | "
                + C.PurchaseOrder.Provider.Name;
            }
            else
                this.title = C.PurchaseOrder.Company.CompanyStartFolio.PrefixPurchaseOrder
                //+ (this.ProblemIMP == true ? "<span class='bg-warning text-white padding-trafficLight'> < i class='fas fa-exclamation-triangle'></i></span>" : "")
                + C.PurchaseOrder.Folio
                + " | "
                + C.PurchaseOrder.PurchaseOrderExternal_INC?.Folio.ToString()
                + " | "
                + C.PurchaseOrder.Provider.Name;

            this.description = C.TypeLogistic.Name;
            this.allDay = true;
            if (ETA)
            {
                this.start = C.ETA.Value.Date;
                this.end = C.ETA.Value.Date;
            }
            else
            {
                this.start = C.ETD.Value.Date;
                this.end = C.ETD.Value.Date;
            }

            if (!C.PurchaseOrder.ArticleService)
            {
                if (C.Sys_StatusId_FK == 1)
                    this.color = "#009933";
                else
                    this.color = "#ff9900";
            }
            else
            if (this.start < DateTime.Now && C.Sys_StatusId_FK == 2)
                this.color = "#ff4d4d";
            else
            if (C.Sys_StatusId_FK == 2)
                this.color = "#006699";
            else
            if (C.Sys_StatusId_FK == 3)
                this.color = "#ffcc00";
            else
            if (C.Sys_StatusId_FK == 1)
                this.color = "#009933";
            else
            if (C.Sys_StatusId_FK == 4)
                this.color = "#9c27b0";

        }
         
        public CalendarVM(Model.PurchaseOrder C, bool ETA, bool? Resived)
        {
            this.id = 0;
            this.PLoad = false;
            if (C.PurchaseOrderExternal_INC == null)
            {
                this.title = C.Company.CompanyStartFolio.PrefixPurchaseOrder + C.Folio + " | " + C.Provider.Name;
            }
            else
            this.title = C.Company.CompanyStartFolio.PrefixPurchaseOrder
             + C.Folio
             + " | "
             + C.PurchaseOrderExternal_INC?.Folio.ToString()
             + " | "
             + C.Provider.Name;

            this.allDay = true;
            if (ETA)
            {
                this.start = C.RequiredDate.Date;
                this.end = C.RequiredDate.Date;
            }
            if (Resived == null)
                this.color = "#999999";
            else
            if (Resived.Value)
                this.color = "#009933";
            else
                this.color = "#999999";

            this.groupId = C.Id;

        }


        public CalendarVM(Model.Sale C, bool CalBon)
        {
            this.id = 0;
            this.title =  C.Company.CompanyStartFolio.PrefixSale + C.Folio;
            this.description = "";
            this.start = C.CommitmentDate.Date;
            this.end = C.CommitmentDate.Date;
            this.color = "#999999";
            this.PLoad = false;
            this.allDay = true;
            this.groupId = 1;
            this.idSale = C.Id;
            
            this.Status = C.SA_StatusId_FK;

            this.ArticleItems = string.Join(", ", C.SaleItem.Select(item => item.Article.Name));


            this.titleSale = string.Format("{0} | {1} | {2} | Producto :{3}", C.Company.CompanyStartFolio.PrefixSale + C.Folio, C.Customer.Name, C.CustomerShipTo.Name, ArticleItems);

            if (CalBon)
            {
                this.color = C.SaleItem.Any(c=>c.LogisticOVProgram.Any(v=>v.Status== LogisticOVStatus.Programada || v.Status == LogisticOVStatus.ReProgramada)) ? "#ffc107" : "#009933";

               
            }

           

        }
        public CalendarVM(Model.IdentificacionVehicular i, DateTime Date)
        {
            id = i.Id ;
            decimal InUse = i.Sale.Where(w => w.ProgramLoadDate.Value.Date == Date.Date  && w.SA_StatusId_FK != 7).Sum(s => s.SaleItem.Sum(s2 => s2.Quantity));
            allDay = true;
            start = Date;
            end = Date;
            this.Date = Date.ToShortDateString();
            color = "#343a40";
            PLoad = true;
            LoadC = Convert.ToInt32((InUse*100)/i.Max_Load);
            title = i.Name;
            PLoadFull = 1;
            description = "Region: " + i.Region.Name + "| Capacidad: " + string.Format("{0:n2}", LoadC) + "% | Disponible: " + string.Format("{0:n2}", (i.Max_Load - InUse)) + " KG";
            Available = string.Format("{0:n2}", (i.Max_Load - InUse));
            if (LoadC > 70 && LoadC <= 100)
            {
                PLoadFull = 2;
            }
            if (LoadC > 100)
            {
                PLoadFull = 3;
            }
            this.groupId = 2;
        }
    }
}