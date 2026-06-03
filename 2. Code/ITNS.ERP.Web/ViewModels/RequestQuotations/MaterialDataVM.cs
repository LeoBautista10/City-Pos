using ITNS.ERP.Model;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using ITNS.ERP.Web.Validations.RequestQuotations;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.RequestQuotations
{
    public class MaterialDataVM
    {
        public int? NumberPresentationPieces { get; set; }
        public int? ApplicationID { get; set; }
        public bool? WorkingConditions { get; set; }
        public string Description { get; set; }
        public int? UnitOfMeasureID { get; set; }
        public bool? Adhesive { get; set; }
        public int? BaseAdhesiveID { get; set; }
        public int? TypeAdhesiveID { get; set; }
        public int? TypeSupportID { get; set; }
        public int? AdhesiveAreaID { get; set; }
        public int? QtyMonthly { get; set; }
        public int? QtyAnnual { get; set; }
        public bool? Manufacture { get; set; }
        public bool? SingleManufacture { get; set; }
        public bool? ManufacturingProgram { get; set; }
        public int? TimeReqInProduction { get; set; }
        public int? NumberOfSamplesForApproval { get; set; }
        public int? BusinessTypeID { get; set; }
        public int? DesignBasis { get; set; }
        public bool? IsDeliveredDraw { get; set; }
        public bool? IsDeliveredSample { get; set; }
        public bool? IsDeliveredTemplate { get; set; }
        public string CurrentReview { get; set; }
        public string MaterialSpecifications { get; set; }
        public string ApplicableStandardInt { get; set; }
        public int? ToleranceID { get; set; }
        public int? TypeMarketID { get; set; }
        public int? PresentationID { get; set; }
        public bool? IsDesvirado { get; set; }
        public int? ArrangementID { get; set; }
        public int? PackagingID { get; set; }
        public bool? RoHS { get; set; }
        public bool? REACH { get; set; }
        public bool? IMDS { get; set; }
        public bool? UL { get; set; }
        public int? PPAPID { get; set; }
        public bool? APQP { get; set; }
        public bool? CertificateMaterials { get; set; }
        public bool? DimensionalReport { get; set; }
        public int? LabelID { get; set; }
        public bool? MasterLabel { get; set; }
        public int? TypeFlooringID { get; set; }
        public int? TypeBoxID { get; set; }
        public bool? PackingList { get; set; }
        public string PartSAI { get; set; }
        public bool? Returned { get; set; }
        public string SpecialRequirements { get; set; }
        public int? NumberPiecesToDimension { get; set; }
        public List<MaterialDataMaterialVM> Materials { get; set; }


        public MaterialDataVM(RequestQuotation rq)
        {
            this.NumberPresentationPieces = rq.RequestQuotationMaterialData.NumberPresentationPieces;
            this.ApplicationID = rq.RequestQuotationMaterialData.Cat_RQ_ApplicationId_FK;
            this.WorkingConditions = rq.RequestQuotationMaterialData.WorkingConditions;
            this.Description = rq.RequestQuotationMaterialData.Description;
            this.UnitOfMeasureID = rq.RequestQuotationMaterialData.UnitOfMeasureID_FK;
            this.BusinessTypeID = rq.RequestQuotationMaterialData.Cat_RQ_BusinessTypeId_FK;
            this.DesignBasis = rq.RequestQuotationMaterialData.Cat_RQ_DesignBasisId_FK;
            this.QtyMonthly = rq.RequestQuotationMaterialData.QtyMonthly;
            this.QtyAnnual = rq.RequestQuotationMaterialData.QtyAnnual;
            this.TimeReqInProduction = rq.RequestQuotationMaterialData.TimeReqInProduction;
            this.NumberOfSamplesForApproval = rq.RequestQuotationMaterialData.NumberOfSamplesForApproval;
            this.Adhesive = rq.RequestQuotationMaterialData.Adhesive;
            this.Manufacture = rq.RequestQuotationMaterialData.ManufacturingProgram;
            this.SpecialRequirements = rq.RequestQuotationMaterialData.SpecialRequirements;
            //Information Adhesive
            this.BaseAdhesiveID = rq.RequestQuotationMaterialData.Cat_RQ_AdhesiveBaseId_FK;
            this.TypeAdhesiveID = rq.RequestQuotationMaterialData.Cat_RQ_AdhesiveTypeId_FK;
            this.TypeSupportID = rq.RequestQuotationMaterialData.Cat_RQ_TypeSupportId_FK;
            this.AdhesiveAreaID = rq.RequestQuotationMaterialData.Cat_RQ_AdhesiveAreaId_FK;
            //IsDelivered
            this.IsDeliveredDraw = rq.RequestQuotationMaterialData.IsDeliveredDraw;
            this.IsDeliveredSample = rq.RequestQuotationMaterialData.IsDeliveredSample;
            this.IsDeliveredTemplate = rq.RequestQuotationMaterialData.IsDeliveredTemplate;
            //
            this.CurrentReview = rq.RequestQuotationMaterialData.CurrentReview;
            this.MaterialSpecifications = rq.RequestQuotationMaterialData.MaterialSpecifications;
            this.ApplicableStandardInt = rq.RequestQuotationMaterialData.ApplicableStandardInt;
            this.ToleranceID = rq.RequestQuotationMaterialData.Cat_RQ_ToleranceId_FK;
            this.TypeMarketID = rq.RequestQuotationMaterialData.Cat_RQ_TypeMarketId_FK;
            //Information Package
            this.PresentationID = rq.RequestQuotationMaterialData.Cat_RQ_PresentationId_FK;
            this.IsDesvirado = rq.RequestQuotationMaterialData.IsDesvirado;
            this.ArrangementID = rq.RequestQuotationMaterialData.Cat_RQ_ArrangementId_FK;
            this.PackagingID = rq.RequestQuotationMaterialData.Cat_RQ_PackagingId_FK;
            //Information Legal
            this.RoHS = rq.RequestQuotationMaterialData.RoHS;
            this.REACH = rq.RequestQuotationMaterialData.REACH;
            this.IMDS = rq.RequestQuotationMaterialData.IMDS;
            this.UL = rq.RequestQuotationMaterialData.UL;
            //DocumentsForApproval
            this.PPAPID = rq.RequestQuotationMaterialData.Cat_RQ_PPAPId_FK;
            this.APQP = rq.RequestQuotationMaterialData.APQP;
            this.CertificateMaterials = rq.RequestQuotationMaterialData.CertificateMaterials;
            this.DimensionalReport = rq.RequestQuotationMaterialData.DimensionalReport;
            this.NumberPiecesToDimension = rq.RequestQuotationMaterialData.NumberPiecesToDimension;
            //Identification Requirements
            this.LabelID = rq.RequestQuotationMaterialData.Cat_RQ_LabelIRGSAId_FK;
            this.MasterLabel = rq.RequestQuotationMaterialData.MasterLabel;
            //Requirements Shipping
            this.TypeFlooringID = rq.RequestQuotationMaterialData.Cat_RQ_TypeFlooringId_FK;
            this.TypeBoxID = rq.RequestQuotationMaterialData.Cat_RQ_TypeBoxId_FK;
            this.PackingList = rq.RequestQuotationMaterialData.PackingList;
            this.PartSAI = rq.RequestQuotationMaterialData.PartSAI;

            List<MaterialDataMaterialVM> Materials = new List<MaterialDataMaterialVM>();
            if (rq.RQ_MaterialDataMaterial != null)
                foreach (var item in rq.RQ_MaterialDataMaterial)
                    Materials.Add(new MaterialDataMaterialVM(item));
            this.Materials = Materials;

            this.Returned = rq.RequestQuotationMaterialData.Returned;
        }

        public MaterialDataVM() { }
    }
}