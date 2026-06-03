using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels
{
    public class POSItemsVM
    {
        public int? Id { get; set; }
        [JsonIgnore]
        public int? Departure { get; set; }
        public int? ItemId { get; set; }
        public string ItemDescription { get; set; }
     
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        [JsonIgnore]
        public bool? TAE_PaymentService { get; set; }//NUll=NA, TAE=true , pago servico= false,se usa para el pago de recargas/servicios

        [JsonIgnore]
        public List<POSItemsLotVM> Lst_SA_POSItemsLot { get; set; }
        public List<string> Series { get; set; }//para telefonos seria el IMEI

        [JsonIgnore]
        public decimal? QuantityReturn { get; set; }
        [JsonIgnore]
        public bool Gift { get; set; } = false;
        public POSItemsVM(Model.SA_POSItems item)
        {

            
            this.Id = item.Id;
            this.ItemId = item.Cat_ItemId_FK;
            //this.ItemDescription = "falta armar";
            this.Quantity = decimal.Round(item.Quantity, 0);
            this.Price = item.UnitPrice;
            this.Subtotal = item.SubTotal;
            this.Total = item.Total;
            this.QuantityReturn = item.QuantityReturn;
            if (item.SA_POS.RetailTypeSale.Withdrawal)
            {
                this.Total = item.Total * -1;
                this.Price = item.UnitPrice * -1;
                this.Subtotal = item.SubTotal * -1;
            }


            if (item.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))
            {
                int WarehouseId = item.SA_POS.Cat_BranchOfficeId_FK;
            }

            this.Lst_SA_POSItemsLot = new List<POSItemsLotVM>();
            item.SA_POSItemsLot?.ToList()
                                .ForEach(lot =>
                                {

                                    var LotData = new POSItemsLotVM(lot);
                                    this.Lst_SA_POSItemsLot.Add(LotData);

                                    if (LotData.Lst_Series != null && LotData.Lst_Series.Count > 0)

                                    {
                                        if (this.Series == null)
                                            this.Series = LotData.Lst_Series;
                                        else { this.Series.Union(LotData.Lst_Series).ToList(); }
                                    }

                                });





            this.ItemDescription = item.Article.GetFullName_POS;

            bool AddAutorizationCode = true;

            if (item.CellPhoneMinutes != null)
            {
                this.TAE_PaymentService = item.CellPhoneMinutes.TAE;
                var NewItemDescription = new StringBuilder();
                NewItemDescription.Append(this.ItemDescription);
                NewItemDescription.Append(" | ");
                NewItemDescription.Append(item.CellPhoneMinutes.Description);
                //NewItemDescription.Append(" - ");
                //NewItemDescription.Append(item.CellPhoneMinutes.Amount);
                NewItemDescription.Append(" | telefono / referencia: ");
                NewItemDescription.Append(item.PhoneNumber);
                NewItemDescription.Append(" | Codigo autorización: ");
                NewItemDescription.Append(item.AuthorizationCode);
                this.ItemDescription = NewItemDescription.ToString();
            }
            else
            {
                AddAutorizationCode = false;
            }




            if (item.Article.SubGroup.Code.ToUpper() == "SIM")
            {

                var Number = item.PhoneNumber != null ? item.PhoneNumber : item.SA_POS.SA_POSCreditPayJoy?.PhoneNumber;
                var DescChips = new StringBuilder();
                DescChips.Append(this.ItemDescription);
                DescChips.Append(" / ");
                DescChips.Append(Number);
                this.ItemDescription = DescChips.ToString();
            }
            else
            {
                AddAutorizationCode = false;
            }
            ///venta TELCEL PAGOS CREDITO
            if (item.SA_POS.RetailTypeSaleId_FK == 16)
            {
                var Number = item.SA_POS.SA_POSMonthlyPayment.PhoneNumber;
                var Contract = item.SA_POS.SA_POSMonthlyPayment.Tag;

                var NewItemDescription = new StringBuilder();
                NewItemDescription.Append(this.ItemDescription);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(Contract);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(Number);
                this.ItemDescription = NewItemDescription.ToString();

            }
            else
            {
                AddAutorizationCode = false;
            }

            if (!string.IsNullOrEmpty(item.AuthorizationCode) && AddAutorizationCode)
                this.ItemDescription += "Codigo autorización: " + item.AuthorizationCode;


            Gift = item.ItIsAGift;

        }
        public POSItemsVM() { }
    }
}