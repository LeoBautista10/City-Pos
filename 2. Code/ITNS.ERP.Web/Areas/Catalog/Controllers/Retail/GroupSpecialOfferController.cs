using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog.SpecialOffers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.SpecialOffers
{
    public class GroupSpecialOfferController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Group_SpecialOffer> _Group_SpecialOfferRepository;
        private readonly IEntityBaseRepository<Group_SpecialOfferItems> _Group_SpecialOfferItemsRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IComboBox _IComboBox;
        #endregion
        #region Constructor
        public GroupSpecialOfferController(
            IEntityBaseRepository<Group_SpecialOffer> Group_SpecialOfferRepository,
            IEntityBaseRepository<Group_SpecialOfferItems> Group_SpecialOfferItemsRepository,
            IEntityBaseRepository<Article> ArticleRepository,
             IComboBox IComboBox,
            IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _Group_SpecialOfferRepository = Group_SpecialOfferRepository;
            _Group_SpecialOfferItemsRepository = Group_SpecialOfferItemsRepository;
            _ArticleRepository = ArticleRepository;
            _IComboBox = IComboBox;
        }
        #endregion
        // GET: Catalog/GroupSpecialOffer
        #region Actions

        public ActionResult Index()
        {
            List<Group_SpecialOfferVM> Items = new List<Group_SpecialOfferVM>();
            _Group_SpecialOfferRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                         .ToList()
                                         .ForEach(item => Items.Add(new Group_SpecialOfferVM(item)));

            ViewBag.ActionMenuUrl = "/Catalog/GroupSpecialOffer/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Items);
        }

        public ActionResult Create()
        {


            ViewBag.Title = string.Format("{0} {1} || {2}", Resource.Group, Resource.SpecialOffer, Resource.Gift);
            ViewBag.Action = "Create";
            GetViewBags();
            
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Group_SpecialOfferVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                if (_Group_SpecialOfferRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                {
                    ModelState.AddModelError("Code", Resource.CodeExists);
                    goto _return;
                }

                if (!vm.Items.Any(a => a.Selected))
                {
                    ModelState.AddModelError("Items", Resource.RequisitionError2);
                    goto _return;
                }

                Group_SpecialOffer NewOffer = new Group_SpecialOffer();
                NewOffer.UpdateGroup_SpecialOffer(vm, CurrentUserId, CurrentCompanyId, true);
                _Group_SpecialOfferRepository.Add(NewOffer);
                _unitOfWork.Commit();
                return RedirectToAction("Index");


            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            ViewBag.Title = string.Format("{0} {1} || {2}", Resource.Group, Resource.SpecialOffer, Resource.Gift);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuOperation = "Write";
            GetViewBags();
            return View(vm);

        }

        public ActionResult Edit(int Id)
        {
            var OfferData = _Group_SpecialOfferRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (OfferData == null)
                return RedirectToAction("Index");
            ViewBag.Title = string.Format("{0} {1} || {2}", Resource.Group, Resource.SpecialOffer, Resource.Gift);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuOperation = "Edit";
            GetViewBags();
            return View("Create", new Group_SpecialOfferVM(OfferData));
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult Edit(Group_SpecialOfferVM vm)
        {
            var OfferData = _Group_SpecialOfferRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (OfferData == null)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                goto _return;

            if (_Group_SpecialOfferRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
            {
                ModelState.AddModelError("Code", Resource.CodeExists);
                goto _return;
            }

            if (!vm.Items.Any(a => a.Selected))
            {
                ModelState.AddModelError("Items", Resource.RequisitionError2);
                goto _return;
            }


            try
            {
                _Group_SpecialOfferItemsRepository.DeleteWhere(a => a.Cat_Group_SpecialOfferId_FK == vm.Id);
                _unitOfWork.Commit();

                OfferData.UpdateGroup_SpecialOffer(vm, CurrentUserId, CurrentCompanyId, false);
                _Group_SpecialOfferRepository.Edit(OfferData);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


        _return:
            _Group_SpecialOfferItemsRepository.DeleteWhere(a => a.Cat_Group_SpecialOfferId_FK == vm.Id);
            _unitOfWork.Commit();


            ViewBag.Title = string.Format("{0} {1} || {2}", Resource.Group, Resource.SpecialOffer, Resource.Gift);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuOperation = "Edit";
            GetViewBags();
            return View("Create", new Group_SpecialOfferVM(OfferData));


        }

        

        public ActionResult Detail(int Id)
        {
            var offerdata = _Group_SpecialOfferRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (offerdata == null)
                return RedirectToAction("Index");

            Group_SpecialOfferVM vm = new Group_SpecialOfferVM(offerdata);
            

            ViewBag.Title = string.Format("{0} {1} || {2}", Resource.Group, Resource.SpecialOffer,Resource.Gift);
            ViewBag.Action = "Detail";

            ViewBag.ActionMenuOperation = "Detail";
            GetViewBags();
            return View("Create",vm);
        }

        #endregion
        #region Private

        public void GetViewBags()
        {
            ViewBag.ActionMenuUrl = "/Catalog/GroupSpecialOffer/Index";

            ViewBag.Type = _IComboBox.GetType(CurrentCompanyId, true);
            ViewBag.Class = _IComboBox.GetClass(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.TypeProduct = _IComboBox.GetTypeProduct(true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, null);
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.SubGroup = _IComboBox.GetSubGroup(null, true);
            ViewBag.Article = _IComboBox.GetArticle(CurrentCompanyId, true);

            ViewBag.Cl1 = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Cl2 = _IComboBox.GetArt_Classification_2(CurrentCompanyId, true);
            ViewBag.Cl3 = _IComboBox.GetArt_Classification_3(CurrentCompanyId, true);
            ViewBag.Cl4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);
            ViewBag.Cl5 = _IComboBox.GetArt_Classification_5(CurrentCompanyId, true);
        }
        #endregion

        #region Ajax

        public ActionResult GetItems( int? Type,int? Class,int? Brand, int? ArticleId,int? GroupId, int? SubgroupId,  int? Cl1, int? Cl2, int? Cl3, int? Cl4, int? Cl5, int? Group3Id)
        {

            List<Group_SpecialOfferVM> PriceListItems = new List<Group_SpecialOfferVM>();
            try
            {

              

                    

                var TypeProduct = new List<int>() { 2,7};
          

                var ItemData = _ArticleRepository.GetArticles(CurrentCompanyId, Type, Class, GroupId, SubgroupId, TypeProduct, Brand, ArticleId, Cl1, Cl2, Cl3, Cl4, Cl5, true, Group3Id).ToList();

                //ItemData.Select(a => new { a.Id, a.GetFullName_POS });

                return Json(ItemData.Select(a => new { a.Id, Name=a.GetFullName_POS }));

                    
            }
            catch (System.Exception e)
            {

                return Json(0);
            }

        }
        public ActionResult GetSubGroups(int GroupId)
        {
            return Json(_IComboBox.GetSubGroup(GroupId, true));
        }
        public ActionResult GetThirdGroupBySubGroup(List<int> SubGroupId)
        {
            return Json(_IComboBox.GetThirdGroup(CurrentCompanyId, SubGroupId, true));
        }

        #endregion
    }
}