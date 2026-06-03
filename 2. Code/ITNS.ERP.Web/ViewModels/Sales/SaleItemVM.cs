using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Sales
{
    public class SaleItemVM
    {
        public int? Id { get; set; }
        public int Index { get; set; }
        public string OVFolio { get; set; }
        public string OVStatus { get; set; }
        public int OVStatusId { get; set; }
        public int OVId { get; set; }
        public int TypeSaleId { get; set; }

        public int? ArticleId { get; set; }
        public string Code { get; set; }
        public string Article { get; set; }
        public string ArticleSAT { get; set; }
        public string UnitOfMeasure { get; set; }
        public string UnitSAT { get; set; }
        public string Custummer { get; set; }
        public string Seller { get; set; }
        public string Currency { get; set; }
        public string CurrencyCode { get; set; }
        public string TypeSale { get; set; }

        public decimal? LastPrice { get; set; }
        public string LastPriceString { get; set; }
        public bool Produce { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Tare { get; set; }
        public decimal? SubTotalWeight { get; set; }
        public decimal? SuggestedPrice { get; set; }
        public decimal? Price { get; set; }
        public decimal? SubTotal { get; set; }
        public string Comments { get; set; }
        public bool? SoldOut { get; set; }
        public string ObservationForArticle { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public string Operation { get; set; }
        public DateTime? DateOperation { get; set; }
        public string Folio { get; set; }
        public int? TypeOperation { get; set; }
        public string TotalMoney { get; set; }

        public bool Gift { get; set; }
        public decimal? UnitPrice { get; set; }
        public DateTime? RequiredDate { get; set; }
        public decimal? QuantityPickingList { get; set; }

        //PickingList
        public decimal? Delivered { get; set; }
        public decimal? ToDeliver { get; set; }
        public decimal? Deliver { get; set; }

        public bool? Planned { get; set; }
        public bool FreePrice { get; set; }
        public bool AutCreditLimit { get; set; }
        public List<ExitNoteItemVM> Lst_ExitNoteItemVM { get; set; }
        public string FileNetWeigth { get; set; }
        public string FileTare { get; set; }
        public ArticleVM ArticleVM { get; set; }
        public decimal? Cases { get; set; }
        public bool EnableToDelete { get; set; }
        public ArticleSellerCenter ArticleSellerCenterMain { get; set; }

        public SaleItemVM(
              Article A
            , decimal EquivalenteConversion
            , decimal UltimoCosto
            , decimal ValorMoneda
            , decimal ValorMonedaConvertir
            , bool vendido
            , decimal CantidadVendida
            , decimal UMVendida
            )
        {
            string LastCostSTring = "";
            if (vendido)
            {
                decimal valor = (CantidadVendida * EquivalenteConversion);
                this.LastPrice = valor / UltimoCosto;
                this.LastPrice = (LastPrice * ValorMoneda) / ValorMonedaConvertir;
                LastCostSTring = string.Format("{0:N2}", LastPrice);

            }
            else
                LastCostSTring = "0";

        }
        public SaleItemVM(SaleItem cr, int? DecimalPrecision)
        {
            this.Id = cr.Id;
            this.OVId = cr.SA_SaleId_FK;
            this.OVFolio = string.Format("{0}{1}", cr.Sale.Company.CompanyStartFolio.PrefixSale, cr.Sale.Folio); ;
            this.OVStatus = cr.Sale.Sale_Status.Name;
            this.OVStatusId = cr.Sale.SA_StatusId_FK;
            this.Index = cr.Index;
            this.ArticleId = cr.Cat_ArticleId_FK;
            this.Code = cr.Article.Code;
            this.Article = String.Format("{0} | {1}", cr.Article.Code, cr.Article.Name);
            this.ArticleSAT = string.Format("{0} | {1}", cr.Article.SAT_ProdServ_Key, cr.Article.SAT_ProdServ_KeyDescription);
            this.UnitOfMeasure = string.Format("{0}", cr.UnitOfMeasure.Name);
            this.UnitOfMeasureId = cr.Cat_UnitOfMeasureId_FK;
            this.UnitSAT = string.Format("{0} - {1}", cr.UnitOfMeasure.CodeSat, cr.UnitOfMeasure.DescriptionSAT);
            this.LastPrice = cr.LastPrice;
            this.Produce = cr.Produce;
            this.Amount = cr.Quantity;
            this.UnitPrice = cr.UnitPrice;
            this.SoldOut = cr.SoldOut;
            this.ObservationForArticle = cr.Comments;
            //this.SubTotal = decimal.Round( cr.Quantity * cr.UnitPrice,6);

            this.SubTotal = decimal.Round(
                            (cr.Quantity * cr.UnitPrice),
                            DecimalPrecision ?? 6,
                            MidpointRounding.AwayFromZero
                            );


            this.Gift = cr.Article.Gift;
            this.Comments = cr.Comments;
            this.RequiredDate = cr.RequiredDate;

            bool AllCancelledPicking = cr.PickingListItem.All(a => a.PickingList.SA_StatusId_FK == 130 && a.PickingList.Invoiced == true);
            bool AllInvoiceCancelled = cr.CFDI_InvoiceItem.All(b => b.Invoice.InvoiceStatusId_FK == 9);



            if (cr.PickingListItem.All(a => a.PickingList.Invoiced == true))
            {
                this.Planned = !cr.PlanningHead.Any() && AllCancelledPicking && AllInvoiceCancelled;
                
            }
            else
            {
                bool ActivePickings = cr.PickingListItem.Where(a => a.PickingList.Invoiced == false)
                                                          .Any(a => a.PickingList.SA_StatusId_FK != 130);

                this.Planned = !cr.PlanningHead.Any() && AllCancelledPicking && AllInvoiceCancelled && ActivePickings==false;
            }

            
            bool AllCancelledPicking1 = cr.PickingListItem.Where(a => a.Invoiced == false)
                                                        .All(a => a.PickingList.SA_StatusId_FK == 130);
            bool AllInvoiceCancelled1 = cr.CFDI_InvoiceItem.All(b => b.Invoice.InvoiceStatusId_FK == 9);



            this.EnableToDelete = (AllCancelledPicking1 && AllInvoiceCancelled1 && cr.PlanningHead.Any() == false);
            
            
           





            // || cr.PickingListItem.Any(a => a.PickingList.SA_StatusId_FK != 130);
            this.FreePrice = cr.FreePrice;
            this.ArticleVM = new ArticleVM(cr.Article);
            //this.ArticleSellerCenterMain = cr.Article.ArticleSellerCenter.;


            if (cr.Sale.Sys_TypeSaleId_FK == 4 && cr.ExitNoteItem != null)
            {
                List<ExitNoteItemVM> lst_exit = new List<ExitNoteItemVM>();
                foreach (var item in cr.ExitNoteItem)
                    lst_exit.Add(new ExitNoteItemVM(item));
                this.Lst_ExitNoteItemVM = lst_exit;

                this.Amount = lst_exit.Sum(a => a.NetWeight);
                this.Tare = lst_exit.Sum(a => a.Tara);
                this.SubTotalWeight = lst_exit.Sum(a => a.TotalWeight);

            }
            this.Custummer = cr.Sale.Customer.Name;
            this.Seller = cr.Sale.User_Seller == null ? "" : cr.Sale.User_Seller.FullName;
            this.Currency = cr.Sale.Currency.Name;
            this.CurrencyCode = cr.Sale.Currency.Code;
            this.TypeSale = cr.Sale.TypeSale.Name;
            this.TypeSaleId = cr.Sale.Sys_TypeSaleId_FK;
            this.AutCreditLimit = cr.Sale.AutCreditLimit;
            this.QuantityPickingList = cr.QuantityPickingList;

            if (cr.QuantityCases != null)
                this.Cases = cr.QuantityCases;
        }

        public SaleItemVM(SaleItem cr, bool Clone)
        {
            this.Index = cr.Index;
            this.ArticleId = cr.Cat_ArticleId_FK;
            this.Gift = cr.Article.Gift;
            this.Code = cr.Article.Code;
            this.Article = string.Format("{0} | {1}", cr.Article.Code, cr.Article.Name);
            this.ArticleSAT = string.Format("{0} | {1}", cr.Article.SAT_ProdServ_Key, cr.Article.SAT_ProdServ_KeyDescription);
            this.UnitOfMeasure = string.Format("{0}", cr.UnitOfMeasure.Name);
            this.UnitOfMeasureId = cr.Cat_UnitOfMeasureId_FK;
            this.UnitSAT = string.Format("{0} - {1}", cr.UnitOfMeasure.CodeSat, cr.UnitOfMeasure.DescriptionSAT);
            this.LastPrice = cr.LastPrice;
            this.Produce = cr.Produce;
            this.Amount = cr.Quantity;
            this.UnitPrice = cr.UnitPrice;
            this.SoldOut = cr.SoldOut;
            this.ObservationForArticle = cr.Comments;
            this.SubTotal = decimal.Round(cr.Quantity * cr.UnitPrice, 6);

            this.Comments = cr.Comments;
            this.FreePrice = cr.FreePrice;
            //this.RequiredDate = ;//cr.RequiredDate;
            if (cr.QuantityCases != null)
                this.Cases = cr.QuantityCases;
            if (cr.Sale.Sys_TypeSaleId_FK == 4 && cr.ExitNoteItem != null)
            {
                List<ExitNoteItemVM> lst_exit = new List<ExitNoteItemVM>();
                foreach (var item in cr.ExitNoteItem)
                    lst_exit.Add(new ExitNoteItemVM(item));
                this.Lst_ExitNoteItemVM = lst_exit;

                this.Amount = lst_exit.Sum(a => a.NetWeight);
                this.Tare = lst_exit.Sum(a => a.Tara);
                this.SubTotalWeight = lst_exit.Sum(a => a.TotalWeight);

            }

        }

        public IDictionary<string, string> GetNames()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.OVFolio)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Article)] = Resource.Article,
                [MemberInfoGetting.GetMemberName(() => this.Comments)] = Resource.Comments,
                [MemberInfoGetting.GetMemberName(() => this.Produce)] = Resource.Produce,
                [MemberInfoGetting.GetMemberName(() => this.Amount)] = Resource.Amount,
                [MemberInfoGetting.GetMemberName(() => this.UnitPrice)] = Resource.UnitPrice,
                [MemberInfoGetting.GetMemberName(() => this.RequiredDate)] = Resource.RequiredDate

            };

            return Dic;
        }


        public SaleItemVM() { }

    }
}