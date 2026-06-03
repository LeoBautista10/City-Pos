namespace ITNS.ERP.Model
{
    public class RequestQuotationMaterialData:CommonTableTracking
    {
        public RequestQuotationMaterialData() { }

        public int RequestQuotationID_FK { get; set; } 
        public int Admin_UserId_FK { get; set; }
        public int NumberPresentationPieces { get; set; } 
        public int Cat_RQ_ApplicationId_FK { get; set; }
        public string Material01 { get; set; }
        public string Material02 { get; set; }
        public string Material03 { get; set; }
        public bool WorkingConditions { get; set; }
        public string Description { get; set; } 
        public int UnitOfMeasureID_FK { get; set; }
        public bool Adhesive { get; set; } 
        public int? Cat_RQ_AdhesiveBaseId_FK { get; set; } 
        public int? Cat_RQ_AdhesiveTypeId_FK { get; set; } 
        public int? Cat_RQ_TypeSupportId_FK { get; set; } 
        public int? Cat_RQ_AdhesiveAreaId_FK { get; set; }
        public int QtyMonthly { get; set; }
        public int QtyAnnual { get; set; }
        public bool SingleManufacture { get; set; }
        public bool ManufacturingProgram { get; set; }
        public int TimeReqInProduction { get; set; }
        public int NumberOfSamplesForApproval { get; set; } 
        public int Cat_RQ_BusinessTypeId_FK { get; set; }
        public bool IsDeliveredDraw { get; set; }
        public bool IsDeliveredSample { get; set; }
        public bool IsDeliveredTemplate { get; set; }
        public string CurrentReview { get; set; }
        public string MaterialSpecifications { get; set; }
        public string ApplicableStandardInt { get; set; } 
        public int Cat_RQ_ToleranceId_FK { get; set; } 
        public int Cat_RQ_TypeMarketId_FK { get; set; } 
        public int Cat_RQ_PresentationId_FK { get; set; }
        public bool IsDesvirado { get; set; } 
        public int Cat_RQ_ArrangementId_FK { get; set; } 
        public int Cat_RQ_PackagingId_FK { get; set; }
        public bool RoHS { get; set; }
        public bool REACH { get; set; }
        public bool IMDS { get; set; }
        public bool UL { get; set; } 
        public int Cat_RQ_PPAPId_FK { get; set; }
        public bool APQP { get; set; }
        public bool CertificateMaterials { get; set; }
        public bool DimensionalReport { get; set; } 
        public int Cat_RQ_LabelIRGSAId_FK { get; set; }
        public bool MasterLabel { get; set; } 
        public int Cat_RQ_TypeFlooringId_FK { get; set; } 
        public int Cat_RQ_TypeBoxId_FK { get; set; }
        public bool PackingList { get; set; }
        public string PartSAI { get; set; }
        public bool Returned { get; set; }
        public int Cat_RQ_DesignBasisId_FK { get; set; }
        public string SpecialRequirements { get; set; }
        public int NumberPiecesToDimension { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
        public virtual User User { get; set; }
        public virtual RQ_Application RQ_Application { get; set; }
        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
        public virtual RQ_AdhesiveBase RQ_AdhesiveBase { get; set; }
        public virtual RQ_AdhesiveType RQ_AdhesiveType { get; set; }
        public virtual RQ_TypeSupport RQ_TypeSupport { get; set; }
        public virtual RQ_AdhesiveArea RQ_AdhesiveArea { get; set; }
        public virtual RQ_BusinessType RQ_BusinessType { get; set; }
        public virtual RQ_Tolerance RQ_Tolerance { get; set; }
        public virtual RQ_TypeMarket RQ_TypeMarket { get; set; }
        public virtual RQ_Presentation RQ_Presentation { get; set; }
        public virtual RQ_Arrangement RQ_Arrangement { get; set; }
        public virtual RQ_Packaging RQ_Packaging { get; set; }
        public virtual RQ_PPAP RQ_PPAP { get; set; }
        public virtual RQ_LabelIRGSA RQ_LabelIRGSA { get; set; }
        public virtual RQ_TypeFlooring RQ_TypeFlooring { get; set; }
        public virtual RQ_TypeBox RQ_TypeBox { get; set; }
        public virtual RQ_DesignBasis RQ_DesignBasis { get; set; }
    }
}
