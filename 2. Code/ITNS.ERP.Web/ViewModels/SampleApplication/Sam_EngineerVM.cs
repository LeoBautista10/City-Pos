using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.SampleApplication
{
    public class Sam_EngineerVM
    {        
        public string ProductNumber { get; set; }
        public int? NumberOfPieces { get; set; }
        public int? MachineId { get; set; }
        public string TypeTappet { get; set; }
        public bool? FullSelected { get; set; }
        public string Observation { get; set; }
        public IEnumerable<int> MaterialsId { get; set; }
        public string Materials { get; set; }
        public int PresentationId { get; set; }
        public string Presentation { get; set; }
        public int ArrangementId { get; set; }
        public string Arrangement { get; set; }
        public int PackagingId { get; set; }
        public string Packaging { get; set; }
        public string SpecialRequirements { get; set; }        

        public List<Sam_EngineerProcessVM> Process { get; set; }

        public Sam_EngineerVM(Model.SampleApplication sa)
        {
            List<Sam_EngineerProcessVM> Process = new List<Sam_EngineerProcessVM>();
            ICollection<int> MaterialId = new List<int>();

            this.ProductNumber = sa.SampleApplicationEnginner.ProductNumber;
            this.NumberOfPieces = sa.SampleApplicationEnginner.NumberOfPieces;
            this.TypeTappet = sa.SampleApplicationEnginner.TypeTappet;
            this.FullSelected = sa.SampleApplicationEnginner.FullSelected;
            this.MachineId = sa.SampleApplicationEnginner.MachineId_FK;
            this.PackagingId = sa.SampleApplicationEnginner.PackagingId_FK;
            this.Packaging = string.Format("{0}|{1}", sa.SampleApplicationEnginner.Packaging.Code, sa.SampleApplicationEnginner.Packaging.Name);
            this.PresentationId = sa.SampleApplicationEnginner.PresentationId_FK;
            this.Presentation = string.Format("{0}|{1}", sa.SampleApplicationEnginner.Presentation.Code, sa.SampleApplicationEnginner.Presentation.Name);
            this.ArrangementId = sa.SampleApplicationEnginner.ArrangementId_FK;
            this.Arrangement = string.Format("{0}|{1}", sa.SampleApplicationEnginner.Arrangement.Code, sa.SampleApplicationEnginner.Arrangement.Name);
            this.Observation = sa.SampleApplicationEnginner.Observation;
            this.SpecialRequirements = sa.SampleApplicationEnginner.SpecialRequirements;            

            //Material
            if(sa.SampleApplicationMaterial != null)
            {
                foreach (var item in sa.SampleApplicationMaterial)
                {
                    MaterialId.Add(item.ArticleId_FK);
                    this.Materials = Materials + string.Format("{0}|{1}", item.Article.Code, item.Article.Name);
                }
            }
            this.MaterialsId = MaterialId;

            //ProcessRequired
            if (sa.SampleApplicationProcesses != null)
                foreach (var item in sa.SampleApplicationProcesses.OrderBy(a => a.Order))
                    Process.Add(new Sam_EngineerProcessVM(item));
            this.Process = Process;
        }

        public Sam_EngineerVM(Model.SampleApplication sa, bool Quote)
        {
            List<Sam_EngineerProcessVM> Process = new List<Sam_EngineerProcessVM>();
            ICollection<int> MaterialId = new List<int>();

            this.ProductNumber = sa.RequestQuotation.PartCustomer;
            //this.MachineID = sa.RequestQuotation.RequestQuotationEngineer.TypeMachineryID_FK;//TODO
            this.PresentationId = sa.RequestQuotation.RequestQuotationMaterialData.Cat_RQ_PresentationId_FK;
            this.ArrangementId = sa.RequestQuotation.RequestQuotationMaterialData.Cat_RQ_ArrangementId_FK;
            this.PackagingId = sa.RequestQuotation.RequestQuotationMaterialData.Cat_RQ_PackagingId_FK;
            this.SpecialRequirements = sa.RequestQuotation.RequestQuotationMaterialData.SpecialRequirements;            

            //Material
            foreach (var item in sa.RequestQuotation.RQ_PurchasesItem)
                MaterialId.Add(item.RQ_MaterialID_FK);
            this.MaterialsId = MaterialId;

            //ProcessRequired
            foreach (var item in sa.RequestQuotation.RQ_ProcessItem.OrderBy(a => a.Order))
                Process.Add(new Sam_EngineerProcessVM(item));
            this.Process = Process;
        }

        public Sam_EngineerVM() { }
    }
}