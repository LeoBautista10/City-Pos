using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Sales.Items;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Sales.Controllers
{
    public class ItemsController : BaseController
    {


        #region Properties
        private readonly IEntityBaseRepository<PreInventoryPorgram_Inventory> _PreInventoryPorgram_InventoryRepository;
        private readonly IEntityBaseRepository<Model.SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<SA_POSPaymentsMethod> _SA_POSPaymentsMethodRepository;
        private readonly IEntityBaseRepository<SA_POSAuditFiles> _SA_POSAuditFilesRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IEntityBaseRepository<RetailTypeSalePaymentMethods> _RetailTypeSalePaymentMethods;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Article> _ItemsRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<POSItems_Denied> _POSItems_DeniedRepository;
        private readonly IEntityBaseRepository<Model.Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<RetailTypeFiles> _RetailTypeFilesRepository;
        private readonly IEntityBaseRepository<SpecialOffer> _SpecialOfferRepository;
        private readonly IEntityBaseRepository<SpecialOfferSpecificCustomers> _SpecialOfferSpecificCustomersRepository;
        private readonly IEntityBaseRepository<SpecialOfferSpecificWarehouses> _SpecialOfferSpecificWarehousesRepository;
        private readonly IEntityBaseRepository<RetailPayWeekly> _RetailPayWeeklyRepository;
        private readonly IEntityBaseRepository<RetailDownPaymentPercentages> _RetailDownPaymentPercentagesRepository;
        private readonly IEntityBaseRepository<RetailCustomerTags> _RetailCustomerTagsRespository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<SA_POSInvoice> _SA_POSInvoice;
        private readonly IEntityBaseRepository<ArticleTaxes> _ArticleTaxesRelation;
        private readonly IEntityBaseRepository<Insaurce> _InsaurceRespository;
        private readonly IEntityBaseRepository<FileExtensions> _FileExtensionsRetail;
        private readonly IEntityBaseRepository<SA_POSCreditPayJoy> _SA_POSCreditPayJoyRetail;
        private readonly IComboBox _IComboBox;
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly IEntityBaseRepository<Model.PayJoy_Discount_Tab> _PayJoyDiscountTabRepository;
        private readonly IEntityBaseRepository<Model.Coupons> _CouponsRepository;
        private readonly IEntityBaseRepository<Model.CellPhoneMinutes> _CellPhoneMinutesRepository;
        private readonly IEntityBaseRepository<ExternalConnection> _ConexionesAPIRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
      
        private readonly IEntityBaseRepository<CreSA_POS_Credito> _CreSA_POS_CreditoRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<User> _userRepository;
      

      
        private readonly IEntityBaseRepository<Model.Retail_DownPRangeFinancial> _Retail_DownPRangeFinancialRepository;
        private readonly IEntityBaseRepository<RetailCustomerTag_PaymentRenference> _RetailCustomerTag_PaymentRenference;

        #endregion



        #region constructor
        public ItemsController(
  IEntityBaseRepository<Model.SA_POS> SA_POSRepository
, IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
, IEntityBaseRepository<SA_POSPaymentsMethod> SA_POSPaymentsMethodRepository
, IEntityBaseRepository<SA_POSAuditFiles> SA_POSAuditFilesRepository
, IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository
, IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository
, IEntityBaseRepository<RetailTypeSalePaymentMethods> RetailTypeSalePaymentMethods
, IEntityBaseRepository<Customer> CustomerRepository
, IEntityBaseRepository<Warehouse> WarehouseRepository
, IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
, IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
, IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
, IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
, IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
, IEntityBaseRepository<Article> ItemsRepository
, IEntityBaseRepository<Company> CompanyRepository
, IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
, IEntityBaseRepository<POSItems_Denied> POSItems_DeniedRepository
, IEntityBaseRepository<Model.Parameter> ParameterRepository
, IEntityBaseRepository<RetailTypeFiles> RetailTypeFilesRepository
, IEntityBaseRepository<SpecialOffer> SpecialOfferRepository
, IEntityBaseRepository<SpecialOfferSpecificCustomers> SpecialOfferSpecificCustomersRepository
, IEntityBaseRepository<SpecialOfferSpecificWarehouses> SpecialOfferSpecificWarehousesRepository
, IEntityBaseRepository<RetailPayWeekly> RetailPayWeeklyRepository
, IEntityBaseRepository<RetailDownPaymentPercentages> RetailDownPaymentPercentagesRepository
, IEntityBaseRepository<RetailCustomerTags> RetailCustomerTagsRespository
, IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
, IEntityBaseRepository<SA_POSInvoice> SA_POSInvoice
, IEntityBaseRepository<ArticleTaxes> ArticleTaxesRelation
, IEntityBaseRepository<Insaurce> InsaurceRespository
, IEntityBaseRepository<FileExtensions> FileExtensionsRetail
, IEntityBaseRepository<SA_POSCreditPayJoy> SA_POSCreditPayJoyRetail
, IEntityBaseRepository<Model.PayJoy_Discount_Tab> PayJoyDiscountTabRepository
, IEntityBaseRepository<Model.Coupons> CouponsRepository
, IEntityBaseRepository<Model.CellPhoneMinutes> CellPhoneMinutesRepository
, IEntityBaseRepository<ExternalConnection> ConexionesAPIRepository
, IEntityBaseRepository<PreInventoryPorgram_Inventory> PreInventoryPorgram_InventoryRepository
, IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
, IComboBox IComboBox
, Sqids.SqidsEncoder sqids
, IEntityBaseRepository<CreSA_POS_Credito> CreSA_POS_CreditoRepository
, IEntityBaseRepository<CreCredito> CreCreditoRepository
, IEntityBaseRepository<Model.Retail_DownPRangeFinancial> Retail_DownPRangeFinancialRepository
, IEntityBaseRepository<User> userRepository
, IEntityBaseRepository<RetailCustomerTag_PaymentRenference> RetailCustomerTag_PaymentRenference
, IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _SA_POSPaymentsMethodRepository = SA_POSPaymentsMethodRepository;
            _SA_POSAuditFilesRepository = SA_POSAuditFilesRepository;
            _CustomerRepository = CustomerRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _RetailTypeSalePaymentMethods = RetailTypeSalePaymentMethods;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _ItemsRepository = ItemsRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _POSItems_DeniedRepository = POSItems_DeniedRepository;
            _ParameterRepository = ParameterRepository;
            _RetailTypeFilesRepository = RetailTypeFilesRepository;
            _SpecialOfferRepository = SpecialOfferRepository;
            _IComboBox = IComboBox;
            _sqids = sqids;
            _SpecialOfferSpecificCustomersRepository = SpecialOfferSpecificCustomersRepository;
            _SpecialOfferSpecificWarehousesRepository = SpecialOfferSpecificWarehousesRepository;
            _RetailPayWeeklyRepository = RetailPayWeeklyRepository;
            _RetailDownPaymentPercentagesRepository = RetailDownPaymentPercentagesRepository;
            _RetailCustomerTagsRespository = RetailCustomerTagsRespository;

            _InvoiceRepository = InvoiceRepository;
            _SA_POSInvoice = SA_POSInvoice;
            _ArticleTaxesRelation = ArticleTaxesRelation;
            _InsaurceRespository = InsaurceRespository;
            _FileExtensionsRetail = FileExtensionsRetail;
            _SA_POSCreditPayJoyRetail = SA_POSCreditPayJoyRetail;
            _PayJoyDiscountTabRepository = PayJoyDiscountTabRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _CouponsRepository = CouponsRepository;
            _CellPhoneMinutesRepository = CellPhoneMinutesRepository;
            _ConexionesAPIRepository = ConexionesAPIRepository;

            _PreInventoryPorgram_InventoryRepository = PreInventoryPorgram_InventoryRepository;
            _CreSA_POS_CreditoRepository = CreSA_POS_CreditoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _userRepository = userRepository;
            _Retail_DownPRangeFinancialRepository = Retail_DownPRangeFinancialRepository;
            _RetailCustomerTag_PaymentRenference = RetailCustomerTag_PaymentRenference;
        }
        #endregion



        // GET: Sales/Items
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Search(int? FromReturnId, int? CustomerReturnId, decimal? AmountReturnMXN, string cre = "", int? RetailTypeSaleId = 0)
        {
            //ViewBag.ActionMenuUrl = "/Sales/POS/Index";
            //ViewBag.ActionMenuOperation = "Write";

            var comapany = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId);

            POSVM vm = new POSVM
            {
                RequireInvoice = false,
                BranchOfficeId = CurrentUserWarehouseId,
                CanYouChangeBranch = User.IsInRole("Admin") || User.IsInRole("POS_Supervisor") || User.IsInRole("POS_Admin") || User.IsInRole("POS_Coordinador")
                ,
                POSInvoiceDataVM = new POSInvoiceDataVM()
                {
                    SAT_PaymentMethodId = 1,//PUE

                },
                Cat_CustomerId = CustomerReturnId,
                FromReturnId = FromReturnId,
                CustomerReturnId = CustomerReturnId,
                AmountReturnMXN = AmountReturnMXN,
                SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana

            };




            ViewBag.Action = "Create";

            ViewBag.loock = Utilities.POSLoock(CurrentUserWarehouseId, comapany.CompanyConfigPOS.IsBranchBlocked, comapany.CompanyConfigPOS.DayBlocked);
            ViewBag.Title = string.Format("{0} {1}", Resource.Search, Resource.Article);
            



            GetViewBags();

         

            return View(vm);
        }

        [OutputCache(Duration = 60, VaryByParam = "BranchId;RetailTypeSaleId;", Location = System.Web.UI.OutputCacheLocation.Server)]
        public ActionResult GetItemsByTypesaleBranch(int BranchId, int? RetailTypeSaleId)
        {
            Stopwatch sw = new Stopwatch(); // Creación del Stopwatch.
            sw.Start(); // Iniciar la medición.
            try
            {
                var GetTypeSale = _RetailTypeSaleRepository.GetSingle(a => (RetailTypeSaleId == null || a.Id == RetailTypeSaleId) && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active);
                var BranchData = _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CurrentCompanyId);
                List<object> Lst_Items = new List<object>();
                if (GetTypeSale == null || BranchData == null)
                    return Json(Lst_Items);

                if (BranchData.Cat_PriceListId_FK == null)
                    return Json(1);



                List<int> TypeProductIds = new List<int>();
                bool? Serial = null, SpecificItems = null;

                if (GetTypeSale.RetailTypeSaleTypeItems != null)
                {
                    foreach (var TypeItem in GetTypeSale.RetailTypeSaleTypeItems.Select(a => a.RetailTypeItems).ToList())
                    {
                        switch (TypeItem)
                        {
                            case TypeItems.AllProducts:
                                TypeProductIds.Add(2);
                                TypeProductIds.Add(4);
                                break;
                            case TypeItems.ProductLot:
                                TypeProductIds.Add(2);
                                Serial = false;
                                break;
                            case TypeItems.ProductSerial:
                                TypeProductIds.Add(2);
                                Serial = true;
                                break;
                            case TypeItems.Services:
                                TypeProductIds.Add(4);
                                Serial = false;
                                break;
                        }
                    }
                    TypeProductIds = TypeProductIds.Distinct().ToList();
                }


                List<WarehouseItem> WarehouseItems = new List<WarehouseItem>();
                IEnumerable<int> SpecificItemsId = new List<int>();

                SpecificItems = GetTypeSale.RetailTypeSaleSpecificItems.Any();

                if (SpecificItems == true)
                    SpecificItemsId = GetTypeSale.RetailTypeSaleSpecificItems.Select(a => a.Cat_ItemId_FK).ToList();


                List<int> Group1 = new List<int>(), Group2 = new List<int>(), Group3 = new List<int>();

                if (GetTypeSale.RetailTypeSaleSubGroupTwo != null && GetTypeSale.RetailTypeSaleSubGroupTwo.Count > 0)
                    Group3 = GetTypeSale.RetailTypeSaleSubGroupTwo.Select(a => a.Cat_ThirdGroupId_FK).ToList();
                else
                {
                    if (GetTypeSale.RetailTypeSaleSubGroup != null && GetTypeSale.RetailTypeSaleSubGroup.Count > 0)
                        Group2 = GetTypeSale.RetailTypeSaleSubGroup.Select(a => a.Cat_SubGroupId_FK).ToList();
                    else
                        Group1 = GetTypeSale.RetailTypeSaleGroupOne?.Select(a => a.Cat_GroupId_FK).ToList();
                }


                if (GetTypeSale.RetailTypeSaleTypeItems.Count() == 1 && GetTypeSale.RetailTypeSaleTypeItems.Any(a => a.RetailTypeItems == TypeItems.ProductSerial))
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                       a.Active &&
                                                                       a.WHS_WarehouseId_FK == BranchId &&
                                                                       a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                       (Serial == null || a.Article.Serialized == Serial) &&
                                                                       (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                        (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                          (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                          (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))

                                                                       ).AsNoTracking().ToList();
                }
                else
                {
                    WarehouseItems = _WarehouseItemRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                        a.Active &&
                                                                        a.WHS_WarehouseId_FK == BranchId &&
                                                                        a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                        //(Serial == null || a.Article.Serialized == Serial) &&
                                                                        (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK)) &&
                                                                          (Group3.Count == 0 || Group3.Contains(a.Article.Cat_ThirdGroupId_FK ?? 0)) &&
                                                                          (Group2.Count == 0 || Group2.Contains(a.Article.Cat_SubgroupId_FK)) &&
                                                                          (Group1.Count == 0 || Group1.Contains(a.Article.SubGroup.Cat_GroupId_FK))


                                                                        ).AsNoTracking().ToList();
                }






                //servicio


                WarehouseItems
      .Where(a => !a.Article.Serialized && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 4))
      .ToList()
      .ForEach(item =>
      {
          var price = FindDataItems(BranchId, true, item.Id, null); // Obtenemos el precio

        Lst_Items.Add(new
          {
              Name = item.Article.GetFullName_POS,
              Existence = 1,
              item.Id,
              ItemId = item.Cat_ArticleId_FK,
            Price = price.PriceList,
            DiscountPrice = price.DiscountPrice,
            Group = "Servicios",
              Series = new List<string>(),
              DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
          });
      });


                //seriales 
                if (Serial == true)
                {
                    WarehouseItems
    .Where(a => a.Article.Serialized)
    .ToList()
    .ForEach(item =>
    {
        if (item.Quantity <= 0)
        {
            var price = FindDataItems(BranchId, true, item.Id,null);

            Lst_Items.Add(new
            {
                Name = item.Article.GetFullName_POS,
                Existence = 0,
                item.Id,
                ItemId = item.Cat_ArticleId_FK,
                Price = price.PriceList,
                DiscountPrice = price.DiscountPrice,
                Group = "Series",
                Series = new List<string>(),
                DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
            });
        }
        else
        {
            item.Warehouse_Lot
                .Where(a => a.Warehouse_LotItem.Any(b => b.Quantity > 0 && !b.Finished))
                .ToList()
                .ForEach(serieLot =>
                {
                    serieLot.Warehouse_LotItem
                        .Where(a => a.Quantity > 0 && !a.Finished)
                        .ToList()
                        .ForEach(serie =>
                        {
                            var price = FindDataItems(BranchId, true, serie.Id,null);

                            Lst_Items.Add(new
                            {
                                Name = serie.ArticleFullName,
                                Existence = serie.CurrentQuantity,
                                serie.Id,
                                ItemId = item.Cat_ArticleId_FK,
                                Price = price.PriceList,
                                DiscountPrice = price.DiscountPrice,
                                Group = "Series",
                                Series = serie.NoSerie?.Trim() ?? "",
                                DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                            });
                        });
                });
        }
    });


                }

                //compra venta no seriales 
                WarehouseItems
                            .Where(a => a.Article.Serialized == false && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 4))
                            .ToList()
                            .ForEach(item =>
                            {
                                var price = FindDataItems(BranchId, false, item.Id, null);

                                Lst_Items.Add(new
                                {
                                    Name = item.Article.GetFullName_POS,
                                    Existence = item.Quantity,
                                    item.Id,
                                    ItemId = item.Cat_ArticleId_FK,
                                    Price = price.PriceList,
                                    DiscountPrice = price.DiscountPrice,
                                    Group = "Productos",
                                    Series = new List<string>(),
                                    DownPaymentPercentage = item.Article.SubGroup.Group.RetailDownPaymentPercentages?.Percentage
                                });
                            });

                sw.Stop(); // Detener la medición.
                Console.WriteLine("Time elapsed: {0}", sw.Elapsed.ToString("hh\\:mm\\:ss\\.fff"));
                return new JsonResult
                {
                    Data = Lst_Items,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    MaxJsonLength = int.MaxValue 
                };

            }
            catch
            {

                return Json(0);
            }
        }





        public ActionResult GetDataTypeSale(int RetailTypeSaleId)
        {
            try
            {
                var DataTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == RetailTypeSaleId &&
                                                           a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                           a.Active);
                if (DataTypeSale == null)
                    return Json(0);

                int? RetailPaymentMethod = null;

                if (DataTypeSale.FinancialCompanyData != null)
                    RetailPaymentMethod = DataTypeSale.RetailTypeSalePaymentMethods.Where(a => a.RetailPaymentMethod.Code == "CREDITO" && a.RetailPaymentMethod.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.RetailPaymentMethodId_FK).FirstOrDefault();


                List<int> DefaultItems = DataTypeSale.RetailTypeSaleSpecificItems?.Select(a => a.Cat_ItemId_FK).ToList();

                return Json(new
                {
                    DataTypeSale.SpecificCustomer,
                    Cat_CustomerId = DataTypeSale.Cat_CustomerId_Fk,
                    DataTypeSale.FinancialCompanyData,
                    DefaultItems,
                    DataTypeSale.ItsAPayment,
                    DataTypeSale.ItsALayaway,
                    DataTypeSale.ItsACancel,
                    RequiredFinancialPaymethodId = RetailPaymentMethod,
                    DataTypeSale.MaximumAmountPerPayment,
                    DataTypeSale.IsChips,
                    DataTypeSale.IsTag,
                    DataTypeSale.Invoice,
                    DataTypeSale.Insurance,
                    DataTypeSale.Cat_ArticleId_Insurance,
                    DataTypeSale.IsItSellingTelephoneRecharges,
                    ArticleNameInsurance = DataTypeSale.Article?.GetFullName_POS,
                    NameDataTypeSale = DataTypeSale.Name,
                    DataTypeSale.Code
                });


            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult GetBranchDataById(int BranchId)
        {
            var BranchData = _WarehouseRepository.GetSingle(a => a.Id == BranchId && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (BranchData == null)
                return Json(0);

            bool BranchPayJoyPaymentgV2 = false;
            if (BranchData.WarehouseFinancial != null && BranchData.WarehouseFinancial.Any(a => a.Retail_FinancialKeys != null))
                BranchPayJoyPaymentgV2 = BranchData.WarehouseFinancial.Any(a => a.Retail_FinancialKeys.Financial == FinancialCompanies.PayJoy);

            return Json(new { BranchData.SalesWithin_Soriana, BranchData.Code, BranchPayJoyPaymentgV2 });
        }


        [ValidateAntiForgeryToken]
        //private ItemPricesVM FindDataItems(int BranchId, bool IsSerial, int LotItemIdOrLotId, decimal? PriceLimit)
        //{
        //    try
        //    {
        //        if (IsSerial)
        //        {
        //            var dataItemLot = _Warehouse_LotItemRepository.FindBy(a =>
        //                    a.Id == LotItemIdOrLotId &&
        //                    a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
        //                    a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchId &&
        //                    a.Warehouse_Lot.WarehouseItem.Article.Serialized)
        //                .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.PriceList)
        //                .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer)
        //                .FirstOrDefault();

        //            if (dataItemLot == null || dataItemLot.Warehouse_Lot?.WarehouseItem?.Warehouse == null)
        //                return new ItemPricesVM();

        //            var item = dataItemLot.Warehouse_Lot.WarehouseItem;
        //            var priceList = Utilities.GetPriceListLastChild(item.Warehouse.PriceList);
        //            var discountList = Utilities.GetPriceListLastChild(item.Warehouse.SpeecialOffer);

        //            return new ItemPricesVM
        //            {
        //                PriceList = priceList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == item.Cat_ArticleId_FK)?.Price ?? 0,
        //                DiscountPrice = discountList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == item.Cat_ArticleId_FK)?.Price ?? 0
        //            };
        //        }
        //        else
        //        {
        //            var dataItem = _WarehouseItemRepository.GetSingle(a =>
        //                a.Id == LotItemIdOrLotId &&
        //                a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

        //            if (dataItem == null || dataItem.Warehouse == null)
        //                return new ItemPricesVM();

        //            var priceList = Utilities.GetPriceListLastChild(dataItem.Warehouse.PriceList);
        //            var discountList = Utilities.GetPriceListLastChild(dataItem.Warehouse.SpeecialOffer);

        //            return new ItemPricesVM
        //            {
        //                PriceList = priceList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == dataItem.Cat_ArticleId_FK)?.Price ?? 0,
        //                DiscountPrice = discountList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == dataItem.Cat_ArticleId_FK)?.Price ?? 0
        //            };
        //        }
        //    }
        //    catch
        //    {
        //        return new ItemPricesVM();
        //    }
        //}


     
        private ItemPricesVM FindDataItems(int BranchId, bool IsSerial, int LotItemIdOrLotId, decimal? PriceLimit)
        {
            try
            {
                if (IsSerial)
                {
                    var dataItemLot = _Warehouse_LotItemRepository.FindBy(a =>
                            a.Id == LotItemIdOrLotId &&
                            a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                            a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == BranchId &&
                            a.Warehouse_Lot.WarehouseItem.Article.Serialized)
                        .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.PriceList)
                        .Include(a => a.Warehouse_Lot.WarehouseItem.Warehouse.SpeecialOffer)
                        .FirstOrDefault();

                    if (dataItemLot == null || dataItemLot.Warehouse_Lot?.WarehouseItem?.Warehouse == null)
                        return new ItemPricesVM();

                    var item = dataItemLot.Warehouse_Lot.WarehouseItem;
                    var warehouse = item.Warehouse;
                    var priceList = Utilities.GetPriceListLastChild(warehouse.PriceList);
                    var discountList = (warehouse.SpeecialOffer?.Active == true)
                        ? Utilities.GetPriceListLastChild(warehouse.SpeecialOffer)
                        : null;

                    return new ItemPricesVM
                    {
                        PriceList = priceList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == item.Cat_ArticleId_FK)?.Price ?? 0,
                        DiscountPrice = discountList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == item.Cat_ArticleId_FK)?.Price ?? 0
                    };
                }
                else
                {
                    var dataItem = _WarehouseItemRepository.GetSingle(a =>
                        a.Id == LotItemIdOrLotId &&
                        a.Warehouse.Cat_CompanyId_FK == CurrentCompanyId);

                    if (dataItem == null || dataItem.Warehouse == null)
                        return new ItemPricesVM();

                    var warehouse = dataItem.Warehouse;
                    var priceList = Utilities.GetPriceListLastChild(warehouse.PriceList);
                    var discountList = (warehouse.SpeecialOffer?.Active == true)
                        ? Utilities.GetPriceListLastChild(warehouse.SpeecialOffer)
                        : null;

                    return new ItemPricesVM
                    {
                        PriceList = priceList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == dataItem.Cat_ArticleId_FK)?.Price ?? 0,
                        DiscountPrice = discountList?.PriceListItems.FirstOrDefault(p => p.Cat_ItemId_FK == dataItem.Cat_ArticleId_FK)?.Price ?? 0
                    };
                }
            }
            catch
            {
                return new ItemPricesVM();
            }
        }







        private void SetRetailTypeSaleForCreditoTotal(int RetailTypeSale)
        {
            ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSaleForSoriana(CurrentCompanyId, true, RetailTypeSale);
        }

        private void GetViewBags()
        {
            var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

            ViewBag.State = _IComboBox.GetState(1, true);
            ViewBag.Brand = _IComboBox.GetBrands(CurrentCompanyId, true);
            //ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true);


            int? PlazaId = null, ZonaId = null, BranchOfficeId = null;
            bool IsRol_Pos_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Retiro");
            bool IsRol_Pos_Admin_Retiro = User.IsInRole("Admin") || User.IsInRole("POS_Admin_Retiro");

            if (User.IsInRole("POS_Vendedor"))
                BranchOfficeId = CurrentUserWarehouseId;


            if (User.IsInRole("POS_Supervisor"))
                PlazaId = CurrentUserPlazaId;
            if (User.IsInRole("POS_Coordinador"))
                ZonaId = CurrentUserZoneId;

            bool SalesWithin_Soriana = _WarehouseRepository.GetSingle(a => a.Id == CurrentUserWarehouseId && a.Cat_CompanyId_FK == CurrentCompanyId).SalesWithin_Soriana;

            if (SalesWithin_Soriana)
                ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, true);
            else
            {
                if (BranchOfficeId != null)
                {

                    ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, false);
                }
                else
                {
                    ViewBag.RetailTypeSale = _IComboBox.GetRetailTypeSale(CurrentCompanyId, true, IsRol_Pos_Retiro, IsRol_Pos_Admin_Retiro, null);
                }
            }


            ViewBag.BranchOffices = _IComboBox.GetWarehouse(CurrentCompanyId, true, null, PlazaId, ZonaId, BranchOfficeId);

            ViewBag.Customers = _IComboBox.GetCustomer(CurrentCompanyId, true, CompanyData.CompanySystemAlteration.Branch);

            ViewBag.UsoCFDI = _IComboBox.GetUsoCFDI(true);
            ViewBag.TaxRegimen = _IComboBox.GetSatTaxRegime(true);
            ViewBag.PaymentMethods = _IComboBox.GetPaymentMethod(true);
            ViewBag.WayToPay = _IComboBox.GetWayToPay(true);
            ViewBag.Countries = _IComboBox.GetCountry(true);
            ViewBag.TPVs = _IComboBox.GetTPvsByBranchId(CurrentCompanyId, CurrentUserWarehouseId);
            ViewBag.DefaultPathFiles = Path.Combine(_ParameterRepository.GetParameter("Admin", "DefaultPathFiles"), CurrentCompanyId.ToString(), "Sales", "POS");
            ViewBag.PercentPayLayaway = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId)?.CompanyConfigPOS.DownPaymentPercentage;


            ////para controlar en modal de negados
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Clasification = _IComboBox.GetArt_Classification_1(CurrentCompanyId, true);
            ViewBag.Clasification4 = _IComboBox.GetArt_Classification_4(CurrentCompanyId, true);

            ViewBag.MontoMaximoSemanalPayJoy = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId)?.CompanyConfigPOS.MaximumPaymentAmount_PayJoy;
            ViewBag.RetailPayWeekly = _IComboBox.GetRetailPayWeekly(CurrentCompanyId, true);
            ViewBag.ReasonForCancellation = Enumerable.Empty<SelectListItem>();


            ViewBag.TimeFinanciamieto = CbmTimeFinanciamieto;

            ViewBag.DiasSemana = Utilities.WeekDays((int)DateTime.Now.DayOfWeek);  // Créditos


            ViewBag.TypePOS = CompanyData.CompanySystemAlteration.POSType;


        }


        private IEnumerable<SelectListItem> CbmTimeFinanciamieto
        {
            get
            {
                yield return new SelectListItem { Text = "1 año", Value = "1" };
                yield return new SelectListItem { Text = "9 Meses", Value = "9" };
                yield return new SelectListItem { Text = "6 meses", Value = "6" };
            }
        }


    }
}