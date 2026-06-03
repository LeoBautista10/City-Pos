using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.DataToSync;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Catalog; 
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ArticleController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<ArticleProviderAgreement> _ArticleProviderAgreementRepository;
        private readonly IEntityBaseRepository<ArticleCustomer> _ArticleCustumerRepository;
        private readonly IEntityBaseRepository<ArticlePrice> _ArticlePriceRepository;
        private readonly IEntityBaseRepository<ArticleTypeProduct> _ArticleTypeProductRepository;
        private readonly IEntityBaseRepository<ArticleProductSpecification> _ArticleProductSpecificationRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<WarehouseTypeProduct> _WarehouseTypeProductRepository;
        private readonly IEntityBaseRepository<ProviderGroup> _ProviderGroupRepository;
        private readonly IEntityBaseRepository<ArticleImage> _ArticleImageRepository;
        private readonly IEntityBaseRepository<ArticleFile> _ArticleFileRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasurerepository;
        private readonly IEntityBaseRepository<Company> _Companyrepository;
        private readonly IEntityBaseRepository<ArticleExtraField> _ArticleExtraFieldRepository;
        private readonly IEntityBaseRepository<ArticleTaxes> _ArticleTaxesRepository;
        private readonly IEntityBaseRepository<ArticleComponent> _ArticleComponentRepository;
        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;
        private readonly IEntityBaseRepository<Label_Icon> _Label_IconRepository;
        private readonly IEntityBaseRepository<Label_ArtIcon> _Label_ArtIconRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly IDataToSync _IDataToSync;
        private readonly IEntityBaseRepository<PriceList> _PriceListRepository;
        private readonly IEntityBaseRepository<PriceListItems> _PriceListItemsRepository;
        private readonly IEntityBaseRepository<ExtraField> _ExtraFieldRepository;
        private readonly IEntityBaseRepository<Class> _ClassRepository;
        private readonly IEntityBaseRepository<ItemBarcodes> _ItemBarcodesRepository;
        #endregion

        #region Constructor 
        public ArticleController(
            IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<ArticleProviderAgreement> ArticleProviderAgreementRepository
            , IEntityBaseRepository<ArticleCustomer> ArticleCustumerRepository
            , IEntityBaseRepository<ArticlePrice> ArticlePriceRepository
            , IEntityBaseRepository<ArticleTypeProduct> ArticleTypeProductRepository
            , IEntityBaseRepository<ArticleProductSpecification> ArticleProductSpecificationRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<WarehouseTypeProduct> WarehouseTypeProductRepository
            , IEntityBaseRepository<ProviderGroup> ProviderGroupRepository
            , IEntityBaseRepository<ArticleImage> ArticleImageRepository
            , IEntityBaseRepository<ArticleFile> ArticleFileRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasurerepository
            , IEntityBaseRepository<Company> Companyrepository
            , IEntityBaseRepository<ArticleExtraField> ArticleExtraFieldRepository
            , IEntityBaseRepository<ArticleTaxes> ArticleTaxesRepository
            , IEntityBaseRepository<ArticleComponent> ArticleComponentRepository
            , INotificationServices NotificationServices
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IEntityBaseRepository<Label_Icon> Label_IconRepository
            , IEntityBaseRepository<Label_ArtIcon> Label_ArtIconRepository
            , IComboBox IComboBox
            ,IUnitOfWork unitOfWork
            , IDataToSync iDataToSync
            , IEntityBaseRepository<PriceList> PriceListRepository
            , IEntityBaseRepository<PriceListItems> PriceListItemsRepository
            , IEntityBaseRepository<ExtraField> ExtraFieldRepository
            , IEntityBaseRepository<Class> ClassRepository
            , IEntityBaseRepository<ItemBarcodes> ItemBarcodesRepository

            ) : base(unitOfWork)
        {
            _ArticleComponentRepository = ArticleComponentRepository;
            _ArticleRepository = ArticleRepository;
            _ArticleProviderAgreementRepository = ArticleProviderAgreementRepository;
            _ArticleCustumerRepository = ArticleCustumerRepository;
            _ArticlePriceRepository = ArticlePriceRepository;
            _ArticleTypeProductRepository = ArticleTypeProductRepository;
            _ArticleProductSpecificationRepository = ArticleProductSpecificationRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _WarehouseTypeProductRepository = WarehouseTypeProductRepository;
            _ProviderGroupRepository = ProviderGroupRepository;
            _IComboBox = IComboBox;
            _ArticleImageRepository = ArticleImageRepository;
            _ArticleFileRepository = ArticleFileRepository;
            _ParameterRepository= ParameterRepository;
            _UnitOfMeasurerepository = UnitOfMeasurerepository;
            _Companyrepository = Companyrepository;
            _ArticleExtraFieldRepository = ArticleExtraFieldRepository;
            _ArticleTaxesRepository = ArticleTaxesRepository;
            _NotificationServices = NotificationServices;
            _IDataToSync = iDataToSync;
            _UserGroupRepository = UserGroupRepository;
            _Label_IconRepository = Label_IconRepository;
            _Label_ArtIconRepository = Label_ArtIconRepository;
            _PriceListRepository = PriceListRepository;
            _PriceListItemsRepository = PriceListItemsRepository;
            _ExtraFieldRepository = ExtraFieldRepository;
            _ClassRepository = ClassRepository;
            _ItemBarcodesRepository = ItemBarcodesRepository;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {

            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Detail";
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            int page = 1;

            ICollection<ArticleVM> Result = new List<ArticleVM>();
            try
            {




                #region ExtraField
                var EsxtraFieldData = _ExtraFieldRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Catalog_Code == "CA001" && 
                                                                        a.Active && a.Filter)
                                                           .AsNoTracking()
                                                           .ToList();


                //var EsxtraFieldData1 = _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId
                //    , i => i.ExtraField.Select(s => s.TypeField))
                //    .ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active && s.Filter);

                foreach (var C in EsxtraFieldData)
                {
                    EF.Add(new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    });
                }
                #endregion
            }
            catch { }

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId,true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId,true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId,true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);


            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.Cl6 = _IComboBox.GetArt_Classification_6(CurrentCompanyId, true);
            ViewBag.Cl7 = _IComboBox.GetArt_Classification_7(CurrentCompanyId, true);
            ViewBag.Cl8 = _IComboBox.GetArt_Classification_8(CurrentCompanyId, true);
            ViewBag.Cl9 = _IComboBox.GetArt_Classification_9(CurrentCompanyId, true);
            ViewBag.Cl10 = _IComboBox.GetArt_Classification_10(CurrentCompanyId, true);
            ViewBag.Cl11 = _IComboBox.GetArt_Classification_11(CurrentCompanyId, true);
            ViewBag.Cl12 = _IComboBox.GetArt_Classification_12(CurrentCompanyId, true);
            ViewBag.Cl13 = _IComboBox.GetArt_Classification_13(CurrentCompanyId, true);
            ViewBag.Cl14 = _IComboBox.GetArt_Classification_14(CurrentCompanyId, true);
            ViewBag.Cl15 = _IComboBox.GetArt_Classification_15(CurrentCompanyId, true);
            ViewBag.CreArticle = _IComboBox.GetCreArticle(true);


            var model = new PaginateVM<ArticleVM>(Result, page, totalPages, pageSize, TotalRecords);

            ViewBag.EXtraField = EF;
            return View(model);
        }

        [HttpPost]
        public ActionResult IndexData(int? Type, int? Class, int? Group, int? SubgroupId, int? TypeProduct, int? Article, int? Brand, string JsonExtraField, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5,
                                      int? Cl6, int? Cl7, int? Cl8, int? Cl9, int? Cl10, int? Cl11, int? Cl12, int? Cl13, int?  Cl14, int? Cl15, bool? Active, int? Group3Id, string Name, int page = 1)
        {

            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Detail";
            
            int pageSize = 100;

            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            ICollection<ArticleVM> Result = new List<ArticleVM>();
            try
            {


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var Data = _ArticleRepository.GetArticles(CurrentCompanyId, Type, Class, Group, SubgroupId, TypeProduct, Article, Brand, Cl1, Cl2, Cl3, Cl4, Cl5, 
                                                          Cl6, Cl7, Cl8, Cl9, Cl10, Cl11, Cl12, Cl13, Cl14, Cl15, Active, users, Group3Id,null, Name);


                int totalRecords = Data.Count();
                int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var pageItems = Data
                    .Include(a => a.Type)
                    .Include(a => a.Class)
                    .Include(a => a.ArticleTypeProduct)
                    .Include(a=> a.SubGroup.Group)
                    .Include(a => a.SubGroup)
                    .Include(a => a.ThirdGroup)
                    .Include(a => a.Company)
                    .Include(a => a.UnitOfMeasure)
                    .Include(a => a.Cat_Brand)
                    .Include(a=>a.Classification_1)
                    .Include(a => a.Classification_2)
                    .Include(a => a.Classification_3)
                    .Include(a => a.Classification_4)
                    .Include(a => a.Classification_5)
                    .Include(a => a.Classification_6)
                    .Include(a => a.Classification_7)
                    .Include(a => a.Classification_8)
                    .Include(a => a.Classification_9)
                    .Include(a => a.Classification_10)
                    .Include(a => a.Classification_11)
                    .Include(a => a.Classification_12)
                    .OrderBy(a => a.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToList();

                Result = pageItems
                    .AsParallel()
                    .Select(item => new ArticleVM(item, true))
                    .ToList();


                var model = new PaginateVM<ArticleVM>(Result, page, totalPages, pageSize, totalRecords);


                ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
                ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
                ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
                ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
                ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
                ViewBag.EXtraField = EF;
                ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
                ViewBag.Group2 = SubgroupId;
                ViewBag.Group3 = Group3Id;


                ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

                ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
                ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
                ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
                ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
                ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

                ViewBag.Cl6 = _IComboBox.GetArt_Classification_6(CurrentCompanyId, true);
                ViewBag.Cl7 = _IComboBox.GetArt_Classification_7(CurrentCompanyId, true);
                ViewBag.Cl8 = _IComboBox.GetArt_Classification_8(CurrentCompanyId, true);
                ViewBag.Cl9 = _IComboBox.GetArt_Classification_9(CurrentCompanyId, true);
                ViewBag.Cl10 = _IComboBox.GetArt_Classification_10(CurrentCompanyId, true);
                ViewBag.Cl11 = _IComboBox.GetArt_Classification_11(CurrentCompanyId, true);
                ViewBag.Cl12 = _IComboBox.GetArt_Classification_12(CurrentCompanyId, true);
                ViewBag.Cl13 = _IComboBox.GetArt_Classification_13(CurrentCompanyId, true);
                ViewBag.Cl14 = _IComboBox.GetArt_Classification_14(CurrentCompanyId, true);
                ViewBag.Cl15 = _IComboBox.GetArt_Classification_15(CurrentCompanyId, true);
                ViewBag.CreArticle = _IComboBox.GetCreArticle(true);


                return Json(model);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public ActionResult GetExcelArticle(int? Type, int? Class, int? Group, int? SubgroupId, int? TypeProduct, int? Article, int? Brand, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5,
                                            int? Cl6, int? Cl7, int? Cl8, int? Cl9, int? Cl10, int? Cl11, int? Cl12, int? Cl13, int? Cl14, int? Cl15, bool? Active, int? Group3)
        {
            try
            {


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var GetArticle = _ArticleRepository.GetArticles(CurrentCompanyId, Type, Class, Group, SubgroupId, TypeProduct, Article, Brand, Cl1, Cl2, Cl3, Cl4, Cl5,
                                                                Cl6, Cl7, Cl8, Cl9, Cl10, Cl11, Cl12, Cl13, Cl14, Cl15, Active, users, Group3).AsNoTracking().ToList();

                string FileName = string.Format(Resource.Article);

                string c1 = ViewBag.Classification1;
                string c2 = ViewBag.Classification2;
                string c3 = ViewBag.Classification3;
                string c4 = ViewBag.Classification4;
                string c5 = ViewBag.Classification5;
                string c8 = ViewBag.Classification8;
                string c9 = ViewBag.Classification9;
                string c10 = ViewBag.Classification10;
                string c11 = ViewBag.Classification11;
                string c12 = ViewBag.Classification12;
                string c13 = ViewBag.Classification13;
                string c14 = ViewBag.Classification14;

                var FileBytes = Web.Helpers.DownloadReports.Catalog.ItemsReports.GetExcelItemsServer(GetArticle, c1, c2, c3, c4, c5, c8, c9, c10, c11, c12, c13, c14);



                if (FileBytes == null)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR-Llego nulo");
                    return Content("No file name provided");

                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Regresado archivo excel");
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

                }
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }
        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Write";
            var CompanySystemAlteration = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId, a => a.CompanySystemAlteration).CompanySystemAlteration;
            bool IsEnglish= CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;
            ArticleVM vm = new ArticleVM
            {
                Sys_ManageSellercenter = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.SellerCenter,
                CodeAutogenerate = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Article,
                SAT_ProdServ_Key = IsEnglish ? "1" : null,
                SAT_ProdServ_KeyDescription= IsEnglish ? "No Tax" : null
            };
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.Article);
            ViewBag.Action = "Create";
            #region ExtraField
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            foreach (var C in _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.ExtraField.Select(s => s.TypeField)).ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active))
            {
                EF.Add(new ExtraFieldVM(C));
            }
            ViewBag.EXtraField = EF;
            #endregion
            GetViewbags();


            return View("Article", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ArticleVM vm, List<HttpPostedFileBase> fileToUploadValidationTypeProyect, List<HttpPostedFileBase> fileToUploadValidationTypeProyectPdf)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.AutoGenerate = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Article;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();

            try
            {
                if (ViewBag.Branch && ViewBag.AutoGenerate)
                {
                    Regex regex = new Regex("[a-zA-Z]");
                    List<int> list = _ArticleRepository.GetAll()
                    .Where(w => w.Cat_CompanyId_FK == CurrentCompanyId)
                    .ToList()
                    .Where(w => !regex.IsMatch(w.Code))
                    .Select(s => int.Parse(s.Code))
                    .ToList();

                    int newcode = list.Any() ? list.Max() + 1 : 1;
                    vm.Code = newcode.ToString();
                }
                else
                {
                    if (vm.Code != null)
                    {
                        if (_ArticleRepository.CodeExists(CurrentCompanyId, vm.Code, null))
                            ModelState.AddModelError("Code", Resource.CodeExists);
                    }
                    else
                    {
                        ModelState.AddModelError("Code", Resource.Required);
                    }
                }


                #region ExtraField 
                if (vm.JsonExtraField != null && vm.JsonExtraField != "")
                {
                    var values = JsonConvert.DeserializeObject<Dictionary<string, string>>(vm.JsonExtraField);
                    foreach (var C in _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.ExtraField.Select(s => s.TypeField)).ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active))
                    {
                        ExtraFieldVM E = new ExtraFieldVM(C);
                        E.DefaultValue = values.FirstOrDefault(w => w.Key == E.Code).Value;
                        if (E.Requerid && (E.DefaultValue == "" || E.DefaultValue == null))
                            ModelState.AddModelError(E.Code, Resource.Required);
                        EF.Add(E);
                    }
                }
                #endregion

                if (ModelState.IsValid)
                {

                    vm.Code = vm.CodeAutogenerate ? _ArticleRepository.NextCode(CurrentCompanyId).ToString() : vm.Code;

                    Article NewArticle = new Article();
                    NewArticle.UpdateArticle(vm, CurrentCompanyId, CurrentUserId, true);

                    #region Provider Add To Group
                    if (vm.AgreementItem != null)
                    {
                        if (vm.AgreementItem.Count > 0)
                        {
                            foreach (var item in vm.AgreementItem)
                            {
                                var ProviderGroup = _ProviderGroupRepository.GetSingle(a => a.Cat_ProviderId_FK == item.ProviderId && a.Cat_GroupId_FK == vm.GroupId);
                                if (ProviderGroup == null)
                                {
                                    ProviderGroup NewProviderGroup = new ProviderGroup();
                                    NewProviderGroup.AddProviderGroup(item.ProviderId.Value, vm.GroupId.Value, CurrentUserId);

                                    _ProviderGroupRepository.Add(NewProviderGroup);
                                }
                            }
                        }
                    }
                    #endregion


                    #region Add Component
                    if (vm.Article != null && vm.TypeProduct.Value==7)
                    {
                        decimal Cost = 0;
                        if (vm.Article.Count > 0)
                        {
                            foreach (var item in vm.Article)
                            {
                                ArticleComponent AC = new ArticleComponent();
                                AC.Soon_ArticleId_FK = item.ArticleId.Value;
                                AC.Price = item.Cost;
                                AC.Quantity = item.Quantity;
                                AC.Created_Date = DateTime.Now;
                                AC.Created_User = CurrentUserId;
                                Cost += item.Cost.Value;
                                NewArticle.ParentArticleComponent.Add(AC);
                            }
                            NewArticle.AverageCost = Cost;
                        }
                    }
                    #endregion


                    #region Add LabelInfo
                    if (vm.LabelInfo != null )
                    {
                        if (vm.LabelInfo.Label_DesingId_FK > 0)
                        {
                            Label_Info lbl = new Label_Info();
                            lbl.Label_DesingId_FK = vm.LabelInfo.Label_DesingId_FK.Value;
                            lbl.DirecctionProv = vm.LabelInfo.DirecctionProv;
                            lbl.DirecctionAc = vm.LabelInfo.DirecctionAc;
                            lbl.Den_Distin = vm.LabelInfo.Den_Distin;
                            lbl.Conteint = vm.LabelInfo.Conteint;
                            lbl.Register = vm.LabelInfo.Register;
                            lbl.Import = vm.LabelInfo.Import;
                            lbl.Leyend = vm.LabelInfo.Leyend;
                            lbl.Den_General = vm.LabelInfo.Den_General;
                            lbl.Import_String = vm.LabelInfo.Import_String;
                            lbl.Leyend_String = vm.LabelInfo.Leyend_String;
                            lbl.Quantity = vm.LabelInfo.Quantity;
                            lbl.QuantityBox = vm.LabelInfo.QuantityBox;
                            lbl.Created_Date = DateTime.Now;
                            lbl.Created_User = CurrentUserId;


                            NewArticle.Label_Info.Add(lbl);
                        }
                        if (vm.LabelInfo.labelIcon != null)
                            if (vm.LabelInfo.labelIcon.Count() > 0)
                            {
                                foreach (var i in vm.LabelInfo.labelIcon)
                                {
                                    Label_ArtIcon AI = new Label_ArtIcon();
                                    AI.Cat_Label_IconId_FK = i;
                                    AI.Created_Date = DateTime.Now;
                                    AI.Created_User = CurrentUserId;
                                    NewArticle.Label_ArtIcon.Add(AI);
                                }
                            }
                    }
                    #endregion

                    #region ExtraField  
                    foreach (var C in EF)
                    {
                        ArticleExtraField E = new ArticleExtraField
                        {
                            Value = C.DefaultValue,
                            Cat_ExtraFieldId_FK = C.Id,
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId
                        };
                        NewArticle.ArticleExtraField.Add(E);
                    }
                    #endregion

                    _ArticleRepository.Add(NewArticle);
                    _unitOfWork.Commit();

                    #region Upload Images
                    if (fileToUploadValidationTypeProyect != null)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", NewArticle.Id.ToString());
                        Directory.CreateDirectory(pathString);
                        DateTime DateNow = DateTime.Now;

                        string Date = string.Format("{0}_{1}_{2}_{3}_{4}_", DateNow.Day, DateNow.Month, DateNow.Year, DateNow.Hour, DateNow.Minute);

                        //ruta a alamcenar los files->>CurrentPathFiles/CurrentCompanyId/"Article"/ArticleId/name_image.png  

                        ICollection<ArticleImage> articleImages = new List<ArticleImage>();
                        foreach (var itemFile in fileToUploadValidationTypeProyect)
                        {
                            if (itemFile != null)
                            {
                                string FileName = Date + Path.GetFileName(itemFile.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                itemFile.SaveAs(physicalPath);

                                ArticleImage img = new ArticleImage
                                {
                                    ArticleId_FK = NewArticle.Id,
                                    NameFile = FileName,
                                    Active = true,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };

                                _ArticleImageRepository.Add(img);
                            
                            }
                        }
                    }
                    #endregion

                    #region UploadPdf
                    if (fileToUploadValidationTypeProyectPdf != null)
                    {

                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", NewArticle.Id.ToString());

                        Directory.CreateDirectory(pathString);

                        DateTime DateNow = DateTime.Now;
                        string Date = string.Format("{0}_{1}_{2}_{3}_{4}_", DateNow.Day, DateNow.Month, DateNow.Year, DateNow.Hour, DateNow.Minute);


                        ICollection<ArticleFile> articleFile = new List<ArticleFile>();
                        int fileIndex = 0;
                        foreach (var itemFile in fileToUploadValidationTypeProyectPdf)
                        {
                            fileIndex++;
                            if (itemFile != null)
                            {

                                string FileName = Date + Path.GetFileName(itemFile.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);

                                
                                
                                    itemFile.SaveAs(physicalPath);

                                    ArticleFile pdf = new ArticleFile
                                    {
                                        ItemId_Fk = NewArticle.Id,
                                        Name = FileName,
                                        Created_User = CurrentUserId,
                                        Created_Date = DateTime.Now
                                    };

                                    _ArticleFileRepository.Add(pdf);
                                
                            }
                        }
                    }
                            
                    #endregion

                    _unitOfWork.Commit();

                    var ItemData = _ArticleRepository.GetSingle(a => a.Id == NewArticle.Id && a.Cat_CompanyId_FK==CurrentCompanyId,b=>b.ArticleTypeProduct.Select(c=>c.TypeProduct));

                    if (ItemData != null)
                    {
                        if(ItemData.ArticleTypeProduct.Any(a => a.TypeProduct.DoTheProductsNeedAuthorization))//fala aqui 
                        {

                            ItemData.Active = false;
                            _ArticleRepository.Edit(ItemData);
                            _unitOfWork.Commit();
                            _NotificationServices.NewItemIndirect(NewArticle.Id);
                        }

                        if (ItemData.ArticleTypeProduct.Any(a=>a.Sys_TypeProductId_FK==1 || a.Sys_TypeProductId_FK==2))
                            ItemAddToPriceLists(NewArticle.Id, (vm.PriceItem.Any(a => a.Active)?vm.PriceItem.Where(a => a.Active).First().Price.Value: 99999));
                        
                    }





                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Article, NewArticle.Id, CurrentUserId, CurrentCompanyId);



                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.Article);
            ViewBag.Action = "Create";
            ViewBag.EXtraField = EF;


            GetViewbags();
            return View("Article", vm);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;

            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            ArticleVM vm = new ArticleVM();
            try
            {
                var Article = _ArticleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Article == null)
                    return RedirectToAction("Index");

                vm = new ArticleVM(Article)
                {
                    PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", Article.Id.ToString()),
                    CodeAutogenerate = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Article
                };
               
                foreach (var C in _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.ExtraField.Select(s => s.TypeField)).ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active))
                {
                    var AEF = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id);
                    ExtraFieldVM E = new ExtraFieldVM(C);
                    if (AEF != null)
                    {
                        E.AEF_Id = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Id;
                        E.DefaultValue = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Value; 
                    }
                    EF.Add(E);
                }

            }
            catch { return RedirectToAction("Index"); }

            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry( true);
            ViewBag.Title = Resource.Edit + " " + Resource.Article + ": " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.EXtraField = EF;
            GetViewbags();
            return View("Article", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ArticleVM vm, List<HttpPostedFileBase> fileToUploadValidationTypeProyect, List<HttpPostedFileBase> fileToUploadValidationTypeProyectPdf)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();

            try
            {
                var Article = _ArticleRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Article == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (vm.Code != null)
                    if (_ArticleRepository.CodeExists(CurrentCompanyId ,Article.Code, Article.Id))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                #region ExtraField 
                if (vm.JsonExtraField != null && vm.JsonExtraField != "")
                {
                    var values = JsonConvert.DeserializeObject<Dictionary<string, string>>(vm.JsonExtraField);
                    foreach (var C in _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.ExtraField.Select(s => s.TypeField)).ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active))
                    {
                        ExtraFieldVM E = new ExtraFieldVM(C);
                        E.DefaultValue = values.FirstOrDefault(w => w.Key == E.Code).Value;
                        if (E.Requerid && (E.DefaultValue == "" || E.DefaultValue == null))
                            ModelState.AddModelError(E.Code, Resource.Required);
                        EF.Add(E);
                    }
                }
                #endregion

                

               if (ModelState.IsValid)
                {
                    _ArticleProviderAgreementRepository.DeleteWhere(a => a.Cat_ArticleId_FK == Article.Id);
                    _ArticleProductSpecificationRepository.DeleteWhere(a => a.Cat_ArticleId_FK == Article.Id);
                    _Label_ArtIconRepository.DeleteWhere(a => a.Cat_ArticleId_FK == Article.Id);
                    _ItemBarcodesRepository.DeleteWhere(a => a.Cat_ItemId_FK == Article.Id);
                    #region WarehouseItem

                    #region To Deactivate
                    if (vm.WarehouseIds == null || vm.WarehouseIds.Count() == 0)
                    {
                        foreach (var item in _WarehouseItemRepository.FindBy(a => a.Cat_ArticleId_FK == Article.Id))
                            item.ActiveWarehouseItem(false, CurrentUserId);
                    }
                    else
                    {
                        var ToDeactivate = Article.WarehouseItem.Where(a => !vm.WarehouseIds.Contains(a.WHS_WarehouseId_FK));
                        foreach (var item in ToDeactivate)
                            item.ActiveWarehouseItem(false, CurrentUserId);
                    }

                    if (vm.ValueTaxesIds != null)
                    {
                        if (vm.ValueTaxesIds.Count() != 0)
                        {
                            _ArticleTaxesRepository.DeleteWhere(a => a.Cat_ArticleId_FK == Article.Id);

                            _unitOfWork.Commit();

                            foreach (var item in vm.ValueTaxesIds)
                            {
                                Article.ArticleTaxes.Add(new ArticleTaxes()
                                {
                                    Cat_ValueTaxesId_FK = item
                                    ,
                                    Created_User = CurrentUserId
                                    ,
                                    Created_Date = DateTime.Now
                                });
                            }
                        }
                        else
                        {
                            if (Article.ArticleTaxes.Any())
                                _ArticleTaxesRepository.DeleteWhere(a => a.Cat_ArticleId_FK == Article.Id);

                        }
                    }
                    else
                    {
                        if (Article.ArticleTaxes.Any())
                            _ArticleTaxesRepository.DeleteWhere(a => a.Cat_ArticleId_FK == Article.Id);

                    }
                    #endregion

                    #region To Active
                    if (vm.WarehouseIds != null)
                    {
                        foreach (var item in vm.WarehouseIds)
                        {
                            var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.Cat_ArticleId_FK == Article.Id && a.WHS_WarehouseId_FK == item);
                            if (WarehouseItem != null)
                                WarehouseItem.ActiveWarehouseItem(true, CurrentUserId);
                            else
                            {
                                WarehouseItem NewWarehouseItem = new WarehouseItem();
                                NewWarehouseItem.AddWarehouseItem(item, Article.Id, 0, CurrentUserId);

                                _WarehouseItemRepository.Add(NewWarehouseItem);
                            }
                        }
                    }
                    #endregion

                    #endregion

                    #region To Deactivate Price List
                    if (vm.PriceItem != null)
                        foreach (var item in vm.PriceItem.Where(a => !a.Active))
                            _ArticleCustumerRepository.DeleteWhere(a => a.Cat_ArticlePriceId_FK == item.Id);
                    #endregion


                    #region Add LabelInfo
                    if (vm.LabelInfo != null)
                    {
                        if (vm.LabelInfo.Label_DesingId_FK > 0)
                        {
                            if (Article.Label_Info.Count() > 0)
                            {
                                Label_Info lbl = Article.Label_Info.FirstOrDefault();
                                lbl.Label_DesingId_FK = vm.LabelInfo.Label_DesingId_FK.Value; 
                                lbl.DirecctionProv = vm.LabelInfo.DirecctionProv; 
                                lbl.DirecctionAc = vm.LabelInfo.DirecctionAc;
                                lbl.Den_Distin = vm.LabelInfo.Den_Distin;
                                lbl.Den_General = vm.LabelInfo.Den_General;
                                lbl.Conteint = vm.LabelInfo.Conteint;
                                lbl.Register = vm.LabelInfo.Register;
                                lbl.Import = vm.LabelInfo.Import;
                                lbl.Leyend = vm.LabelInfo.Leyend;
                                lbl.Import_String = vm.LabelInfo.Import_String;
                                lbl.Leyend_String = vm.LabelInfo.Leyend_String;
                                lbl.Quantity = vm.LabelInfo.Quantity;
                                lbl.QuantityBox = vm.LabelInfo.QuantityBox;
                                lbl.Modified_Date = DateTime.Now;
                                lbl.Modified_User = CurrentUserId;
                            }
                            else
                            {

                                Label_Info lbl = new Label_Info();
                                lbl.Label_DesingId_FK = vm.LabelInfo.Label_DesingId_FK.Value; 
                                lbl.DirecctionProv = vm.LabelInfo.DirecctionProv; 
                                lbl.DirecctionAc = vm.LabelInfo.DirecctionAc;
                                lbl.Den_Distin = vm.LabelInfo.Den_Distin;
                                lbl.Den_General = vm.LabelInfo.Den_General;
                                lbl.Conteint = vm.LabelInfo.Conteint;
                                lbl.Register = vm.LabelInfo.Register;
                                lbl.Import = vm.LabelInfo.Import;
                                lbl.Leyend = vm.LabelInfo.Leyend;
                                lbl.Import_String = vm.LabelInfo.Import_String;
                                lbl.Leyend_String = vm.LabelInfo.Leyend_String;
                                lbl.Quantity = vm.LabelInfo.Quantity;
                                lbl.QuantityBox = vm.LabelInfo.QuantityBox;
                                lbl.Created_Date = DateTime.Now;
                                lbl.Created_User = CurrentUserId;
                                Article.Label_Info.Add(lbl);
                            }
                        }

                        if (vm.LabelInfo.labelIcon != null)
                            if (vm.LabelInfo.labelIcon.Count() > 0)
                            {
                                foreach (var i in vm.LabelInfo.labelIcon)
                                {
                                    Label_ArtIcon AI = new Label_ArtIcon();
                                    AI.Cat_Label_IconId_FK = i;
                                    AI.Created_Date = DateTime.Now;
                                    AI.Created_User = CurrentUserId;
                                    Article.Label_ArtIcon.Add(AI);
                                }
                            }
                    }
                    #endregion

                    _ArticleTypeProductRepository.DeleteWhere(a => a.Cat_ArticleId_FK == Article.Id);
                    Article.UpdateArticle(vm, CurrentCompanyId, CurrentUserId, false);
                     
                    #region Add Component
                    if (vm.Article != null && vm.TypeProduct.Value == 7)
                    {
                        _ArticleComponentRepository.DeleteWhere(w => w.Parent_ArticleId_FK == vm.Id);
                        _unitOfWork.Commit();
                        decimal Cost = 0;
                        if (vm.Article.Count > 0)
                        {
                            foreach (var item in vm.Article)
                            {
                                ArticleComponent AC = new ArticleComponent();
                                AC.Soon_ArticleId_FK = item.ArticleId.Value;
                                AC.Price = item.Cost;
                                AC.Quantity = item.Quantity;
                                AC.Created_Date = DateTime.Now;
                                AC.Created_User = CurrentUserId;
                                Cost += item.Cost.Value;
                                Article.ParentArticleComponent.Add(AC);
                            }
                            Article.AverageCost = Cost;
                        }
                    }
                    #endregion


                    #region Provider Add To Group
                    if (vm.AgreementItem != null)
                    {
                        if (vm.AgreementItem.Count > 0)
                        {
                            foreach (var item in vm.AgreementItem)
                            {
                                var ProviderGroup = _ProviderGroupRepository.GetSingle(a => a.Cat_ProviderId_FK == item.ProviderId && a.Cat_GroupId_FK == vm.GroupId);
                                if (ProviderGroup == null)
                                {
                                    ProviderGroup NewProviderGroup = new ProviderGroup();
                                    NewProviderGroup.AddProviderGroup(item.ProviderId.Value, vm.GroupId.Value, CurrentUserId);

                                    _ProviderGroupRepository.Add(NewProviderGroup);
                                }
                            }
                        }
                    }
                    #endregion
                     
                    if (fileToUploadValidationTypeProyect != null)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", Article.Id.ToString());
                        Directory.CreateDirectory(pathString);
                        DateTime DateNow = DateTime.Now;

                        string Date = string.Format("{0}_{1}_{2}_{3}_{4}_", DateNow.Day, DateNow.Month, DateNow.Year, DateNow.Hour, DateNow.Minute);

                        //ruta a alamcenar los files->>CurrentPathFiles/CurrentCompanyId/"Article"/ArticleId/name_image.png   

                        foreach (var itemFile in fileToUploadValidationTypeProyect)
                        {
                            if (itemFile != null)
                            {

                                string FileName = Date + Path.GetFileName(itemFile.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                itemFile.SaveAs(physicalPath);

                                ArticleImage img = new ArticleImage
                                {
                                    ArticleId_FK = Article.Id,
                                    NameFile = FileName,
                                    Active = true,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };

                                _ArticleImageRepository.Add(img); 
                            }
                        }
                    }

                    if (fileToUploadValidationTypeProyectPdf != null)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", Article.Id.ToString());
                        Directory.CreateDirectory(pathString);
                        DateTime DateNow = DateTime.Now;

                        string Date = string.Format("{0}_{1}_{2}_{3}_{4}_", DateNow.Day, DateNow.Month, DateNow.Year, DateNow.Hour, DateNow.Minute);

                        //ruta a alamcenar los files->>CurrentPathFiles/CurrentCompanyId/"Article"/ArticleId/name_image.png  

                        ICollection<ArticleFile> articleFile = new List<ArticleFile>();
                        foreach (var itemFile in fileToUploadValidationTypeProyectPdf)
                        {
                            if (itemFile != null)
                            {
                                string FileName = Date + Path.GetFileName(itemFile.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                itemFile.SaveAs(physicalPath);

                                ArticleFile pdf = new ArticleFile
                                {
                                    ItemId_Fk = Article.Id,
                                    Name = FileName,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };

                                _ArticleFileRepository.Add(pdf);

                            }
                        }

                    }

                    #region ExtraField  
                    foreach (var C in EF)
                    {
                        var AEF = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id);
                        if (AEF != null)
                        {
                            AEF.Value = C.DefaultValue;
                            AEF.Modified_Date = DateTime.Now;
                            AEF.Modified_User = CurrentUserId;
                            _ArticleExtraFieldRepository.Edit(AEF);
                        }
                        else
                        {
                            ArticleExtraField E = new ArticleExtraField();
                            E.Value = C.DefaultValue;
                            E.Cat_ExtraFieldId_FK = C.Id;
                            E.Created_Date = DateTime.Now;
                            E.Created_User = CurrentUserId;
                            Article.ArticleExtraField.Add(E);
                        }
                    }
                    #endregion 
                    _ArticleRepository.Edit(Article);
                    _unitOfWork.Commit();
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Article, vm.Id.Value, CurrentUserId, CurrentCompanyId);

                    return RedirectToAction("Index");
                }
            }
            catch(Exception e) { 
                ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Title = Resource.Edit + " " + Resource.Article + ": " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "Edit";

            GetViewbags();
            ViewBag.EXtraField = EF;
           
            return View("Article", vm);
        }

        public ActionResult Detail(int Id)
        {
            ArticleVM vm = new ArticleVM();
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            try
            {
                var Article = _ArticleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Article == null)
                    return RedirectToAction("Index");

                
                vm = new ArticleVM(Article)
                {
                    PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", Article.Id.ToString())
                };

                foreach (var C in _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.ExtraField.Select(s => s.TypeField)).ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active))
                {
                    var AEF = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id);
                    ExtraFieldVM E = new ExtraFieldVM(C);
                    if (AEF != null)
                    {
                        E.AEF_Id = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Id;
                        E.DefaultValue = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Value;
                    }
                    EF.Add(E);
                }
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Title = Resource.Detail + " " + Resource.Article + ": " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "Detail";

     
            ViewBag.EXtraField = EF;

            GetViewbags();
            return View("Article", vm);
        }

        public ActionResult ArticleCustomer()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Article/ArticleCustomer";
            ViewBag.Title = Resource.ArticleCustomerTitle;
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;

            ICollection<ArticleCustumerVM> Result = new List<ArticleCustumerVM>();

            try
            {
                //foreach (var item in _ArticleCustumerRepository.GetArticleCustumer(null, null))
                //    Result.Add(new ArticleCustumerVM(item));
            }
            catch { }

            IEnumerable<int> TypeProductIds = new List<int>()
            {
                2,3,4,7
            };
            
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProductIds, null);
            ViewBag.TypeProduct = CbmTypeProduct;

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ArticleCustomer(int? Customer, int? Article)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Article/ArticleCustomer";
            ViewBag.Title = Resource.ArticleCustomerTitle;
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;

            ICollection<ArticleCustumerVM> Result = new List<ArticleCustumerVM>();

            try
            {
                foreach (var item in _ArticleCustumerRepository.GetArticleCustumer(Customer, Article))
                    Result.Add(new ArticleCustumerVM(item));
            }
            catch { }

            IEnumerable<int> TypeProductIds = new List<int>()
            {
                2,3,4
            };

            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Article = _IComboBox.GetArticleByTypeProduct(CurrentCompanyId, TypeProductIds, null);
            ViewBag.TypeProduct = CbmTypeProduct;

            return View(Result);
        }


        public ActionResult Clone(int Id)
        {
            ArticleVM vm = new ArticleVM();

            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Write";
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            try
            {
                var Article = _ArticleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Article == null)
                    return RedirectToAction("Index");

                vm = new ArticleVM(Article)
                {
                    Code = "",
                    CodeAutogenerate = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Article,
                    Lst_ArticleImage = new List<ArticleImageVM>(),
                    Lst_ArticleFile = new List<ArticleFileVM>()
                    
                };

                foreach (var C in _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.ExtraField.Select(s => s.TypeField)).ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active))
                {
                    var AEF = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id);
                    ExtraFieldVM E = new ExtraFieldVM(C);
                    if (AEF != null)
                    {
                        E.AEF_Id = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Id;
                        E.DefaultValue = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Value;
                    }
                    EF.Add(E);
                }
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.Title = Resource.New + Resource.Article;
            ViewBag.Action = "Create";

            GetViewbags();


            ViewBag.EXtraField = EF;
            return View("Article", vm);
        }

        #endregion

        #region Action Marketing

        public ActionResult IndexM()
        {

            //ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Detail";
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            int pageSize = 0;
            int TotalRecords = 0;
            int totalPages = 0;
            int page = 1;

            ICollection<ArticleVM> Result = new List<ArticleVM>();
            try
            {




                #region ExtraField
                var EsxtraFieldData = _ExtraFieldRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Catalog_Code == "CA001" &&
                                                                        a.Active && a.Filter)
                                                           .AsNoTracking()
                                                           .ToList(); 

                foreach (var C in EsxtraFieldData)
                {
                    EF.Add(new ExtraFieldVM(C)
                    {
                        DefaultValue = ""
                    });
                }
                #endregion
            }
            catch { }

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);


            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
            ViewBag.Cl6 = _IComboBox.GetArt_Classification_6(CurrentCompanyId, true);
            ViewBag.Cl7 = _IComboBox.GetArt_Classification_7(CurrentCompanyId, true);
            ViewBag.Cl8 = _IComboBox.GetArt_Classification_8(CurrentCompanyId, true);
            ViewBag.Cl9 = _IComboBox.GetArt_Classification_9(CurrentCompanyId, true);
            ViewBag.Cl10 = _IComboBox.GetArt_Classification_10(CurrentCompanyId, true);
            ViewBag.Cl11 = _IComboBox.GetArt_Classification_11(CurrentCompanyId, true);
            ViewBag.Cl12 = _IComboBox.GetArt_Classification_12(CurrentCompanyId, true);
            ViewBag.Cl13 = _IComboBox.GetArt_Classification_13(CurrentCompanyId, true);
            ViewBag.Cl14 = _IComboBox.GetArt_Classification_14(CurrentCompanyId, true);
            ViewBag.Cl15 = _IComboBox.GetArt_Classification_15(CurrentCompanyId, true);
            ViewBag.CreArticle = _IComboBox.GetCreArticle(true);


            var model = new PaginateVM<ArticleVM>(Result, page, totalPages, pageSize, TotalRecords);

            ViewBag.EXtraField = EF;
            return View(model);
        }

        [HttpPost]
        public ActionResult IndexDataM(int? Type, int? Class, int? Group, int? SubgroupId, int? TypeProduct, int? Article, int? Brand, string JsonExtraField, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5,
                              int? Cl6, int? Cl7, int? Cl8, int? Cl9, int? Cl10, int? Cl11, int? Cl12, int? Cl13, int? Cl14, int? Cl15, bool? Active, int? Group3Id, string Name, int page = 1)
        {

            //ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Detail";

            int pageSize = 100;

            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            ICollection<ArticleVM> Result = new List<ArticleVM>();
            try
            {


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;

                var Data = _ArticleRepository.GetArticles(CurrentCompanyId, Type, Class, Group, SubgroupId, TypeProduct, Article, Brand, Cl1, Cl2, Cl3, Cl4, Cl5,
                                                          Cl6, Cl7, Cl8, Cl9, Cl10, Cl11, Cl12, Cl13, Cl14, Cl15, Active, users, Group3Id, null, Name);


                int totalRecords = Data.Count();
                int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var pageItems = Data
                    .Include(a => a.Type)
                    .Include(a => a.Class)
                    .Include(a => a.ArticleTypeProduct)
                    .Include(a => a.SubGroup.Group)
                    .Include(a => a.SubGroup)
                    .Include(a => a.ThirdGroup)
                    .Include(a => a.Company)
                    .Include(a => a.UnitOfMeasure)
                    .Include(a => a.Cat_Brand)
                    .Include(a => a.Classification_1)
                    .Include(a => a.Classification_2)
                    .Include(a => a.Classification_3)
                    .Include(a => a.Classification_4)
                    .Include(a => a.Classification_5)
                    .Include(a => a.Classification_6)
                    .Include(a => a.Classification_7)
                    .Include(a => a.Classification_8)
                    .Include(a => a.Classification_9)
                    .Include(a => a.Classification_10)
                    .Include(a => a.Classification_11)
                    .Include(a => a.Classification_12)
                    .OrderBy(a => a.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .AsNoTracking()
                    .ToList();

                Result = pageItems
                    .AsParallel()
                    .Select(item => new ArticleVM(item, true))
                    .ToList();


                var model = new PaginateVM<ArticleVM>(Result, page, totalPages, pageSize, totalRecords);


                ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
                ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
                ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
                ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
                ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
                ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
                ViewBag.EXtraField = EF;
                ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
                ViewBag.Group2 = SubgroupId;
                ViewBag.Group3 = Group3Id;


                ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);

                ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
                ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
                ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
                ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
                ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

                ViewBag.Cl6 = _IComboBox.GetArt_Classification_6(CurrentCompanyId, true);
                ViewBag.Cl7 = _IComboBox.GetArt_Classification_7(CurrentCompanyId, true);
                ViewBag.Cl8 = _IComboBox.GetArt_Classification_8(CurrentCompanyId, true);
                ViewBag.Cl9 = _IComboBox.GetArt_Classification_9(CurrentCompanyId, true);
                ViewBag.Cl10 = _IComboBox.GetArt_Classification_10(CurrentCompanyId, true);
                ViewBag.Cl11 = _IComboBox.GetArt_Classification_11(CurrentCompanyId, true);
                ViewBag.Cl12 = _IComboBox.GetArt_Classification_12(CurrentCompanyId, true);
                ViewBag.Cl13 = _IComboBox.GetArt_Classification_13(CurrentCompanyId, true);
                ViewBag.Cl14 = _IComboBox.GetArt_Classification_14(CurrentCompanyId, true);
                ViewBag.Cl15 = _IComboBox.GetArt_Classification_15(CurrentCompanyId, true);
                ViewBag.CreArticle = _IComboBox.GetCreArticle(true);


                return Json(model);

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        public ActionResult GetExcelArticleM(int? Type, int? Class, int? Group, int? SubgroupId, int? TypeProduct, int? Article, int? Brand, int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5,
                                            int? Cl6, int? Cl7, int? Cl8, int? Cl9, int? Cl10, int? Cl11, int? Cl12, int? Cl13, int? Cl14, int? Cl15, bool? Active, int? Group3)
        {
            try
            {


                var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == CurrentUserId)?.Admin_UserId_FK;
                var GetArticle = _ArticleRepository.GetArticles(CurrentCompanyId, Type, Class, Group, SubgroupId, TypeProduct, Article, Brand, Cl1, Cl2, Cl3, Cl4, Cl5,
                                                                Cl6, Cl7, Cl8, Cl9, Cl10, Cl11, Cl12, Cl13, Cl14, Cl15, Active, users, Group3).AsNoTracking().ToList();

                string FileName = string.Format(Resource.Article);

                string c1 = ViewBag.Classification1;
                string c2 = ViewBag.Classification2;
                string c3 = ViewBag.Classification3;
                string c4 = ViewBag.Classification4;
                string c5 = ViewBag.Classification5;
                string c8 = ViewBag.Classification8;
                string c9 = ViewBag.Classification9;
                string c10 = ViewBag.Classification10;
                string c11 = ViewBag.Classification11;
                string c12 = ViewBag.Classification12;
                string c13 = ViewBag.Classification13;
                string c14 = ViewBag.Classification14;

                var FileBytes = Web.Helpers.DownloadReports.Catalog.ItemsReports.GetExcelItemsServer(GetArticle, c1, c2, c3, c4, c5, c8, c9, c10, c11, c12, c13, c14);



                if (FileBytes == null)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR-Llego nulo");
                    return Content("No file name provided");

                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Regresado archivo excel");
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", FileName));

                }
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }


        public ActionResult EditM(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;

            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();
            ArticleVM vm = new ArticleVM();
            try
            {
                var Article = _ArticleRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Article == null)
                    return RedirectToAction("Index");

                vm = new ArticleVM(Article)
                {
                    PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Articles", Article.Id.ToString()),
                    CodeAutogenerate = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Article
                };

                foreach (var C in _Companyrepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.ExtraField.Select(s => s.TypeField)).ExtraField.Where(s => s.Catalog_Code == "CA001" && s.Active))
                {
                    var AEF = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id);
                    ExtraFieldVM E = new ExtraFieldVM(C);
                    if (AEF != null)
                    {
                        E.AEF_Id = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Id;
                        E.DefaultValue = Article.ArticleExtraField.FirstOrDefault(w => w.Cat_ExtraFieldId_FK == C.Id).Value;
                    }
                    EF.Add(E);
                }

            }
            catch { return RedirectToAction("Index"); }

            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Title = Resource.Edit + " " + Resource.Article + " Marketing: " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "EditM";
            ViewBag.EXtraField = EF;
            GetViewbags();
            return View("ArticleM", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditM(ArticleVM vm, List<HttpPostedFileBase> fileToUploadValidationTypeProyect, List<HttpPostedFileBase> fileToUploadValidationTypeProyectPdf)
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Branch = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            List<ExtraFieldVM> EF = new List<ExtraFieldVM>();

            try
            {
                var Article = _ArticleRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();
                if (Article == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (vm.Code != null)
                    if (_ArticleRepository.CodeExists(CurrentCompanyId, Article.Code, Article.Id))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                 

                var errors = ModelState.Select(a => a.Value.Errors).Where(x => x.Count > 0).ToList();

                if (ModelState.IsValid)
                {

                    Article.Name = vm.Name;
                    Article.NameUS = vm.NameUS;
                    Article.Description = vm.Description;
                    Article.DescriptionUS = vm.DescriptionUS;
                    Article.Modified_Date = DateTime.Now;
                    Article.Modified_User = CurrentUserId; 
                     
                    if (fileToUploadValidationTypeProyect != null)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", Article.Id.ToString());
                        Directory.CreateDirectory(pathString);
                        DateTime DateNow = DateTime.Now;

                        string Date = string.Format("{0}_{1}_{2}_{3}_{4}_", DateNow.Day, DateNow.Month, DateNow.Year, DateNow.Hour, DateNow.Minute);

                        //ruta a alamcenar los files->>CurrentPathFiles/CurrentCompanyId/"Article"/ArticleId/name_image.png   

                        foreach (var itemFile in fileToUploadValidationTypeProyect)
                        {
                            if (itemFile != null)
                            {

                                string FileName = Date + Path.GetFileName(itemFile.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                itemFile.SaveAs(physicalPath);

                                ArticleImage img = new ArticleImage
                                {
                                    ArticleId_FK = Article.Id,
                                    NameFile = FileName,
                                    Active = true,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };

                                _ArticleImageRepository.Add(img);
                            }
                        }
                    }

                    if (fileToUploadValidationTypeProyectPdf != null)
                    {
                        string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", Article.Id.ToString());
                        Directory.CreateDirectory(pathString);
                        DateTime DateNow = DateTime.Now;

                        string Date = string.Format("{0}_{1}_{2}_{3}_{4}_", DateNow.Day, DateNow.Month, DateNow.Year, DateNow.Hour, DateNow.Minute);

                        //ruta a alamcenar los files->>CurrentPathFiles/CurrentCompanyId/"Article"/ArticleId/name_image.png  

                        ICollection<ArticleFile> articleFile = new List<ArticleFile>();
                        foreach (var itemFile in fileToUploadValidationTypeProyectPdf)
                        {
                            if (itemFile != null)
                            {
                                string FileName = Date + Path.GetFileName(itemFile.FileName);
                                var physicalPath = Path.Combine(pathString, FileName);
                                itemFile.SaveAs(physicalPath);

                                ArticleFile pdf = new ArticleFile
                                {
                                    ItemId_Fk = Article.Id,
                                    Name = FileName,
                                    Created_User = CurrentUserId,
                                    Created_Date = DateTime.Now
                                };

                                _ArticleFileRepository.Add(pdf);

                            }
                        }

                    }
                     
                    _ArticleRepository.Edit(Article);
                    _unitOfWork.Commit();
                    _IDataToSync.NewDataToSync(Model.System.enums.ModelsToSync.Article, vm.Id.Value, CurrentUserId, CurrentCompanyId);

                    return RedirectToAction("IndexM");
                }
            }
            catch (Exception e) { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Title = Resource.Edit + " " + Resource.Article + " Marketing: " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "EditM";

            GetViewbags();
            ViewBag.EXtraField = EF;

            return View("ArticleM", vm);
        }

        #endregion

        #region Ajax

        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroup(GroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetThirdGroupBySubGroup(int SubGroupId)
        {
            try
            {
                return Json(_IComboBox.GetThirdGroup(CurrentCompanyId,SubGroupId, true));
            }
            catch { return Json(0); }
        }
        public ActionResult GetProviders()
        {
            try
            {
                return Json(_IComboBox.GetProvider(CurrentCompanyId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetArticlePrice(int Article)
        {
            try
            {
                ICollection<SelectListItem> Result = new List<SelectListItem>();

                var Articles = _ArticlePriceRepository
                    .FindBy(a =>
                        a.Cat_ArticleId_FK == Article
                        && a.Active
                        && a.Article.Active
                    );

                foreach (var item in Articles)
                    Result.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} | {1} | {2}", item.Name, item.Currency.Code, item.Price.Value.ToString("c6"))
                        ,Value = item.Id.ToString()
                    });

                return Json(Result);
            }
            catch { return Json(0); }
        }

        public ActionResult SaveArticleCustomer(bool New, int CustomerId, int ArticleId, int ArticlePriceId)
        {
            try
            {
                var ArticleCustumer = _ArticleCustumerRepository.GetSingle(a => a.Cat_CustomerId_FK == CustomerId && a.ArticlePrice.Cat_ArticleId_FK == ArticleId);
                if (New)
                {
                    if (ArticleCustumer != null)
                        return Json(2);

                    ArticleCustomer NewArticleCustumer = new ArticleCustomer();
                    NewArticleCustumer.UpdateArticleCustumer(CustomerId, ArticlePriceId, CurrentUserId, true);
                    _ArticleCustumerRepository.Add(NewArticleCustumer);
                }
                else
                {
                    if (ArticleCustumer == null)
                        return Json(0);

                    ArticleCustumer.UpdateArticleCustumer(CustomerId, ArticlePriceId, CurrentUserId, false);
                }

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult DeleteArticleCustomer(int ArticleCustomerId)
        {
            try
            {
                var ArticleCustomer = _ArticleCustumerRepository.GetSingle(a => a.Id == ArticleCustomerId);
                if (ArticleCustomer == null)
                    return Json(0);

                _ArticleCustumerRepository.Delete(ArticleCustomer);

                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult GetWarehouse(List<int> TypeProductIds)
        {
            try
            {
                ICollection<SelectListItem> Result = new List<SelectListItem>();
                var Warehouses = _WarehouseTypeProductRepository
                    .FindBy(a => 
                        TypeProductIds.Contains(a.Sys_TypeProductId_FK)
                        && a.Warehouse.Active
                        && a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                    )
                    .GroupBy(a => new
                    {
                        a.Warehouse.Id
                        ,a.Warehouse.Name
                        ,a.Warehouse.Code
                    });


                foreach (var item in Warehouses)
                    Result.Add(new SelectListItem()
                    {
                        Text = string.Format("{0} - {1}", item.Key.Code, item.Key.Name)
                        ,Value = item.Key.Id.ToString()
                    });

                return Json(Result);
            }
            catch { return Json(0); }
        }

        public ActionResult DowloadImage(int Id)
        {
            try
            {
                var ArticleImage = _ArticleImageRepository.GetSingle((a => a.Id == Id));
                if (ArticleImage == null)
                    return null;

                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", ArticleImage.ArticleId_FK.ToString());
                string fullPath = Path.Combine(pathString, ArticleImage.NameFile);

                if(!System.IO.File.Exists(fullPath))
                    return Content(Resource.NotFound); 


                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, ArticleImage.NameFile);
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DisabledEnabledImage(int Id, bool Active)
        {
            try
            {
                var dataImage = _ArticleImageRepository.GetSingle(a => a.Id == Id);

                if (dataImage == null)
                    return Json(0);

                dataImage.Active = Active;

                _ArticleImageRepository.Edit(dataImage);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch 
            {
                return Json(0);
            }
        }

        public ActionResult DeleteImage(int Id)
        {
            try
            {
                var DataImage = _ArticleImageRepository.GetSingle(a => a.Id == Id);

                if (DataImage == null)
                    return Json(0);

                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", DataImage.ArticleId_FK.ToString());
                string fullPath = Path.Combine(pathString, DataImage.NameFile);

                if (!System.IO.File.Exists(fullPath))
                    return Content(Resource.NotFound);

                System.IO.File.Delete(fullPath);

                _ArticleImageRepository.Delete(DataImage);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch 
            {

                return Json(0);
            }

        }
        public ActionResult AddPrice(int Id)
        {
            try
            {
                Article Ar = _ArticleRepository.GetSingle(s => s.Id == Id, i => i.ArticlePrice);

                int Index = Ar.ArticlePrice.Max(s => s.Index) + 1;

                ArticlePrice AP = new ArticlePrice();
                AP.Index = Index;
                AP.Active = false;
                AP.Created_Date = DateTime.Now;
                AP.Created_User = CurrentUserId;

                Ar.ArticlePrice.Add(AP);
                _ArticleRepository.Edit(Ar);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult DowloadPDF(int Id)
        {
            try
            {

                var ArticleFile = _ArticleFileRepository.GetSingle((a => a.Id == Id));
                if (ArticleFile == null)
                    return null;

                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", ArticleFile.ItemId_Fk.ToString());
                string fullPath = Path.Combine(pathString, ArticleFile.Name);

                if (!System.IO.File.Exists(fullPath))
                    return Content(Resource.NotFound);


                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, ArticleFile.Name);
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DeletePDF(int Id)
        {
            try
            {
                var DataPdf = _ArticleFileRepository.GetSingle(a => a.Id == Id);

                if (DataPdf == null)
                    return Json(0);

                string pathString = Path.Combine(CurrentPathFiles, CurrentCompanyId.ToString(), "Articles", DataPdf.ItemId_Fk.ToString());
                string fullPath = Path.Combine(pathString, DataPdf.Name);

                if (!System.IO.File.Exists(fullPath))
                    return Content(Resource.NotFound);

                System.IO.File.Delete(fullPath);

                _ArticleFileRepository.Delete(DataPdf);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch
            {

                return Json(0);
            }

        }

        [HttpPost]
        public ActionResult GetCodeUM(int Id)
        {
            try
            {
                var DataUM = _UnitOfMeasurerepository.GetSingle(a => a.Id == Id);

                if (DataUM == null)
                    return Json(0);

                return Json(DataUM.Code);
            }
            catch 
            {
                return Json(0);
            }
        }


        public ActionResult GetArticleCost(int Id)
        {
            try
            {  
                var Articles = _ArticleRepository
                    .GetSingle(a =>
                        a.Id == Id
                    );  

                return Json(Articles.AverageCost);
            }
            catch { return Json(0); }
        }

        public ActionResult GetLabelIcon()
        {
            try
            {
                List<LabelIconVM> icon = new List<LabelIconVM>();
                foreach (var l in _Label_IconRepository.GetAll().Where(w => w.Active))
                {
                    icon.Add(new LabelIconVM(l, "/Files/" + CurrentCompanyId + "/LabelIcon/"));
                }
                return Json(icon);
            }
            catch { return Json(0); }
        }

        #endregion

        #region Private
        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.RawMaterial, Value = "1" };
                yield return new SelectListItem { Text = Resource.FinishedProduct, Value = "2" };
                yield return new SelectListItem { Text = Resource.Miscellaneous, Value = "3" };
            }
        }

        private IEnumerable<SelectListItem> CbmTypeProduct
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Raw + " " + Resource.Material2, Value = "1" };
                yield return new SelectListItem { Text = Resource.Finished + " " + Resource.Product, Value = "2" };
                yield return new SelectListItem { Text = Resource.Miscellaneous , Value = "3" };
                yield return new SelectListItem { Text = Resource.Trading, Value = "-5" };
                yield return new SelectListItem { Text = Resource.Service, Value = "4" };
                yield return new SelectListItem { Text = Resource.Indirect, Value = "5" };
                yield return new SelectListItem { Text = Resource.Indirect + " " + Resource.Billable, Value = "-6" };
                yield return new SelectListItem { Text = Resource.kit, Value = "7" };
            }
        }

        private IEnumerable<SelectListItem> CmbStandarLabels
        {
            get
            {
                yield return new SelectListItem { Text = ITNS.ERP.Model.System.enums.Catalogs.StandarLabels.GS1128.GetDisplayName(), Value = ((int)ITNS.ERP.Model.System.enums.Catalogs.StandarLabels.GS1128).ToString() };
                //yield return new SelectListItem { Text = ITNS.ERP.Model.System.enums.Catalogs.StandarLabels.EAN128.GetDisplayName(), Value = ((int)ITNS.ERP.Model.System.enums.Catalogs.StandarLabels.EAN128).ToString() };
            }
        }

        private void GetViewbags()
        {
   

            #region Special Permissions

            bool ArticlePrice = false;
            bool Articleagreement = false;
            if (User.IsInRole("Articulo_Precio") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin"))
                ArticlePrice = true;

            if (User.IsInRole("Articulo_Convenio") || User.IsInRole("Admin") || User.IsInRole("ITNS_System_Admin"))
                Articleagreement = true;

            ViewBag.ArticlePrice = ArticlePrice;
            ViewBag.Articleagreement = Articleagreement;

            #endregion
       

            ViewBag.UnitOfMeasure = _IComboBox.GetUnitOfMeasure(true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.ProductSpecification = _IComboBox.GetProductSpecification(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.TypeCountCom = _IComboBox.GetTypeCount(true);
            ViewBag.UnitMeasureCustoms = _IComboBox.GetUnitMeasureCustoms(true);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.ValueTaxes = _IComboBox.GetValueTaxes(0, 0, true);
            ViewBag.TypeProduct = CbmTypeProduct;
            
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);

            ViewBag.GroupByUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.TypeTaxesInItem = _IComboBox.GetTypeTaxesinArticle();
            ViewBag.SellerCenters = _IComboBox.GetSellerCenters(CurrentCompanyId, true);
            ViewBag.Gifts = _IComboBox.GetGifts(CurrentCompanyId, true);
            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);

            ViewBag.Cl6 = _IComboBox.GetArt_Classification_6(CurrentCompanyId, true);
            ViewBag.Cl7 = _IComboBox.GetArt_Classification_7(CurrentCompanyId, true);
            ViewBag.Cl8 = _IComboBox.GetArt_Classification_8(CurrentCompanyId, true);
            ViewBag.Cl9 = _IComboBox.GetArt_Classification_9(CurrentCompanyId, true);
            ViewBag.Cl10 = _IComboBox.GetArt_Classification_10(CurrentCompanyId, true);
            ViewBag.Cl11 = _IComboBox.GetArt_Classification_11(CurrentCompanyId, true);
            ViewBag.Cl12 = _IComboBox.GetArt_Classification_12(CurrentCompanyId, true);
            ViewBag.Cl13 = _IComboBox.GetArt_Classification_13(CurrentCompanyId, true);
            ViewBag.Cl14 = _IComboBox.GetArt_Classification_14(CurrentCompanyId, true);
            ViewBag.Cl15 = _IComboBox.GetArt_Classification_15(CurrentCompanyId, true);
            ViewBag.CreArticle = _IComboBox.GetCreArticle(true);
            ViewBag.HazardousMaterial = _IComboBox.GetHazardousWaste(true);
            ViewBag.PackagingType = _IComboBox.GetPackagingType(true);
            ViewBag.BarcodesFromProviders = _IComboBox.GetBarCodesFromProviders(CurrentCompanyId, true);

            var CompanySystemAlteration = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration;
            bool InEnglish = CompanySystemAlteration.DefaultLanguaje == ITNS.ERP.Model.System.enums.Languages.en_us;

            ViewBag.InEnglish = InEnglish;



            ViewBag.StandarLabels = CmbStandarLabels;


        }

     


        private void ItemAddToPriceLists(int ItemId, decimal Price)
        {
            try
            {
                List<PriceListItems> PlItems = new List<PriceListItems>();


                _PriceListRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.IsThisAPriceList)
                                    .ToList()
                                    .ForEach(ppl => PlItems.Add(new PriceListItems()
                                    {
                                        Cat_PriceListId_FK = ppl.Id,
                                        Cat_ItemId_FK = ItemId,
                                        Price = Price,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId
                                    }));

                _PriceListItemsRepository.AddRange(PlItems);
                _unitOfWork.Commit();
            }
            catch 
            {

                
            }


        }
        #endregion
    }
}