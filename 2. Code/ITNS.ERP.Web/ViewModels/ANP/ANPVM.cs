using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Validations.RequestQuotations;
using ITNS.ERP.Web.ViewModels.RequestQuotations;
using ITNS.ERP.Web.ViewModels.SampleApplication;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels
{
    public class ANPVM : IValidatableObject
    {
        public int? Id { get; set; }
        public int? Folio { get; set; }
        public int? SampleId { get; set; }
        public string Sample { get; set; }
        public int? CustomerId { get; set; }
        public int? CustomerIdval { get; set; }
        public string Customer { get; set; }
        public string PartNumber { get; set; }
        public int? Cat_TypeDocuemntApprovalId { get; set; }
        public string DateApproval { get; set; }
        public string ProjectManager { get; set; }
        public string Observation { get; set; }
        public int? StatusId { get; set; }
        public string Status { get; set; }
        public List<ANP_MaterialsVM> LstMaterials { get; set; }
        public ANP_PlanningVM Planning { get; set; }
        public ANP_QualityVM Quality { get; set; }
        public ANP_EngineeringVM Engineering { get; set; }
        public ANP_ProductionVM Production { get; set; }
        public ANP_ProcessVM Process { get; set; }
        public List<ANP_FilesVM> LstFile { get; set; }
        public List<Sam_FileVM> LstFileSample { get; set; }
        public List<ANPLogVM> Log { get; set; }

        public bool ContainsMachine { get; set; } =false;

        public ANPVM() { }

        public ANPVM(ANP a)
        {

            this.Id = a.Id;
            this.Folio = a.Folio;
            this.SampleId = a.SampleId_FK;
            this.Sample = string.Format("{0}{1}", a.SampleApplication.Folio, a.SampleApplication.SampleApplicationEnginner.ProductNumber);
            this.PartNumber = a.PartNumber;
            this.Cat_TypeDocuemntApprovalId = a.Cat_TypeDocuemntApprovalId_FK;
            this.DateApproval = a.DateApproval.ToString("yyyy-MM-dd");
            this.CustomerId = a.Cat_CustomerId_FK;
            this.Customer = a.Customer.Name;
            this.ProjectManager = a.ProjectManager;
            this.Observation = a.Observation;
            this.StatusId = a.Sys_ANPStausId_FK;
            this.Status = a.ANPStatus.Name;

            List<ANP_MaterialsVM> materials = new List<ANP_MaterialsVM>();
            a.ANP_Materials.ToList().ForEach(material => materials.Add(new ANP_MaterialsVM(material)));
            this.LstMaterials = materials;

            List<ANP_FilesVM> Files = new List<ANP_FilesVM>();
            a.ANP_Files.ToList().ForEach(file => Files.Add(new ANP_FilesVM(file)));
            this.LstFile = Files;

            ///planning///
            if (a.ANP_Planning != null)
                this.Planning = new ANP_PlanningVM(a);
            else
                this.Planning = new ANP_PlanningVM();
            this.ContainsMachine = false;
            this.ContainsMachine = a.ANP_Planning.Any(x => x.ANP_Planning_Machines.Any());


            /////////////

            ///Quality///////
            if (a.ANP_Quality != null)
                this.Quality = new ANP_QualityVM(a);
            else
                this.Quality = new ANP_QualityVM();

            ////////////////

            /// Engeering////
            if (a.ANP_Engineering != null)
                this.Engineering = new ANP_EngineeringVM(a);
            else
                this.Engineering = new ANP_EngineeringVM();

            /////////////////


            ///production
            if (a.ANP_Production != null)
                this.Production = new ANP_ProductionVM(a);
            else
                this.Production = new ANP_ProductionVM();


            ////process
            if (a.ANP_Process != null)
                this.Process = new ANP_ProcessVM(a);
            else
                this.Process = new ANP_ProcessVM();


            //List<Sam_FileVM> FilesSample = new List<Sam_FileVM>();
            //a.SampleApplication.SampleApplicationFile.ToList().ForEach(fileS => FilesSample.Add(new Sam_FileVM(fileS)));
            //this.LstFileSample = FilesSample;

            List<Sam_FileVM> FilesSample = new List<Sam_FileVM>();
            
           foreach (var item in a.SampleApplication.SampleApplicationFile)
                FilesSample.Add(new Sam_FileVM(item));
            this.LstFileSample = FilesSample;




            List<ANPLogVM> ANPLog=new  List<ANPLogVM>();
            a.ANP_LOG.ToList().ForEach(alog => ANPLog.Add(new ANPLogVM(alog)));
            this.Log = ANPLog;



        }



        public IEnumerable<ValidationResult> Validate(ValidationContext validateContext)
        {
            var validator = new ANPVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}