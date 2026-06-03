using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System.Collections.Generic;


namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class RQ_PDFVM
    {
        public int Folio { get; set; }
        //Header//
        public string ProductName { get; set; }
        public string ProyectName { get; set; }
        public string Custumer { get; set; }
        public string PartCustomer { get; set; }
        public string Contact { get; set; }
        public string DateApplication { get; set; }
        public string Seller { get; set; }

        //Material Data
        /// <MaterialData>
        public int NumberPresentationPieces { get; set; }
        public string Application { get; set; }
        public string Material01 { get; set; }
        public string Material02 { get; set; }
        public string Material03 { get; set; }
        public string WorkingConditions { get; set; }
        public string Description { get; set; }
        public string UnitOfMeasure { get; set; }
        public string Adhesive { get; set; }
        public string BaseAdhesive { get; set; }
        public string TypeAdhesive { get; set; }
        public string TypeSupport { get; set; }
        public string AdhesiveArea { get; set; }
        public int? QtyMonthly { get; set; }
        public int? QtyAnnual { get; set; }
        public string Manufacture { get; set; }
        public int? TimeReqInProduction { get; set; }
        public int? NumberOfSamplesForApproval { get; set; }
        public string BusinessType { get; set; }
        public string DesignBasis { get; set; }
        public string IsDeliveredDraw { get; set; }
        public string IsDeliveredSample { get; set; }
        public string IsDeliveredTemplate { get; set; }
        public string CurrentReview { get; set; }
        public string MaterialSpecifications { get; set; }
        public string ApplicableStandardInt { get; set; }
        public string Tolerance { get; set; }
        public string TypeMarket { get; set; }
        public string Presentation { get; set; }
        public string IsDesvirado { get; set; }
        public string Arrangement { get; set; }
        public string Packaging { get; set; }
        public string RoHS { get; set; }
        public string REACH { get; set; }
        public string IMDS { get; set; }
        public string UL { get; set; }
        public string PPAP { get; set; }
        public string APQP { get; set; }
        public string CertificateMaterials { get; set; }
        public string DimensionalReport { get; set; }
        public string Label { get; set; }
        public string MasterLabel { get; set; }
        public string TypeFlooring { get; set; }
        public string TypeBox { get; set; }
        public string PackingList { get; set; }
        public string PartSAI { get; set; }
        public string SpecialRequirements { get; set; }
        public int? NumberPiecesToDimension { get; set; }

        /// </summary>

        public OpeningQuoteRequestVM Header { get; set; }
        public MaterialDataVM MaterialData { get; set; }
        public RQ_PurchaseVM Purchase { get; set; }
        public RQ_ProductionVM Production { get; set; }
        public RQ_PlanningVM Planning { get; set; }
        public RQ_QuoterVM Quoter { get; set; }
        public ReportRequestEngineering Engineer { get; set; }
        public bool Img { get; set; }

        public RQ_PDFVM(RequestQuotation rq, RequestQuotationParametersSalesExpensesAndAdmon Rqpsea, decimal typeChange)
        {
            this.Folio = rq.Folio;
            this.ProyectName = rq.ProyectName;
            this.ProductName = rq.ProductName;
            this.Custumer = rq.Customer.Name;
            this.PartCustomer = rq.PartCustomer;
            this.Contact = rq.Contact;
            this.Seller = rq.User.FullName;
            this.DateApplication = string.Format("{0:yyyy-MM-dd}", rq.DateApplication);

            if (rq.RequestQuotationMaterialData != null)
            {
                this.Application = "";
                this.WorkingConditions = ValueStringBoolean(rq.RequestQuotationMaterialData.WorkingConditions);
                this.Material01 = rq.RequestQuotationMaterialData.Material01;
                this.Material02 = rq.RequestQuotationMaterialData.Material02;
                this.Material03 = rq.RequestQuotationMaterialData.Material03;
                this.Description = rq.RequestQuotationMaterialData.Description;
                this.UnitOfMeasure = string.Format("{0}|{1}", rq.RequestQuotationMaterialData.UnitOfMeasure.Code, rq.RequestQuotationMaterialData.UnitOfMeasure.Name);
                this.BusinessType = rq.RequestQuotationMaterialData.RQ_BusinessType.Name;
                this.DesignBasis = rq.RequestQuotationMaterialData.RQ_BusinessType.Name;
                this.QtyMonthly = rq.RequestQuotationMaterialData.QtyMonthly;
                this.QtyAnnual = rq.RequestQuotationMaterialData.QtyAnnual;
                this.TimeReqInProduction = rq.RequestQuotationMaterialData.TimeReqInProduction;
                this.NumberOfSamplesForApproval = rq.RequestQuotationMaterialData.NumberOfSamplesForApproval;
                this.Adhesive = ValueStringBoolean(rq.RequestQuotationMaterialData.Adhesive);
                this.Manufacture = ValueStringBoolean(rq.RequestQuotationMaterialData.ManufacturingProgram);
                this.SpecialRequirements = rq.RequestQuotationMaterialData.SpecialRequirements;
                //Information Adhesive
                if (rq.RequestQuotationMaterialData.Adhesive)
                {
                    this.BaseAdhesive = rq.RequestQuotationMaterialData.RQ_AdhesiveBase.Name;
                    this.TypeAdhesive = rq.RequestQuotationMaterialData.RQ_AdhesiveType.Name;
                    this.TypeSupport = rq.RequestQuotationMaterialData.RQ_TypeSupport.Name;
                    this.AdhesiveArea = rq.RequestQuotationMaterialData.RQ_AdhesiveArea.Name;
                }
                else
                {
                    this.BaseAdhesive = EmptyVariable();
                    this.TypeAdhesive = EmptyVariable();
                    this.TypeSupport = EmptyVariable();
                    this.AdhesiveArea = EmptyVariable();
                }
                //IsDelivered
                this.IsDeliveredDraw = ValueStringBoolean(rq.RequestQuotationMaterialData.IsDeliveredDraw);
                this.IsDeliveredSample = ValueStringBoolean(rq.RequestQuotationMaterialData.IsDeliveredSample);
                this.IsDeliveredTemplate = ValueStringBoolean(rq.RequestQuotationMaterialData.IsDeliveredTemplate);
                //
                this.CurrentReview = rq.RequestQuotationMaterialData.CurrentReview;
                this.MaterialSpecifications = rq.RequestQuotationMaterialData.MaterialSpecifications;
                this.ApplicableStandardInt = rq.RequestQuotationMaterialData.ApplicableStandardInt;
                this.Tolerance = rq.RequestQuotationMaterialData.RQ_Tolerance.Name;
                this.TypeMarket = rq.RequestQuotationMaterialData.RQ_Tolerance.Name;
                //Information Package
                this.Presentation = rq.RequestQuotationMaterialData.RQ_Presentation.Name;
                this.IsDesvirado = ValueStringBoolean(rq.RequestQuotationMaterialData.IsDesvirado);
                this.Arrangement = rq.RequestQuotationMaterialData.RQ_Arrangement.Name;
                this.Packaging = rq.RequestQuotationMaterialData.RQ_Arrangement.Name;
                //Information Legal
                this.RoHS = ValueStringBoolean(rq.RequestQuotationMaterialData.RoHS);
                this.REACH = ValueStringBoolean(rq.RequestQuotationMaterialData.REACH);
                this.IMDS = ValueStringBoolean(rq.RequestQuotationMaterialData.IMDS);
                this.UL = ValueStringBoolean(rq.RequestQuotationMaterialData.UL);
                //DocumentsForApproval
                this.PPAP = rq.RequestQuotationMaterialData.Cat_RQ_PPAPId_FK.ToString();
                this.APQP = ValueStringBoolean(rq.RequestQuotationMaterialData.APQP);
                this.CertificateMaterials = ValueStringBoolean(rq.RequestQuotationMaterialData.CertificateMaterials);
                this.DimensionalReport = ValueStringBoolean(rq.RequestQuotationMaterialData.DimensionalReport);
                this.NumberPiecesToDimension = rq.RequestQuotationMaterialData.NumberPiecesToDimension;
                //Identification Requirements
                this.Label = rq.RequestQuotationMaterialData.RQ_LabelIRGSA.Name;
                this.MasterLabel = ValueStringBoolean(rq.RequestQuotationMaterialData.MasterLabel);
                //Requirements Shipping
                this.TypeFlooring = rq.RequestQuotationMaterialData.RQ_TypeFlooring.Name;
                this.TypeBox = rq.RequestQuotationMaterialData.RQ_TypeBox.Name;
                this.PackingList = ValueStringBoolean(rq.RequestQuotationMaterialData.PackingList);
                this.PartSAI = rq.RequestQuotationMaterialData.PartSAI;
            }
            else
            {
                this.Application = EmptyVariable();
                this.WorkingConditions = EmptyVariable();
                this.Material01 = EmptyVariable();
                this.Material02 = EmptyVariable();
                this.Material03 = EmptyVariable();
                this.Description = EmptyVariable();
                this.UnitOfMeasure = EmptyVariable();
                this.BusinessType = EmptyVariable();
                this.Adhesive = EmptyVariable();
                this.Manufacture = EmptyVariable();
                this.SpecialRequirements = EmptyVariable();
                //Information Adhesive
                this.BaseAdhesive = EmptyVariable();
                this.TypeAdhesive = EmptyVariable();
                this.TypeSupport = EmptyVariable();
                this.AdhesiveArea = EmptyVariable();
                //IsDelivered
                this.IsDeliveredDraw = EmptyVariable();
                this.IsDeliveredSample = EmptyVariable();
                this.IsDeliveredTemplate = EmptyVariable();
                //
                this.CurrentReview = EmptyVariable();
                this.MaterialSpecifications = EmptyVariable();
                this.ApplicableStandardInt = EmptyVariable();
                this.Tolerance = EmptyVariable();
                this.TypeMarket = EmptyVariable();
                //Information Package
                this.Presentation = EmptyVariable();
                this.IsDesvirado = EmptyVariable();
                this.Arrangement = EmptyVariable();
                this.Packaging = EmptyVariable();
                //Information Legal
                this.RoHS = EmptyVariable();
                this.REACH = EmptyVariable();
                this.IMDS = EmptyVariable();
                this.UL = EmptyVariable();
                //DocumentsForApproval
                this.PPAP = EmptyVariable();
                this.APQP = EmptyVariable();
                this.CertificateMaterials = EmptyVariable();
                this.DimensionalReport = EmptyVariable();
                //Identification Requirements
                this.Label = EmptyVariable();
                this.MasterLabel = EmptyVariable();
                //Requirements Shipping
                this.TypeFlooring = EmptyVariable();
                this.TypeBox = EmptyVariable();
                this.PackingList = EmptyVariable();
                this.PartSAI = EmptyVariable();
            }

            //Purchase
            if (rq.RequestQuotationPurchase != null)
                this.Purchase = new RQ_PurchaseVM(rq, typeChange);
            else
                this.Purchase = new RQ_PurchaseVM();

            //Engineer
            if (rq.RequestQuotationEngineer != null)
                this.Engineer = new ReportRequestEngineering(rq);
            else
                this.Engineer = new ReportRequestEngineering();

            //Production
            if (rq.RequestQuotationProduction != null)
                this.Production = new RQ_ProductionVM(rq);
            else if (rq.RQ_ProcessItem != null)
                this.Production = new RQ_ProductionVM(rq.RQ_ProcessItem);
            else
                this.Production = new RQ_ProductionVM();

            //Planning
            if (rq.RequestQuotationPlanning != null)
                this.Planning = new RQ_PlanningVM(rq);
            else
                this.Planning = new RQ_PlanningVM();
            //Quoter
            if(rq.RequestQuotationQuoter!=null)     
            this.Quoter = new RQ_QuoterVM(rq, Rqpsea,typeChange);
            else
                this.Quoter = new RQ_QuoterVM();
            //this.SalesExpensesAdmon = new ParametersSalesExpensesAndAdmonVM(rqea);
        }

        /// </summary>
        /// 

        public string ValueStringBoolean(bool? value)
        {
            if (value == null)
                return "N/A";
            else if (value.Value)
                return Resource.Yes;
            else
                return "No";

        }
        public string EmptyVariable()
        {
            return "N/A";
        }
        public RQ_PDFVM() { }        
    }

    public class ReportRequestEngineering
    {
        public string TypeMaterial { get; set; }
        public string TypeProcess { get; set; }
        public string TypeTooling { get; set; }
        public string TechnicalSpecification { get; set; }
        public string Tolerance { get; set; }
        public string CompleteDraw { get; set; }
        public string SampleReceived { get; set; }
        public decimal? Cost { get; set; }
        public string MeasurementEquip { get; set; }
        public int? Cavities { get; set; }
        public decimal? PiecesPerPresentation { get; set; }
        public string EngineerObservation { get; set; }
        public List<RQ_ProcessItemVM> Process { get; set; }
        RQ_PDFVM RQVM = new RQ_PDFVM();
        public ReportRequestEngineering(RequestQuotation rq)
        {

            this.Process = new List<RQ_ProcessItemVM>();
            this.TypeMaterial = RQVM.ValueStringBoolean(rq.RequestQuotationEngineer?.TypeMaterial);
            this.TypeProcess = RQVM.ValueStringBoolean(rq.RequestQuotationProcess?.ProcessType);
            this.TypeTooling = RQVM.ValueStringBoolean(rq.RequestQuotationProcess?.ToolingType);
            this.TechnicalSpecification = RQVM.ValueStringBoolean(rq.RequestQuotationEngineer?.TechnicalSpecification);
            this.Tolerance = RQVM.ValueStringBoolean(rq.RequestQuotationProcess?.Tolerance);
            this.CompleteDraw = RQVM.ValueStringBoolean(rq.RequestQuotationProcess?.CompleteDraw);
            this.Cost = rq.RequestQuotationEngineer?.Cost;
            this.Cavities = rq.RequestQuotationProcess?.Cavities;
            this.PiecesPerPresentation = rq.RequestQuotationProcess?.PiecesPerPresentation;
            this.SampleReceived = RQVM.ValueStringBoolean(rq.RequestQuotationProcess?.RecivedSample);
            this.MeasurementEquip = RQVM.ValueStringBoolean(rq.RequestQuotationEngineer?.TypeMaterial);
            this.EngineerObservation = rq.RequestQuotationProcess?.Observation;
        }
        public ReportRequestEngineering()
        {
            this.TypeMaterial = RQVM.EmptyVariable();
            this.TypeProcess = RQVM.EmptyVariable();
            this.TypeTooling = RQVM.EmptyVariable();
            this.TechnicalSpecification = RQVM.EmptyVariable();
            this.Tolerance = RQVM.EmptyVariable();
            this.CompleteDraw = RQVM.EmptyVariable();
            this.SampleReceived = RQVM.EmptyVariable();
            this.MeasurementEquip = RQVM.EmptyVariable();
            this.EngineerObservation = RQVM.EmptyVariable();
        }
    }

    public class ReportRequestProduction { }
}