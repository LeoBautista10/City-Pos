using ITNS.ERP.Web.ViewModels.RequestQuotations;
using System.Collections.Generic;
using ITNS.ERP.Web.Validations.SampleApplication;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class SampleApplicationVM : IValidatableObject
    {
        public int Id { get; set; }
        public int Folio { get; set; }
        public bool RequestQuotation { get; set; }
        public OpeningSampleApplicationVM Header { get; set; }
        public Sam_ToolingVM Tooling { get; set; }
        public Sam_EngineerVM Engineer { get; set; }
        public List<Sam_PlanningVM> Planning { get; set; }
        public List<Sam_MaterialVM> Material { get; set; }
        public List<Sam_ProcessVM> Process { get; set; }
        public List<Sam_LogVM> Log { get; set; }
        public List<RQ_FileVM> RQ_File { get; set; }
        public List<Sam_FileVM> Sam_File { get; set; }

        public SampleApplicationVM(Model.SampleApplication sa)
        {
            this.Id = sa.Id;
            this.Folio = sa.Folio;
            this.RequestQuotation = sa.RequestQuotationId_FK != null ? true : false;

            //Header
            this.Header = new OpeningSampleApplicationVM(sa);

            //Tooling
            if (sa.SampleApplicationTooling != null)
                this.Tooling = new Sam_ToolingVM(sa);
            else
                this.Tooling = new Sam_ToolingVM();

            //Engineer
            if (sa.SampleApplicationEnginner != null)
                this.Engineer = new Sam_EngineerVM(sa);
            else if (sa.TypeRequestId_FK == 1 || sa.TypeRequestId_FK == 2)
            {
                if (sa.RequestQuotationId_FK != null)
                    this.Engineer = new Sam_EngineerVM(sa, true);
                else
                    this.Engineer = new Sam_EngineerVM();
            }
            else
                this.Engineer = new Sam_EngineerVM();

            //Planning
            List<Sam_PlanningVM> Planning = new List<Sam_PlanningVM>();
            if (sa.SampleApplicationMaterial != null)
                foreach (var item in sa.SampleApplicationMaterial)
                    Planning.Add(new Sam_PlanningVM(item));
            this.Planning = Planning;

            //Material
            List<Sam_MaterialVM> Material = new List<Sam_MaterialVM>();
            if (sa.SampleApplicationMaterial != null)
                foreach (var item in sa.SampleApplicationMaterial)
                    Material.Add(new Sam_MaterialVM(item));

            //Process
            List<Sam_ProcessVM> Proccess = new List<Sam_ProcessVM>();
            if (sa.SampleApplicationProcesses != null)
                foreach (var item in sa.SampleApplicationProcesses)
                    Proccess.Add(new Sam_ProcessVM(item));

            //Log
            List<Sam_LogVM> Log = new List<Sam_LogVM>();
            if (sa.SampleApplicationLog != null)
                foreach (var item in sa.SampleApplicationLog)
                    Log.Add(new Sam_LogVM(item));

            //Files For SampleApplication
            List<Sam_FileVM> Files = new List<Sam_FileVM>();
            foreach (var item in sa.SampleApplicationFile)
                Files.Add(new Sam_FileVM(item));

            //Files For RequestQuotation and SampleApplication in Detail
            List<RQ_FileVM> FilesRQ = new List<RQ_FileVM>();
            if (sa.RequestQuotationId_FK != null)
                foreach (var item in sa.RequestQuotation.RQ_File)
                    FilesRQ.Add(new RQ_FileVM(item));
            this.RQ_File = FilesRQ;

            foreach (var item in sa.SampleApplicationFile)
                Files.Add(new Sam_FileVM(item));

            this.Material = Material;
            this.Process = Proccess;
            this.Log = Log;
            this.RQ_File = FilesRQ;
            this.Sam_File = Files;
        }

        public SampleApplicationVM() { }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new SampleApplicationVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }
    }
}