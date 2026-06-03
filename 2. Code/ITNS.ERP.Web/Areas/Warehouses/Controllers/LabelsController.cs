using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Label;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNS.ERP.Web.ViewModels.Warehouses.Consolidated;
using ITNS.ERP.Web.ViewModels.Warehouses.Labels;
using ITNSPDF;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Warehouses.Controllers
{
    public class LabelsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<PlanningFinishedProduct> _PlanningFinishedProductRepository;
        private readonly IEntityBaseRepository<Consolidated> _ConsolidatedRepository;
        private readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        private readonly IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository;
        private readonly IEntityBaseRepository<Assets> _AssetsRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        protected readonly IComboBox _IComboBox;
        #endregion

        #region Constructor 
        public LabelsController(
            IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<PlanningFinishedProduct> PlanningFinishedProductRepository
            , IEntityBaseRepository<Consolidated> ConsolidatedRepository
            , IEntityBaseRepository<Reception> ReceptionRepository
            , IEntityBaseRepository<ReceptionItem> ReceptionItemRepository
            , IEntityBaseRepository<Assets> AssetsRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<MassTransfer> MassTransferRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _PlanningFinishedProductRepository = PlanningFinishedProductRepository;
            _ConsolidatedRepository = ConsolidatedRepository;
            _IComboBox = IComboBox;
            _ReceptionRepository = ReceptionRepository;
            _ReceptionItemRepository = ReceptionItemRepository;
            _AssetsRepository = AssetsRepository;
            _ArticleRepository = ArticleRepository;
            _ParameterRepository = ParameterRepository;
            _MassTransferRepository = MassTransferRepository;
        }
        #endregion

        #region Actions

        public ActionResult FinishedProductFromLotItemFolio()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FinishedProductFromLotItemFolio(FinishedProductVM vm)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/FP");
            try
            {
                int StandardPack = vm.StandardPack;

                var LotItem = _Warehouse_LotItemRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (LotItem == null)
                    return RedirectToAction("Index", "Home", new { Area = "" });

                var ParendId = ReturnParendId(LotItem);

                var FinishedProduct = _PlanningFinishedProductRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == ParendId, a => a.PlanningHead.SaleItem.Article.ProductionData);
                if (FinishedProduct == null)
                {
                    vm = new FinishedProductVM(LotItem, StandardPack);

                    //return RedirectToAction("Index", "Home", new { Area = "" });
                }
                else
                    vm = new FinishedProductVM(FinishedProduct, StandardPack, LotItem.CurrentQuantity);

                // vm.LotItemFolio = LotItem.Folio;

                //FinishedProductVM vm = new FinishedProductVM(FinishedProduct);

                Directory.CreateDirectory(PathTemp);

                #region Bar Codes

                //ArticleCode
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //PartNumber
                Image ImgPartNumber = BarCode.BarCode128(vm.PartNumber, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "PartNumber.png";
                ImgPartNumber.Save(FullPath);
                ViewBag.ImgPartNumber = FullPath;

                //StandardPack
                Image ImgStandardPack = BarCode.BarCode128(vm.StandardPack.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "StandardPack.png";
                ImgStandardPack.Save(FullPath);
                ViewBag.ImgStandardPack = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //LotItemFolio
                Image ImgLotItemFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "LotItemFolio.png";
                ImgLotItemFolio.Save(FullPath);
                ViewBag.ImgLotItemFolio = FullPath;

                //Residue
                if (vm.Residue != 0)
                {
                    Image ImgResidue = BarCode.BarCode128(vm.Residue.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "Residue.png";
                    ImgResidue.Save(FullPath);
                    ViewBag.ImgResidue = FullPath;
                }

                //SaleArticleCode
                Image ImgSaleArticleCode = BarCode.BarCode128(vm.SaleArticleCode, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "SaleArticleCode.png";
                ImgSaleArticleCode.Save(FullPath);
                ViewBag.ImgSaleArticleCode = FullPath;

                #endregion

                var builder = new PDFResult(this, "FinishedProduct", vm, true, 439, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                return pdf;
            }
            catch { return RedirectToAction("Index", "Home", new { Area = "" }); }
            finally
            {
                try
                {
                    if (Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp, true);
                }
                catch { }
            }

            //return View();
        }

        public ActionResult FinishedProduct(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/FP");
            try
            {
                var FinishedProduct = _PlanningFinishedProductRepository.GetSingle(a => a.Id == Id, a => a.PlanningHead.SaleItem.Article.ProductionData);
                if (FinishedProduct == null)
                    return RedirectToAction("Index", "Home", new { Area = "" });

                FinishedProductVM vm = new FinishedProductVM(FinishedProduct);

                Directory.CreateDirectory(PathTemp);

                #region Bar Codes

                //ArticleCode
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //PartNumber
                Image ImgPartNumber = BarCode.BarCode128(vm.PartNumber, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "PartNumber.png";
                ImgPartNumber.Save(FullPath);
                ViewBag.ImgPartNumber = FullPath;

                //StandardPack
                Image ImgStandardPack = BarCode.BarCode128(vm.StandardPack.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "StandardPack.png";
                ImgStandardPack.Save(FullPath);
                ViewBag.ImgStandardPack = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //LotItemFolio
                Image ImgLotItemFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "LotItemFolio.png";
                ImgLotItemFolio.Save(FullPath);
                ViewBag.ImgLotItemFolio = FullPath;

                //Residue
                if (vm.Residue != 0)
                {
                    Image ImgResidue = BarCode.BarCode128(vm.Residue.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "Residue.png";
                    ImgResidue.Save(FullPath);
                    ViewBag.ImgResidue = FullPath;
                }

                //SaleArticleCode
                Image ImgSaleArticleCode = BarCode.BarCode128(vm.SaleArticleCode, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "SaleArticleCode.png";
                ImgSaleArticleCode.Save(FullPath);
                ViewBag.ImgSaleArticleCode = FullPath;

                #endregion

                var builder = new PDFResult(this, "FinishedProduct", vm, true, 439, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                return pdf;
            }
            catch (Exception e)
            { return RedirectToAction("Index", "Home", new { Area = "" }); }
            finally
            {
                try
                {
                    if (Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp, true);
                }
                catch { }
            }
        }

        public ActionResult FinishedProductFromLotItem(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/FP");
            try
            {
                var LotItem = _Warehouse_LotItemRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (LotItem == null)
                    return RedirectToAction("Index", "Home", new { Area = "" });

                var ParendLotItemId = ReturnParendId(LotItem);

                var FinishedProduct = _PlanningFinishedProductRepository.GetSingle(a => a.WHS_WarehouseLotItemId_FK == ParendLotItemId, a => a.PlanningHead.SaleItem.Article.ProductionData);
                if (FinishedProduct == null)
                    return RedirectToAction("Index", "Home", new { Area = "" });

                FinishedProductVM vm = new FinishedProductVM(FinishedProduct, LotItem.Folio, Convert.ToInt32(LotItem.CurrentQuantity));

                Directory.CreateDirectory(PathTemp);

                #region Bar Codes

                //ArticleCode
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //PartNumber
                Image ImgPartNumber = BarCode.BarCode128(vm.PartNumber, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "PartNumber.png";
                ImgPartNumber.Save(FullPath);
                ViewBag.ImgPartNumber = FullPath;

                //StandardPack
                Image ImgStandardPack = BarCode.BarCode128(vm.StandardPack.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "StandardPack.png";
                ImgStandardPack.Save(FullPath);
                ViewBag.ImgStandardPack = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //LotItemFolio
                Image ImgLotItemFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "LotItemFolio.png";
                ImgLotItemFolio.Save(FullPath);
                ViewBag.ImgLotItemFolio = FullPath;

                //Residue
                if (vm.Residue != 0)
                {
                    Image ImgResidue = BarCode.BarCode128(vm.Residue.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "Residue.png";
                    ImgResidue.Save(FullPath);
                    ViewBag.ImgResidue = FullPath;
                }

                //SaleArticleCode
                Image ImgSaleArticleCode = BarCode.BarCode128(vm.SaleArticleCode, 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "SaleArticleCode.png";
                ImgSaleArticleCode.Save(FullPath);
                ViewBag.ImgSaleArticleCode = FullPath;

                #endregion

                var builder = new PDFResult(this, "FinishedProduct", vm, true, 439, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                return pdf;
            }
            catch { return RedirectToAction("Index", "Home", new { Area = "" }); }
            finally
            {
                try
                {
                    if (Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp, true);
                }
                catch { }
            }
        }

        public ActionResult RawMaterial()
        {
            ViewBag.ActionMenuUrl = "/Warehouses/Labels/RawMaterial";

            return View();
        }

        public ActionResult LabelRawMaterialFromMassTransfer(RawMaterialVM vm)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/RM");
            try
            {
                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == vm.LotItemId, a => a.Warehouse_Lot.WarehouseItem.Article);
                if (LotItem == null)
                    return RedirectToAction("Index", "Home", new { Area = "" });

                vm.ArticleCode = LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
                vm.Articledescription = LotItem.Warehouse_Lot.WarehouseItem.Article.Name;
                vm.Lot = LotItem.Warehouse_Lot.Lot;
                vm.LotItemFolio = LotItem.Folio;
                vm.Reception = LotItem.Created_Date;
                vm.SReception = LotItem.Created_Date.ToString("yyyy-MM-dd");

                if (vm.Articledescription.Count() > 40)
                    vm.ShortArticledescription = vm.Articledescription.Substring(0, 40);
                else
                    vm.ShortArticledescription = vm.Articledescription;

                Directory.CreateDirectory(PathTemp);

                #region Bar Codes

                //ArticleCode
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode, 60);
                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //Folio
                Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Quantity
                Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 60);
                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Quantity.png";
                ImgQuantity.Save(FullPath);
                ViewBag.ImgQuantity = FullPath;

                #endregion

                var builder = new PDFResult(this, "LabelRawMaterial", vm, true, 439, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                return pdf;
            }
            catch { return RedirectToAction("Index", "Home", new { Area = "" }); }
            finally
            {
                try
                {
                    if (Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp, true);
                }
                catch { }
            }
        }

        public ActionResult LabelRawMaterial(RawMaterialVM vm)
        {
            string PathTemp = Server.MapPath("~/Files/Labels/RM");
            try
            {
                if (ModelState.IsValid)
                {
                    Directory.CreateDirectory(PathTemp);

                    #region Bar Codes

                    //ArticleCode
                    Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode, 60);
                    string FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "ArticleCode.png";
                    ImgArticleCode.Save(FullPath);
                    ViewBag.ImgArticleCode = FullPath;

                    //Lot
                    Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Lot.png";
                    ImgLot.Save(FullPath);
                    ViewBag.ImgLot = FullPath;

                    //Folio
                    Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                    ImgFolio.Save(FullPath);
                    ViewBag.ImgFolio = FullPath;

                    //Quantity
                    Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Quantity.png";
                    ImgQuantity.Save(FullPath);
                    ViewBag.ImgQuantity = FullPath;

                    #endregion

                    var builder = new PDFResult(this, "LabelRawMaterial", vm, true, 439, 297, 3, 3, 3, 3);
                    var pdf = builder.GetPdfLabels();

                    return pdf;
                    //return View(vm);
                }
                else
                {
                    return RedirectToAction("Index", "Home", new { Area = "" });
                }
            }
            catch { return RedirectToAction("Index", "Home", new { Area = "" }); }
            finally
            {
                try
                {
                    if (Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp, true);
                }
                catch { }
            }
        }

        public ActionResult Consolidated(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Consolidated");
            try
            {
                var Consolidated = _ConsolidatedRepository.GetSingle(a => a.Id == Id);
                if (Consolidated == null)
                    return RedirectToAction("Index", "Home", new { Area = "" });

                ConsolidatedVM vm = new ConsolidatedVM(Consolidated);

                Directory.CreateDirectory(PathTemp);

                #region Bar Codes

                //Article Code
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Folio
                Image ImgFolio = BarCode.BarCode128(vm.Folio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Quantity
                Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Quantity.ToString() + "_" + "Quantity.png";
                ImgQuantity.Save(FullPath);
                ViewBag.ImgQuantity = FullPath;

                #endregion

                var builder = new PDFResult(this, "Consolidated", vm, true, 439, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                return pdf;
            }
            catch { return RedirectToAction("Index", "Home", new { Area = "" }); }
            finally
            {
                try
                {
                    if (Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp, true);
                }
                catch { }
            }
        }

        public ActionResult GetLabelReceptionByItem(int ReceptionItemId)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                var data = _ReceptionItemRepository.GetSingle(a => a.Id == ReceptionItemId);

                if (data == null)
                    return RedirectToAction("ServerConection", "Error", new { area = "" });

                Web.ViewModels.Labels.ReceptionItemVM vm = new ViewModels.Labels.ReceptionItemVM(data);

                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);
                //Article Code
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Folio
                Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Lot.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //Quantity
                Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Quantity.ToString() + "_" + "Quantity.png";
                ImgQuantity.Save(FullPath);
                ViewBag.ImgQuantity = FullPath;

                //Serie
                if (!string.IsNullOrEmpty(vm.Serie))
                {
                    Image ImgSerie = BarCode.BarCode128(vm.Serie.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.Serie.ToString() + "_" + "Serie.png";
                    ImgSerie.Save(FullPath);
                    ViewBag.ImgSerie = FullPath;
                }
                else
                    ViewBag.ImgSerie = "";

                #endregion


                if (data.PurchaseOrderItem.Article.Label_Info.Count() != 0)
                {

                    //Folio QR
                    Image ImgFolioQR = BarCode.BarCodeQR(vm.LotItemFolio.ToString());
                    FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                    string Icon1 = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                    ImgFolioQR.Save(FullPath); 

                    var LI = data.PurchaseOrderItem.Article.Label_Info.FirstOrDefault();
                    LabelEntities Data = new LabelEntities();

                    Data.Den_Distin = LI.Den_Distin;
                    Data.Den_General = LI.Den_General;
                    Data.Referencia = data.PurchaseOrderItem.Article.Code; 
                    Data.Serie = data.NoSerialized;
                    Data.Caducidad = data.Warehouse_LotItem.ExpireDate.Value.ToShortDateString();
                    Data.Conteint = LI.Conteint;
                    Data.QR = FullPath;
                    Data.Icon1 = Server.MapPath("~/Files/Labels/Icon/Icono2.PNG");
                    if (LI.Import)
                    {
                        Data.ImportData = LI.Import_String;
                        Data.ImportDataFullAddres = data.Reception.Company.FullAddres;
                    }
                    else
                    {
                        Data.ImportData = "";
                        Data.ImportDataFullAddres = "";
                    } 
                    Data.DirecctionProv = LI.DirecctionProv;
                    Data.Register = LI.Register;
                    Data.Icon2 = "";
                    if (LI.Leyend)
                    {
                        Data.Legend = LI.Leyend_String;
                    }
                    else
                    {
                        Data.Legend = "";
                    } 
                    if (LI.Quantity)
                    {
                        Data.Icon2 += @"<img style='width:20px;' src='" + Server.MapPath("~/Files/Labels/Icon/cantidad.PNG") + "' />" + string.Format("{0:n0}", LI.QuantityBox);
                      
                    }
                    foreach (var ic in data.PurchaseOrderItem.Article.Label_ArtIcon)
                    {
                        Data.Icon2 += @"<img style='width:20px;float: right;' src='" + ic.Label_Icon.Url+"' />";
                    } 
                    Data.LotItemFolio = vm.LotItemFolio.ToString();

                    string body = BindDataToNotification(Data, LI.Label_Desing.Body);

                    ViewBag.body = body;

                    var builder = new PDFResult(this, "GetLabelByArt", vm, true,
                        LI.Label_Desing.Width, 
                        LI.Label_Desing.Heigth, 
                        LI.Label_Desing.MarginX, 
                        LI.Label_Desing.MarginX, 
                        LI.Label_Desing.MarginY, 
                        LI.Label_Desing.MarginY);
                    var pdf = builder.GetPdfLabels();

                    if (!Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp);

                    return pdf;
                }
                else
                {

                    var builder = new PDFResult(this, "GetLabelReceptionByItem", vm, true, 300, 297, 3, 3, 3, 3);
                    var pdf = builder.GetPdfLabels();

                    //var builder = new PDFResult(this, "FinishedProduct", vm);
                    //var pdf = builder.GetPdf();

                    if (!Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp);

                    return pdf;
                }


            }
            catch (Exception e)
            {
                return RedirectToAction("ServerConection", "Error", new { area = "" });
            }

        }

        public ActionResult GetLabelWitemByItem(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                var data = _Warehouse_LotItemRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return RedirectToAction("ServerConection", "Error", new { area = "" });



                Web.ViewModels.Labels.ReceptionItemVM vm = new ViewModels.Labels.ReceptionItemVM(data, "", "");

                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);
                //Article Code
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Folio
                Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Lot.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //Quantity
                Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Quantity.ToString() + "_" + "Quantity.png";
                ImgQuantity.Save(FullPath);
                ViewBag.ImgQuantity = FullPath;

                //Serie
                if (!string.IsNullOrEmpty(vm.Serie))
                {
                    Image ImgSerie = BarCode.BarCode128(vm.Serie.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.Serie.ToString() + "_" + "Serie.png";
                    ImgSerie.Save(FullPath);
                    ViewBag.ImgSerie = FullPath;
                }
                else
                    ViewBag.ImgSerie = "";

                #endregion

                var builder = new PDFResult(this, "GetLabelReceptionByItem", vm, true, 300, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                if (!Directory.Exists(PathTemp))
                    Directory.Delete(PathTemp);

                return pdf;


            }
            catch
            {
                return RedirectToAction("ServerConection", "Error", new { area = "" });
            }

        }


        public ActionResult GetLabelWitemByItem_Entry(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                var data = _Warehouse_LotItemRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return RedirectToAction("ServerConection", "Error", new { area = "" });
                //return Content("DAta null id=>" + Id);
                string LabelNumber = "";
                string CPU = "";

                if (data.Warehouse_Lot.WarehouseItem.Article.IsAsset)
                {
                    int FOlio = Helpers.Utilities.GetLotItemParent(data).Folio;


                    LabelNumber = _AssetsRepository.GetSingle(a => a.Warehouse_LotItem_Folio == FOlio)?.LabelNumber;
                    CPU = _AssetsRepository.GetSingle(a => a.Warehouse_LotItem_Folio == FOlio)?.ExtraField1;

                }


                Web.ViewModels.Labels.ReceptionItemVM vm = new ViewModels.Labels.ReceptionItemVM(data, LabelNumber, CPU);

                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);
                //Article Code
                Image ImgArticleCode = BarCode.BarCode128(vm.Article_Code.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Folio
                //Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 90);
                Image ImgFolio = BarCode.BarCodeQR(vm.LotItemFolio.ToString());

                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Lot.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //Quantity
                Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Quantity.ToString() + "_" + "Quantity.png";
                ImgQuantity.Save(FullPath);
                ViewBag.ImgQuantity = FullPath;

                //Serie
                if (!string.IsNullOrEmpty(vm.Serie))
                {
                    Image ImgSerie = BarCode.BarCode128(vm.Serie.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.Serie.ToString() + "_" + "Serie.png";
                    ImgSerie.Save(FullPath);
                    ViewBag.ImgSerie = FullPath;
                }
                else
                    ViewBag.ImgSerie = "";

                #endregion



                //var builder = new PDFResult(this, "GetLabelWitemByItem_Entry", vm, true, 192, 384, 3, 3, 3, 3);
                var builder = new PDFResult(this, "GetLabelWitemByItem_EntryV2", vm, true, 192, 384, 3, 3, 3, 3);


                var pdf = builder.GetPdfLabels();


                if (Directory.Exists(PathTemp))
                    Directory.Delete(PathTemp, true);

                return pdf;


            }
            catch (Exception e)
            {
                return RedirectToAction("ServerConection", "Error", new { area = "" });

            }

        }


        public ActionResult DemoLabel(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                var data = _ArticleRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return RedirectToAction("ServerConection", "Error", new { area = "" });

                Web.ViewModels.Labels.ReceptionItemVM vm = new ViewModels.Labels.ReceptionItemVM();
                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);
                //Article Code
                Image ImgArticleCode = BarCode.BarCode128(data.Code.ToString(), 60);
                FullPath = PathTemp + "/" + data.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Folio
                Image ImgFolio = BarCode.BarCode128(data.Id.ToString(), 60);
                FullPath = PathTemp + "/" + data.Id.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(data.Code.ToString(), 60);
                FullPath = PathTemp + "/" + data.Code.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                 
                    ViewBag.ImgSerie = "";

                #endregion


                if (data.Label_Info.Count() != 0)
                {

                    var LI = data.Label_Info.FirstOrDefault();
                    LabelEntities Data = new LabelEntities();
                     
                    //Quantity
                    Image ImgQuantity = BarCode.BarCode128(LI.QuantityBox.ToString(), 60);
                    FullPath = PathTemp + "/" + LI.QuantityBox + "_" + "Quantity.png";
                    ImgQuantity.Save(FullPath);
                    ViewBag.ImgQuantity = FullPath;

                    //Folio QR
                    Image ImgFolioQR = BarCode.BarCodeQR(data.Code.ToString());
                    FullPath = PathTemp + "/" + data.Code.ToString() + "_" + "Folio.png";
                    string Icon1 = PathTemp + "/" + data.Code.ToString() + "_" + "Folio.png";
                    ImgFolioQR.Save(FullPath);

                    Data.Den_Distin = LI.Den_Distin;
                    Data.Den_General = LI.Den_General;
                    Data.Referencia = data.Code;
                    Data.Serie = "";
                    Data.Caducidad = data.Created_Date.ToShortDateString();
                    Data.Conteint = LI.Conteint;
                    Data.QR = FullPath;
                    Data.Icon1 = Server.MapPath("~/Files/Labels/Icon/Icono2.PNG");
                    if (LI.Import)
                    {
                        Data.ImportData = LI.Import_String;
                        Data.ImportDataFullAddres = data.Company.FullAddres;
                    }
                    else
                    {
                        Data.ImportData = "";
                        Data.ImportDataFullAddres = "";
                    }
                    Data.DirecctionProv = LI.DirecctionProv;
                    Data.Register = LI.Register;
                    Data.Icon2 = "";
                    if (LI.Leyend)
                    {
                        Data.Legend = LI.Leyend_String;
                    }
                    else
                    {
                        Data.Legend = "";
                    }
                    if (LI.Quantity)
                    {
                        Data.Icon2 += @"<img style='width:20px;' src='" + Server.MapPath("~/Files/Labels/Icon/cantidad.PNG") + "' />" + string.Format("{0:n0}", LI.QuantityBox);

                    }
                    foreach (var ic in data.Label_ArtIcon)
                    {
                        Data.Icon2 += @"<img style='width:20px;float: right;' src='" + ic.Label_Icon.Url + "' />";
                    }
                    Data.LotItemFolio = data.Code.ToString();

                    string body = BindDataToNotification(Data, LI.Label_Desing.Body);

                    ViewBag.body = body;

                    var builder = new PDFResult(this, "GetLabelByArt", vm, true,
                        LI.Label_Desing.Width,
                        LI.Label_Desing.Heigth,
                        LI.Label_Desing.MarginX,
                        LI.Label_Desing.MarginX,
                        LI.Label_Desing.MarginY,
                        LI.Label_Desing.MarginY);
                    var pdf = builder.GetPdfLabels();

                    if (!Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp);

                    return pdf;
                }
                else
                {

                    var builder = new PDFResult(this, "GetLabelReceptionByItem", vm, true, 300, 297, 3, 3, 3, 3);
                    var pdf = builder.GetPdfLabels(); 

                    if (!Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp);

                    return pdf;
                }


            }
            catch (Exception e)
            {
                return RedirectToAction("ServerConection", "Error", new { area = "" });
            }

        }
        #endregion

        #region Ajax

        public ActionResult SearchFolioRM(int Folio)
        {
            try
            {
                ICollection<int> TypeProducts = new List<int>()
                {
                    1//Materia Prima
                    ,3//Misceláneo
                    ,5//Indirecto
                };

                ICollection<int> Folios = new List<int>();

                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrens(LotItemParent.Folio, null);
                Folios = Childrens.Select(a => a.Folio).ToList();


                //var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == Folio, a => a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct);
                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => Folios.Contains(a.Folio), a => a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct);
                if (LotItem == null)
                    return Json(2);

                if (!LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => TypeProducts.Contains(a.Sys_TypeProductId_FK)))
                    return Json(3);

                RawMaterialVM vm = new RawMaterialVM(LotItem);
                vm.Reception = LotItemParent.Created_Date;
                vm.SReception = LotItemParent.Created_Date.ToString("yyyy-MM-dd");
                return Json(vm);
            }
            catch { return Json(0); }
        }

        public ActionResult SearchFolioFP(int Folio)
        {
            try
            {
                ICollection<int> TypeProducts = new List<int>()
                {
                    2//PT
                };
                ICollection<int> Folios = new List<int>();

                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrens(LotItemParent.Folio, null);
                Folios = Childrens.Select(a => a.Folio).ToList();

                //var LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Folio == Folio, a => a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct);

                var LotItem = _Warehouse_LotItemRepository.GetSingle(a => Folios.Contains(a.Folio), a => a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct);
                //&& (Folio == null || Folios.Contains(a.Folio))
                if (LotItem == null)
                    return Json(2);

                if (!LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => TypeProducts.Contains(a.Sys_TypeProductId_FK)))
                    return Json(3);

                FinishedProductVM vm = new FinishedProductVM(LotItem);

                return Json(vm);
            }
            catch { return Json(0); }
        }

        #endregion

        #region Private

        public int ReturnParendId(Warehouse_LotItem wli)
        {
            if (wli.Warehouse_LotItem_Parent == null)
            {
                return wli.Id;
            }
            else
            {
                return ReturnParendId(wli.Warehouse_LotItem_Parent);
            }
        }

        private string BindDataToNotification<T>(T input, string template)
        {
            var result = string.Empty;
            if (input == null || string.IsNullOrEmpty(template))
            {
                return "";
            }

            try
            {
                var members = input.GetType().GetProperties();
                result = template;

                foreach (var member in members)
                {
                    var attributes = member.GetCustomAttributes(true);
                    foreach (var attribute in attributes)
                    {
                        if (attribute is LabelFieldAttribute)
                        {
                            try
                            {
                                var value = member.GetValue(input).ToString();
                                var proprName = string.Format("[{0}]", ((LabelFieldAttribute)attribute).FieldName);

                                result = result.Replace(proprName, value);
                            }
                            catch
                            { }
                        }

                    }
                }
            }
            catch { return ""; }

            return result;
        }

        #endregion




        public ActionResult GetLabelReceptionByItemV2(int ReceptionItemId)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                var data = _ReceptionItemRepository.GetSingle(a => a.Id == ReceptionItemId);

                if (data == null)
                    return RedirectToAction("ServerConection", "Error", new { area = "" });

                Web.ViewModels.Labels.ReceptionItemVM vm = new ViewModels.Labels.ReceptionItemVM(data);

                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);
                //Article Code
                Image ImgArticleCode = BarCode.BarCode128(vm.ArticleCode.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Folio
                Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 60);
                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Lot.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //Quantity
                Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 60);
                FullPath = PathTemp + "/" + vm.Quantity.ToString() + "_" + "Quantity.png";
                ImgQuantity.Save(FullPath);
                ViewBag.ImgQuantity = FullPath;

                //Serie
                if (!string.IsNullOrEmpty(vm.Serie))
                {
                    Image ImgSerie = BarCode.BarCode128(vm.Serie.ToString(), 60);
                    FullPath = PathTemp + "/" + vm.Serie.ToString() + "_" + "Serie.png";
                    ImgSerie.Save(FullPath);
                    ViewBag.ImgSerie = FullPath;
                }
                else
                    ViewBag.ImgSerie = "";

                #endregion


                if (data.PurchaseOrderItem.Article.Label_Info.Count() != 0)
                {

                    //Folio QR
                    Image ImgFolioQR = BarCode.BarCodeQR(vm.LotItemFolio.ToString());
                    FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                    string Icon1 = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                    ImgFolioQR.Save(FullPath);

                    var LI = data.PurchaseOrderItem.Article.Label_Info.FirstOrDefault();
                    LabelEntities Data = new LabelEntities();

                    Data.Den_Distin = LI.Den_Distin;
                    Data.Den_General = LI.Den_General;
                    Data.Referencia = data.PurchaseOrderItem.Article.Code;
                    Data.Serie = data.NoSerialized;
                    Data.Caducidad = data.Warehouse_LotItem.ExpireDate.Value.ToShortDateString();
                    Data.Conteint = LI.Conteint;
                    Data.QR = FullPath;
                    Data.Icon1 = Server.MapPath("~/Files/Labels/Icon/Icono2.PNG");
                    if (LI.Import)
                    {
                        Data.ImportData = LI.Import_String;
                        Data.ImportDataFullAddres = data.Reception.Company.FullAddres;
                    }
                    else
                    {
                        Data.ImportData = "";
                        Data.ImportDataFullAddres = "";
                    }
                    Data.DirecctionProv = LI.DirecctionProv;
                    Data.Register = LI.Register;
                    Data.Icon2 = "";
                    if (LI.Leyend)
                    {
                        Data.Legend = LI.Leyend_String;
                    }
                    else
                    {
                        Data.Legend = "";
                    }
                    if (LI.Quantity)
                    {
                        Data.Icon2 += @"<img style='width:20px;' src='" + Server.MapPath("~/Files/Labels/Icon/cantidad.PNG") + "' />" + string.Format("{0:n0}", LI.QuantityBox);

                    }
                    foreach (var ic in data.PurchaseOrderItem.Article.Label_ArtIcon)
                    {
                        Data.Icon2 += @"<img style='width:20px;float: right;' src='" + ic.Label_Icon.Url + "' />";
                    }
                    Data.LotItemFolio = vm.LotItemFolio.ToString();

                    string body = BindDataToNotification(Data, LI.Label_Desing.Body);

                    ViewBag.body = body;

                    var builder = new PDFResult(this, "GetLabelByArt", vm, true,
                        LI.Label_Desing.Width,
                        LI.Label_Desing.Heigth,
                        LI.Label_Desing.MarginX,
                        LI.Label_Desing.MarginX,
                        LI.Label_Desing.MarginY,
                        LI.Label_Desing.MarginY);
                    var pdf = builder.GetPdfLabels();

                    if (!Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp);

                    return pdf;
                }
                else
                {

                    var builder = new PDFResult(this, "GetLabelReceptionByItemV2", vm, true, 70, 297, 3, 3, 3, 3);
                    var pdf = builder.GetPdfLabels();

                    //var builder = new PDFResult(this, "FinishedProduct", vm);
                    //var pdf = builder.GetPdf();

                    if (!Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp);

                    return pdf;
                }


            }
            catch (Exception e)
            {
                return RedirectToAction("ServerConection", "Error", new { area = "" });
            }

        }




        public ActionResult GetLabelReceptionByItemV2List(int ReceptionId)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                List<Web.ViewModels.Labels.ReceptionItemVM> ListVms = new List<Web.ViewModels.Labels.ReceptionItemVM>();

                var data2 = _ReceptionRepository.GetSingle(a => a.Id == ReceptionId);
                var Label = _ParameterRepository.GetParameter("Admin","Label");

                foreach (var item in data2.ReceptionItem.Where(r=>!r.PurchaseOrderItem.Article.Serialized))
                {
                    for (int i = 0; i < item.ToReceive; i++)
                    {
                        Web.ViewModels.Labels.ReceptionItemVM vms = new ViewModels.Labels.ReceptionItemVM(item, Label);
                        #region Bar Codes

                        if (!Directory.Exists(PathTemp))
                            Directory.CreateDirectory(PathTemp);
                        //Article Code
                        Image ImgArticleCode = BarCode.BarCode128(vms.ProductCode.ToString(), 15);
                        FullPath = PathTemp + "/" + vms.Id.ToString() + "_" + "ArticleCode.png";
                        ImgArticleCode.Save(FullPath);
                        vms.FullPath = FullPath;



                        //Serie
                        if (!string.IsNullOrEmpty(vms.Serie))
                        {
                            Image ImgSerie = BarCode.BarCode128(vms.Serie.ToString(), 15);
                            FullPath = PathTemp + "/" + vms.Serie.ToString() + "_" + "Serie.png";
                            ImgSerie.Save(FullPath);
                            ViewBag.ImgSerie = FullPath;
                        }
                       
                            

                        #endregion
                        ListVms.Add(vms);
                     }
                }

              
           


                

                    var builder = new PDFResult(this, "GetLabelReceptionByItemV2", ListVms, true, 400, 297, 3, 3, 3, 3);
                    var pdf = builder.GetPdfLabels();

                    //var builder = new PDFResult(this, "FinishedProduct", vm);
                    //var pdf = builder.GetPdf();

                    if (!Directory.Exists(PathTemp))
                        Directory.Delete(PathTemp);

                    return pdf;
                


            }
            catch (Exception e)
            {
                return RedirectToAction("ServerConection", "Error", new { area = "" });
            }
        }




        #region LABEL TMA


        public ActionResult GetLabelList(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                List<Web.ViewModels.Labels.ReceptionItemVM> ListVms = new List<Web.ViewModels.Labels.ReceptionItemVM>();

                var data2 = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                var Label = _ParameterRepository.GetParameter("Admin", "Label");


                foreach (var item in data2.MassTransferItemSol.Where(x => !x.Article.Serialized))
                {
                    for (int i = 0; i < item.Quantity; i++)
                    {
                        Web.ViewModels.Labels.ReceptionItemVM vms = new ViewModels.Labels.ReceptionItemVM(item, Label);
                        #region Bar Codes

                        if (!Directory.Exists(PathTemp))
                            Directory.CreateDirectory(PathTemp);
                        //Article Code
                        Image ImgArticleCode = BarCode.BarCode128(vms.ProductCode.ToString(), 15);
                        FullPath = PathTemp + "/" + vms.Id.ToString() + "_" + "ArticleCode.png";
                        ImgArticleCode.Save(FullPath);
                        vms.FullPath = FullPath;



                        //Serie
                        if (!string.IsNullOrEmpty(vms.Serie))
                        {
                            Image ImgSerie = BarCode.BarCode128(vms.Serie.ToString(), 15);
                            FullPath = PathTemp + "/" + vms.Serie.ToString() + "_" + "Serie.png";
                            ImgSerie.Save(FullPath);
                            ViewBag.ImgSerie = FullPath;
                        }



                        #endregion
                        ListVms.Add(vms);
                    }
                }
                var builder = new PDFResult(this, "~/Areas/Warehouses/Views/Labels/GetLabelReceptionByItemV2.cshtml", ListVms, true, 400, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                if (!Directory.Exists(PathTemp))
                    Directory.Delete(PathTemp);

                return pdf;

            }
            catch (Exception)
            {

                throw;
            }
        }

        public ActionResult GetLabelListByTransfer(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                List<Web.ViewModels.Labels.ReceptionItemVM> ListVms = new List<Web.ViewModels.Labels.ReceptionItemVM>();

                var data2 = _MassTransferRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                var Label = _ParameterRepository.GetParameter("Admin", "Label");


                foreach (var item in data2.MassTransferItem.Where(x => !x.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.Serialized))
                {
                    for (int i = 0; i < item.Quantity; i++)
                    {
                        Web.ViewModels.Labels.ReceptionItemVM vms = new ViewModels.Labels.ReceptionItemVM(item, Label);
                        #region Bar Codes

                        if (!Directory.Exists(PathTemp))
                            Directory.CreateDirectory(PathTemp);
                        //Article Code
                        Image ImgArticleCode = BarCode.BarCode128(vms.ProductCode.ToString(), 15);
                        FullPath = PathTemp + "/" + vms.Id.ToString() + "_" + "ArticleCode.png";
                        ImgArticleCode.Save(FullPath);
                        vms.FullPath = FullPath;



                        //Serie
                        if (!string.IsNullOrEmpty(vms.Serie))
                        {
                            Image ImgSerie = BarCode.BarCode128(vms.Serie.ToString(), 15);
                            FullPath = PathTemp + "/" + vms.Serie.ToString() + "_" + "Serie.png";
                            ImgSerie.Save(FullPath);
                            ViewBag.ImgSerie = FullPath;
                        }



                        #endregion
                        ListVms.Add(vms);
                    }
                }
                var builder = new PDFResult(this, "~/Areas/Warehouses/Views/Labels/GetLabelReceptionByItemV2.cshtml", ListVms, true, 400, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                if (!Directory.Exists(PathTemp))
                    Directory.Delete(PathTemp);

                return pdf;

            }
            catch (Exception)
            {

                throw;
            }
        }



        #endregion


        #region LABEL Inventory

        public ActionResult GetLabelInventoryList(int Id, double QuantityLabel)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                List<Web.ViewModels.Labels.ReceptionItemVM> ListVms = new List<Web.ViewModels.Labels.ReceptionItemVM>();

                var data = _Warehouse_LotItemRepository.GetSingle(a => a.Id == Id);
                var Label = _ParameterRepository.GetParameter("Admin", "Label");
                WarehouseLotVM vmData = new WarehouseLotVM(data);
                string LabelNumber = "";
                string CPU = "";


                //var suma= data.Where(x=>x.Id===Id).Sum()


                //var TotalItems = item.CurrentQuantity + (item.Warehouse_Reserved == null ? 0 : item.Warehouse_Reserved.Quantity);

                for (int i = 0; i < QuantityLabel; i++)
                {
                    Web.ViewModels.Labels.ReceptionItemVM vm = new ViewModels.Labels.ReceptionItemVM(data, LabelNumber, CPU, Label);
                    #region Bar Codes

                    if (!Directory.Exists(PathTemp))
                        Directory.CreateDirectory(PathTemp);
                    //Article Code
                    Image ImgArticleCode = BarCode.BarCode128(vm.ProductCode.ToString(), 15);
                    FullPath = PathTemp + "/" + data.Id.ToString() + "_" + "ArticleCode.png";
                    ImgArticleCode.Save(FullPath);
                    vm.FullPath = FullPath;



                    //Serie
                    if (!string.IsNullOrEmpty(vm.Serie))
                    {
                        Image ImgSerie = BarCode.BarCode128(vm.Serie.ToString(), 15);
                        FullPath = PathTemp + "/" + vm.Serie.ToString() + "_" + "Serie.png";
                        ImgSerie.Save(FullPath);
                        ViewBag.ImgSerie = FullPath;
                    }



                    #endregion
                    ListVms.Add(vm);
                }

                var builder = new PDFResult(this, "~/Areas/Warehouses/Views/Labels/GetLabelReceptionByItemV2.cshtml", ListVms, true, 400, 297, 3, 3, 3, 3);
                var pdf = builder.GetPdfLabels();

                //var builder = new PDFResult(this, "FinishedProduct", vm);
                //var pdf = builder.GetPdf();

                if (!Directory.Exists(PathTemp))
                    Directory.Delete(PathTemp);

                return pdf;

            }
            catch (Exception)
            {

                throw;
            }
        }


        #endregion



        public ActionResult GetLabelWitemByItem_EntryV3(int Id)
        {
            string FullPath = "";
            string PathTemp = Server.MapPath("~/Files/Labels/Reception");
            try
            {
                var data = _Warehouse_LotItemRepository.GetSingle(a => a.Id == Id);

                if (data == null)
                    return RedirectToAction("ServerConection", "Error", new { area = "" });
                //return Content("DAta null id=>" + Id);
                string LabelNumber = "";
                string CPU = "";

                if (data.Warehouse_Lot.WarehouseItem.Article.IsAsset)
                {
                    int FOlio = Helpers.Utilities.GetLotItemParent(data).Folio;


                    LabelNumber = _AssetsRepository.GetSingle(a => a.Warehouse_LotItem_Folio == FOlio)?.LabelNumber;
                    CPU = _AssetsRepository.GetSingle(a => a.Warehouse_LotItem_Folio == FOlio)?.ExtraField1;

                }


                Web.ViewModels.Labels.ReceptionItemVM vm = new ViewModels.Labels.ReceptionItemVM(data, LabelNumber, CPU);

                #region Bar Codes

                if (!Directory.Exists(PathTemp))
                    Directory.CreateDirectory(PathTemp);
                //Article Code
                Image ImgArticleCode = BarCode.BarCode128(vm.LabelNumber.ToString(), 15);

                FullPath = PathTemp + "/" + vm.Id.ToString() + "_" + "ArticleCode.png";
                ImgArticleCode.Save(FullPath);
                ViewBag.ImgArticleCode = FullPath;

                //Folio
                //Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(), 90);
                Image ImgFolio = BarCode.BarCode128(vm.LotItemFolio.ToString(),15);

                FullPath = PathTemp + "/" + vm.LotItemFolio.ToString() + "_" + "Folio.png";
                ImgFolio.Save(FullPath);
                ViewBag.ImgFolio = FullPath;

                //Lot
                Image ImgLot = BarCode.BarCode128(vm.Lot.ToString(), 15);
                FullPath = PathTemp + "/" + vm.Lot.ToString() + "_" + "Lot.png";
                ImgLot.Save(FullPath);
                ViewBag.ImgLot = FullPath;

                //Quantity
                Image ImgQuantity = BarCode.BarCode128(vm.Quantity.ToString(), 15);
                FullPath = PathTemp + "/" + vm.Quantity.ToString() + "_" + "Quantity.png";
                ImgQuantity.Save(FullPath);
                ViewBag.ImgQuantity = FullPath;

                //Serie
                if (!string.IsNullOrEmpty(vm.Serie) && vm.Serie.ToString() != "S/N" && vm.Serie.ToString() != "S/S" && vm.Serie.ToString() != "S/M") 
                {
                    Image ImgSerie = BarCode.BarCode128(vm.Serie.ToString(), 15);
                    FullPath = PathTemp + "/" + vm.Serie.ToString() + "_" + "Serie.png";
                    ImgSerie.Save(FullPath);
                    ViewBag.ImgSerie = FullPath;
                }
                else
                    ViewBag.ImgSerie = "";

                #endregion



            
                var builder = new PDFResult(this, "GetLabelWitemByItem_EntryV3", vm, true, 96, 192, 3, 3, 3, 3);


                var pdf = builder.GetPdfLabels();


                if (Directory.Exists(PathTemp))
                    Directory.Delete(PathTemp, true);

                return pdf;


            }
            catch (Exception e)
            {
                return RedirectToAction("ServerConection", "Error", new { area = "" });

            }

        }




    }
}