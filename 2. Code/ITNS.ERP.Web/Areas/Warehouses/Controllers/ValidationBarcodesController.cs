using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class ValidationBarcodesController : BaseController
    {
        #region Properties

        private readonly IEntityBaseRepository<Model.Article> _ItemReporsitory;
        private readonly IEntityBaseRepository<Model.ItemBarcodes> _ItemBarCodeRepository;

        #endregion 
        #region Constrcutor
        public ValidationBarcodesController(IEntityBaseRepository<Model.Article> ItemReporsitory,
            IEntityBaseRepository<Model.ItemBarcodes> ItemBarCodeRepository,
             IUnitOfWork _unitOfWork
            ) : base(_unitOfWork)
        {
            _ItemReporsitory = ItemReporsitory;
            _ItemBarCodeRepository = ItemBarCodeRepository;
        }
        #endregion

        // GET: Warehouses/ValidationBarcodes
        //[OutputCache(Duration = 360)]
        public ActionResult Index()
        {
            return View();
        }
     
        #region ajax

        
        [OutputCache(Duration = 30, VaryByParam = "ItemCode", Location = OutputCacheLocation.Server)]
        public ActionResult GetDataByItemCode(string ItemCode)
        {
            var Codes = _ItemBarCodeRepository.FindBy(a => a.BarCodesFromProviders.Code == ItemCode)
               .Select(a => new { Id = a.Cat_ItemId_FK,a.Article.Code, a.Article.Name, a.Article.Description, a.Article.Active, StandarLabelId= a.Article.StandarLabels })
               .ToList();

            var Item = _ItemReporsitory.FindBy(a => a.UPC == ItemCode)
                 .Select(a => new { a.Id,a.Code, a.Name, a.Description, a.Active, StandarLabelId=a.StandarLabels })
                 .ToList();



            var _codes = new Dictionary<int, object>();

            if (Codes.Any())
            {
                foreach (var item in Codes)
                {
                    var datos = new
                    {
                        item.Id,
                        item.Name,
                        item.Code,
                        item.Description,
                        item.Active,
                        item.StandarLabelId,
                        StandarLabel = item.StandarLabelId?.GetDisplayName()
                    };
                    
                        
                    _codes.Add(item.Id, datos);
                }

            }

            if (Item.Any())
            {
                foreach (var item in Item)
                {
                    var datos = new
                    {
                        item.Id,
                        item.Code,
                        item.Name,
                        item.Description,
                        item.Active,
                        item.StandarLabelId,
                        StandarLabel = item.StandarLabelId?.GetDisplayName()
                    };
                    _codes.Add(item.Id, datos);
                }
                    
            }

            if (_codes.Any())
                    return Json( _codes.Values.Distinct());
                
               
            

            return Json(0);

        }
        #endregion
    }
}