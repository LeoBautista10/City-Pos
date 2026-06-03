using ITNS.ERP.Controllers;
using ITNS.ERP.Data;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Ecommerce;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Ecommerce
{
    public class EcommerceController : BaseController
    {
        // GET: Ecommerce/Ecommerce
        #region Properties 

        private readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<Ecommerce_Cat_Article> _Ecommerce_ItemsRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Ecommerce_Cat_Group> _E_GroupRepository;
        private readonly IEntityBaseRepository<Ecommerce_Cat_SubGroup> _E_Group2Repository;
        private readonly IEntityBaseRepository<Ecommerce_Cat_ThirdGroup> _E_Group3Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_1> _E_Classification_1Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_2> _E_Classification_2Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_3> _E_Classification_3Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_4> _E_Classification_4Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_5> _E_Classification_5Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_6> _E_Classification_6Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_7> _E_Classification_7Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_8> _E_Classification_8Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_9> _E_Classification_9Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_10> _E_Classification_10Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_11> _E_Classification_11Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_12> _E_Classification_12Repository;

        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<SubGroup> _Group2Repository;
        private readonly IEntityBaseRepository<ThirdGroup> _Group3Repository;

        private readonly IEntityBaseRepository<Classification_1> _Classification_1Repository;
        private readonly IEntityBaseRepository<Classification_2> _Classification_2Repository;
        private readonly IEntityBaseRepository<Classification_3> _Classification_3Repository;
        private readonly IEntityBaseRepository<Classification_4> _Classification_4Repository;
        private readonly IEntityBaseRepository<Classification_5> _Classification_5Repository;
        private readonly IEntityBaseRepository<Classification_6> _Classification_6Repository;
        private readonly IEntityBaseRepository<Classification_7> _Classification_7Repository;
        private readonly IEntityBaseRepository<Classification_8> _Classification_8Repository;
        private readonly IEntityBaseRepository<Classification_9> _Classification_9Repository;
        private readonly IEntityBaseRepository<Classification_10> _Classification_10Repository;
        private readonly IEntityBaseRepository<Classification_11> _Classification_11Repository;
        private readonly IEntityBaseRepository<Classification_12> _Classification_12Repository;

        private readonly IEntityBaseRepository<Company> _Companyrepository;

        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<EcommerceArticleImage> _EcommerceArticleImageRepository;
        private readonly IEntityBaseRepository<Ecommerce_Article_Classification1> _Ecommerce_Article_Classification1Repository;
        #endregion

        #region Constructor
        public EcommerceController(

             IComboBox ComboBoxExtensions,
             IEntityBaseRepository<Ecommerce_Cat_Article> Ecommerce_ItemsRepository,
             IEntityBaseRepository<WarehouseItem> WarehouseItemRepository,
             IEntityBaseRepository<Ecommerce_Cat_Group> E_GroupRepository,
             IEntityBaseRepository<Ecommerce_Cat_SubGroup> E_Group2Repository,
             IEntityBaseRepository<Ecommerce_Cat_ThirdGroup> E_Group3Repository,
             IEntityBaseRepository<Ecommerce_Classification_1> E_Classification_1Repository,
             IEntityBaseRepository<Ecommerce_Classification_2> E_Classification_2Repository,
             IEntityBaseRepository<Ecommerce_Classification_3> E_Classification_3Repository,
             IEntityBaseRepository<Ecommerce_Classification_4> E_Classification_4Repository,
             IEntityBaseRepository<Ecommerce_Classification_5> E_Classification_5Repository,
             IEntityBaseRepository<Ecommerce_Classification_6> E_Classification_6Repository,
             IEntityBaseRepository<Ecommerce_Classification_7> E_Classification_7Repository,
             IEntityBaseRepository<Ecommerce_Classification_8> E_Classification_8Repository,
             IEntityBaseRepository<Ecommerce_Classification_9> E_Classification_9Repository,
             IEntityBaseRepository<Ecommerce_Classification_10> E_Classification_10Repository,
             IEntityBaseRepository<Ecommerce_Classification_11> E_Classification_11Repository,
             IEntityBaseRepository<Ecommerce_Classification_12> E_Classification_12Repository,

             IEntityBaseRepository<Group> GroupRepository,
             IEntityBaseRepository<SubGroup> Group2Repository,
             IEntityBaseRepository<ThirdGroup> Group3Repository,

              IEntityBaseRepository<Classification_1> Classification_1Repository,
             IEntityBaseRepository<Classification_2> Classification_2Repository,
             IEntityBaseRepository<Classification_3> Classification_3Repository,
             IEntityBaseRepository<Classification_4> Classification_4Repository,
             IEntityBaseRepository<Classification_5> Classification_5Repository,
             IEntityBaseRepository<Classification_6> Classification_6Repository,
             IEntityBaseRepository<Classification_7> Classification_7Repository,
             IEntityBaseRepository<Classification_8> Classification_8Repository,
             IEntityBaseRepository<Classification_9> Classification_9Repository,
             IEntityBaseRepository<Classification_10> Classification_10Repository,
             IEntityBaseRepository<Classification_11> Classification_11Repository,
             IEntityBaseRepository<Classification_12> Classification_12Repository,

             IEntityBaseRepository<Company> Companyrepository,
             IEntityBaseRepository<Parameter> ParameterRepository,
             IEntityBaseRepository<EcommerceArticleImage> EcommerceArticleImageRepository,
             IEntityBaseRepository<Ecommerce_Article_Classification1> Ecommerce_Article_Classification1Repository,


        IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {

            _IComboBox = ComboBoxExtensions;
            _Ecommerce_ItemsRepository = Ecommerce_ItemsRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _E_GroupRepository = E_GroupRepository;
            _E_Group2Repository = E_Group2Repository;
            _E_Group3Repository = E_Group3Repository;

            _E_Classification_1Repository= E_Classification_1Repository;
            _E_Classification_2Repository = E_Classification_2Repository;
            _E_Classification_3Repository = E_Classification_3Repository;
            _E_Classification_4Repository = E_Classification_4Repository;
            _E_Classification_5Repository = E_Classification_5Repository;
            _E_Classification_6Repository = E_Classification_6Repository;
            _E_Classification_7Repository = E_Classification_7Repository;
            _E_Classification_8Repository = E_Classification_8Repository;
            _E_Classification_9Repository = E_Classification_9Repository;
            _E_Classification_10Repository = E_Classification_10Repository;
            _E_Classification_11Repository = E_Classification_11Repository;
            _E_Classification_12Repository = E_Classification_12Repository;

            _GroupRepository = GroupRepository;
            _Group2Repository = Group2Repository;
            _Group3Repository = Group3Repository;

            _Classification_1Repository = Classification_1Repository;
            _Classification_2Repository = Classification_2Repository;
            _Classification_3Repository = Classification_3Repository;
            _Classification_4Repository = Classification_4Repository;
            _Classification_5Repository = Classification_5Repository;
            _Classification_6Repository = Classification_6Repository;
            _Classification_7Repository = Classification_7Repository;
            _Classification_8Repository = Classification_8Repository;
            _Classification_9Repository = Classification_9Repository;
            _Classification_10Repository = Classification_10Repository;
            _Classification_11Repository = Classification_11Repository;
            _Classification_12Repository = Classification_12Repository;

            _Companyrepository = Companyrepository;

            _ParameterRepository = ParameterRepository;
            _EcommerceArticleImageRepository = EcommerceArticleImageRepository;
            _Ecommerce_Article_Classification1Repository = Ecommerce_Article_Classification1Repository;

        }
        #endregion

        public ActionResult Index()
        {

            List<EcommerceItemVM> Lst_Item = new List<EcommerceItemVM>();

            var GetData = _Ecommerce_ItemsRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId).ToList();
            foreach (var data in GetData)
                Lst_Item.Add(new EcommerceItemVM(data));

            ViewBag.Action = "Index";
            GetViewBags();
            return View(Lst_Item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult Index( int? GroupId, int? SubgroupId, int? Group3Id, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Cl6, int? Cl7, int? Cl8, int? Cl9, int? Cl10
            , int? Cl11, int? Cl12, int? Cl13, int? Cl14, int? Cl15)
        {
            List<EcommerceItemVM> Lst_Item = new List<EcommerceItemVM>();
            try
            {


                var GetData = _Ecommerce_ItemsRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId
                && (GroupId == null || x.Ecommerce_Cat_SubGroup.Ecommerce_Cat_GroupId_FK == GroupId)
                && (SubgroupId == null || x.Ecommerce_Cat_SubGroupId_FK == SubgroupId)
                && (Group3Id == null || x.Ecommerce_Cat_ThirdGroupId_FK == Group3Id)
                && (Cl2 == null || x.Ecommerce_Cat_Classification_2Id_FK == Cl2)
                && (Cl3 == null || x.Ecommerce_Cat_Classification_3Id_FK == Cl3)
                && (Cl4 == null || x.Ecommerce_Cat_Classification_4Id_FK == Cl4)
                && (Cl5 == null || x.Ecommerce_Cat_Classification_5Id_FK == Cl5)
                && (Cl6 == null || x.Ecommerce_Cat_Classification_6Id_FK == Cl6)
                && (Cl7 == null || x.Ecommerce_Cat_Classification_7Id_FK == Cl7)
                && (Cl8 == null || x.Ecommerce_Cat_Classification_8Id_FK == Cl8)
                && (Cl9 == null || x.Ecommerce_Cat_Classification_9Id_FK == Cl9)
                && (Cl10 == null || x.Ecommerce_Cat_Classification_10Id_FK == Cl10)
                && (Cl11 == null || x.Ecommerce_Cat_Classification_11Id_FK == Cl11)
                && (Cl12 == null || x.Ecommerce_Cat_Classification_12Id_FK == Cl12)
                && (Cl13 == null || x.Ecommerce_Cat_Classification_13Id_FK == Cl13)
                && (Cl14 == null || x.Ecommerce_Cat_Classification_14Id_FK == Cl14)
                && (Cl15 == null || x.Ecommerce_Cat_Classification_15Id_FK == Cl15)
                ).ToList();
                foreach (var data in GetData)
                    Lst_Item.Add(new EcommerceItemVM(data));
            }
            catch (Exception)
            {

                throw;
            }
            ViewBag.Action = "Index";
            GetViewBags();
            return View(Lst_Item);
        }



        public ActionResult Sync()
        {

            List<EcommerceItemVM> Lst_Item = new List<EcommerceItemVM>();

            var GetData = _Ecommerce_ItemsRepository.FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId).ToList();
            foreach (var data in GetData)
                Lst_Item.Add(new EcommerceItemVM(data));

            ViewBag.Action = "Sync";
            GetViewBags();
            return View(Lst_Item);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Sync(List<int> Warehouse, int? GroupId, int? SubgroupId)
        {
            SyncGroups();
            SyncClassifications();

            if (Warehouse == null || !Warehouse.Any())
                return RedirectToAction("Sync");

            // =========================
            // DATA ORIGEN
            // =========================
            var rawData = _WarehouseItemRepository
                .FindBy(x =>
                    Warehouse.Contains(x.WHS_WarehouseId_FK) &&
                    (GroupId == null || x.Article.SubGroup.Cat_GroupId_FK == GroupId) &&
                    (SubgroupId == null || x.Article.Cat_SubgroupId_FK == SubgroupId) &&
                    x.Quantity > 0
                )
                .Select(x => new
                {
                    x.Article,
                    x.Quantity
                })
                .ToList();

            // =========================
            // buequeda de items padres
            // =========================
            var warehouseData = rawData
                .GroupBy(x => new
                {
                    ParentName = GetParentName(x.Article.Name)
                        .Trim()
                        .ToUpperInvariant(),
                    x.Article.Cat_SubgroupId_FK,
                    x.Article.Cat_CompanyId_FK
                })
                .Select(g => new
                {
                    ParentName = g.Key.ParentName,
                    Article = g.First().Article, // artículo representativo
            Existence = g.Sum(x => x.Quantity),
                    VariantsCount = g
                        .Select(x => x.Article.Id)
                        .Distinct()
                        .Count()
                })
                .ToList();

            const int batchSize = 250;

            foreach (var batch in warehouseData.Batch(batchSize))
            {
                using (var context = new ERPContext())
                using (var tx = context.Database.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in batch)
                        {
                            var a = item.Article;

                            int? classification1Id =
                                item.VariantsCount > 1
                                    ? (int?)null
                                    : a.Cat_Classification_1Id_FK;

                            // =========================
                            // UPSERT PADRE (POR ID)
                            // =========================
                            context.Database.ExecuteSqlCommand(@"
IF EXISTS (
    SELECT 1
    FROM Tb_Ecommerce_Cat_Article
    WHERE Cat_CompanyId_FK = @CompanyId
      AND Cat_ArticleOriginalId_FK = @OriginalArticleId
)
BEGIN
    UPDATE Tb_Ecommerce_Cat_Article
    SET
        Existence = @Existence,
        Modified_Date = GETDATE(),
        Modified_User = @UserId
    WHERE Cat_CompanyId_FK = @CompanyId
      AND Cat_ArticleOriginalId_FK = @OriginalArticleId
END
ELSE
BEGIN
    INSERT INTO Tb_Ecommerce_Cat_Article
    (
        Cat_CompanyId_FK,
        Cat_ArticleOriginalId_FK,
        Code,
        Name,
        Ecommerce_Cat_SubGroupId_FK,
        Ecommerce_Cat_ThirdGroupId_FK,
        Ecommerce_Cat_Classification_1Id_FK,
        Existence,
        Created_Date,
        Created_User,
        Active
    )
    VALUES
    (
        @CompanyId,
        @OriginalArticleId,
        @Code,
        @ParentName,
        @SubGroupId,
        @ThirdGroupId,
        @C1,
        @Existence,
        GETDATE(),
        @UserId,
        1
    )
END",
                                new SqlParameter("@CompanyId", a.Cat_CompanyId_FK),
                                new SqlParameter("@OriginalArticleId", a.Id),
                                new SqlParameter("@Code", a.Code),
                                new SqlParameter("@ParentName", item.ParentName),
                                new SqlParameter("@SubGroupId", a.Cat_SubgroupId_FK),
                                new SqlParameter("@ThirdGroupId", (object)a.Cat_ThirdGroupId_FK ?? DBNull.Value),
                                new SqlParameter("@C1", (object)classification1Id ?? DBNull.Value),
                                new SqlParameter("@Existence", item.Existence),
                                new SqlParameter("@UserId", CurrentUserId)
                            );

                            // =========================
                            // OBTENER ID PADRE (POR ID)
                            // =========================
                            var ecommerceArticleId = context.Database.SqlQuery<int>(@"
SELECT Id
FROM Tb_Ecommerce_Cat_Article
WHERE Cat_CompanyId_FK = @CompanyId
  AND Cat_ArticleOriginalId_FK = @OriginalArticleId",
                                new SqlParameter("@CompanyId", a.Cat_CompanyId_FK),
                                new SqlParameter("@OriginalArticleId", a.Id)
                            ).Single();

                            // =========================
                            // VARIANTES (CLASIFICACIÓN) - ATRIBUTOS
                            // =========================
                            var colorDetail = rawData
                                .Where(x =>
                                    GetParentName(x.Article.Name)
                                        .Trim()
                                        .ToUpperInvariant() == item.ParentName &&
                                    x.Article.Cat_SubgroupId_FK == a.Cat_SubgroupId_FK &&
                                    x.Article.Cat_CompanyId_FK == a.Cat_CompanyId_FK &&
                                    x.Article.Cat_Classification_1Id_FK != null
                                )
                                .GroupBy(x => new
                                {
                                    x.Article.Id,
                                    x.Article.Cat_Classification_1Id_FK
                                })
                                .Select(g => new
                                {
                                    OriginalArticleId = g.Key.Id,
                                    Classification1Id = g.Key.Cat_Classification_1Id_FK.Value,
                                    Existence = g.Sum(x => x.Quantity)
                                })
                                .ToList();

                            foreach (var color in colorDetail)
                            {
                                context.Database.ExecuteSqlCommand(@"
IF EXISTS (
    SELECT 1
    FROM Tb_Ecommerce_Article_Classification1
    WHERE Ecommerce_Cat_ArticleId_FK = @EcommerceArticleId
      AND Cat_ArticleId_FK = @OriginalArticleId
      AND Cat_Classification_1Id_FK = @Classification1Id
)
BEGIN
    UPDATE Tb_Ecommerce_Article_Classification1
    SET
        Existence = @Existence,
        Modified_Date = GETDATE(),
        Modified_User = @UserId
    WHERE Ecommerce_Cat_ArticleId_FK = @EcommerceArticleId
      AND Cat_ArticleId_FK = @OriginalArticleId
      AND Cat_Classification_1Id_FK = @Classification1Id
END
ELSE
BEGIN
    INSERT INTO Tb_Ecommerce_Article_Classification1
    (
        Ecommerce_Cat_ArticleId_FK,
        Cat_ArticleId_FK,
        Cat_Classification_1Id_FK,
        Existence,
        Created_Date,
        Created_User
    )
    VALUES
    (
        @EcommerceArticleId,
        @OriginalArticleId,
        @Classification1Id,
        @Existence,
        GETDATE(),
        @UserId
    )
END",
                                    new SqlParameter("@EcommerceArticleId", ecommerceArticleId),
                                    new SqlParameter("@OriginalArticleId", color.OriginalArticleId),
                                    new SqlParameter("@Classification1Id", color.Classification1Id),
                                    new SqlParameter("@Existence", color.Existence),
                                    new SqlParameter("@UserId", CurrentUserId)
                                );
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }

            return RedirectToAction("Sync");
        }

        public ActionResult Detail(int Id)
        {
            EcommerceItemVM vm;

            try
            {
                var Article = _Ecommerce_ItemsRepository
                    .GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Article == null)
                    return RedirectToAction("Index");

                vm = new EcommerceItemVM(Article)
                {
                    Lst_ArticleImage = new List<EcommerceItemImageVM>()
                };

                string physicalBasePath = Server.MapPath(
                    $"~/Files/{CurrentCompanyId}/EcommerceArticles/{Article.Cat_ArticleOriginalId_FK}"
                );

                string webBasePath = Url.Content(
                    $"~/Files/{CurrentCompanyId}/EcommerceArticles/{Article.Cat_ArticleOriginalId_FK}"
                );

                vm.PathFiles = webBasePath;

                if (!Directory.Exists(physicalBasePath))
                    goto END;

                
                var imagesFromDb = _EcommerceArticleImageRepository
                    .FindBy(x =>
                        x.Ecommerce_Cat_ArticleId_FK == Article.Id &&
                        x.Active)
                    .Select(x => new
                    {
                        x.Id,
                        x.NameFile,
                        VariantIds = x.Ecommerce_Cat_Article
                            .Ecommerce_Article_Classification1
                            .Select(c => c.Cat_ArticleId_FK)
                            .ToList()
                    })
                    .ToList();

                bool hasVariants =
                    _Ecommerce_Article_Classification1Repository
                                .FindBy(x => x.Ecommerce_Cat_ArticleId_FK == Id)
                                .Count() > 1;
                var imagesLookup = new Dictionary<string, int>();

                foreach (var img in imagesFromDb)
                {
                   
                    if (!hasVariants)
                    {
                        imagesLookup[$"0/{img.NameFile}".ToLower()] = img.Id;
                    }
                    else
                    {
                        
                        foreach (var variantId in img.VariantIds)
                        {
                            imagesLookup[$"{variantId}/{img.NameFile}".ToLower()] = img.Id;
                        }
                    }
                }

                
                foreach (var file in Directory.GetFiles(physicalBasePath))
                {
                    string fileName = Path.GetFileName(file);
                    string key = $"0/{fileName}".ToLower();

                    imagesLookup.TryGetValue(key, out int imageId);

                    vm.Lst_ArticleImage.Add(new EcommerceItemImageVM
                    {
                        Id = imageId,
                        VariantId = null,
                        NameFile = fileName,
                        ImageUrl = $"{webBasePath}/{fileName}",
                        Active = true
                    });
                }

              
                foreach (var variantDir in Directory.GetDirectories(physicalBasePath))
                {
                    string dirName = Path.GetFileName(variantDir);

                    if (!int.TryParse(dirName, out int variantId))
                        continue;

                    foreach (var file in Directory.GetFiles(variantDir))
                    {
                        string fileName = Path.GetFileName(file);
                        string key = $"{variantId}/{fileName}".ToLower();

                        imagesLookup.TryGetValue(key, out int imageId);

                        vm.Lst_ArticleImage.Add(new EcommerceItemImageVM
                        {
                            Id = imageId,
                            VariantId = variantId,
                            NameFile = fileName,
                            ImageUrl = $"{webBasePath}/{variantId}/{fileName}",
                            Active = true
                        });
                    }
                }
            }
            catch
            {
                return RedirectToAction("Index");
            }

        END:
            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ViewBag.Title = Resource.Detail + " " + Resource.Article + ": " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "Detail";

            GetViewBags();

            return View("Article", vm);
        }

        //public ActionResult Edit(int Id)
        //{
        //    //ViewBag.ActionMenuUrl = "/Catalog/Article/Index";
        //    ViewBag.ActionMenuOperation = "Edit";

        //    EcommerceItemVM vm = new EcommerceItemVM();
        //    try
        //    {
        //        var Article = _Ecommerce_ItemsRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
        //        if (Article == null)
        //            return RedirectToAction("Index");

        //        vm = new EcommerceItemVM(Article)
        //        {
        //            PathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "EcommerceArticles", Article.Cat_ArticleOriginalId_FK.ToString()),
        //            CodeAutogenerate = _Companyrepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Article
        //        };



        //    }
        //    catch { return RedirectToAction("Index"); }

        //    ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
        //    ViewBag.Country = _IComboBox.GetCountry(true);
        //    ViewBag.Title = Resource.Edit + " " + Resource.Article + ": " + vm.Code + " | " + vm.Name;
        //    ViewBag.Action = "Edit";
        //    GetViewBags();
        //    return View("Article", vm);
        //}

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuOperation = "Edit";

            EcommerceItemVM vm;

            try
            {
                var Article = _Ecommerce_ItemsRepository
                    .GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Article == null)
                    return RedirectToAction("Index");

                vm = new EcommerceItemVM(Article)
                {
                    Lst_ArticleImage = new List<EcommerceItemImageVM>()
                };

                string physicalBasePath = Server.MapPath(
                    $"~/Files/{CurrentCompanyId}/EcommerceArticles/{Article.Cat_ArticleOriginalId_FK}"
                );

                string webBasePath = Url.Content(
                    $"~/Files/{CurrentCompanyId}/EcommerceArticles/{Article.Cat_ArticleOriginalId_FK}"
                );

                vm.PathFiles = webBasePath;

                if (!Directory.Exists(physicalBasePath))
                    goto _return;

               
                var imagesFromDb = _EcommerceArticleImageRepository
                    .FindBy(x =>
                        x.Ecommerce_Cat_ArticleId_FK == Article.Id &&
                        x.Active)
                    .Select(x => new
                    {
                        x.Id,
                        x.NameFile,
                        VariantIds = x.Ecommerce_Cat_Article.Ecommerce_Article_Classification1
                            .Select(c => c.Cat_ArticleId_FK)
                            .ToList()
                    })
                    .ToList();
                bool hasVariants = _Ecommerce_Article_Classification1Repository
                                .FindBy(x => x.Ecommerce_Cat_ArticleId_FK == Id)
                                .Count() > 1; ;

                var imagesLookup = new Dictionary<string, int>();

                foreach (var img in imagesFromDb)
                {
                    // Imagen SIN variantes
                    if (!hasVariants)
                    {
                        imagesLookup[$"0/{img.NameFile}".ToLower()] = img.Id;
                    }
                    else
                    {
                        // Imagen CON variantes
                        foreach (var variantId in img.VariantIds)
                        {
                            imagesLookup[$"{variantId}/{img.NameFile}".ToLower()] = img.Id;
                        }
                    }
                }

                
                foreach (var file in Directory.GetFiles(physicalBasePath))
                {
                    string fileName = Path.GetFileName(file);
                    string key = $"0/{fileName}".ToLower();

                    imagesLookup.TryGetValue(key, out int imageId);

                    vm.Lst_ArticleImage.Add(new EcommerceItemImageVM
                    {
                        Id = imageId,
                        VariantId = null,
                        NameFile = fileName,
                        ImageUrl = $"{webBasePath}/{fileName}",
                        Active = true
                    });
                }

               
                foreach (var variantDir in Directory.GetDirectories(physicalBasePath))
                {
                    string dirName = Path.GetFileName(variantDir);

                    if (!int.TryParse(dirName, out int variantId))
                        continue;

                    foreach (var file in Directory.GetFiles(variantDir))
                    {
                        string fileName = Path.GetFileName(file);
                        string key = $"{variantId}/{fileName}".ToLower();

                        imagesLookup.TryGetValue(key, out int imageId);

                        vm.Lst_ArticleImage.Add(new EcommerceItemImageVM
                        {
                            Id =  imageId,
                            VariantId = variantId,
                            NameFile = fileName,
                            ImageUrl = $"{webBasePath}/{variantId}/{fileName}",
                            Active = true
                        });
                    }
                }
            }
            catch
            {
                return RedirectToAction("Index");
            }

        _return:
            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Title = Resource.Edit + " " + Resource.Article + ": " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "Edit";
            GetViewBags();

            return View("Article", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EcommerceItemVM vm,List<HttpPostedFileBase> Images,List<int> VariantIds,List<HttpPostedFileBase> fileToUploadValidationTypeProyectPdf)
        {
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Branch = _Companyrepository
                .GetSingle(a => a.Id == CurrentCompanyId)
                .CompanySystemAlteration.Branch;
            var Article = _Ecommerce_ItemsRepository
                   .FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId)
                   .FirstOrDefault();

            try
            {
               


                
                if (Article == null)
                {
                    ModelState.AddModelError("", Resource.AnUnexpectedError);
                    return View("Article", vm);
                }
                var ArticleAttribute = _Ecommerce_Article_Classification1Repository.GetSingle(x => x.Cat_ArticleId_FK == Article.Cat_ArticleOriginalId_FK);
                ArticleAttribute.Cat_Classification_1Id_FK = vm.Classification_1.Value;
                _Ecommerce_Article_Classification1Repository.Edit(ArticleAttribute);
                if (vm.Code != null &&
                    _Ecommerce_ItemsRepository.CodeExists(CurrentCompanyId, vm.Code, Article.Id))
                {
                    ModelState.AddModelError("Code", Resource.CodeExists);
                }

                if (!ModelState.IsValid)
                    goto _return;

                
                Article.UpdateArticleEcommerce(vm, CurrentCompanyId, CurrentUserId, false);

                if (Images == null || Images.Count == 0)
                {
                    _Ecommerce_ItemsRepository.Edit(Article);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

                
                var imagePairs = Images
                    .Select((file, index) => new { file, index })
                    .Where(x => x.file != null && x.file.ContentLength > 0)
                    .ToList();

                if (imagePairs.Count == 0)
                {
                    _Ecommerce_ItemsRepository.Edit(Article);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

                bool hasVariants = VariantIds != null && VariantIds.Any();

                string basePath = Path.Combine(
                    CurrentPathFiles,
                    CurrentCompanyId.ToString(),
                    "EcommerceArticles",
                    Article.Cat_ArticleOriginalId_FK.ToString()
                );

               
                if (!hasVariants)
                {
                    string path = Path.Combine(basePath);
                    Directory.CreateDirectory(path);

                    foreach (var img in imagePairs)
                    {
                        string fileName = $"{Guid.NewGuid()}{Path.GetExtension(img.file.FileName)}";
                        img.file.SaveAs(Path.Combine(path, fileName));

                        _EcommerceArticleImageRepository.Add(new EcommerceArticleImage
                        {
                            Ecommerce_Cat_ArticleId_FK = Article.Id,
                            NameFile = fileName,
                            Active = true,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now,
                            Cat_ArticleOreiginalId_FK= Article.Cat_ArticleOriginalId_FK
                        });
                    }
                }
                else
                {
                    
                    foreach (var img in imagePairs)
                    {
                        if (img.index >= VariantIds.Count)
                            continue;

                        int variantId = VariantIds[img.index];

                        string path = Path.Combine(basePath, variantId.ToString());
                        Directory.CreateDirectory(path);

                        string fileName = $"{Guid.NewGuid()}{Path.GetExtension(img.file.FileName)}";
                        img.file.SaveAs(Path.Combine(path, fileName));

                        _EcommerceArticleImageRepository.Add(new EcommerceArticleImage
                        {
                            Ecommerce_Cat_ArticleId_FK = Article.Id,
                            NameFile = fileName,
                            Active = true,
                            Created_User = CurrentUserId,
                            Created_Date = DateTime.Now,
                            Cat_ArticleOreiginalId_FK= variantId
                        });
                    }
                }
                
                _Ecommerce_ItemsRepository.Edit(Article);
                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
               
            }
            _return:
            ViewBag.Label_Desing = _IComboBox.GetLabel_Desing();
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Title = Resource.Edit + " " + Resource.Article + ": " + vm.Code + " | " + vm.Name;
            ViewBag.Action = "Edit";
            vm = new EcommerceItemVM(Article);
            GetViewBags();

            return View("Article", vm);

        }

        public ActionResult DownloadImage(int Id, int? VariantId)
        {
            try
            {
                var ArticleImage = _EcommerceArticleImageRepository
                    .GetSingle(a => a.Id == Id);

                if (ArticleImage == null)
                    return Content(Resource.NotFound);

                
                string basePath = Path.Combine(
                    CurrentPathFiles,
                    CurrentCompanyId.ToString(),
                    "EcommerceArticles",
                    ArticleImage.Ecommerce_Cat_Article.Cat_ArticleOriginalId_FK.ToString()
                );

                string fullPath;

                
                if (VariantId == null)
                {
                    fullPath = Path.Combine(basePath, ArticleImage.NameFile);
                }
              
                else
                {
                    fullPath = Path.Combine(
                        basePath,
                        VariantId.ToString(),
                        ArticleImage.NameFile
                    );
                }

                if (!System.IO.File.Exists(fullPath))
                    return Content(Resource.NotFound);

                byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

                return File(
                    fileBytes,
                    System.Net.Mime.MediaTypeNames.Application.Octet,
                    ArticleImage.NameFile
                );
            }
            catch
            {
                return Content(Resource.NotFound);
            }
        }

        public ActionResult DisabledEnabledImage(int Id, bool Active)
        {
            try
            {
                var dataImage = _EcommerceArticleImageRepository.GetSingle(a => a.Id == Id);

                if (dataImage == null)
                    return Json(0);

                dataImage.Active = Active;

                _EcommerceArticleImageRepository.Edit(dataImage);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }

        public ActionResult DeleteImage(int Id, int? VariantId)
        {
            try
            {
                var DataImage = _EcommerceArticleImageRepository
                    .GetSingle(a => a.Id == Id);

                if (DataImage == null)
                    return Json(0);

                string basePath = Path.Combine(
                    CurrentPathFiles,
                    CurrentCompanyId.ToString(),
                    "EcommerceArticles",
                    DataImage.Ecommerce_Cat_Article.Cat_ArticleOriginalId_FK.ToString()
                );

                string fullPath;

                
                if (VariantId == null)
                {
                    fullPath = Path.Combine(basePath, DataImage.NameFile);
                }
                else
                {
                    fullPath = Path.Combine(
                        basePath,
                        VariantId.ToString(),
                        DataImage.NameFile
                    );
                }

                if (!System.IO.File.Exists(fullPath))
                    return Json(0);

                System.IO.File.Delete(fullPath);

                _EcommerceArticleImageRepository.Delete(DataImage);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            {
                return Json(0);
            }
        }

        #region ajax

        public void SyncGroups()
        {
            using (var context = new ERPContext())
            using (var tx = context.Database.BeginTransaction())
            {
                try
                {
                    var grupo1POS = _GroupRepository
                        .FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId)
                        .ToList();

                    var grupo2POS = _Group2Repository
                        .FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId)
                        .ToList();

                    var grupo3POS = _Group3Repository
                        .FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId)
                        .ToList();

                
                    context.Database.ExecuteSqlCommand(
                        "SET IDENTITY_INSERT Tb_Ecommerce_Cat_Group ON"
                    );

                    foreach (var g in grupo1POS)
                    {
                        context.Database.ExecuteSqlCommand(@"
                    IF NOT EXISTS (
                        SELECT 1
                        FROM Tb_Ecommerce_Cat_Group
                        WHERE Id = @Id
                    )
                    BEGIN
                        INSERT INTO Tb_Ecommerce_Cat_Group
                        (Id, Code, Name, Description, Active, Cat_CompanyId_FK, Created_Date, Created_User)
                        VALUES
                        (@Id, @Code, @Name, @Description, @Active, @CompanyId, @CreatedDate, @UserId)
                    END",
                            new SqlParameter("@Id", g.Id),
                            new SqlParameter("@Code", g.Code),
                            new SqlParameter("@Name", (object)g.Name ?? DBNull.Value),
                            new SqlParameter("@Description", (object)g.Name ?? DBNull.Value),
                            new SqlParameter("@Active", g.Active),
                            new SqlParameter("@CompanyId", g.Cat_CompanyId_FK),
                            new SqlParameter("@CreatedDate", (object)g.Created_Date ?? DBNull.Value),
                            new SqlParameter("@UserId", CurrentUserId)
                        );
                    }

                    context.Database.ExecuteSqlCommand(
                        "SET IDENTITY_INSERT Tb_Ecommerce_Cat_Group OFF"
                    );

                   
                    context.Database.ExecuteSqlCommand(
                        "SET IDENTITY_INSERT Tb_Ecommerce_Cat_SubGroup ON"
                    );

                    foreach (var g in grupo2POS)
                    {
                        context.Database.ExecuteSqlCommand(@"
                    IF EXISTS (
                        SELECT 1
                        FROM Tb_Ecommerce_Cat_Group
                        WHERE Id = @GroupId
                    )
                    AND NOT EXISTS (
                        SELECT 1
                        FROM Tb_Ecommerce_Cat_SubGroup
                        WHERE Id = @Id
                    )
                    BEGIN
                        INSERT INTO Tb_Ecommerce_Cat_SubGroup
                        (Id, Code, Name, Description, Active, Cat_CompanyId_FK,
                         Ecommerce_Cat_GroupId_FK, Created_Date, Created_User)
                        VALUES
                        (@Id, @Code, @Name, @Description, @Active, @CompanyId,
                         @GroupId, @CreatedDate, @UserId)
                    END",
                            new SqlParameter("@Id", g.Id),
                            new SqlParameter("@Code", g.Code),
                            new SqlParameter("@Name", (object)g.Name ?? DBNull.Value),
                            new SqlParameter("@Description", (object)g.Name ?? DBNull.Value),
                            new SqlParameter("@Active", g.Active),
                            new SqlParameter("@CompanyId", g.Cat_CompanyId_FK),
                            new SqlParameter("@GroupId", g.Cat_GroupId_FK),
                            new SqlParameter("@CreatedDate", (object)g.Created_Date ?? DBNull.Value),
                            new SqlParameter("@UserId", CurrentUserId)
                        );
                    }

                    context.Database.ExecuteSqlCommand(
                        "SET IDENTITY_INSERT Tb_Ecommerce_Cat_SubGroup OFF"
                    );

                   
                    context.Database.ExecuteSqlCommand(
                        "SET IDENTITY_INSERT Tb_Ecommerce_Cat_ThirdGroup ON"
                    );

                    foreach (var g in grupo3POS)
                    {
                        context.Database.ExecuteSqlCommand(@"
                    IF EXISTS (
                        SELECT 1
                        FROM Tb_Ecommerce_Cat_SubGroup
                        WHERE Id = @SubGroupId
                    )
                    AND NOT EXISTS (
                        SELECT 1
                        FROM Tb_Ecommerce_Cat_ThirdGroup
                        WHERE Id = @Id
                    )
                    BEGIN
                        INSERT INTO Tb_Ecommerce_Cat_ThirdGroup
                        (Id, Code, Name, Description, Active, Cat_CompanyId_FK,
                         Ecommerce_Cat_SubGroupId_FK, Created_Date, Created_User)
                        VALUES
                        (@Id, @Code, @Name, @Description, @Active, @CompanyId,
                         @SubGroupId, @CreatedDate, @UserId)
                    END",
                            new SqlParameter("@Id", g.Id),
                            new SqlParameter("@Code", g.Code),
                            new SqlParameter("@Name", (object)g.Name ?? DBNull.Value),
                            new SqlParameter("@Description", (object)g.Name ?? DBNull.Value),
                            new SqlParameter("@Active", g.Active),
                            new SqlParameter("@CompanyId", g.Cat_CompanyId_FK),
                            new SqlParameter("@SubGroupId", g.Cat_SubGroupId_FK),
                            new SqlParameter("@CreatedDate", (object)g.Created_Date ?? DBNull.Value),
                            new SqlParameter("@UserId", CurrentUserId)
                        );
                    }

                    context.Database.ExecuteSqlCommand(
                        "SET IDENTITY_INSERT Tb_Ecommerce_Cat_ThirdGroup OFF"
                    );

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public void SyncClassifications()
        {
            using (var context = new ERPContext())
            {
                context.Database.Connection.Open(); 

                using (var tx = context.Database.BeginTransaction())
                {
                    try
                    {
                        SyncLevel(context, "Tb_Cat_Art_Classification_1", "Tb_Ecommerce_Cat_Art_Classification_1");
                        SyncLevel(context, "Tb_Cat_Art_Classification_2", "Tb_Ecommerce_Cat_Art_Classification_2");
                        SyncLevel(context, "Tb_Cat_Art_Classification_3", "Tb_Ecommerce_Cat_Art_Classification_3");
                        SyncLevel(context, "Tb_Cat_Art_Classification_4", "Tb_Ecommerce_Cat_Art_Classification_4");
                        SyncLevel(context, "Tb_Cat_Art_Classification_5", "Tb_Ecommerce_Cat_Art_Classification_5");
                        SyncLevel(context, "Tb_Cat_Art_Classification_6", "Tb_Ecommerce_Cat_Art_Classification_6");
                        SyncLevel(context, "Tb_Cat_Art_Classification_7", "Tb_Ecommerce_Cat_Art_Classification_7");
                        SyncLevel(context, "Tb_Cat_Art_Classification_8", "Tb_Ecommerce_Cat_Art_Classification_8");
                        SyncLevel(context, "Tb_Cat_Art_Classification_9", "Tb_Ecommerce_Cat_Art_Classification_9");
                        SyncLevel(context, "Tb_Cat_Art_Classification_10", "Tb_Ecommerce_Cat_Art_Classification_10");
                        SyncLevel(context, "Tb_Cat_Art_Classification_11", "Tb_Ecommerce_Cat_Art_Classification_11");
                        SyncLevel(context, "Tb_Cat_Art_Classification_12", "Tb_Ecommerce_Cat_Art_Classification_12");

                        tx.Commit();
                    }
                    catch
                    {
                        if (tx.UnderlyingTransaction.Connection != null)
                            tx.Rollback();

                        throw;
                    }
                }
            }
        }

        private void SyncLevel(
       ERPContext context,
       string posTable,
       string ecommerceTable)
        {
            context.Database.ExecuteSqlCommand($"SET IDENTITY_INSERT {ecommerceTable} ON");

            context.Database.ExecuteSqlCommand($@"
        INSERT INTO {ecommerceTable}
        (Id, Code, Name, Description, Active, Cat_CompanyId_FK, Created_Date, Created_User)
        SELECT
            p.Id,
            p.Code,
            p.Name,
            p.Name,
            p.Active,
            p.Cat_CompanyId_FK,
            p.Created_Date,
            @UserId
        FROM {posTable} p
        WHERE p.Cat_CompanyId_FK = @CompanyId
          AND NOT EXISTS (
              SELECT 1
              FROM {ecommerceTable} e
              WHERE e.Id = p.Id
          )",
                new SqlParameter("@CompanyId", CurrentCompanyId),
                new SqlParameter("@UserId", CurrentUserId)
            );

            context.Database.ExecuteSqlCommand($"SET IDENTITY_INSERT {ecommerceTable} OFF");
        }


        public ActionResult GetSubgroupByGroup(int GroupId)
        {
            try
            {
                return Json(_IComboBox.GetSubGroupEcommerce(GroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetThirdGroupBySubGroup(int SubGroupId)
        {
            try
            {
                return Json(_IComboBox.GetThirdGroupEcommerce(CurrentCompanyId, SubGroupId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult CancelItem(int Id)
        {
            try
            {
                var _data = _Ecommerce_ItemsRepository.GetSingle(a => a.Id == Id);
                if (_data == null)
                    return Json(0);

                //if (_Inventory.Sys_InventoryStatusId_FK > 4)
                //    return Json(0);

                _data.Active = false;
                _data.Modified_User = CurrentUserId;
                _data.Modified_Date = DateTime.Now;

                _unitOfWork.Commit();

                return Json(1);



            }
            catch { return Json(0); }
        }


      
        #endregion


        private void GetViewBags()
        {

            ViewBag.TypeWarehouse = _IComboBox.GetTypeWarehouse(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.ValueWithExistence = true;
            ViewBag.ValueWithExpiration = 1;
            ViewBag.Group = _IComboBox.GetGroupEcommerce(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroupL(CurrentCompanyId, true);
            //ViewBag.ShowCosts = CurrentUserShowCosts;
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
           
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.GroupbyUser = _IComboBox.GetGroupbyUser(CurrentCompanyId, true, CurrentUserId);
            ViewBag.Cl1 = _IComboBox.GetArt_E_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_E_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_E_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_E_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_E_Classification_5(CurrentCompanyId, true);

            ViewBag.Cl6 = _IComboBox.GetArt_E_Classification_6(CurrentCompanyId, true);
            ViewBag.Cl7 = _IComboBox.GetArt_E_Classification_7(CurrentCompanyId, true);
            ViewBag.Cl8 = _IComboBox.GetArt_E_Classification_8(CurrentCompanyId, true);
            ViewBag.Cl9 = _IComboBox.GetArt_E_Classification_9(CurrentCompanyId, true);
            ViewBag.Cl10 = _IComboBox.GetArt_E_Classification_10(CurrentCompanyId, true);
            ViewBag.Cl11 = _IComboBox.GetArt_E_Classification_11(CurrentCompanyId, true);
            ViewBag.Cl12 = _IComboBox.GetArt_E_Classification_12(CurrentCompanyId, true);



        }



        private string GetParentName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return name;

            int lastDash = name.LastIndexOf('-');
            return lastDash > 0 ? name.Substring(0, lastDash) : name;
        }



    }
}