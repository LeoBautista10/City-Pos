using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.RequestQuotations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RequestQuotationVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public OpeningQuoteRequestVM Header { get; set; }
        public MaterialDataVM MaterialData { get; set; }
        public RQ_PurchaseVM RQ_Purchase { get; set; }
        public RQ_EngineerVM RQ_Engineer { get; set; }
        public RQ_ProcessVM RQ_Process { get; set; }
        public RQ_ProductionVM RQ_Production { get; set; }
        public RQ_PlanningVM RQ_Planning { get; set; }
        public RQ_QuoterVM RQ_Quoter { get; set; }
        public List<LogVM> Log { get; set; }
        public List<RQ_FileVM> File { get; set; }
         

        public RequestQuotationVM(RequestQuotation rq,decimal? typeChange)
        {
            List<LogVM> Log = new List<LogVM>();
            List<RQ_FileVM> Files = new List<RQ_FileVM>();

            this.Id = rq.Id;
            Folio = rq.Folio;
            this.Header = new OpeningQuoteRequestVM(rq);


            //Material Data
            if (rq.RequestQuotationMaterialData != null)
                this.MaterialData = new MaterialDataVM(rq);
            else
                this.MaterialData = new MaterialDataVM();

            //Purchase
            if (rq.RequestQuotationPurchase != null)
                this.RQ_Purchase = new RQ_PurchaseVM(rq, typeChange);
            else
                this.RQ_Purchase = new RQ_PurchaseVM();

            ////Engineer
            if (rq.RequestQuotationEngineer != null)
                this.RQ_Engineer = new RQ_EngineerVM(rq);
            else
                this.RQ_Engineer = new RQ_EngineerVM();

            ////Process
            if (rq.RequestQuotationProcess != null)
                this.RQ_Process = new RQ_ProcessVM(rq);
            else
                this.RQ_Process = new RQ_ProcessVM();

            ////Production
            if (rq.RequestQuotationProduction != null)
                this.RQ_Production = new RQ_ProductionVM(rq);
            else if (rq.RQ_ProcessItem != null)
                this.RQ_Production = new RQ_ProductionVM(rq.RQ_ProcessItem);
            else
                this.RQ_Production = new RQ_ProductionVM();

            ////Planning
            if (rq.RequestQuotationPlanning != null)
                this.RQ_Planning = new RQ_PlanningVM(rq);
            else if (rq.RQ_PurchasesItem != null)
                this.RQ_Planning = new RQ_PlanningVM(rq.RQ_PurchasesItem);
            else
                this.RQ_Planning = new RQ_PlanningVM();

            ////QuoterVM
            if (rq.RequestQuotationQuoter != null)
                this.RQ_Quoter = new RQ_QuoterVM(rq,typeChange);
            else
                this.RQ_Quoter = new RQ_QuoterVM();

            //Logs
            foreach (var item in rq.RequestQuotationLog)
                Log.Add(new LogVM(item));

            ////Files
            foreach (var item in rq.RQ_File)
                Files.Add(new RQ_FileVM(item));

            this.Log = Log;
            this.File = Files;
        }

        public RequestQuotationVM(RequestQuotation rq, RequestQuotationParametersSalesExpensesAndAdmon rqsa,decimal? typeChange)
        {
            List<LogVM> Log = new List<LogVM>();
            List<RQ_FileVM> Files = new List<RQ_FileVM>();

            Folio = rq.Folio;
            this.Header = new OpeningQuoteRequestVM(rq);

            //Material Data
            if (rq.RequestQuotationMaterialData != null)
                this.MaterialData = new MaterialDataVM(rq);
            else
                this.MaterialData = new MaterialDataVM();

            //Purchase
            if (rq.RequestQuotationPurchase != null)
                this.RQ_Purchase = new RQ_PurchaseVM(rq, typeChange);
            else
                this.RQ_Purchase = new RQ_PurchaseVM();

            ////Engineer
            if (rq.RequestQuotationEngineer != null)
                this.RQ_Engineer = new RQ_EngineerVM(rq);
            else
                this.RQ_Engineer = new RQ_EngineerVM();

            ////Process
            if (rq.RequestQuotationProcess != null)
                this.RQ_Process = new RQ_ProcessVM(rq);
            else
                this.RQ_Process = new RQ_ProcessVM();

            ////Production
            if (rq.RequestQuotationProduction != null)
                this.RQ_Production = new RQ_ProductionVM(rq);
            else if (rq.RQ_ProcessItem != null)
                this.RQ_Production = new RQ_ProductionVM(rq.RQ_ProcessItem);
            else
                this.RQ_Production = new RQ_ProductionVM();

            ////Planning
            if (rq.RequestQuotationPlanning != null)
                this.RQ_Planning = new RQ_PlanningVM(rq);
            else
                this.RQ_Planning = new RQ_PlanningVM();

            ////QuoterVM
            this.RQ_Quoter = new RQ_QuoterVM(rq, rqsa, typeChange);

            //Logs
            foreach (var item in rq.RequestQuotationLog)
                Log.Add(new LogVM(item));

            //Files
            foreach (var item in rq.RQ_File)
                Files.Add(new RQ_FileVM(item));

            this.Log = Log;
            this.File = Files;
        }

        public RequestQuotationVM() { }


        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new RequestQuotationVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}