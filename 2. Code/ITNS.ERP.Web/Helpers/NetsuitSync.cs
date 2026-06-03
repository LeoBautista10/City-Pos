using ITNS.ERP.Data;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.NetSuite;
using ITNS.ERP.Web.ViewModels.Purchases.PurchaseOrders;
using ITNS.ERP.Web.ViewModels.Purchases.Requisitions;
using ITNS.ERP.Web.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.Helpers
{
    public class NetsuitSync
    {
        public NetsuitSync() { }

        #region Ventas
        public void SyncData(int CurrentCompanyId, int CurrentUserId)
        {
            using (ERPContext _context = new ERPContext())
            {
                DateTime DateStart = DateTime.Now.AddDays(-1);
                DateTime DateEnd = DateTime.Now;

                NSSaleVM SALESORDERModel = new NSSaleVM();
                NSSaleItemVM SALESORDER_ITEMModel = new NSSaleItemVM();


                #region Encabezado
                int SAcount = 0, itemResult = 0;
                do
                {
                    var SALESORDER = Helpers.NetSuit.Gettable("SALESORDER", DateEnd.ToString("yyyy-MM-ddT00:00:00"), DateEnd.ToString("yyyy-MM-ddT23:59:00"), 100, SAcount);
                    var Result = new JavaScriptSerializer().Deserialize<NSSaleVM>(SALESORDER.ToString());
                    itemResult = Result == null ? 0 : Result.rows.Count();

                    if (itemResult != 0)
                    {
                        SALESORDERModel.rows.AddRange(Result.rows);
                    }
                    SAcount += 100;

                } while (itemResult != 0);
                #endregion

                #region Items

                SAcount = 0; itemResult = 0;
                do
                {
                    var SALESORDER_ITEMLIST = Helpers.NetSuit.Gettable("SALESORDER_ITEMLIST", DateEnd.ToString("yyyy-MM-ddT00:00:00"), DateEnd.ToString("yyyy-MM-ddT23:59:00"), 100, SAcount);
                    var Result = new JavaScriptSerializer().Deserialize<NSSaleItemVM>(SALESORDER_ITEMLIST.ToString());
                    itemResult = Result == null ? 0 : Result.rows.Count();

                    if (itemResult != 0)
                    {
                        SALESORDER_ITEMModel.rows.AddRange(Result.rows);
                    }
                    SAcount += 100;

                } while (itemResult != 0);

                #endregion
                List<int> FoliosSale = _context.Sale.Where(w=> w.Cat_CompanyId_FK==CurrentCompanyId).Select(a => a.Folio).ToList();
                foreach (var so in SALESORDERModel.rows.Where(w=> !FoliosSale.Contains(w.tranid)))
                {
                    if (so.tranid == 331973)
                    {
                        var r = 0;
                    }
                    if (!_context.Sale.Any(a => a.Folio == so.tranid))
                    {
                        SaleVM SVM = new SaleVM();
                        SVM.Folio = so.tranid;
                        SVM.CustomerRFC = so.custbodyrfc;
                        SVM.CommitmentDate = so.trandate;
                        SVM.SaleItemVM = new List<SaleItemVM>();
                        SVM.Observations = so.custbody_memo_journalentry + " " + so.custbody9 + " " + so.custbody8;
                        SVM.PurchaseOrder = so.otherrefnum;

                        if (_context.PaymentTerms.Any(w => w.Cat_CompanyId_FK == CurrentCompanyId
                         && w.Description == so.terms_name))
                        {
                            SVM.PaymentTermId = _context.PaymentTerms.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                           && w.Description == so.terms_name).FirstOrDefault().Id;
                        }
                        else
                        {
                            SVM.PaymentTermId = _context.PaymentTerms.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                        }

                        SVM.CustomerShipToVM = new CustomerShipToVM();
                        SVM.CustomerShipToVM.City = so.shippingaddress_city;
                        SVM.CustomerShipToVM.State = so.shippingaddress_state;
                        SVM.CustomerShipToVM.Country = so.shippingaddress_country;
                        SVM.CustomerShipToVM.Phones = so.shippingaddress_addrphone;
                        SVM.CustomerShipToVM.Name = so.shippingaddress_addressee;
                        SVM.CustomerShipToVM.PostalCode = so.shippingaddress_zip;
                        SVM.CustomerShipToVM.Street = so.shippingaddress_addr1;
                        SVM.CustomerShipToVM.Colony = so.shippingaddress_addr2;


                        foreach (var si in SALESORDER_ITEMModel.rows.Where(w => w.fk_internalid == so.internalid
                        && w.custcol_oz_itemtype == "InvtPart"
                        && w.units == "Pieza"
                        && w.quantity != ""
                        ))
                        {
                            SaleItemVM SVItem = new SaleItemVM();
                            SVItem.Amount = Convert.ToDecimal(si.quantity);
                            SVItem.Index = Convert.ToInt32(si.line);
                            SVItem.Code = si.custcol_itemcolcodprove;
                            SVItem.Article = si.item_name;
                            SVItem.UnitOfMeasure = si.units;
                            SVItem.UnitPrice = si.rate;

                            SVM.SaleItemVM.Add(SVItem);
                        }
                        if (SVM.SaleItemVM.Count() > 0)
                            CreateSale(SVM, CurrentCompanyId, CurrentUserId, _context);
                    }

                }
            }
        }

        public bool CreateSale(SaleVM sale, int CurrentCompanyId, int CurrentUserId, ERPContext _context)
        {

            try
            {
                SaleFullIFields SaleServer = new SaleFullIFields(sale);
                int WarehousePT_Id = _context.Warehouse.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;

                SaleVM vm = new SaleVM();
                Model.Sale _NewSale = new Sale();
                SaleServer.CompanyId = CurrentCompanyId;
                SaleServer.PaymentTermId = sale.PaymentTermId;
                int Folio = sale.Folio.Value;

                SaleServer.WHS_WarehouseId = WarehousePT_Id;
                Model.Customer Customer = _context.Customer.FirstOrDefault(a => a.RFC == sale.CustomerRFC);
                if (Customer == null)
                {
                    #region Add  Customer
                    var Company = _context.Company.Single(a => a.Id == SaleServer.CompanyId);

                    var NewCustomer = new Customer();
                    NewCustomer.AddCustomerWithCode(Company, CurrentUserId);
                    NewCustomer.Cat_PaymentTermsId_FK = _context.PaymentTerms.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                    NewCustomer.Cat_CurrencyId_FK = _context.Currency.FirstOrDefault().Id;
                    NewCustomer.Cat_SAT_PaymentMethodId_FK = _context.SAT_PaymentMethod.FirstOrDefault().Id;
                    NewCustomer.Cat_SAT_WayToPayId_FK = _context.SAT_WayToPay.FirstOrDefault().Id;
                    NewCustomer.Cat_SAT_UseCFDIId_FK = _context.SAT_UseCFDI.FirstOrDefault().Id;
                    NewCustomer.Admin_UserManagerId_FK = _context.UserCompanyStructure.Where(w => w.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Admin_UserId_FK;
                    NewCustomer.Cat_IncotermId_FK = _context.Incoterm.FirstOrDefault().Id;
                    NewCustomer.Code = !_context.Customer.Any() ? "1" : (_context.Customer.Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1).ToString();
                    NewCustomer.RFC = sale.CustomerRFC;
                    NewCustomer.Name = sale.CustomerRFC;

                    foreach (var CSP in NewCustomer.CustomerShipTo)
                    {
                        CSP.Cat_CityId_FK = null;
                        CSP.Txt_Country = sale.CustomerShipToVM.Country == null ? "" : sale.CustomerShipToVM.Country;
                        CSP.Txt_State = sale.CustomerShipToVM.State == null ? "" : sale.CustomerShipToVM.State;
                        CSP.Txt_City = sale.CustomerShipToVM.City == null ? "" : sale.CustomerShipToVM.City;
                        CSP.PhoneNumber = sale.CustomerShipToVM.Phones == null ? "" : sale.CustomerShipToVM.Phones;
                        CSP.Name = sale.CustomerShipToVM.Name == null ? "" : sale.CustomerShipToVM.Name;

                        CSP.Street = sale.CustomerShipToVM.Street == null ? "" : sale.CustomerShipToVM.Street.Length > 120 ? sale.CustomerShipToVM.Street.Substring(1, 120) : sale.CustomerShipToVM.Street;

                        CSP.Colony = sale.CustomerShipToVM.Colony==null?"": sale.CustomerShipToVM.Colony;
                        CSP.PostalCode = sale.CustomerShipToVM.PostalCode == null ? "" : sale.CustomerShipToVM.PostalCode;
                    }

                    _context.Customer.Add(NewCustomer);
                    _context.Commit();

                    Customer = _context.Customer.Where(a => a.Id == NewCustomer.Id).FirstOrDefault();

                    #endregion
                }

                SaleServer.CustomerId = Customer.Id;

                if (Customer.CustomerShipTo.Any(w => w.Street == sale.CustomerShipToVM.Street))
                    SaleServer.CustumerShiptoId = Customer.CustomerShipTo.Where(w => w.Street == sale.CustomerShipToVM.Street).FirstOrDefault().Id;
                else
                {
                    CustomerShipTo CSP = new CustomerShipTo();
                    CSP.Cat_CustomerId_FK = Customer.Id;
                    CSP.Cat_CityId_FK = null;
                    CSP.Txt_Country = sale.CustomerShipToVM.Country == null ? "" : sale.CustomerShipToVM.Country;
                    CSP.Txt_State = sale.CustomerShipToVM.State == null ? "" : sale.CustomerShipToVM.State;
                    CSP.Txt_City = sale.CustomerShipToVM.City == null ? "" : sale.CustomerShipToVM.City;
                    CSP.PhoneNumber = sale.CustomerShipToVM.Phones;
                    CSP.Name = sale.CustomerShipToVM.Name == null ? "" : sale.CustomerShipToVM.Name;
                    CSP.Street = sale.CustomerShipToVM.Street == null ? "" : sale.CustomerShipToVM.Street.Length > 120 ? sale.CustomerShipToVM.Street.Substring(1, 120) : sale.CustomerShipToVM.Street;
                     
                    CSP.Colony = sale.CustomerShipToVM.Colony==null?"": sale.CustomerShipToVM.Colony;
                    CSP.PostalCode = sale.CustomerShipToVM.PostalCode == null ? "" : sale.CustomerShipToVM.PostalCode;
                    CSP.Active = true;
                    CSP.Created_Date = DateTime.Now;
                    CSP.Created_User = CurrentUserId;
                    _context.CustomerShipTo.Add(CSP);
                    _context.Commit();
                    SaleServer.CustumerShiptoId = CSP.Id;
                }


                foreach (var item in SaleServer.ItemsFull)
                {
                    var UM = _context.UnitOfMeasure.Single(a => a.Code == item.UnitOfMeasure);

                    if (UM != null)
                        item.UnitOfMeasureId = UM.Id;

                    var article = _context.Article.FirstOrDefault(a => a.Code == item.Code);
                    if (article == null)
                    {

                        int TypeId = _context.Type.Where(a => a.Active).FirstOrDefault().Id;
                        int ClassId = _context.Class.Where(a => a.Active).FirstOrDefault().Id;
                        int SubGruopId = _context.SubGroup.Where(a => a.Active).FirstOrDefault().Id;

                        Article NewArticle = new Article();

                        ArticleVM articleVM = new ArticleVM()
                        {
                            Code = item.Code,
                            Name = item.Article,
                            NameUS = item.Article,
                            Description = item.Article,
                            DescriptionUS = item.Article,
                            SAT_ProdServ_Key = "",
                            SAT_ProdServ_KeyDescription = "",
                            Active = true,
                            NumberDays = 0,
                            Inventory = true,
                            TariffFraction = "",
                            TypeProduct = 2,
                            UnitOfMeasureId = item.UnitOfMeasureId,
                            TypeId = TypeId,
                            ClassId = ClassId,
                            SubgroupId = SubGruopId,
                            AverageCost = item.UnitPrice,
                            WarehouseIds = new List<int>
                        {
                            WarehousePT_Id
                        }
                            ,
                            Lot = false,
                            Serialized = false,
                            IsAsset = false,

                        };

                        NewArticle.UpdateArticle(articleVM, SaleServer.CompanyId.Value, CurrentUserId, true);

                        NewArticle.SafetyStock = false;

                        _context.Article.Add(NewArticle);
                        _context.Commit();

                        item.ArticleId = NewArticle.Id;
                        //se crea
                    }
                    else
                        item.ArticleId = article.Id;
                }
                if (sale.Observations.Length > 300)
                {
                    SaleServer.Observations = sale.Observations.Substring(1, 300);
                }
                _NewSale = NewSale(SaleServer, 1, true, CurrentCompanyId);
                _NewSale.Folio = Folio;
                _context.Sale.Add(_NewSale);
                _context.Commit();

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public static Sale NewSale(SaleFullIFields VM, int UserId, bool create, int CompanyId)
        {
            Sale o = new Sale();
            o.WHS_WarehouseId_FK = VM.WHS_WarehouseId.Value;
            o.PurchaseOrder = VM.PurchaseOrder;
            o.Cat_IncotermId_FK = 2; ;
            o.Cat_CustomerShipToId_FK = VM.CustumerShiptoId.Value;
            o.Cat_PaymentTermsId_FK = VM.PaymentTermId.Value;
            o.CommitmentDate = VM.CommitmentDate.Value;
            o.Observations = VM.Observations;
            o.ObservationsForCustomer = "";
            o.Cat_CompanyId_FK = CompanyId;
            o.SendMail = false;
            o.SA_StatusId_FK = 2;

            o.SaleReference = false;

            o.PurchaseOrder = VM.PurchaseOrderCustomer;

            if (create)
            {
                o.Sys_TypeSaleId_FK = 1;
                o.Folio = 0;
                o.Cat_CustomerId_FK = VM.CustomerId.Value;
                o.Cat_CurrencyId_FK = 1;// VM.CurrencyId.Value;
                o.DateExchangeRate = DateTime.Now;// VM.LastExchangeRate.Value;
                o.ExchangeRate = 1;// VM.ExchangeRate.Value;
                o.IVA = 0;// VM.ZeroRate == true ? 0 : VM.IVA.Value;
                o.Created_User = UserId;
                o.Created_Date = DateTime.Now;
                o.ZeroRate = VM.ZeroRate;

            }
            else
            {
                o.Modified_User = UserId;
                o.Modified_Date = DateTime.Now;
            }

            ICollection<SaleItem> items = new List<SaleItem>();
            if (VM.ItemsFull != null)
            {
                int Count = 1;
                foreach (var item in VM.ItemsFull)
                {
                    SaleItem _item = new SaleItem
                    {
                        SA_SaleId_FK = o.Id,
                        Cat_ArticleId_FK = item.ArticleId.Value,
                        LastPrice = 0,// item.LastPrice.Value;
                        Index = Count,
                        Produce = true,//item.Produce,
                        Quantity = item.Amount.Value,
                        UnitPrice = item.UnitPrice.Value,
                        Comments = item.Article,//item.Comments,
                        Cat_UnitOfMeasureId_FK = item.UnitOfMeasureId.Value,
                        QuantityInvoiced = 0,
                        RequiredDate = (item.RequiredDate == null ? VM.CommitmentDate.Value : item.RequiredDate.Value),
                        FreePrice = false,//item.FreePrice,
                        ZeroRate = o.ZeroRate
                    };

                    if (create)
                    {

                        _item.Created_User = UserId;
                        _item.Created_Date = DateTime.Now;
                    }
                    else
                    {
                        _item.Modified_Date = DateTime.Now;
                        _item.Modified_User = UserId;

                    }
                    items.Add(_item);

                    Count++;
                }
                o.SaleItem = items;
            }

            return o;
        }
        #endregion

        #region OrdenCommpra
        public void SyncDataOP(int CurrentCompanyId, int CurrentUserId)
        {
            using (ERPContext _context = new ERPContext())
            {
                DateTime DateStart = new DateTime(2023, 10, 18); //DateTime.Now.AddDays(-1);
                DateTime DateEnd = new DateTime(2023, 10, 18);// DateTime.Now;

                NSPurchaseOrdersVM NSPurchaseOrdersVM = new NSPurchaseOrdersVM();
                NSPurchaseOrdersItemVM NSPurchaseOrdersItemVM = new NSPurchaseOrdersItemVM();


                #region Encabezado
                int SAcount = 0, itemResult = 0;
                do
                {
                    var PURCHASEORDER = Helpers.NetSuit.Gettable("PURCHASEORDER", DateEnd.ToString("yyyy-MM-ddT00:00:00"), DateEnd.ToString("yyyy-MM-ddT23:59:00"), 100, SAcount);
                    var Result = new JavaScriptSerializer().Deserialize<NSPurchaseOrdersVM>(PURCHASEORDER.ToString());
                    itemResult = Result == null ? 0 : Result.rows.Count();

                    if (itemResult != 0)
                    {
                        NSPurchaseOrdersVM.rows.AddRange(Result.rows);
                    }
                    SAcount += 100;

                } while (itemResult != 0);
                #endregion

                #region Items

                SAcount = 0; itemResult = 0;
                do
                {
                    var PURCHASEORDER_ITEMLIST = Helpers.NetSuit.Gettable("PURCHASEORDER_ITEMLIST", DateEnd.ToString("yyyy-MM-ddT00:00:00"), DateEnd.ToString("yyyy-MM-ddT23:59:00"), 100, SAcount);
                    var Result = new JavaScriptSerializer().Deserialize<NSPurchaseOrdersItemVM>(PURCHASEORDER_ITEMLIST.ToString());
                    itemResult = Result == null ? 0 : Result.rows.Count();

                    if (itemResult != 0)
                    {
                        NSPurchaseOrdersItemVM.rows.AddRange(Result.rows);
                    }
                    SAcount += 100;

                } while (itemResult != 0);

                #endregion


                List<int> FoliosPO = _context.PurchaseOrder.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.Folio).ToList(); 

                foreach (var so in NSPurchaseOrdersVM.rows.Where(w => !FoliosPO.Contains(w.tranid)&& w.entity_internalid != "" && w.entity_internalid != null && w.custbody157_internalid != ""))
                {
                    if (!_context.PurchaseOrder.Any(a => a.Folio == so.tranid))
                    {
                        PurchaseDirectVM SVM = new PurchaseDirectVM();
                        SVM.Folio = so.tranid+"";
                        SVM.ProviderRFC = so.custbodyrfc!=null && so.custbodyrfc != "" ?so.custbodyrfc: so.entity_internalid;
                        SVM.RequiredDate = so.createddate;
                        SVM.ProviderName = so.entity_name;
                        SVM.CurrencyId = so.currency_name == "Pesos" ? 1: so.currency_name == "Euro" ? 3:2;
                        SVM.Items = new List<PurchaseDirectItemVM>();
                        SVM.Observations = so.memo;

                        SVM.PaymentTermsId = _context.PaymentTerms.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId ).FirstOrDefault().Id;  

                        foreach (var si in NSPurchaseOrdersItemVM.rows.Where(w => w.fk_internalid == so.internalid
                        && w.custcol_oz_itemtype == "InvtPart"
                        && w.custcol_unidadmedida == "Pieza"
                        && w.quantity != 0
                        ))
                        {
                            PurchaseDirectItemVM SVItem = new PurchaseDirectItemVM();
                            SVItem.Quantity = Convert.ToDecimal(si.quantity); 
                            SVItem.Code = si.custcol_itemcolcodprove;
                            SVItem.Name = si.item_name;
                            SVItem.UnitOfMeasure = si.custcol_unidadmedida; 
                            SVItem.UnitCost = si.rate;
                            SVM.Items.Add(SVItem);
                        }
                        if (SVM.Items.Count() > 0)
                            CreatePO(SVM, CurrentCompanyId, CurrentUserId, _context);
                    }

                }
            }
        }  

        public bool CreatePO(PurchaseDirectVM vm, int CurrentCompanyId, int CurrentUserId, ERPContext _context)
        {
            try
            {
                
                PurchaseOrderExternal FolioEx = new PurchaseOrderExternal();
                PurchaseOrderExternalVM PO_ExternalVM = new PurchaseOrderExternalVM();
                decimal ValueTaXR = 0;
                vm.LocationId = _context.Location.Where(w=> w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                vm.DepartmentId = _context.Department.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                vm.GroupId = _context.Group.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;

                int NewPOId = 0;
                List<int> NewPoisId = new List<int>();
                vm.RequiredDate = vm.ETD_W == true ? vm.ETD_S : vm.ETA_W == true ? vm.ETA_S : vm.RequiredDate;
                int WarehousePT_Id = _context.Warehouse.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                vm.WarehouseId = WarehousePT_Id;

                Model.Provider Provider = _context.Provider.FirstOrDefault(a => a.RFC == vm.ProviderRFC);
                if (Provider == null)
                {
                    #region Add  Customer
                    var Company = _context.Company.Single(a => a.Id == CurrentCompanyId);

                    var NewProvider = new Provider();

                    NewProvider.RFC = vm.ProviderRFC;
                    NewProvider.Name = vm.ProviderName;
                    NewProvider.LegalName = vm.ProviderName;
                    NewProvider.Cat_PaymentTermId_FK = _context.PaymentTerms.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                    NewProvider.Cat_CurrencyId_FK = vm.CurrencyId.Value;
                    NewProvider.Foreign = vm.Foreign;
                    NewProvider.Admin_UserManagerId_FK = _context.UserCompanyStructure.Where(w => w.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Admin_UserId_FK;
                    NewProvider.Code = !_context.Provider.Any() ? "1" : (_context.Provider.Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1).ToString();
                    NewProvider.Cat_AccountId_FK = _context.Account.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                    NewProvider.Cat_CityId_FK = _context.City.FirstOrDefault().Id;
                    NewProvider.Active = true;
                    NewProvider.Cat_CompanyId_FK = CurrentCompanyId;
                    NewProvider.Created_User = CurrentUserId;
                    NewProvider.Created_Date = DateTime.Now;


                    NewProvider.Street = "";
                    NewProvider.OutdoorNumber = "";
                    NewProvider.InteriorNumber = "";
                    NewProvider.ReferenceStreet = "";
                    NewProvider.Colony = "";
                    NewProvider.PostalCode = "";
                    NewProvider.PhoneNumber = "";
                    NewProvider.PhoneNumber = "";
                    NewProvider.Contact_Name = "";

                    ProviderGroup PG = new ProviderGroup();
                    PG.Cat_GroupId_FK = vm.GroupId.Value;
                    PG.Created_Date = DateTime.Now;
                    PG.Created_User = CurrentUserId;
                    NewProvider.ProviderGroup.Add(PG);

                    NewProvider.RFC = vm.ProviderRFC;
                    _context.Provider.Add(NewProvider);
                    _context.Commit();

                    Provider = _context.Provider.Where(a => a.Id == NewProvider.Id).FirstOrDefault();
                    vm.ProviderId = NewProvider.Id;
                    #endregion
                } 
                vm.ProviderId = Provider.Id; 

                foreach (var item in vm.Items)
                {
                    var UM = _context.UnitOfMeasure.Single(a => a.Code == item.UnitOfMeasure);

                    if (UM != null)
                        item.UnitOfMeasureId = UM.Id;

                    var article = _context.Article.FirstOrDefault(a => a.Code == item.Code);
                    if (article == null)
                    {

                        int TypeId = _context.Type.Where(a => a.Active).FirstOrDefault().Id;
                        int ClassId = _context.Class.Where(a => a.Active).FirstOrDefault().Id;
                        int SubGruopId = _context.SubGroup.Where(a => a.Active).FirstOrDefault().Id;

                        Article NewArticle = new Article();

                        ArticleVM articleVM = new ArticleVM()
                        {
                            Code = item.Code,
                            Name = item.Name,
                            NameUS = item.Name,
                            Description = item.Name,
                            DescriptionUS = item.Name,
                            SAT_ProdServ_Key = "",
                            SAT_ProdServ_KeyDescription = "",
                            Active = true,
                            NumberDays = 0,
                            Inventory = true,
                            TariffFraction = "",
                            TypeProduct = 2,
                            UnitOfMeasureId = item.UnitOfMeasureId,
                            TypeId = TypeId,
                            ClassId = ClassId,
                            SubgroupId = SubGruopId,
                            AverageCost = item.UnitCost,
                            WarehouseIds = new List<int>
                        {
                            WarehousePT_Id
                        }
                            ,
                            Lot = true,
                            Serialized = false,
                            IsAsset = false,

                        };

                        NewArticle.UpdateArticle(articleVM, CurrentCompanyId, CurrentUserId, true);

                        NewArticle.Expire = true;
                        NewArticle.SafetyStock = false;

                        _context.Article.Add(NewArticle);
                        _context.Commit();

                        item.ArticleId = NewArticle.Id;
                        //se crea
                    }
                    else
                        item.ArticleId = article.Id;
                }

                using (TransactionScope scope = new TransactionScope())
                {
                    Requisition NewRequisition = new Requisition();
                    Quotation NewQuotation = new Quotation();
                    PurchaseOrder NewPurchaseOrder = new PurchaseOrder();

                    #region Requisicion
                    int Rfolio = _context.Requisition.Where(a => a.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
                    int FolioRequisicion = Rfolio == 0 ? 1 : Rfolio + 1;
                    RequisitionVM requisitionvm = new RequisitionVM()
                    {
                        RequiredDate = vm.RequiredDate,
                        LocationId = vm.LocationId,
                        DepartmentId = vm.DepartmentId,
                        GroupId = vm.GroupId,
                        OrderReference = vm.OrderReference,
                        Observations = vm.Observations,
                        SaleId = vm.OrderReference == true ? vm.ReferenceId : null,
                    };

                    List<RequisitionItemVM> Lst_requisitionItemvm = new List<RequisitionItemVM>();

                    foreach (var item in vm.Items)
                    {
                        RequisitionItemVM requisitionItemvm = new RequisitionItemVM
                        {
                            Quantity = item.Quantity,
                            UnitCost = item.UnitCost,
                            Observations = item.Observations,
                            Manual = false,
                            ArticleId = item.ArticleId,
                            UnitOfMeasureId = item.UnitOfMeasureId
                        };

                        Lst_requisitionItemvm.Add(requisitionItemvm);
                    }
                    requisitionvm.Item = Lst_requisitionItemvm;
                    NewRequisition.UpdateRequisition(requisitionvm, FolioRequisicion, CurrentCompanyId, CurrentUserId, true);
                    _context.Requisition.Add(NewRequisition);
                    NewRequisition.Sys_PurchaseStatusId_FK = 2;
                    NewRequisition.Authorized_Admin_UserId_FK = CurrentUserId;
                    NewRequisition.Authorized_Comments = string.Format("{0} {1}", Resource.Authorization, Resource.Automatic);

                    _context.Commit();
                    #endregion

                    #region Cotizacion
                    int Qfolio = _context.Quotation.Where(a => a.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
                    int QuotationFolio = Qfolio == 0 ? 1 : Qfolio + 1;

                    ViewModels.Purchases.Quotations.DirectQuotationVM DirectQuotationVM = new ViewModels.Purchases.Quotations.DirectQuotationVM()
                    {
                        Folio = QuotationFolio,
                        GroupId = vm.GroupId,
                        CurrencyId = vm.CurrencyId,
                        ProviderId = vm.ProviderId,
                    };

                    NewQuotation.AddDirectQuotation(DirectQuotationVM, QuotationFolio, true, CurrentCompanyId, CurrentUserId);
                    _context.Quotation.Add(NewQuotation);

                    _context.Commit();

                    #endregion

                    #region Compra             
                    int POFolio = 0;
                    int? PO_ParentId = null;

                    POFolio = Convert.ToInt32(vm.Folio);

                    Provider = _context.Provider.Single(a => a.Id == vm.ProviderId);
                    int IVA = int.Parse(_context.Parameter.Single(s => s.Category == "Admin" && s.Name == "IVA").Value); ;
                    decimal ExchangeRate = _context.Currency.Single(a => a.Id == vm.CurrencyId.Value).ExchangeRate;
                    vm.OpenPurchaseOrder = false;
                    vm.TypePurchase = true;
                    NewPurchaseOrder.AddPurchaseOrderDirect(vm, CurrentCompanyId, POFolio, NewQuotation.Id, IVA, ExchangeRate, CurrentUserId, ValueTaXR,null);

                    NewPurchaseOrder.Cat_ProviderId_FK = vm.ProviderId.Value;
                    NewPurchaseOrder.WHS_WarehouseId_FK = vm.WarehouseId;
                    NewPurchaseOrder.IntegratedCost = false;
                    NewPurchaseOrder.Sys_PurchaseStatusId_FK = 24;
                    NewPurchaseOrder.PO_ParentId_FK = PO_ParentId;

                    _context.PurchaseOrder.Add(NewPurchaseOrder);
                    _context.Commit();
                    NewPOId = NewPurchaseOrder.Id;
                    NewPoisId.Add(NewPOId);

                    #endregion

                    foreach (var item in NewRequisition.RequisitionItem)
                    {
                        item.Qtn_QuotationId_FK = NewQuotation.Id;
                        item.PO_PurchaseOrderItemId_FK = NewPurchaseOrder.PurchaseOrderItem.Where(a => a.Cat_ArticleId_FK == item.Cat_ArticleId_FK).FirstOrDefault().Id;

                    }
                    _context.Commit();

                    scope.Complete();
                }

                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        #endregion

        #region Clientes
        public void SyncDataClientes(int CurrentCompanyId, int CurrentUserId)
        {
            using (ERPContext _context = new ERPContext())
            {
                DateTime DateStart = DateTime.Now.AddYears(-10);
                DateTime DateEnd = DateTime.Now;

                CustumerNSVM CustumerModel = new CustumerNSVM(); 


                #region Encabezado
                int SAcount = 0, itemResult = 0;
                do
                {
                    var CUSTUMER = Helpers.NetSuit.Gettable("CUSTOMERS", DateEnd.ToString("yyyy-MM-ddT00:00:00"), DateEnd.ToString("yyyy-MM-ddT23:59:00"), 100, SAcount);
                    var Result = new JavaScriptSerializer().Deserialize<CustumerNSVM>(CUSTUMER.ToString());
                    itemResult = Result == null ? 0 : Result.rows.Count();

                    if (itemResult != 0)
                    {
                        CustumerModel.rows.AddRange(Result.rows);
                    }
                    SAcount += 100;

                } while (itemResult != 0);
                #endregion

                
                List<string> FoliosSale = _context.Customer.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.RFC).ToList();
                foreach (var so in CustumerModel.rows.Where(w => !FoliosSale.Contains(w.basic_customfieldlist_customfield_custentityrfc)))
                {
                    bool save = true;
                    #region Add  Customer
                    if (so.basic_customfieldlist_customfield_custentityrfc == null || so.basic_customfieldlist_customfield_custentityrfc == "")
                    {
                        if (_context.Customer.Any(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.RFC == so.basic_internalid_searchvalue_internalid + ""))
                        { save = false; }
                    }
                    var Company = _context.Company.Single(a => a.Id == CurrentCompanyId); 
                    var NewCustomer = new Customer();
                    NewCustomer.AddCustomerWithCode(Company, CurrentUserId);
                    NewCustomer.Cat_PaymentTermsId_FK = _context.PaymentTerms.Where(w => w.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Id;
                    NewCustomer.Cat_CurrencyId_FK = _context.Currency.FirstOrDefault().Id;
                    NewCustomer.Cat_SAT_PaymentMethodId_FK = _context.SAT_PaymentMethod.FirstOrDefault().Id;
                    NewCustomer.Cat_SAT_WayToPayId_FK = _context.SAT_WayToPay.FirstOrDefault().Id;
                    NewCustomer.Cat_SAT_UseCFDIId_FK = _context.SAT_UseCFDI.FirstOrDefault().Id;
                    NewCustomer.Admin_UserManagerId_FK = _context.UserCompanyStructure.Where(w => w.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId).FirstOrDefault().Admin_UserId_FK;
                    NewCustomer.Cat_IncotermId_FK = _context.Incoterm.FirstOrDefault().Id;
                    NewCustomer.Code = !_context.Customer.Any() ? "1" : (_context.Customer.Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1).ToString();
                    NewCustomer.RFC = so.basic_customfieldlist_customfield_custentityrfc==null? so.basic_internalid_searchvalue_internalid+"" : so.basic_customfieldlist_customfield_custentityrfc;
                    NewCustomer.Name = so.basic_customfieldlist_customfield_custentity_cfdi_nombrefiscal;

                    if (save)
                    {
                        _context.Customer.Add(NewCustomer);
                        _context.Commit();
                    }

                    #endregion
                }
            }
        } 
        #endregion
    }
}