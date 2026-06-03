using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Purchases.Return;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM
{
    public static class PPInvoiceEntities
    {
        public static void AddInvoice(this PPInvoice ppinv, Comprobante33 c33, int ppinverID, bool Create)
        {
            ppinv.InvoiceFolio = c33.Folio != "" && c33.Folio !=null ? c33.Folio: ConvertToJulian(DateTime.Now);
            ppinv.ClientRFC = c33.Receptor.Rfc;
            ppinv.ProviderName = c33.Emisor.Nombre;
            ppinv.ProviderRFC = c33.Emisor.Rfc;
            ppinv.TypeCoin = c33.Moneda;
            ppinv.Rate = Convert.ToDecimal(c33.TipoCambio)==0?1: Convert.ToDecimal(c33.TipoCambio);
            ppinv.Amount = Convert.ToDecimal(c33.Total);
            ppinv.ToPay = ppinv.Amount;
            ppinv.AmountMXN = ppinv.Rate * ppinv.Amount;
            ppinv.InvoiceDate = Convert.ToDateTime(c33.Fecha);
            ppinv.UUID = c33.Complemento.FirstOrDefault().UUID;
            ppinv.PP_InvoiceStatusID_FK = 1;
            ppinv.Complement = false;
            ppinv.TipoDeComprobante = c33.TipoDeComprobante;
            ppinv.ToPay = ppinv.Amount;
            ppinv.LastMonthRate = ppinv.Rate;
            ppinv.Tax = false;
            ppinv.Retention = ppinv.Retention;
            ppinv.Cat_ValueTaxesId_FK = ppinv.Cat_ValueTaxesId_FK;

            ppinv.SAT_WayToPay = c33.FormaPago;
            ppinv.SAT_PaymentMethod = c33.MetodoPago;
            ppinv.SAT_UseCFDI = c33.Receptor.UsoCFDI;

            if (Create)
            {
                ppinv.Created_User = ppinverID;
                ppinv.Created_Date = DateTime.Now;
            }
            else
            {
                ppinv.Modified_User = ppinverID;
                ppinv.Modified_Date = DateTime.Now;
            }
        }

        public static void AddInvoice(this PPInvoice ppinv, Comprobante40 c33, int ppinverID, bool Create)
        {
            ppinv.InvoiceFolio = c33.Folio != "" && c33.Folio != null ? c33.Folio : ConvertToJulian(DateTime.Now);
            ppinv.ClientRFC = c33.Receptor.Rfc;
            ppinv.ProviderName = c33.Emisor.Nombre;
            ppinv.ProviderRFC = c33.Emisor.Rfc;
            ppinv.TypeCoin = c33.Moneda;
            ppinv.Rate = Convert.ToDecimal(c33.TipoCambio) == 0 ? 1 : Convert.ToDecimal(c33.TipoCambio);
            ppinv.Amount = Convert.ToDecimal(c33.Total);
            ppinv.ToPay = ppinv.Amount;
            ppinv.AmountMXN = ppinv.Rate * ppinv.Amount;
            ppinv.InvoiceDate = Convert.ToDateTime(c33.Fecha);
            ppinv.UUID = c33.Complemento.TimbreFiscalDigital?.UUID;
            ppinv.PP_InvoiceStatusID_FK = 1;
            ppinv.Complement = false;
            ppinv.TipoDeComprobante = c33.TipoDeComprobante;
            ppinv.ToPay = ppinv.Amount;
            ppinv.LastMonthRate = ppinv.Rate;
            ppinv.Tax = false;
            ppinv.Retention = ppinv.Retention;
            ppinv.Cat_ValueTaxesId_FK = ppinv.Cat_ValueTaxesId_FK; 
            ppinv.SAT_WayToPay = c33.FormaPago;
            ppinv.SAT_PaymentMethod = c33.MetodoPago;
            ppinv.SAT_UseCFDI = c33.Receptor.UsoCFDI;

            if (Create)
            {
                ppinv.Created_User = ppinverID;
                ppinv.Created_Date = DateTime.Now;
            }
            else
            {
                ppinv.Modified_User = ppinverID;
                ppinv.Modified_Date = DateTime.Now;
            }
        }
        public static void CreateInvoice(this PPInvoice ppinv, PurchaseOrder PO,DateTime InvoiceDate, int ppinverID, bool Create)
        {
            ppinv.InvoiceFolio = PO.Folio+"";
            ppinv.ClientRFC = PO.Company.RFC;
            ppinv.ProviderName = PO.Provider.Name;
            ppinv.ProviderRFC = PO.Provider.RFC;
            ppinv.TypeCoin = PO.Quotation.Currency.Code;
            ppinv.Rate = PO.Quotation.Currency.ExchangeRate;
            ppinv.Amount = Convert.ToDecimal(PO.Total);
            ppinv.AmountMXN = ppinv.Rate * ppinv.Amount;
            ppinv.InvoiceDate = InvoiceDate;
            ppinv.UUID = "";
            ppinv.PP_InvoiceStatusID_FK = 1; 
            ppinv.Cat_CurrencyId_FK = PO.Quotation.Cat_CurrencyId_FK;
            ppinv.Cat_CompanyId_FK = PO.Cat_CompanyId_FK;
            ppinv.Cat_ProviderId_FK = PO.Cat_ProviderId_FK;
            ppinv.Complement = false;
            ppinv.TipoDeComprobante = "I";
            ppinv.ToPay = ppinv.Amount;
            ppinv.LastMonthRate = ppinv.Rate;
            ppinv.Tax = false; 
            ppinv.Retention = ppinv.Retention;
            if (Create)
            {
                ppinv.Created_User = ppinverID;
                ppinv.Created_Date = DateTime.Now;
            }
            else
            {
                ppinv.Modified_User = ppinverID;
                ppinv.Modified_Date = DateTime.Now;
            }
        }

        public static void AddInvoice_Return(this PPInvoice_Return ir, ReturnVM vm, int PPInvoiceId, int Folio, int CompanyId, int UserId)
        {
            ir.Cat_CompanyId_FK = CompanyId;
            ir.PP_InvoiceId_FK = PPInvoiceId;
            ir.Folio = Folio;
            ir.Status = null;

            ICollection<PPInvoice_ReturnItem> ReturnItems = new List<PPInvoice_ReturnItem>();
            foreach (var item in vm.Item.Where(a => a.ToReturn > 0))
            {
                ReturnItems.Add(new PPInvoice_ReturnItem()
                {
                    PP_Invoice_ReturnId_FK = ir.Id
                    ,Cat_ArticleId_FK = item.ArticleId
                    ,UnitCost = item.UnitCost
                    ,Quantity = item.Quantity
                    ,Received = item.Received
                    ,ToReturn = item.ToReturn.Value
                    ,Created_User = UserId
                    ,Created_Date = DateTime.Now
                });
            }
            ir.PPInvoice_ReturnItem = ReturnItems;

            ir.Created_User = UserId;
            ir.Created_Date = DateTime.Now;
        }

        public static void AddInvoice_ReturnItemLot(this PPInvoice_ReturnItemLot iril, int Invoice_ReturnItemId, int LotItemId, decimal Quantity, int UserId)
        {
            iril.PP_Invoice_ReturnItemId_FK = Invoice_ReturnItemId;
            iril.WHS_WarehouseLotItemId_FK = LotItemId;
            iril.Quantity = Quantity;

            iril.Created_User = UserId;
            iril.Created_Date = DateTime.Now;
        }

        public static string ConvertToJulian(DateTime Date)
        {
            int Month = Date.Month;
            int Day = Date.Day;
            int Year = Date.Year;

            if (Month < 3)
            {
                Month = Month + 12;
                Year = Year - 1;
            }
            long JulianDay = Day + (153 * Month - 457) / 5 + 365 * Year + (Year / 4) - (Year / 100) + (Year / 400) + 1721119;
            return JulianDay+"";
        }
    }
}