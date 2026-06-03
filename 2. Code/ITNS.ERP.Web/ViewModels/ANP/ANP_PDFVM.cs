using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System.Collections.Generic;

namespace ITNS.ERP.Web.ViewModels
{
    public class ANP_PDFVM
    {
        public int Folio { get; set; }
        /// <summary>
        /// proyecto
        /// </summary>
        public string Customer { get; set; }
        public string PartNumber { get; set; }
        public string DateApproval { get; set; }
        public string RequestQuotation { get; set; }
        public string TypeApproval { get; set; }
        public string ProyectManager { get; set; }
        public string Observation { get; set; }
        public ANP_PlanningVM Planmning { get; set; }
        public ANP_QualityVM Quality { get; set; }
        public ANP_EngineeringVM Engineering { get; set; }
        public ANP_ProductionVM Production { get; set; }
        public ANP_ProcessVM Process { get; set; }
        public bool Img { get; set; }
        public ANP_PDFVM() { }
        public ANP_PDFVM(ANP a)
        {
            this.Folio = a.Folio;
            this.Customer = a.Customer.Name;
            this.DateApproval = a.DateApproval.ToString("yyyy-mm-dd");
            this.RequestQuotation= string.Format("{0}{1}", a.SampleApplication.Folio, a.SampleApplication.SampleApplicationEnginner.ProductNumber);
            this.PartNumber = a.PartNumber;
            this.TypeApproval = a.TypeDocumentApproval.Name;
            this.ProyectManager = a.ProjectManager;
            this.Observation = a.Observation;

            if (a.ANP_Planning != null)
                this.Planmning = new ANP_PlanningVM(a);
            else
                this.Planmning = new ANP_PlanningVM();

            if (a.ANP_Quality != null)
                this.Quality = new ANP_QualityVM(a);
            else
                this.Quality = new ANP_QualityVM();

            if (a.ANP_Engineering != null)
                this.Engineering = new ANP_EngineeringVM(a);
            else
                this.Engineering = new ANP_EngineeringVM();

            if (a.ANP_Production != null)
                this.Production = new ANP_ProductionVM(a);
            else
                this.Production = new ANP_ProductionVM();

            if (a.ANP_Process != null)
                this.Process = new ANP_ProcessVM(a);
            else
                this.Process = new ANP_ProcessVM();
        }
    }
}