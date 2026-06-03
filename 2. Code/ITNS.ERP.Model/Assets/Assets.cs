using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Assets : CommonTableTrackingWithId
    {
        public Assets()
        {
            this.AssetDevaluations = new HashSet<AssetDevaluations>();
            this.AssetsTemExist = new HashSet<AssetsTemExist>();
            this.AssetsServices = new HashSet<AssetsServices>();
            this.AssetsFile = new HashSet<AssetsFile>();
        }
        public int Folio { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int Cat_DepartmentId_FK { get; set; }
        public int Cat_LocationId_FK { get; set; }
        public int Cat_AssetClassificationId_FK { get; set; }
        public int AssetsManagerId_FK { get; set; }
        public string Name { get; set; }
        public string LabelNumber { get; set; }
        public string SerieNumber { get; set; }
        public string EconomicNumber { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public string Comment { get; set; }
        public int? Re_ReceptionItemId_FK { get; set; }
        public int Sys_AssetsStatusId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public string ExtraField1 { get; set; }
        public string ExtraField2 { get; set; }
        public string ExtraField3 { get; set; }
        public string ExtraField4 { get; set; }
        public int Warehouse_LotItem_Folio { get; set; }///Este sera el padre del lote
        public string ExtraField5 { get; set; }
        public string ExtraField6 { get; set; }
        #region origen
        public string PurchaseOrder { get; set; }
        public string Invoice { get; set; }
        public decimal OriginalValue { get; set; }
        public DateTime DateAdquire { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public int Cat_ProviderId_FK { get; set; }
        #endregion

        #region Depretation
        public DateTime LeavingDate { get; set; }
        public DateTime StartDepreciationDate { get; set; }
        public decimal BookValue { get; set; }
        public decimal DevaluationComulative { get; set; }
        public int MonthUser { get; set; }
        public string DepreciationMethod { get; set; }
        #endregion

        #region Baja
        public string Invoice_Folio { get; set; }
        public string Deregister_Comment { get; set; }
        public int? Deregister_Status { get; set; }
        public int? Deregister_UserAutoriceId_FK { get; set; }
        public DateTime? Deregister_Autorice_Date { get; set; }

        public int? TypeDeregister { get; set; }
        #endregion

        public virtual Company Company { get; set; }
        public virtual Department Department { get; set; }
        public virtual Location Location { get; set; }
        public virtual AssetClassification AssetClassification { get; set; }
        public virtual AssetsManagers UserManager { get; set; }
        public virtual Account Account { get; set; }
        public virtual ReceptionItem ReceptionItem { get; set; }
        public virtual Article Article { get; set; }
        public virtual AssetsStatus AssetsStatus { get; set; }

        public virtual Currency Currency { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual TypeOfAssetDisposal TypeOfAssetDisposal { get; set; }
        public virtual ICollection<AssetDevaluations> AssetDevaluations { get; set; }
        public virtual ICollection<AssetsTemExist> AssetsTemExist { get; set; }
        public virtual ICollection<AssetsServices> AssetsServices { get; set; }
        public virtual ICollection<AssetsFile> AssetsFile { get; set; }
    }
}
