
using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Asset
{
    public class AssetVM : IValidatableObject
    {
        public AssetVM() 
        {
            this.DateAdquire = DateTime.Now;
            this.LeavingDate = DateTime.Now;
            this.StartDepreciationDate = DateTime.Now;
        }

        
        public int? Id { get; set; }
        public int? Folio { get; set; }

        public int? CompanyId { get; set; }
        public string Company { get; set; }
        public int? WarehouseId { get; set; }
        public int? DepartmentId { get; set; }
        public string Department { get; set; }
        public int? LocationId { get; set; }
        public string Location { get; set; }
        public int? AssetClassificationId { get; set; }
        public string AssetClassification { get; set; }
        public int? Admin_UserManagerId { get; set; }
        public string Admin_UserManager { get; set; }
        public int? AssetManagerId { get; set; }
        public string AssetManager { get; set; }


        public string Name { get; set; }
        public string LabelNumber { get; set; }
        public string SerieNumber { get; set; }
        public string EconomicNumber { get; set; }
        public int? AccountId { get; set; }
        public string Account { get; set; }
        public string Comment { get; set; }
        public int? ReceptionItemId { get; set; }
        public int? AssetsStatusId { get; set; }
        public string AssetsStatus { get; set; }
        public int? ArticleId { get; set; }
        public string ExtraField1 { get; set; }
        public string ExtraField2 { get; set; }
        public string ExtraField3 { get; set; }
        public string ExtraField4 { get; set; }
        public string ExtraField5 { get; set; }
        public string ExtraField6 { get; set; }
        #region origen
        public string PurchaseOrder { get; set; }
        public string Invoice { get; set; }
        public HttpPostedFileBase pdf { get; set; }
        public HttpPostedFileBase xml { get; set; }
        public HttpPostedFileBase FileDown { get; set; }
        public bool  AnyXML { get; set; }
        public bool AnyPDF { get; set; }
        public string Url { get; set; }
        public string UrlXML { get; set; }
        public string UrlFileDown { get; set; }
        public decimal? OriginalValue { get; set; }
        public DateTime? DateAdquire { get; set; }
        public int? CurrencyId { get; set; }
        public string Currency { get; set; }
        public int? ProviderId { get; set; }
        #endregion

        #region Depretation
        public DateTime? LeavingDate { get; set; }
        public DateTime? StartDepreciationDate { get; set; }
        public decimal? BookValue { get; set; }
        public decimal? DevaluationComulative { get; set; }
        public decimal? Devaluation { get; set; }
        public decimal? Pending { get; set; }
        public int? MonthPending { get; set; }
        public int? MonthUser { get; set; }
        public string DepreciationMethod { get; set; }
        public DateTime? MonthsToDepreciate { get; set; }
        #endregion

        public string Provider  { get; set; }
        public string Reception { get; set; }
        public decimal? Quantity { get; set; } 
        public string CreatedDate { get; set; }
        public string Brand { get; set; }
        public List<AssetDevVM> AssetDev { get; set; }
        public List<AssetTemExistVM> AssetTemExist { get; set; }

        #region TempExist 
        public int? Or_DepartmentId { get; set; }
        public string Or_Department { get; set; }
        public int? Or_LocationId { get; set; }
        public string Or_Location { get; set; }
        public int? Or_Admin_UserManagerId { get; set; }
        public string Or_Admin_UserManager { get; set; }
        public string TermExtComment { get; set; }
        public int? Des_DepartmentId { get; set; }
        public string Des_Department { get; set; }
        public int? Des_LocationId { get; set; }
        public string Des_Location { get; set; } 
        public int? Des_Admin_UserManagerId { get; set; }
        public string Des_Admin_UserManager { get; set; }

        public string UserAutorice { get; set; }
        public DateTime? Return_Date { get; set; }
        public DateTime? Autorice_Date { get; set; }
        #endregion

        #region Baja
        public string Invoice_Folio { get; set; }
        public string Deregister_Comment { get; set; }
        public int? Deregister_Status { get; set; }
        public int? Deregister_UserAutoriceId { get; set; }
        public DateTime? Deregister_Autorice_Date { get; set; }
        public bool Autorice { get; set; } = false;
        public int? TypeDeregister { get; set; }

        public string TypeDeregisterString { get; set; }

        #endregion

        public int LotItemId { get; set; }
        public decimal ItemAverageCost { get; set; }
        public bool found { get; set; }
        public bool pdfDelete { get; set; } = false;
        public bool xmlDelete { get; set; } = false;
        public AssetVM(Assets a, bool index)
        {
            this.Id = a.Id;
            this.Folio = a.Folio;
            this.CompanyId = a.Cat_CompanyId_FK;
            this.Company = a.Company.Name;
            this.DepartmentId = a.Cat_DepartmentId_FK;
            this.Department = a.Department.Name;
            this.LocationId = a.Cat_LocationId_FK;
            this.Location = a.Location.Name;
            this.AssetClassificationId = a.Cat_AssetClassificationId_FK;
            this.AssetClassification = a.AssetClassification.Name;
             this.Admin_UserManagerId = a.AssetsManagerId_FK;
            this.Admin_UserManager = a.UserManager.Name;
            this.AssetManagerId = a.AssetsManagerId_FK;
            this.AssetManager = a.UserManager.Name;

            this.Name = a.Name;
            this.LabelNumber = a.LabelNumber;
            this.SerieNumber = a.SerieNumber;
            this.EconomicNumber = a.EconomicNumber;
            this.AccountId = a.Cat_AccountId_FK;
            this.Comment = a.Comment;
            this.ReceptionItemId = a.Re_ReceptionItemId_FK;
            this.AssetsStatusId = a.Sys_AssetsStatusId_FK;
            this.AssetsStatus = a.AssetsStatus.Name;
            this.ArticleId = a.Cat_ArticleId_FK;

            this.PurchaseOrder = a.PurchaseOrder;
            this.Invoice = a.Invoice;
            this.OriginalValue = a.OriginalValue;
            this.DateAdquire = a.DateAdquire;
            this.CurrencyId = a.Cat_CurrencyId_FK;
            this.Currency = a.Currency.Code;
            this.ProviderId = a.Cat_ProviderId_FK;
            this.Provider = a.Provider.Name;

            this.LeavingDate = a.LeavingDate;
            this.StartDepreciationDate = a.StartDepreciationDate;
            this.BookValue = a.BookValue;
            this.DevaluationComulative = a.DevaluationComulative+ a.AssetDevaluations.Where(w => w.DateApplication != null).Sum(s => s.Devaluation);
            this.Devaluation = a.AssetDevaluations.Where(w => w.DateApplication != null).Sum(s => s.Devaluation);
            this.Pending = this.OriginalValue - (this.Devaluation+(this.OriginalValue-this.BookValue));
            this.MonthPending = a.AssetDevaluations.Where(w => w.DateApplication == null).Count();
            this.MonthUser = a.MonthUser;
            this.DepreciationMethod = a.DepreciationMethod;
            this.ExtraField1 = a.ExtraField1;
            this.ExtraField2 = a.ExtraField2;
            this.ExtraField3 = a.ExtraField3;
            this.ExtraField4 = a.ExtraField4;
            this.ExtraField5 = a.ExtraField5;
            this.ExtraField6 = a.ExtraField6;
            if (a.ReceptionItem != null)
            {
                this.Name = string.Format("{0} | {1}", a.ReceptionItem.PurchaseOrderItem.Article.Code, a.ReceptionItem.PurchaseOrderItem.Article.Name);
                this.PurchaseOrder = string.Format("{0}{1}", a.ReceptionItem.Reception.Company.CompanyStartFolio.PrefixPurchaseOrder, a.ReceptionItem.PurchaseOrderItem.PurchaseOrder.Folio);
                this.Reception = string.Format("{0}{1}", a.ReceptionItem.Reception.Company.CompanyStartFolio.PrefixReception, a.ReceptionItem.Reception.Folio);
                this.Invoice = "";
                foreach (var pp in a.ReceptionItem.PurchaseOrderItem.PurchaseOrder.PPInvoiceOC)
                {
                    if (pp.PPInvoice.Complement == false)
                        this.Invoice += pp.PPInvoice.InvoiceFolio + " | ";
                }
            }

            this.CreatedDate = a.Created_Date.ToString();

            AssetDev = new List<AssetDevVM>();

            //foreach (var ad in a.AssetDevaluations)
            //    AssetDev.Add(new AssetDevVM(ad));

            #region TemExit
            this.AssetTemExist = new List<AssetTemExistVM>();
            foreach (var ad in a.AssetsTemExist)
                AssetTemExist.Add(new AssetTemExistVM(ad));

            if (a.AssetsTemExist.Any(at => at.Active))
            {
                var TermExt = a.AssetsTemExist.Where(w => w.Active).FirstOrDefault();

                this.Or_DepartmentId = TermExt.Ori_Cat_DepartmentId_FK;
                this.Or_Department = TermExt.Ori_Department.Name;
                this.Or_LocationId = TermExt.Ori_Cat_LocationId_FK;
                this.Or_Location = TermExt.Ori_Location.Name;
                this.Or_Admin_UserManagerId = TermExt.Ori_AssetsManagerId_FK;
                this.Or_Admin_UserManager = TermExt.Ori_UserManager.Name;

                this.Des_DepartmentId = TermExt.Des_Cat_DepartmentId_FK;
                this.Des_Department = TermExt.Des_Department.Name;
                this.Des_LocationId = TermExt.Des_Cat_LocationId_FK;
                this.Des_Location = TermExt.Des_Location.Name;
                this.Des_Admin_UserManagerId = TermExt.Des_AssetsManagerId_FK;
                this.Des_Admin_UserManager = TermExt.Des_UserManager.Name;

                this.Autorice_Date = TermExt.Autorice_Date;
                this.Return_Date = TermExt.Return_Date;
                this.UserAutorice = TermExt.UserAutorice != null ? TermExt.UserAutorice.FullName : "";
                this.TermExtComment = TermExt.Comment;
            }
            else
            {
                this.Or_Department = a.Department.Name;
                this.Or_Location = a.Location.Name;
                this.Or_Admin_UserManager = a.UserManager.Name;

            }
            #endregion

            #region Baja
            this.Invoice_Folio = a.Invoice_Folio;
            this.Deregister_Comment = a.Deregister_Comment;
            this.Deregister_Status = a.Deregister_Status;
            this.Deregister_UserAutoriceId = a.Deregister_UserAutoriceId_FK;
            this.Deregister_Autorice_Date = a.Deregister_Autorice_Date;
            this.TypeDeregister = a.TypeDeregister;
            this.TypeDeregisterString = a.TypeOfAssetDisposal?.Name;
            #endregion



            if ( a.Warehouse_LotItem_Folio != 0)
            {
                using (ERPContext Context = new ERPContext())
                {
                    var wli = Context.Warehouse_LotItem.Where(w => w.Folio == a.Warehouse_LotItem_Folio).FirstOrDefault();

                    var child = Helpers.Utilities.GetLotItemChildrens(wli, wli.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK).ToList();

                    this.LotItemId = child != null ? child.FirstOrDefault().Id : wli.Id;
                }
            }
            this.Brand = a.ExtraField6;
            this.AnyPDF = a.AssetsFile.Any(x => !x.IsXML);
        }
        public AssetVM( Assets a)
        {
           
            this.Id = a.Id;
            this.Folio = a.Folio;
            this.CompanyId = a.Cat_CompanyId_FK;
            this.Company = a.Company.Name;
            this.DepartmentId = a.Cat_DepartmentId_FK;
            this.Department = a.Department.Name;
            this.LocationId = a.Cat_LocationId_FK;
            this.Location = a.Location.Name;
            this.AssetClassificationId = a.Cat_AssetClassificationId_FK;
            this.AssetClassification = a.AssetClassification.Name;
             this.Admin_UserManagerId = a.AssetsManagerId_FK;
            this.Admin_UserManager = a.UserManager.Name;


            this.Name = a.Name;
            this.LabelNumber = a.LabelNumber;
            this.SerieNumber = a.SerieNumber;
            this.EconomicNumber = a.EconomicNumber;
            this.AccountId = a.Cat_AccountId_FK;
            this.Comment = a.Comment;
            this.ReceptionItemId = a.Re_ReceptionItemId_FK;
            this.AssetsStatusId = a.Sys_AssetsStatusId_FK;
            this.AssetsStatus = a.AssetsStatus.Name;
            this.ArticleId = a.Cat_ArticleId_FK;
             
            this.PurchaseOrder = a.PurchaseOrder;
            this.Invoice = a.Invoice;
            this.OriginalValue = a.OriginalValue;
            this.DateAdquire = a.DateAdquire;
            this.CurrencyId = a.Cat_CurrencyId_FK;
            this.Currency = a.Currency.Code;
            this.ProviderId = a.Cat_ProviderId_FK;
            this.Provider = a.Provider.Name; 

            this.LeavingDate = a.LeavingDate;
            this.StartDepreciationDate = a.StartDepreciationDate;
            this.BookValue = a.BookValue;
            this.DevaluationComulative = a.DevaluationComulative;
            this.MonthUser = a.MonthUser;
            this.DepreciationMethod = a.DepreciationMethod;

            this.ExtraField1 = a.ExtraField1;
            this.ExtraField2 = a.ExtraField2;
            this.ExtraField3 = a.ExtraField3;
            this.ExtraField4 = a.ExtraField4;
            this.ExtraField5 = a.ExtraField5;
            this.ExtraField6 = a.ExtraField6;
            if (a.ReceptionItem != null)
            {
                this.Name = string.Format("{0} | {1}", a.ReceptionItem.PurchaseOrderItem.Article.Code, a.ReceptionItem.PurchaseOrderItem.Article.Name);
                this.PurchaseOrder = string.Format("{0}{1}", a.ReceptionItem.Reception.Company.CompanyStartFolio.PrefixPurchaseOrder, a.ReceptionItem.PurchaseOrderItem.PurchaseOrder.Folio);
                this.Reception = string.Format("{0}{1}", a.ReceptionItem.Reception.Company.CompanyStartFolio.PrefixReception, a.ReceptionItem.Reception.Folio);
                this.Invoice = "";
                foreach (var pp in a.ReceptionItem.PurchaseOrderItem.PurchaseOrder.PPInvoiceOC)
                {
                    if (pp.PPInvoice.Complement == false)
                        this.Invoice += pp.PPInvoice.InvoiceFolio + " | ";
                }
            }

            this.CreatedDate = a.Created_Date.ToString();

            AssetDev = new List<AssetDevVM>();

            foreach (var ad in a.AssetDevaluations)
                AssetDev.Add(new AssetDevVM(ad));

            #region TemExit
            this.AssetTemExist = new List<AssetTemExistVM>();
            foreach (var ad in a.AssetsTemExist)
                AssetTemExist.Add(new AssetTemExistVM(ad));

            if (a.AssetsTemExist.Any(at=> at.Active))
            {
                var TermExt = a.AssetsTemExist.Where(w => w.Active).FirstOrDefault();

                this.Or_DepartmentId = TermExt.Ori_Cat_DepartmentId_FK;
                this.Or_Department = TermExt.Ori_Department.Name;
                this.Or_LocationId = TermExt.Ori_Cat_LocationId_FK;
                this.Or_Location = TermExt.Ori_Location.Name;
                this.Or_Admin_UserManagerId = TermExt.Ori_AssetsManagerId_FK;
             this.Or_Admin_UserManager = TermExt.Ori_UserManager.Name;
                 
                this.Des_DepartmentId = TermExt.Des_Cat_DepartmentId_FK;
                this.Des_Department = TermExt.Des_Department.Name;
                this.Des_LocationId = TermExt.Des_Cat_LocationId_FK;
                this.Des_Location = TermExt.Des_Location.Name;
                this.Des_Admin_UserManagerId = TermExt.Des_AssetsManagerId_FK;
                this.Des_Admin_UserManager = TermExt.Des_UserManager.Name;

                this.Autorice_Date = TermExt.Autorice_Date;
                this.Return_Date = TermExt.Return_Date;
                this.UserAutorice = TermExt.UserAutorice != null ? TermExt.UserAutorice.FullName : "";
                this.TermExtComment = TermExt.Comment;
            }
            else
            { 
                this.Or_Department = a.Department.Name; 
                this.Or_Location = a.Location.Name;  
                this.Or_Admin_UserManager = a.UserManager.Name;

            }
            #endregion

            #region Baja
            this.Invoice_Folio = a.Invoice_Folio;
            this.Deregister_Comment = a.Deregister_Comment;
            this.Deregister_Status = a.Deregister_Status;
            this.Deregister_UserAutoriceId  = a.Deregister_UserAutoriceId_FK;
            this.Deregister_Autorice_Date = a.Deregister_Autorice_Date;
            this.TypeDeregister = a.TypeDeregister;
            this.TypeDeregisterString = a.TypeOfAssetDisposal?.Name;
            #endregion
            this.Brand = a.ExtraField6;
            this.AnyXML = a.AssetsFile.Any(x => x.IsXML);
            this.AnyPDF = a.AssetsFile.Any(x => !x.IsXML);
        }

        public AssetVM(ReceptionItem a)
        {
            this.Id = a.Id; 
            this.CompanyId = a.Reception.Cat_CompanyId_FK; 
               
            this.Name = string.Format("{0} | {1}", a.PurchaseOrderItem.Article.Code, a.PurchaseOrderItem.Article.Name);
            this.SerieNumber = a.NoSerialized;
          
            this.ReceptionItemId = a.Id; 
            this.ArticleId = a.PurchaseOrderItem.Cat_ArticleId_FK.Value;
            this.Currency = a.PurchaseOrderItem.PurchaseOrder.Quotation.Currency.Code; 
            this.PurchaseOrder = string.Format("{0}{1}", a.Reception.Company.CompanyStartFolio.PrefixPurchaseOrder, a.PurchaseOrderItem.PurchaseOrder.Folio);
            this.Reception = string.Format("{0}{1}", a.Reception.Company.CompanyStartFolio.PrefixReception, a.Reception.Folio); 
            foreach (var pp in a.PurchaseOrderItem.PurchaseOrder.PPInvoiceOC)
            {
                if(pp.PPInvoice.Complement==false)
                this.Invoice += pp.PPInvoice.InvoiceFolio +" | " ;
            }
            if(this.Invoice=="" || this.Invoice == null)
            this.Invoice = "NA";
            this.DateAdquire = a.Created_Date;
            this.CurrencyId = a.PurchaseOrderItem.PurchaseOrder.Quotation.Cat_CurrencyId_FK; 
            this.ProviderId = a.PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK;
            this.Provider = string.Format("{0} | {1}", a.PurchaseOrderItem.PurchaseOrder.Provider.Code, a.PurchaseOrderItem.PurchaseOrder.Provider.Name);
            this.Quantity = a.ToReceive;
            this.OriginalValue = decimal.Round(a.PurchaseOrderItem.UnitCost * a.ToReceive * a.Reception.ExchangeRate, 6);
            this.BookValue = decimal.Round(a.PurchaseOrderItem.UnitCost * a.ToReceive * a.Reception.ExchangeRate,6);
            this.LeavingDate = DateTime.Now;
            this.StartDepreciationDate = DateTime.Now;

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new AssetVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }


        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.ArticleId)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.DepartmentId)] = Resource.Department,
                [MemberInfoGetting.GetMemberName(() => this.Department)] = Resource.Department,
                [MemberInfoGetting.GetMemberName(() => this.LocationId)] = Resource.Location,
                [MemberInfoGetting.GetMemberName(() => this.Location)] = Resource.Location,
                [MemberInfoGetting.GetMemberName(() => this.AssetClassificationId)] = Resource.AssetClassification,
                [MemberInfoGetting.GetMemberName(() => this.AssetClassification)] = Resource.AssetClassification,
                [MemberInfoGetting.GetMemberName(() => this.CurrencyId)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.Currency)] = Resource.Currency,
                [MemberInfoGetting.GetMemberName(() => this.Admin_UserManagerId)] = Resource.UserInCharge,
                [MemberInfoGetting.GetMemberName(() => this.Admin_UserManager)] = Resource.UserInCharge,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.LabelNumber)] = Resource.LabelNumber,
                [MemberInfoGetting.GetMemberName(() => this.SerieNumber)] = Resource.NoSerie,
                [MemberInfoGetting.GetMemberName(() => this.EconomicNumber)] = Resource.EconomicNumber,
                [MemberInfoGetting.GetMemberName(() => this.AccountId)] = Resource.Account,
                [MemberInfoGetting.GetMemberName(() => this.Account)] = Resource.Account,
                [MemberInfoGetting.GetMemberName(() => this.PurchaseOrder)] = Resource.PurchaseOrder,
                [MemberInfoGetting.GetMemberName(() => this.ExtraField1)] =string.Format("{0} 1", Resource.ExtraField),
                [MemberInfoGetting.GetMemberName(() => this.ExtraField2)] = string.Format("{0} 2", Resource.ExtraField),
                [MemberInfoGetting.GetMemberName(() => this.ExtraField3)] = string.Format("{0} 3", Resource.ExtraField),
                [MemberInfoGetting.GetMemberName(() => this.Comment)] = Resource.Comments,
                [MemberInfoGetting.GetMemberName(() => this.AssetsStatus)] = string.Format("{0} {1}",Resource.Asset,Resource.Status),

                
                [MemberInfoGetting.GetMemberName(() => this.Invoice)] = Resource.Invoice,
                [MemberInfoGetting.GetMemberName(() => this.OriginalValue)] = string.Format("{0} {1}", Resource.Original, Resource.Value),
                [MemberInfoGetting.GetMemberName(() => this.DateAdquire)] = Resource.AcquisitionDate,
                
                [MemberInfoGetting.GetMemberName(() => this.ProviderId)] = Resource.Provider,
                [MemberInfoGetting.GetMemberName(() => this.CurrencyId)] = Resource.Currency,

                [MemberInfoGetting.GetMemberName(() => this.LeavingDate)] = Resource.LeavingDate,
                [MemberInfoGetting.GetMemberName(() => this.StartDepreciationDate)] = Resource.StartDepreciationDate,
                [MemberInfoGetting.GetMemberName(() => this.BookValue)] = Resource.BookValue,
                [MemberInfoGetting.GetMemberName(() => this.DevaluationComulative)] = Resource.DevaluationComulative,
                [MemberInfoGetting.GetMemberName(() => this.MonthsToDepreciate)] = Resource.MonthsToDepreciate,
                [MemberInfoGetting.GetMemberName(() => this.MonthUser)] = Resource.MonthsToDepreciate,


            };

            return Dic;
        }

    }

    public class AssetDevVM
    {
        public AssetDevVM() { }
        public int Id { get; set; }
        public int AssetsId  { get; set; }

        public string LabelNumber { get; set; }
        public string type { get; set; }
        public string Name { get; set; }
        public int Folio { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Devaluation { get; set; }
        public decimal AccumulateDevaluation { get; set; }
        public decimal ValueBooks { get; set; }
        public DateTime? DateApplication { get; set; }
        public string PolFolio { get; set; }
        public int PolId { get; set; }

        public AssetDevVM(AssetDevaluations a) {

            this.type = a.Assets.AssetClassification.Name;
            this.Id = a.Id;
            this.Name = a.Assets.Name;
            this.LabelNumber = a.Assets.LabelNumber;
            this.Folio = a.Assets.Folio;
            this.AssetsId = a.AssetsId_FK;
            this.Year = a.Year;
            this.Month = a.Month;
            this.Devaluation = a.Devaluation;
            this.AccumulateDevaluation = a.AccumulateDevaluation;
            this.ValueBooks = a.ValueBooks;
            this.DateApplication = a.DateApplication;

            if (a.Assets.Company.SyncPOL.Any(w => w.Sys_PolicyProcessTypeId_FK == 700 && w.Concept.Contains(a.Month+"-"+a.Year)  &&  w.SyncPOLDetail.Any(s => s.Account.Id == a.Assets.Cat_AccountId_FK)))
            {
                var pol = a.Assets.Company.SyncPOL.Where(w => w.Sys_PolicyProcessTypeId_FK == 700 && w.Concept.Contains(a.Month + "-" + a.Year) && w.SyncPOLDetail.Any(s => s.Account.Id == a.Assets.Cat_AccountId_FK))
                    .FirstOrDefault();
                this.PolFolio = pol.Folio+"";
                this.PolId = pol.Id;
            }

        }

    }


    public class AssetDevGroupVM
    {
        public AssetDevGroupVM() { }  
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Devaluation { get; set; } 
        public DateTime DateApplication { get; set; } 

    }
    public class AssetTemExistVM
    {
        public AssetTemExistVM() { }
        public int AssetsId { get; set; }  

        public int? Or_DepartmentId { get; set; }
        public string Or_Department { get; set; }
        public int? Or_LocationId { get; set; }
        public string Or_Location { get; set; }
        public int? Or_Admin_UserManagerId { get; set; }
        public string Or_Admin_UserManager { get; set; }

        public int? Des_DepartmentId { get; set; }
        public string Des_Department { get; set; }
        public int? Des_LocationId { get; set; }
        public string Des_Location { get; set; }
        public int? Des_Admin_UserManagerId { get; set; }
        public string Des_Admin_UserManager { get; set; }

        public string UserAutorice { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? Return_Date { get; set; }
        public DateTime? Autorice_Date { get; set; }
        public DateTime? Modified_Date { get; set; }

        public string Comment { get; set; }
        public bool Active { get; set; }

        public AssetTemExistVM(AssetsTemExist a)
        {

            this.AssetsId = a.AssetsId_FK;

            this.Or_DepartmentId = a.Ori_Cat_DepartmentId_FK;
            this.Or_Department = a.Ori_Department.Name;
            this.Or_LocationId = a.Ori_Cat_LocationId_FK;
            this.Or_Location = a.Ori_Location.Name;
            this.Or_Admin_UserManagerId = a.Ori_AssetsManagerId_FK;
            this.Or_Admin_UserManager = a.Ori_UserManager.Name;


            this.Des_DepartmentId = a.Des_Cat_DepartmentId_FK;
            this.Des_Department = a.Des_Department.Name;
            this.Des_LocationId = a.Des_Cat_LocationId_FK;
            this.Des_Location = a.Des_Location.Name;
            this.Des_Admin_UserManagerId = a.Des_AssetsManagerId_FK;
            this.Des_Admin_UserManager = a.Des_UserManager.Name;

            this.Autorice_Date = a.Autorice_Date;
            this.Return_Date = a.Return_Date;
            this.Active = a.Active;
            this.CreateDate = a.Created_Date;
            if (a.Autorice_Date != null)
            {
                this.UserAutorice = a.UserAutorice != null ? a.UserAutorice.FullName : "";
            }
            if(!a.Active) 
                this.Modified_Date = a.Modified_Date;
            this.Comment = a.Comment;

        }

    }
}