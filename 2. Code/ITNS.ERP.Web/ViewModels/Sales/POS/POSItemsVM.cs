using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Sales.POS
{
    public class POSItemsVM
    {
        public int? Id { get; set; }
        public int? Departure { get; set; }
        public int? ItemId { get; set; }
        public int? WHS_WarehouseLotItemId { get; set; }//serial
        public int? WHS_WarehouseItemId { get; set; }//lote Fifo
        public string ItemDescription { get; set; }
        public bool? ItemSerie { get; set; }
        public bool? Service { get; set; }
        public int? Avalaible { get; set; } 
        public decimal? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Total { get; set; }
        public List<POSItemsLotVM> Lst_SA_POSItemsLot { get; set; }
        public List<string> Series { get; set; }//para telefonos seria el IMEI
        public bool Cancel { get; set; } = false;
        public bool Swap { get; set; }
        public decimal? QuantityReturn { get; set; }
        public bool Gift { get; set; } = false;
        public bool IsInsurance { get; set; }
        public List<string> Images { get; set; }
        public string PhoneNumber { get; set; }
        public int? Cat_CellPhoneMinutesId { get; set; }
        public int POSId { get; set; }
        public decimal? AverageCost { get; set; }
        public string Tag { get; set; }
        public int? Cat_TagPayReferenceId { get; set; }
        public string External_SKU { get; set; }
        public bool? TAE_PaymentService { get; set; }//NUll=NA, TAE=true , pago servico= false,se usa para el pago de recargas/servicios
        public string Code { get; set; }
        public TAEServiceType? TAEServiceType { get; set; }
        public POSItemsVM(Model.SA_POSItems item, bool Swap=false) {

            this.POSId =item.SA_POSId_FK;
            this.Id = item.Id;
            this.Departure = 0;
            this.ItemId = item.Cat_ItemId_FK;
            //this.ItemDescription = "falta armar";
            this.Avalaible = 0;
            this.Quantity =decimal.Round( item.Quantity,0);
            this.Price = item.UnitPrice;
            this.Subtotal = item.SubTotal;
            this.Total = item.Total;
            this.Swap = Swap;
            this.QuantityReturn = item.QuantityReturn;

            this.Cancel = item.Cancelled;

            if (item.SA_POS.RetailTypeSale.Withdrawal)
            {
                this.Total = item.Total * -1;
                this.Price = item.UnitPrice * -1;
                this.Subtotal = item.SubTotal * -1;
            }


            if (item.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 4))
            {
                int WarehouseId = item.SA_POS.Cat_BranchOfficeId_FK;
                WHS_WarehouseItemId = item.Article.WarehouseItem.Where(a => a.WHS_WarehouseId_FK == WarehouseId).FirstOrDefault()?.Id;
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




            this.ItemDescription = string.Format("{0}-{1}", item.Article.GetFullName_POS, (item.Article.Serialized ? this.Lst_SA_POSItemsLot.FirstOrDefault()?.Serie : ""));

            bool AddAutorizationCode = true;

            if (item.CellPhoneMinutes != null)
            {
                

                this.TAE_PaymentService = item.CellPhoneMinutes.TAE;

                if (item.CellPhoneMinutes.SupplierTAE == Model.System.enums.Catalogs.SupplierTAE.Hit)
                {
                    if (Enum.TryParse(item.CellPhoneMinutes.Operator, true, out Model.System.enums.Sales.POS.TAEServiceType serviceType))
                        this.TAEServiceType = serviceType;
                }

                var NewItemDescription = new StringBuilder();
                NewItemDescription.Append(this.ItemDescription);
                NewItemDescription.Append(" | ");
                NewItemDescription.Append(item.CellPhoneMinutes.Description);
                //NewItemDescription.Append(" - ");
                //NewItemDescription.Append(item.CellPhoneMinutes.Amount);
                NewItemDescription.Append(" | telefono / referencia: ");
                NewItemDescription.Append(item.PhoneNumber);
                NewItemDescription.Append(" | Codigo autorización: " );
                NewItemDescription.Append(item.AuthorizationCode);
                this.ItemDescription = NewItemDescription.ToString();
            }
            else
            {
                AddAutorizationCode = false;
            }

           
            

            if (item.Article.SubGroup.Code.ToUpper()=="SIM")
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
            if (item.SA_POS.Warehouse.Company.CompanySystemAlteration.POSType==2)
            {
                var NewItemDescription = new StringBuilder();
                NewItemDescription.Append(this.ItemDescription);
                NewItemDescription.Append(" / ");
                NewItemDescription.Append(item.SA_POS.Comments);
                this.ItemDescription = NewItemDescription.ToString();
            }
            if (item.SA_POS.RetailTypeSale.ItsAPayment && item.SA_POS.Warehouse.Company.CompanySystemAlteration.POSType == 1)
            {
                
               
                    var Number = item.SA_POS.SA_POSMonthlyPayment?.PhoneNumber;
                    var Contract = item.SA_POS.SA_POSMonthlyPayment?.Tag;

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


            Gift = item.ItIsAGift; //this.Price == 0;


            this.AverageCost = item.AverageCost;


        }
        public POSItemsVM() { }
    }
}