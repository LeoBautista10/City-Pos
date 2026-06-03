using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Synchronizer.Reports.ViewModels.Sales;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.ModelHotspot
{
    class SaleOrderVM
    {
        public string Estatus { get; set; }
        public string Folio { get; set; }
        public string Almacen { get; set; }
        public string Vendedor { get; set; }
        public string CodigoCliente { get; set; }
        public DateTime Pedido { get; set; }
        public DateTime Compromiso { get; set; }
        public decimal? TotalMXN { get; set; }
        [JsonIgnore]
        public decimal TotalPesos { get; set; }
        [JsonIgnore]
        public decimal? IVA { get; set; }
        [JsonIgnore]
        public bool ZeroRate { get; set; }
        
        public List<SaleOrderItemVM> Articulos { get; set; }
        [JsonIgnore]
        public bool? AllCanceledPickingList { get; set; }
        [JsonIgnore]
        public bool? AnyInvoicedPickingLisk { get; set; }

        public SaleOrderVM() { }
        public SaleOrderVM(Sale s, List<Currency> LstExchangRate)
        {
            switch (s.SA_StatusId_FK)
            {
                case 0:
                    this.Estatus = s.Sys_TypeSaleId_FK == 4 ? Resource.Working : Resource.Created;
                    break;
                case 1:
                    if (!s.AutCreditLimit)
                    {
                        if (s.Sys_TypeSaleId_FK == 1 || s.Sys_TypeSaleId_FK == 3 || s.Sys_TypeSaleId_FK == 4)
                        {
                            this.Estatus = Resource.Created;
                        }
                        else
                        {
                            this.Estatus = Resource.InternalAuthorization;
                        }
                    }
                    else
                    {
                        this.Estatus = Resource.PendindAuthorizedLimit;
                    }
                    break;
                case 2:
                    this.Estatus = !s.AutCreditLimit ? Resource.Authorized : string.Format("{0} {1}", Resource.Authorized, Resource.CreditLimit);
                    break;
                case 3:
                    this.Estatus = Resource.Rejected;
                    break;
                case 4:
                    this.Estatus = string.Format("{0} {1}", Resource.PickingList, Resource.Partial);
                    break;
                case 5:
                    this.Estatus = string.Format("{0} {1}", Resource.PickingList, Resource.End);
                    break;
                case 6:
                    this.Estatus = Resource.Closed;
                    break;
                case 7:
                    this.Estatus = Resource.Cancelled;
                    break;
                case 2000:
                    this.Estatus = Resource.Produced;
                    break;
                case 2001:
                    this.Estatus = Resource.Planned;
                    break;
            }

            this.Folio = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixSale, s.Folio);
            this.Almacen= string.Format("{0} | {1}", s.Warehouse.Code, s.Warehouse.Name);
            this.Vendedor= s.User_Seller != null ? s.User_Seller.FullName : "";
            this.CodigoCliente = string.Format("{0}", s.Customer.Code);
            this.Pedido=s.Created_Date; 
            this.Compromiso=s.CommitmentDate;
            List<SaleOrderItemVM> Items = new List<SaleOrderItemVM>();

            switch (s.Sys_TypeSaleId_FK)
            {
                /*
                 * Type Sale
                 1= Pedido por articulo, precios definidos
                 2= Proyecto
                 3= Orden de  Stock
                 4= Orden de salida
                 */
                case 1:
                case 4:
                    if (s.SaleItem != null)
                    {
                        this.TotalMXN = s.SaleItem.Sum(a => a.Quantity * a.UnitPrice);

                        if (TotalMXN != null)
                        {
                            TotalMXN = (TotalMXN * s.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 1).ExchangeRate;
                        }

                        foreach (var item in s.SaleItem)
                            Items.Add(new SaleOrderItemVM(item));
                        this.Articulos = Items;
                    }

                    this.AllCanceledPickingList = s.PickingList.All(a => a.SA_StatusId_FK == 130);
                    this.AnyInvoicedPickingLisk = s.PickingList.Any(a => a.Invoiced == true);
                    break;

                default:
                    this.TotalMXN = Utilities._Tofixed(s.Sale_ProjectConcept.Sum(a => a.Sale_ProjectConceptItem.Sum(b => b.SubTotal)), 2);

                    if (TotalMXN != null)
                    {
                        TotalMXN = (TotalMXN * s.Currency.ExchangeRate) / LstExchangRate.FirstOrDefault(a => a.Id == 1).ExchangeRate;
                    }
                    break;
            }


        }
    }
}
