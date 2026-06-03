using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class Retail_Article_PayjoyModelController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Article> _ItemRepository;
        private readonly IEntityBaseRepository<Retail_Article_PayjoyModel> _Retail_Article_PayjoyModelRepository;
        private readonly IEntityBaseRepository<Retail_PayjoyModel> _Retail_PayjoyModelRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IComboBox _IComboBox;

        #endregion
        #region Constructor
        public Retail_Article_PayjoyModelController(
            IEntityBaseRepository<Model.Article> ItemRepository,
            IEntityBaseRepository<Retail_Article_PayjoyModel> Retail_Article_PayjoyModelRepository,
            IEntityBaseRepository<Retail_PayjoyModel> Retail_PayjoyModelRepository,
            IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _Retail_Article_PayjoyModelRepository = Retail_Article_PayjoyModelRepository;
            _Retail_PayjoyModelRepository = Retail_PayjoyModelRepository;
            _IComboBox = IComboBox;
            _ItemRepository = ItemRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
        }
        #endregion

        // GET: Catalog/Retail_Article_PayjoyModel
        public ActionResult Index()
        {
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true); 
            ViewBag.Classification2 = Resource.Model;
            ViewBag.Title = Resource.Catalog + " " + Resource.Model+" PayJoy";
            ViewBag.PayJoyModels = _IComboBox.GetRetail_PayjoyModel(CurrentCompanyId, true);
            ViewBag.Items = GetItems();
            return View(new List<Retail_Article_PayjoyModelVM>());
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string Brand, int? Model)
        {
            var PayJoyItemsData = _Retail_Article_PayjoyModelRepository.FindBy(a => (Model == null || a.Article.Cat_Classification_2Id_FK == Model) &&
                                                                            (Brand == "" || a.Article.Cat_Brand.Name == Brand))
                                                            .Include(x => x.Article)
                                                            .Include(x => x.Retail_PayjoyModel)
                                                            .AsNoTracking()
                                                            .ToList()
                                                            .Select(x => new Retail_Article_PayjoyModelVM(x));




            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Title = Resource.Catalog + " " + Resource.Model + " PayJoy";
            ViewBag.PayJoyModels = _IComboBox.GetRetail_PayjoyModel(CurrentCompanyId, true);
            ViewBag.Items = GetItems();
            return View(PayJoyItemsData);
        }

        #region Ajax
        [HttpPost]
        public IEnumerable<SelectListItem> GetItems( )
        {

            var PayJoyTypeSale = _RetailTypeSaleRepository.FindBy(a => a.Code == "VTAPAYJOY" && a.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault();

            var typeItems = new List<int>() { 2 };
            var SubGropup = PayJoyTypeSale.RetailTypeSaleSubGroup.Select(a => a.Cat_SubGroupId_FK);

           return  _ItemRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                          a.Active &&
                                          a.ArticleTypeProduct.Any(b => typeItems.Contains(b.Sys_TypeProductId_FK)) &&
                                          SubGropup.Contains(a.Cat_SubgroupId_FK)
                                          ).AsNoTracking()
                                          .ToList().Select(a => new SelectListItem() { Value = a.Id.ToString(), Text = a.GetFullName_POS });







        }


     

        [HttpPost]
        public ActionResult Save(List<int> ArticleId, int PayjoyId)
        {
          
               bool existingRelation= _Retail_Article_PayjoyModelRepository.FindBy(a => a.Cat_Retail_PayjoyModelId_FK == PayjoyId && ArticleId.Contains( a.Cat_ArticleId_FK))
                                                     .Any();

                if (existingRelation)
                    return Json(new { success=false, message="uno o varios articulos ya se encuentran relacionados, favor de verificar" });

              var NewRelations=  ArticleId.Select(id => new Retail_Article_PayjoyModel() { Cat_ArticleId_FK = id, Cat_Retail_PayjoyModelId_FK = PayjoyId,Created_Date=DateTime.Now, Created_User=CurrentUserId }).ToList();
                _Retail_Article_PayjoyModelRepository.AddRange(NewRelations);
                _unitOfWork.Commit();

                return Json(new { success =true});

        }

        [HttpPost]
        public ActionResult Delete(int Id)
        {
            var data = _Retail_Article_PayjoyModelRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if(data==null)
                return Json(new { success = false });

            _Retail_Article_PayjoyModelRepository.Delete(data);
            _unitOfWork.Commit();

            return Json(new { success = true });
        }
        #endregion


    }
}