using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace ITNS.ERP.Services.ReportsServices
{
    public interface IDataDumpService
    {
        void CustomerDataDump(string PathToSaveFile, string Languaje = "en-US");
        void GetInvoiceiItemSpecificCostLotDataDump(string PathToSaveFile);
        void GetInventoryDetailDataDump(string PathToSaveFile);
        void GetCXCDataDump(string PathToSaveFile);
        void GetHistoricInvoicesDataDump(string PathToSaveFile);
        void GetSalesDataDump(string PathToSaveFile);
        void GetOrderItemDataDump(string PathToSaveFile);
        void GetDasboardPurchaseOrder_OCItemDataDump(string PathToSaveFile);
        void GetLedgerDataDump(string PathToSaveFile);
        void GetSaleReportDataDump(string PathToSaveFile);
        void GetRuteoReportDataDump(string PathToSaveFile);
        void GetImportReportDataDump(string PathToSaveFile);
        void GetFreightDataDump(string PathToSaveFile);
    }

    public class DataDumpService : IDataDumpService
    {
        private readonly IReportService _reportService;
        private readonly int CompanyId = 1;

        public DataDumpService(IReportService reportService)
        {
            _reportService = reportService;
            
        }
        public void CustomerDataDump(string PathToSaveFile, string Languaje = "en-us")
        {
            
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);

            var CustomerData = _reportService.GetCustomers(CompanyId);

            DataTable DT = new DataTable();

            DT.Columns.Add(Resource.Code, typeof(string));
            DT.Columns.Add("RFC (TAXID)", typeof(string));
            DT.Columns.Add(Resource.Name, typeof(string));
            DT.Columns.Add(Resource.LegalName, typeof(string));
            DT.Columns.Add(Resource.Currency, typeof(string));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add("Payment method", typeof(string));
            DT.Columns.Add("Way to pay", typeof(string));
            DT.Columns.Add(Resource.UseOfCFDI, typeof(string));
            DT.Columns.Add(Resource.TaxRegime, typeof(string));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Days), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Insurance2), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Extra), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Limit), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Invoiced), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1} (F+OV)", Resource.Credit, Resource.Used), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Available2), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Credit, Resource.Exceeded), typeof(string));
            DT.Columns.Add(Resource.Country, typeof(string));
            DT.Columns.Add(Resource.State, typeof(string));
            DT.Columns.Add(Resource.City, typeof(string));
            DT.Columns.Add("Street", typeof(string));
            DT.Columns.Add("External number", typeof(string));
            DT.Columns.Add("Interior number", typeof(string));
            DT.Columns.Add("Colony", typeof(string));
            DT.Columns.Add(Resource.PostalCode, typeof(string));
            DT.Columns.Add(Resource.Email, typeof(string));
            DT.Columns.Add(Resource.Foreign, typeof(string));
            DT.Columns.Add("Created date", typeof(string));
            DT.Columns.Add(Resource.Region, typeof(string));
            DT.Columns.Add(Resource.CustomerType, typeof(string));
            DT.Columns.Add(Resource.Active, typeof(string));
            DT.Columns.Add(Resource.Comments, typeof(string));
            DT.Columns.Add(Resource.AutomaticInvoice, typeof(string));
            DT.Columns.Add(Resource.Suspended, typeof(string));
            DT.Columns.Add(string.Format("{0}-{1}?", Resource.Create, Resource.Sale), typeof(string));
            DT.Columns.Add(Resource.SuspendedBilling, typeof(string));
            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;

            for (int i = 0; i < CustomerData.Count; i++)
            {
                var item = CustomerData[i];
                DT.Rows.Add(
                       item.Code,
                       item.RFC,
                       item.Name,
                       item.LegalName,
                       item.Currency,
                       item.Seller,
                       string.Format("{0} | {1}", item.PaymentMethodCode, item.PaymentMethod),
                       string.Format("{0} | {1}", item.WayToPayCode, item.WayToPay),
                       string.Format("{0} | {1}", item.UseOfCFDICode, item.UseOfCFDI),
                       string.Format("{0} | {1}", item.TaxRegimeCode, item.TaxRegime),
                       item.CreditDays,
                       item.insuranceCompanyCredit,
                       item.extraCredit,
                       item.CreditLimit,
                    item.CreditInvoiced,
                    item.CreditUsed,
                      item.CreditAvailable,
                      (item.CreditExceeded ? Resource.Yes : Resource.No),//CreditExceded
                      item.Country,
                      item.State,
                      item.City,
                      item.Street,
                      item.OutdoorNumber,
                      item.InteriorNumber,
                      item.Colony,
                      item.PostalCode,
                      item.Email,
                      (item.Foreign ? Resource.Yes : Resource.No),
                      item.CreatedDate.ToString("dd/MM/yyyy hh:mm tt"),
                      item.Region,
                      item.CustomerType,
                      (item.Active ? Resource.Yes : Resource.No),
                      item.Comments,
                      (item.AutomaticInvoice ? Resource.Yes : Resource.No),
                      (item.Suspended ? Resource.Yes : Resource.No),
                      (item.SuspendedOVRequerid ? Resource.Yes : Resource.No),
                      (item.SuspendedBilling ? Resource.Yes : Resource.No)
                   );

            }



            var FileBytesLedgerSimplifiedFortSellers = _Utils._Utilities.DataTableToExcel(DT, "Clientes", true);
            try
            {
                File.WriteAllBytes(PathToSaveFile + @"\Clientes.xlsx", FileBytesLedgerSimplifiedFortSellers);
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Clientes" + e.Message);
            }

        }
        public void GetInvoiceiItemSpecificCostLotDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);

            DateTime DateStart = new DateTime(2020, 08, 01);

            DateTime DateEnd = DateTime.Now;

            var GetInvoiceiItemSpecificCostLotData = _reportService.GetInvoiceiItemSpecificCostLot(CompanyId, DateStart, DateEnd);


            DataTable DT = new DataTable();

            DT.Columns.Add("Invoice", typeof(string));
            DT.Columns.Add(Resource.Date, typeof(DateTime));
            DT.Columns.Add(Resource.Order2, typeof(string));
            DT.Columns.Add(Resource.PO, typeof(string));
            DT.Columns.Add(Resource.Provider, typeof(string));
            DT.Columns.Add(string.Format("{0} ({1})", Resource.Invoice, Resource.Provider), typeof(string));
            DT.Columns.Add(string.Format("{0} MXN", Resource.Total), typeof(decimal));
            DT.Columns.Add(string.Format("{0}-{1}", Resource.Required2, Resource.Date), typeof(DateTime));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add(Resource.Customer, typeof(string));
            DT.Columns.Add(Resource.ConsignedTo, typeof(string));
            DT.Columns.Add(Resource.Code, typeof(string));
            DT.Columns.Add(Resource.Article, typeof(string));
            DT.Columns.Add(Resource.Name, typeof(string));
            DT.Columns.Add(Resource.Brand, typeof(string));
            DT.Columns.Add(Resource.Group, typeof(string));
            DT.Columns.Add(Resource.Subgroup, typeof(string));
            DT.Columns.Add(Resource.Class, typeof(string));
            DT.Columns.Add(Resource.Buyer, typeof(string));
            DT.Columns.Add(Resource.Warehouse, typeof(string));
            DT.Columns.Add(Resource.Lot, typeof(string));
            DT.Columns.Add("Quantity", typeof(decimal));
            DT.Columns.Add(Resource.Currency, typeof(string));
            DT.Columns.Add("Exchange rate", typeof(decimal));
            DT.Columns.Add(Resource.UnitPrice, typeof(decimal));
            DT.Columns.Add(Resource.Subtotal, typeof(decimal));
            DT.Columns.Add(Resource.VAT, typeof(decimal));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(string.Format("{0} USD", Resource.Subtotal), typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.VAT), typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.UnitPrice), typeof(decimal));
            DT.Columns.Add(Resource.SpecificCost, typeof(decimal));
            DT.Columns.Add(string.Format("{0} /KG MXN", "Additional costs"), typeof(decimal));
            DT.Columns.Add(string.Format("{0} /KG MXN", Resource.TotalCost), typeof(decimal));
            DT.Columns.Add(string.Format("{0} ({1})", Resource.UnitCost, Resource.Average), typeof(decimal));
            DT.Columns.Add(string.Format("{0} /KG MXN Total", Resource.SpecificCost), typeof(decimal));
            DT.Columns.Add(string.Format("{0} /KG MXN Total", "Additional costs"), typeof(decimal));
            DT.Columns.Add(Resource.TotalCost, typeof(decimal));
            DT.Columns.Add(Resource.Utility, typeof(decimal));
            DT.Columns.Add(string.Format("{0} %", Resource.Utility), typeof(string));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Utility, Resource.Total), typeof(decimal));
            DT.Columns.Add(Resource.Comments, typeof(string));
            DT.Columns.Add("Fecha Pago PO", typeof(DateTime));
            DT.Columns.Add("Fecha Cobro OV", typeof(DateTime));
            DT.Columns.Add(string.Format("Dias trascurridos, pago PO-Cobro OV", typeof(int)));
            DT.Columns.Add("Facturas Relacionadas", typeof(string));
            DT.Columns.Add("Fecha de vencimiento", typeof(DateTime));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;


            for (int i = 0; i < GetInvoiceiItemSpecificCostLotData.Count; i++)
            {
                var item = GetInvoiceiItemSpecificCostLotData[i];

                DT.Rows.Add(
                                  item.Factura,
                                  item.Fecha,
                                  item.Pedido,
                                  item.OrdenCompra,
                                  item.Proveedor,
                                  item.FacturaProveedor,
                                  item.TotalMXN,
                                  item.FechaRequerido,
                                  item.Vendedor,
                                  item.Cliente,
                                  item.ConsignadoA,
                                  item.Codigo,
                                  item.Articulo,
                                  item.Nombre,
                                  string.Format("{0} || {1}", item.MarcaCodigo, item.Marca),
                                  string.Format("{0} || {1}", item.GrupoCodigo, item.Grupo),
                                  string.Format("{0} || {1}", item.SubgrupoCodigo, item.Subgrupo),
                                  string.Format("{0} || {1}", item.ClaseCodigo, item.Clase),
                                  item.Comprador,
                                  item.Almacen,
                                  item.Lote,
                                  item.Cantidad,
                                  item.Moneda,
                                  item.TipoDeCambio,
                                  item.PrecioUnitario,
                                  item.Subtotal,
                                  item.Iva,
                                  item.Total,
                                  item.Subtotal_USD,
                                  item.SUbtotal_MXN,
                                  item.IVA_MXN,
                                  item.PrecioUnitario_MXN,
                                  item.CostoEspecifico,
                                  item.GastosAdicionales_KG_MXN,
                                  item.CostoTotal_KG_MXN,
                                  item.CostoUnitarioPromedio,
                                  item.CostoEspecifico_KG_MXN_Total,
                                  item.GastosAdicionales_KG_MXN_Total,
                                  item.CostoTotal,
                                  item.Utilidad,
                                  item.PorcentajeUtilidad.ToString("p"),
                                  item.UtilidadTotal,
                                  item.Comentarios,
                                  item.FechaPagoPO,
                                  item.FechaCobroOV,
                                  item.DiasTranscurridosPagoPO_CobroOV,
                                  item.FacturasRelacionadas,
                                  item.FechaVencimiento
                                  );
            }


            var FileBytesLedgerSimplifiedFortSellers = _Utils._Utilities.DataTableToExcel(DT, "Facturacion por articulo costo especifico", true);
            try
            {

                File.WriteAllBytes(PathToSaveFile + @"\FacturacionPorArticuloCostoEspecifico.xlsx", FileBytesLedgerSimplifiedFortSellers);
            }
            catch (Exception e)
            {

                _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Facturacion por articulo costo especifico" + e.Message);
            }

        }
        public void GetInventoryDetailDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            var GetInventoryDetailData = _reportService.GetInventoryDetail(CompanyId);

            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("Warehouse", typeof(string));
                dt.Columns.Add("Supplier", typeof(string));
                dt.Columns.Add("Code Item", typeof(string));
                dt.Columns.Add("Item", typeof(string));
                dt.Columns.Add("Brand", typeof(string));
                dt.Columns.Add("Group", typeof(string));
                dt.Columns.Add("Subgroup", typeof(string));
                dt.Columns.Add("Class", typeof(string));
                dt.Columns.Add("UM", typeof(string));
                dt.Columns.Add("Id", typeof(string));
                dt.Columns.Add("Lot", typeof(string));
                dt.Columns.Add("Consolidated", typeof(string));
                dt.Columns.Add("Shelf", typeof(string));
                dt.Columns.Add("PO", typeof(string));
                dt.Columns.Add("# Serie", typeof(string));
                dt.Columns.Add("Reception", typeof(string));
                dt.Columns.Add("Date Reception", typeof(string));
                dt.Columns.Add("Days", typeof(string));
                dt.Columns.Add("Sales order", typeof(string));
                dt.Columns.Add("Planning", typeof(string));
                dt.Columns.Add("Planning Date", typeof(string));
                dt.Columns.Add("Planning # Days", typeof(string));
                dt.Columns.Add("Temporary Import", typeof(string));
                dt.Columns.Add("Integration Complete", typeof(string));
                dt.Columns.Add("Packing ID Date", typeof(string));
                dt.Columns.Add("Expiration Date", typeof(string));
                dt.Columns.Add("Initial", typeof(decimal));
                dt.Columns.Add("Balance", typeof(decimal));
                dt.Columns.Add("Reserved", typeof(decimal));
                dt.Columns.Add("Total Quantity", typeof(decimal));
                dt.Columns.Add("Pallet content", typeof(string));
                dt.Columns.Add("Unit Cost", typeof(decimal));
                dt.Columns.Add("Average Cost", typeof(decimal));
                dt.Columns.Add("Subtotal", typeof(decimal));
                dt.Columns.Add("Subtotal Unit Cost", typeof(decimal));
                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                for (int i = 0; i < GetInventoryDetailData.Count; i++)
                {
                    var _Data = GetInventoryDetailData[i];

                    dt.Rows.Add(
                            _Data.Warehouse,
                            _Data.ProviderName,
                            _Data.ItemCode,
                            _Data.Article,
                            _Data.Brand,
                            _Data.Group,
                            _Data.SubGroup,
                            _Data.Class,
                            _Data.UnitOfMeasure,
                            string.Format("{0:n0}", _Data.Folio),
                            string.Format("{0:n0}", _Data.Lot),
                            string.Format("{0:n0}", _Data.ConsolidatedFolio),
                            _Data.Shelf,
                            _Data.PO,
                            _Data.NoSerie,
                            _Data.Reception,
                            _Data.ReceptionDate,
                            _Data.DaysPassed,
                            _Data.Order,
                            _Data.Planning,
                            string.Format("{0:yyyy-MM-dd}", _Data.PlanningDate),
                            _Data.PlanningDay,
                            (_Data.TemporaryImport ? Resource.Yes : Resource.No),
                            (_Data.IntegratedCost ? Resource.Yes : Resource.No),
                            string.Format("{0:yyyy-MM-dd}", _Data.PackingDate),
                            string.Format("{0:yyyy-MM-dd}", _Data.ExpireDate),
                            string.Format("{0:n6}", _Data.Quantity),
                            string.Format("{0:n6}", _Data.CurrentQuantity),
                            string.Format("{0:n6}", _Data.Reserved),
                            string.Format("{0:n6}", _Data.TotalCurrentQuantity),
                            _Data.PalletDescription,
                            string.Format("{0:n6}", _Data.UnitCost),
                            string.Format("{0:n6}", _Data.AverageCost),
                            string.Format("{0:n6}", _Data.AverageCost * _Data.TotalCurrentQuantity),
                            string.Format("{0:n6}", _Data.UnitCost * _Data.TotalCurrentQuantity)
                            );
                }

                string fileName = string.Format("{0}_{1}", Resource.Detail, Resource.Inventory);



                var FileBytes = _Utils._Utilities.DataTableToExcel(dt, fileName, true);

                if (FileBytes != null)
                {
                    try
                    {
                        File.WriteAllBytes(PathToSaveFile + @"\Detalle_Inventario.xlsx", FileBytes);
                    }
                    catch (Exception e)
                    {

                        _Utils._Utilities.AddLog2("Sync Reports:Detalle_Inventario, Ocurrio un error al tratar de crear el archivo de xlsx " + e.Message);
                    }

                }

            }
            catch (Exception e)
            {

                _Utils._Utilities.AddLog2("Sync Reports:Detalle_Inventario, Ocurrio un error al tratar de parsear los datos " + e.Message);
            }

        }
        public void GetCXCDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            var CXCData = _reportService.GetCxC(CompanyId);


            DataTable DT = new DataTable();

            DT.Columns.Add(Resource.Customer, typeof(string));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Folio, Resource.Invoice), typeof(string));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add(Resource.Observations, typeof(string));
            DT.Columns.Add(Resource.ShipTo, typeof(string));
            DT.Columns.Add(Resource.Sale, typeof(string));
            DT.Columns.Add("Payment Days", typeof(int));
            DT.Columns.Add(Resource.BillingDate, typeof(DateTime));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Pay), typeof(DateTime));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Days, Resource.Pay), typeof(int));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(Resource.Currency, typeof(string));
            DT.Columns.Add("Exchange rate", typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.Value), typeof(decimal));
            DT.Columns.Add(string.Format("{0}", "Aware"), typeof(decimal));
            DT.Columns.Add(string.Format("30 {0}", Resource.Days), typeof(decimal));
            DT.Columns.Add(string.Format("60 {0}", Resource.Days), typeof(decimal));
            DT.Columns.Add(string.Format("<90 {0}", Resource.Days), typeof(decimal));
            DT.Columns.Add(string.Format("% {0}", Resource.PastDuePortfolio), typeof(decimal));
            DT.Columns.Add(string.Format("% {0} {1}", Resource.Used, Resource.Credit), typeof(decimal));
            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;
            for (int i = 0; i < CXCData.Count; i++)
            {
                var item = CXCData[i];

                DateTime billingDate;
                DateTime collectionDate;

                bool isBillingDateValid = DateTime.TryParse(item.BillingDate, out billingDate);
                bool isCollectionDateValid = DateTime.TryParse(item.CollectionDate, out collectionDate);


                DT.Rows.Add(
                    string.Format("{0} | {1}", item.CustomerCode, item.Customer),
                    item.FolioInvoice,
                    item.Seller,
                    item.Observation,
                    item.ShipTo,
                    item.Sale,
                    item.PaymentDays,
                    isBillingDateValid ? billingDate : (object)DBNull.Value,
                    isCollectionDateValid ? collectionDate : (object)DBNull.Value,
                    item.CollectionDays,
                    item.Total,
                    item.Currency,
                    item.ExchangeRate,
                    item.ValueMXN,
                    item.PaymentsOnTime,
                    item.Days30,
                    item.Days60,
                    item.Days90,
                    item.PastDuePortfolio,
                     item.CreditUsed
                     );
            }


            var FileBytesLedgerSimplifiedFortSellers = _Utils._Utilities.DataTableToExcel(DT, "Estado_de_cuenta", true);
            try
            {

                File.WriteAllBytes(PathToSaveFile + @"\Estado_de_cuenta.xlsx", FileBytesLedgerSimplifiedFortSellers);
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Estado_de_cuenta" + e.Message);
            }


        }
        public void GetHistoricInvoicesDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;
            var HistoricInvoiceData = _reportService.GetHistoricInvoices(CompanyId, DateStart, DateEnd);


            DataTable DT = new DataTable();

            DT.Columns.Add("Origin", typeof(string));
            DT.Columns.Add("Status", typeof(string));
            DT.Columns.Add("Tiene NC", typeof(string));
            DT.Columns.Add("UUID", typeof(string));
            DT.Columns.Add("Folio", typeof(string));
            DT.Columns.Add("Seller", typeof(string));
            DT.Columns.Add("Billed by", typeof(string));
            DT.Columns.Add("Customer", typeof(string));
            DT.Columns.Add("Consigned To", typeof(string));
            DT.Columns.Add("Billing Date", typeof(DateTime));
            DT.Columns.Add("Currency", typeof(string));
            DT.Columns.Add("Exchange rate", typeof(decimal));
            DT.Columns.Add(string.Format("{0} USD", "Amount"), typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", "Amount"), typeof(decimal));
            DT.Columns.Add("Picking list", typeof(string));

            for (int i = 0; i < HistoricInvoiceData.Count; i++)
            {
                var item = HistoricInvoiceData[i];



                DT.Rows.Add(
                            item.Origin,
                            item.Status,
                            (item.InvoiceStatusId_FK != 3 && item.AnyCreditNote) ? "Si" : "No",
                            item.UUID,
                            item.Folio,
                            item.Seller,
                            item.BilledBy,
                            string.Format("{0} | {1}", item.CustomerCode, item.Customer),
                            item.ConsignedTo,
                            item.BillingDate,
                            item.Currency,
                            item.ExchangeRate,
                            item.AmountUSD,
                            item.AmountMXN,
                            item.PickingList
                            );

            }


            var FileBytesLedgerSimplifiedFortSellers = _Utils._Utilities.DataTableToExcel(DT, "Historico_facturas", true);
            try
            {

                File.WriteAllBytes(PathToSaveFile + @"\Historico_facturas.xlsx", FileBytesLedgerSimplifiedFortSellers);
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Historico_facturas" + e.Message);
            }

        }
        public void GetSalesDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;
            var SalesData = _reportService.GetSales(CompanyId, DateStart, DateEnd);


            DataTable DT = new DataTable();

            DT.Columns.Add(Resource.Status, typeof(string));
            DT.Columns.Add(Resource.Folio, typeof(string));
            DT.Columns.Add(Resource.Warehouse, typeof(string));
            DT.Columns.Add(Resource.TypeSale, typeof(string));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add(Resource.Applicant, typeof(string));
            DT.Columns.Add(Resource.Customer, typeof(string));
            DT.Columns.Add(Resource.PO, typeof(string));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.DOrder), typeof(DateTime));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.DCommitment), typeof(DateTime));
            DT.Columns.Add(Resource.Authorized1, typeof(string));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.DAuthorization), typeof(DateTime));

            DT.Columns.Add(Resource.Currency, typeof(string));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.Total), typeof(decimal));
            DT.Columns.Add(string.Format("{0} USD", Resource.Total), typeof(decimal));
            DT.Columns.Add(Resource.InternalObservation, typeof(string));
            DT.Columns.Add(string.Format("{0} OC", Resource.Reference), typeof(string));
            DT.Columns.Add(Resource.Invoice, typeof(string));
            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;



            for (int i = 0; i < SalesData.Count; i++)
            {
                var item = SalesData[i];


                DT.Rows.Add(
                      item.StatusSale,
                      item.FolioNomenclatura,
                      item.WarehouseName,
                      item.TypeSale,
                      item.Seller,
                      item.User,
                      item.Customer,
                      item.PurchaseOrder,
                      item.DateOrder,
                      item.CommitmentDate,
                      item.UserAuthorized,
                      item.DateAuthorization,
                      item.Currency_1,
                      item.Total,
                      item.TotalPesos,
                      item.TotalDolar,
                      item.Observations,
                      item.PursherOrderFolio,
                      item.InvoicesFolio
                          );
            }

            var FileBytesLedgerSimplifiedFortSellers = _Utils._Utilities.DataTableToExcel(DT, "Historico_ventas", true);
            try
            {

                File.WriteAllBytes(PathToSaveFile + @"\Historico_ventas.xlsx", FileBytesLedgerSimplifiedFortSellers);

            }
            catch (Exception e)
            {

                _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Historico_ventas" + e.Message);
            }

        }
        public void GetOrderItemDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;
            var OrderItemData = _reportService.GetOrderItem(CompanyId, DateStart, DateEnd);


            DataTable DT = new DataTable();

            DT.Columns.Add("Status", typeof(string));
            DT.Columns.Add("Folio", typeof(string));
            DT.Columns.Add("PO Resource.Folio", typeof(string));

            DT.Columns.Add("Warehouse", typeof(string));
            DT.Columns.Add("Sales order", typeof(string));
            DT.Columns.Add("Order detail", typeof(string));
            DT.Columns.Add("Customer", typeof(string));
            DT.Columns.Add("Seller", typeof(string));

            DT.Columns.Add("Created", typeof(DateTime));
            DT.Columns.Add("Required", typeof(DateTime));
            DT.Columns.Add("Code", typeof(string));
            DT.Columns.Add("Item", typeof(string));
            DT.Columns.Add("Type", typeof(string));
            DT.Columns.Add("Class", typeof(string));
            DT.Columns.Add("Group", typeof(string));
            DT.Columns.Add("Subgroup", typeof(string));
            DT.Columns.Add("Brand", typeof(string));

            DT.Columns.Add("UM", typeof(string));
            DT.Columns.Add("Quantity Requested", typeof(decimal));
            DT.Columns.Add("Delivered", typeof(decimal));
            DT.Columns.Add("Deliver", typeof(decimal));
            DT.Columns.Add("Currency", typeof(string));
            DT.Columns.Add("Unit price", typeof(decimal));
            DT.Columns.Add("Subtotal MXN", typeof(decimal));

            DT.Columns.Add("Ship to-Name", typeof(string));
            DT.Columns.Add("Ship to-Street", typeof(string));
            DT.Columns.Add("Ship to-Reference", typeof(string));
            DT.Columns.Add("Ship to-#External number/Interior number", typeof(string));
            DT.Columns.Add("Ship to-Colony", typeof(string));
            DT.Columns.Add("Ship to-ZIP Code", typeof(string));
            DT.Columns.Add("Ship to-City", typeof(string));
            DT.Columns.Add("Ship to-State", typeof(string));
            DT.Columns.Add("Ship to-Country", typeof(string));
            DT.Columns.Add("Ship to-Phone", typeof(string));


            DT.Columns.Add("Bill To-Name", typeof(string));
            DT.Columns.Add("Bill To-RFC (TAXID)", typeof(string));
            DT.Columns.Add("Bill To-Tax policies", typeof(string));
            DT.Columns.Add("Bill To-Way to pay", typeof(string));
            DT.Columns.Add("Bill To-Payment method", typeof(string));
            DT.Columns.Add("Bill To-Use of CFDI", typeof(string));
            DT.Columns.Add("Bill To-Street", typeof(string));
            DT.Columns.Add("Bill To-#External number/Interior number", typeof(string));
            DT.Columns.Add("Bill To-Colony", typeof(string));
            DT.Columns.Add("Bill To-ZIP Code", typeof(string));
            DT.Columns.Add("Bill To-City", typeof(string));
            DT.Columns.Add("Bill To-State", typeof(string));
            DT.Columns.Add("Bill To-Country", typeof(string));
            DT.Columns.Add("Bill To-Phone", typeof(string));

            for (int i = 0; i < DT.Columns.Count; i++)
                DT.Columns[i].AllowDBNull = true;

            for (int i = 0; i < OrderItemData.Count; i++)
            {
                var item = OrderItemData[i];

                DT.Rows.Add(
                            item.StatusSale,
                            item.FolioNomenclatura,
                            item.PursherOrderFolio,
                            item.WarehouseName,
                            item.PurchaseOrder,
                            item.Comments,
                            item.Custummer,
                            item.Seller,
                            item.DateOrder,
                            item.RequiredDate,
                            item.Code,
                            item.ArticleName,
                            item.Type,
                            item.Class,
                            item.Group,
                            item.Subgroup,
                            item.Brand,
                            item.UnitOfMeasure,
                            item.Amount,
                            item.QuantityPickingList,
                            item.PendingAmount,
                            item.Currency,
                            item.UnitPrice,
                            item.SubTotal,
                            item.ShipToName,
                            item.ShipToStreet,
                            item.ShipToReferenceStreet,
                            item.ShipToAddress,
                            item.ShipToColony,
                            item.ShipToPostalCode,
                            item.ShipToCity,
                            item.ShipToState,
                            item.ShipToCountry,
                            item.ShipToPhones,
                            item.InvoiceToName,
                            item.InvoiceToRFC,
                            item.InvoiceToTaxRegimen,
                            item.InvoiceToWayToPay,
                            item.InvoiceToPaymentMethod,
                            item.InvoiceToUseCfdi,
                            item.InvoiceToStreet,
                            item.InvoiceToAddress,
                            item.InvoiceToColony,
                            item.InvoiceToPostalCode,
                            item.InvoiceToCity,
                            item.InvoiceToState,
                            item.InvoiceToCountry,
                            item.InvoiceToPhone

             );
            }
            var FileByte_OrderPerItem = _Utils._Utilities.DataTableToExcel(DT, "pedidos_por_articulos", true);
            try
            {

                File.WriteAllBytes(PathToSaveFile + @"\pedidos_por_articulos.xlsx", FileByte_OrderPerItem);

            }
            catch (Exception e)
            {

                _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Ventas_por_articulos" + e.Message);
            }

        }
        public void GetDasboardPurchaseOrder_OCItemDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);

            DateTime DateStart = new DateTime(2021, 01, 01);// DateTime.Now.AddMonths(-5);
            DateTime DateEnd = DateTime.Now;

            var DasboardPurchaseOrder_OCItemData = _reportService.GetOCByProducto(CompanyId, DateStart, DateEnd);

            #region OC_por_producto

            DataTable DT = new DataTable();

            DT.Columns.Add(Resource.Status, typeof(string));
            DT.Columns.Add(Resource.Folio, typeof(string));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Request2), typeof(DateTime));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Reception), typeof(DateTime));
            DT.Columns.Add(Resource.Provider, typeof(string));
            DT.Columns.Add(Resource.Group, typeof(string));
            DT.Columns.Add(Resource.Subgroup, typeof(string));
            DT.Columns.Add(Resource.Class, typeof(string));
            DT.Columns.Add(Resource.Code, typeof(string));
            DT.Columns.Add(Resource.Name, typeof(string));
            DT.Columns.Add(Resource.Brand, typeof(string));
            DT.Columns.Add(Resource.Buyer, typeof(string));
            DT.Columns.Add(Resource.UnitOfMeasureAbbreviated, typeof(string));
            DT.Columns.Add(Resource.Currency, typeof(string));
            DT.Columns.Add("Exchange rate", typeof(decimal));
            DT.Columns.Add(Resource.Quantity, typeof(decimal));
            DT.Columns.Add(string.Format("{0} KG", Resource.Quantity), typeof(decimal));
            DT.Columns.Add(Resource.UnitCost, typeof(decimal));
            DT.Columns.Add(Resource.Subtotal, typeof(decimal));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.UnitCost), typeof(decimal));
            DT.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
            DT.Columns.Add(Resource.Incoterm, typeof(string));
            DT.Columns.Add(Resource.City, typeof(string));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Destination, Resource.Region), typeof(string));

            for (int i = 0; i < DasboardPurchaseOrder_OCItemData.Count; i++)
            {
                var item = DasboardPurchaseOrder_OCItemData[i];

                DT.Rows.Add(
                  item.StatusRow,
                  item.Folio,
                  item.RequiredDate,
                  item.ReceptionDate,
                  item.Provider,
                  item.Group,
                  item.SubGroup,
                  item.Class,
                  item.ArticleCode,
                  item.ArticleName,
                  item.Brand,
                  item.Buyer2,
                  item.UM,
                  item.Currency,
                  item.ExchangeRate,
                  item.Quantity,
                  item.QuantityKG,
                  item.UnitCost,
                  item.Subtotal,
                  item.Total,
                  item.UnitCostMXN,
                  item.SubtotalMXN,
                  item.Incoterm,
                  item.CityIncoterm,
                  item.DestinationRegion
                  );
            }

            #endregion

            #region OC_por_Producto que aun no tiene fecha de recepcion

            DataTable DT_without_DateReception = new DataTable();

            DT_without_DateReception.Columns.Add(Resource.Status, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Folio, typeof(string));
            DT_without_DateReception.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Request2), typeof(DateTime));
            DT_without_DateReception.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Reception), typeof(DateTime));
            DT_without_DateReception.Columns.Add(Resource.Provider, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Group, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Subgroup, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Class, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Code, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Name, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Brand, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Buyer, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.UnitOfMeasureAbbreviated, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.Currency, typeof(string));
            DT_without_DateReception.Columns.Add("Exchange rate", typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Quantity, typeof(decimal));
            DT_without_DateReception.Columns.Add(string.Format("{0} KG", Resource.Quantity), typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.UnitCost, typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Subtotal, typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Total, typeof(decimal));
            DT_without_DateReception.Columns.Add(string.Format("{0} MXN", Resource.UnitCost), typeof(decimal));
            DT_without_DateReception.Columns.Add(string.Format("{0} MXN", Resource.Subtotal), typeof(decimal));
            DT_without_DateReception.Columns.Add(Resource.Incoterm, typeof(string));
            DT_without_DateReception.Columns.Add(Resource.City, typeof(string));
            DT_without_DateReception.Columns.Add(string.Format("{0} {1}", Resource.Destination, Resource.Region), typeof(string));

            var NoRecepcion = DasboardPurchaseOrder_OCItemData.Where(a => a.ReceptionDate == null).ToList();

            for (int i = 0; i < NoRecepcion.Count; i++)
            {
                var item = NoRecepcion[i];

                DT_without_DateReception.Rows.Add(
                 item.StatusRow,
                 item.Folio,
                 item.RequiredDate,
                 item.ReceptionDate,
                 item.Provider,
                 item.Group,
                 item.SubGroup,
                 item.Class,
                 item.ArticleCode,
                 item.ArticleName,
                 item.Brand,
                 item.Buyer2,
                 item.UM,
                 item.Currency,
                 item.ExchangeRate,
                 item.Quantity,
                 item.QuantityKG,
                 item.UnitCost,
                 item.Subtotal,
                 item.Total,
                 item.UnitCostMXN,
                 item.SubtotalMXN,
                 item.Incoterm,
                 item.CityIncoterm,
                 item.DestinationRegion
                 );
            }


            #endregion


            List<_Utils._Utilities.Data_DT_to_xlsx> Lst_Data_dts = new List<_Utils._Utilities.Data_DT_to_xlsx>
            {
                new _Utils._Utilities.Data_DT_to_xlsx()
                {
                    DT = DT,
                    SheetName = "OC_Por_Producto",
                    WithColumnName = true
                },
                new _Utils._Utilities.Data_DT_to_xlsx()
                {
                    DT=DT_without_DateReception,
                    SheetName="OC_No_Fechas_Recepcion",
                    WithColumnName=true
                }
            };
            var FileBytes = _Utils._Utilities.DataTableToExcel(Lst_Data_dts);

            if (FileBytes != null)
            {
                try
                {
                    File.WriteAllBytes(PathToSaveFile + @"\OC_Por_Producto.xlsx", FileBytes);

                }
                catch (Exception e)
                {

                    _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de OC_por_producto " + e.Message);
                }

            }

        }

        public void GetLedgerDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            DateTime DateStart = new DateTime(2020, 08, 01);

            DateTime DateEnd = DateTime.Now;

            var LedgerData = _reportService.GetLedgerAndOtherExpenses(CompanyId, DateStart, DateEnd);
            var dtLedgerList = LedgerData.DT_Ledger;
            var dtOnlyOtherExpensesList = LedgerData.DT_OnlyOtherExpenses;

            var dtResumeLedger = LedgerData.DT_LedgerResume;


            #region ledger y gastos


            DataTable DT_Ledger = new DataTable();

            DT_Ledger.Columns.Add("PO", typeof(string));
            DT_Ledger.Columns.Add("Item", typeof(string));
            DT_Ledger.Columns.Add("Operation", typeof(string));
            DT_Ledger.Columns.Add("Folio", typeof(string));
            DT_Ledger.Columns.Add("Invoice type", typeof(string));
            DT_Ledger.Columns.Add("Customer/Supplier", typeof(string));
            DT_Ledger.Columns.Add("Date", typeof(DateTime));
            DT_Ledger.Columns.Add("Currency", typeof(string));
            DT_Ledger.Columns.Add("Unit value", typeof(decimal));
            DT_Ledger.Columns.Add("Subtotal", typeof(decimal));
            DT_Ledger.Columns.Add("Tax", typeof(decimal));
            DT_Ledger.Columns.Add("Total", typeof(decimal));
            DT_Ledger.Columns.Add("Exchange rate", typeof(decimal));
            DT_Ledger.Columns.Add("Subtotal MXN", typeof(decimal));
            DT_Ledger.Columns.Add("Tax MXN",  typeof(decimal));
            DT_Ledger.Columns.Add("Total MXN",  typeof(decimal));

            for (int i = 0; i < dtLedgerList.Count; i++)
            {
                var item = dtLedgerList[i];


                DT_Ledger.Rows.Add(
                               item.PrefixFolio,
                               item.Article,
                               item.PurchaseOrder,
                               item.FolioOperation,
                               item.TypeInvoice,
                               item.Provider,
                               item.DeliveryDate,
                               item.Currency,
                               item.UnitValue,
                               item.Subtotal,
                               item.TotalIVA,
                               item.Total,
                               item.ExchangeRate,
                               item.SubtotalMXN,
                               item.TotalIVA_MXN,
                               item.TotalMXN
                               );
            }



            DataTable DT_OnlyOtherExpenses = new DataTable();

            DT_OnlyOtherExpenses.Columns.Add("PO", typeof(string));
            DT_OnlyOtherExpenses.Columns.Add("Item", typeof(string));
            DT_OnlyOtherExpenses.Columns.Add("Operation", typeof(string));
            DT_OnlyOtherExpenses.Columns.Add("Folio", typeof(string));
            DT_OnlyOtherExpenses.Columns.Add("Invoice type", typeof(string));
            DT_OnlyOtherExpenses.Columns.Add("Customer/Supplier", typeof(string));
            DT_OnlyOtherExpenses.Columns.Add("Date", typeof(DateTime));
            DT_OnlyOtherExpenses.Columns.Add("Currency", typeof(string));
            DT_OnlyOtherExpenses.Columns.Add("Unit value", typeof(decimal));
            DT_OnlyOtherExpenses.Columns.Add("Subtotal", typeof(decimal));
            DT_OnlyOtherExpenses.Columns.Add("Tax", typeof(decimal));
            DT_OnlyOtherExpenses.Columns.Add("Total", typeof(decimal));
            DT_OnlyOtherExpenses.Columns.Add("Exchange rate", typeof(decimal));
            DT_OnlyOtherExpenses.Columns.Add("Subtotal MXN", typeof(decimal));
            DT_OnlyOtherExpenses.Columns.Add("Tax MXN", typeof(decimal));
            DT_OnlyOtherExpenses.Columns.Add("Total MXN", typeof(decimal));

           

            for (int i = 0; i < dtOnlyOtherExpensesList.Count; i++)
            {
                var item = dtOnlyOtherExpensesList[i];


                DT_OnlyOtherExpenses.Rows.Add(
                               item.PrefixFolio,
                               item.Article,
                               item.PurchaseOrder,
                               item.FolioOperation,
                               item.TypeInvoice,
                               item.Provider,
                               item.DeliveryDate,
                               item.Currency,
                               item.UnitValue,
                               item.Subtotal,
                               item.TotalIVA,
                               item.Total,
                               item.ExchangeRate,
                               item.SubtotalMXN,
                               item.TotalIVA_MXN,
                               item.TotalMXN
                               );
            }

            DataTable DT_LedgerSimplifiedFortSellers = new DataTable();

            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Status, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Folio, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} PO", Resource.Date), typeof(DateTime));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Provider, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Article, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Group, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Brand, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.BuyerInitials, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} PO", "Exchange rate"), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} {1}", "Exchange rate", Resource.Invoice), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.UnitCost, typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} KG MXN", Resource.AdditionalCosts), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} KG MXN", Resource.TotalCost), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("KG {0}", Resource.Bought), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("KG {0}", Resource.Sold), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Utility, typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0}/KG MXN", Resource.Utility), typeof(decimal));


            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} MXN", Resource.Sale), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} MXN", Resource.Purchase), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} MXN", Resource.OtherExpenses), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0}", Resource.MarineInsurance), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0}", Resource.FinancingCost), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0}", Resource.ProfitSplitAdjustment), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0}", Resource.CreditInsurance), typeof(decimal));
          
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} MXN", Resource.Profit, Resource.Total), typeof(decimal));


            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0} MXN", Resource.EstimatedProfit), typeof(decimal));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.Comments, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.ClosingDate, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(Resource.AdvanceInvoice, typeof(string));
            DT_LedgerSimplifiedFortSellers.Columns.Add(string.Format("{0}", Resource.DistributionCost), typeof(decimal));


            for (int i = 0; i < dtResumeLedger.Count; i++)
            {
                var item = dtResumeLedger[i];


                DT_LedgerSimplifiedFortSellers.Rows.Add(
                               item.StatustLedger_Txt,
                               item.PrefixFolio,
                               item.CreateDate,
                               item.Provider,
                               item.Article,
                               item.Group,
                               item.Brand,
                               item.BuyerInitials,
                               item.ExchangeRatePO,
                               item.ExchangeRateInvoicePP,
                               item.UnitCostMNXKG,
                               item.OtherCost,
                               item.OtherCostUnitCostMNXKG,
                               item.AmountWarehouse,
                               item.QuantitySold,
                               item.ProfitPertsentage,
                               item.ProfitKG,

                               item.TotalMNXSumCfdis,
                               item.TotalMNXPO,
                               item.TotalMNXSumCfdisP,
                               item.Total_MarineInsurance,
                               item.FinancingCost,
                               item.ValuePOExchangeCoverage,
                               item.Total_CreditInsure,
                              
                               item.Profit,

                               item.EstimatedProfit,
                               item.CommentsReject,
                               item.DateClosePO,
                               item._cfdisAdvanced,
                                item.DistributionCost
                               );
            }



            List<_Utils._Utilities.Data_DT_to_xlsx> Lst_Data_dts = new List<_Utils._Utilities.Data_DT_to_xlsx>();


            _Utils._Utilities.Data_DT_to_xlsx data_dt = new _Utils._Utilities.Data_DT_to_xlsx()
            {
                DT = DT_Ledger,
                SheetName = "Ledger",
                WithColumnName = true
            };

            _Utils._Utilities.Data_DT_to_xlsx data_dt1 = new _Utils._Utilities.Data_DT_to_xlsx()
            {
                DT = DT_OnlyOtherExpenses,
                SheetName = "OtrosGastos",
                WithColumnName = true
            };

            Lst_Data_dts.Add(data_dt);
            Lst_Data_dts.Add(data_dt1);
            var FileBytes = _Utils._Utilities.DataTableToExcel(Lst_Data_dts);

            if (FileBytes != null)
            {
                try
                {

                    File.WriteAllBytes(PathToSaveFile + @"\ledger_gastos.xlsx", FileBytes);
                }
                catch (Exception e)
                {

                    _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de gastos " + e.Message);

                }

            }

            var FileBytesLedgerSimplifiedFortSellers = _Utils._Utilities.DataTableToExcel(DT_LedgerSimplifiedFortSellers, "Resumen_Ledger_ventas", true);
            try
            {
                File.WriteAllBytes(PathToSaveFile + @"\Resumen_Ledger_ventas.xlsx", FileBytesLedgerSimplifiedFortSellers);
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Sync Reports: Ocurrio un error al intentar crear el xlsx de  Resumen_Ledger_ventas" + e.Message);
            }


            #endregion

        }

        public void GetSaleReportDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            DateTime DateStart = new DateTime(2020, 08, 01);//new DateTime(DateTime.Now.Year, 01, 01); //
            DateTime DateEnd = DateTime.Now;//DateStart.AddMonths(1).AddDays(-1);

            var GetSaleReportData = _reportService.GetSaleReport(CompanyId, DateStart, DateEnd).ToList();

            DataTable DT = new DataTable();

            DT.Columns.Add(Resource.Invoice, typeof(string));
            DT.Columns.Add(Resource.PurchaseOrder, typeof(string));
            DT.Columns.Add(Resource.Date + " " + Resource.Sale, typeof(DateTime));
            DT.Columns.Add(Resource.DueDate + " " + Resource.Invoice, typeof(DateTime));
            DT.Columns.Add(Resource.Date + " " + Resource.Pay, typeof(DateTime));
            DT.Columns.Add(Resource.Status, typeof(string));
            DT.Columns.Add(Resource.Lot, typeof(string));
            DT.Columns.Add(Resource.Code, typeof(string));
            DT.Columns.Add(Resource.Article, typeof(string));
            DT.Columns.Add(Resource.Group, typeof(string));
            DT.Columns.Add(Resource.Subgroup, typeof(string));
            DT.Columns.Add(Resource.Brand, typeof(string));
            DT.Columns.Add(Resource.Customer, typeof(string));
            DT.Columns.Add(Resource.City, typeof(string));
            DT.Columns.Add(Resource.State, typeof(string));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add(Resource.Quantity, typeof(decimal));
            DT.Columns.Add(Resource.Currency, typeof(string));
            DT.Columns.Add("Exchange rate", typeof(decimal));
            DT.Columns.Add(Resource.UnitPrice, typeof(decimal));
            DT.Columns.Add(Resource.Subtotal, typeof(decimal));
            DT.Columns.Add(Resource.Subtotal + " MXN", typeof(decimal));
            DT.Columns.Add(Resource.SpecificCost, typeof(decimal));
            DT.Columns.Add(Resource.OtherExpenses, typeof(decimal));
            DT.Columns.Add(Resource.Utility, typeof(decimal));
            DT.Columns.Add(Resource.Utility + " %", typeof(decimal));
            DT.Columns.Add(Resource.Sale + " " + Resource.PurchaseOrder + " %", typeof(decimal));




            foreach (var item in GetSaleReportData.SelectMany(s => s.Margen))
            {
                DT.Rows.Add(
               item.Invoice,
               item.PurchaseOrder,
               item.SaleDate,
               item.InvoiceDueDate,
               item.BankDate,
               item.Status,
               item.Lote,
               item.ArticleCode,
               item.ArticleName,
               item.Group,
               item.SubGroup,
               item.Brand,

               item.CustumerName,
               item.City,
               item.State,
               item.pusherName,

               item.Qty,
               item.CurrencyCode,
               item.ExchangeRate,
               item.UnitCost,
               item.Total,
               item.TotalMXN,
               item.SpecificCost,
               item.Expense,
               item.Utility,
               item.UtilityPercentage,
               GetSaleReportData.Where(a => a.Invoice == item.Invoice).FirstOrDefault().Direct_POR

               );


            }

            string FileName = "Current_Year";//string.Format("{0}_{1}_{2}", Resource.Invoices, filters.DateStart.ToString("yyyy_MM_dd"), filters.DateEnd.ToString("yyyy_MM_dd"));
            var FileBytes = _Utils._Utilities.DataTableToExcel(DT, FileName, true);

            if (FileBytes != null)
            {
                try
                {
                    File.WriteAllBytes(PathToSaveFile + @"\DetalleKPI_ventas.xlsx", FileBytes);
                }
                catch (Exception e)
                {


                }

            }
        }

        public void GetRuteoReportDataDump(string PathToSaveFile)
        {

            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);

            DateTime DateStart = new DateTime(2022, 1, 01);//new DateTime(DateTime.Now.Year, 1, 01);//solicitado por jorg
            DateTime DateEnd = DateTime.Now;

            var GetRuteoReportData = _reportService.GetRuteoReport(CompanyId, DateStart, DateEnd).ToList();

            DataTable DT = new DataTable();

            DT.Columns.Add(Resource.Programming, typeof(DateTime));
            DT.Columns.Add(Resource.Truck, typeof(string));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add("TIF", typeof(string));
            DT.Columns.Add(Resource.Warehouse, typeof(string));
            DT.Columns.Add(Resource.Article, typeof(string));
            DT.Columns.Add(Resource.Description, typeof(string));
            DT.Columns.Add(Resource.TypeMovement, typeof(string));
            DT.Columns.Add(Resource.Lot, typeof(string));
            DT.Columns.Add(Resource.Sale, typeof(string));
            DT.Columns.Add(Resource.DateOf + " Pedido", typeof(string));
            DT.Columns.Add(Resource.Movement, typeof(decimal));
            DT.Columns.Add(Resource.Group, typeof(string));
            DT.Columns.Add(Resource.Customer, typeof(string));
            for (int i = 0; i < GetRuteoReportData.Count; i++)
            {
                var item = GetRuteoReportData[i];

                DT.Rows.Add(
                                   item.ProgramLoadDate,
                                   item.VehicleIdentification,
                                   item.Seller,
                                   item.Company,
                                   item.Warehouse,
                                   item.ArticleCode,
                                   item.ArticleName,
                                   item.PickingFolio,
                                   item.Lot,
                                   item.SaleFolio,
                                   item.CommitmentDate,
                                   item.Quantity,
                                   item.Group,
                                   item.CustomerName
                                   );
            }





            string FileName = "Current_Year";//string.Format("{0}_{1}_{2}", Resource.Invoices, filters.DateStart.ToString("yyyy_MM_dd"), filters.DateEnd.ToString("yyyy_MM_dd"));
            var FileBytes = _Utils._Utilities.DataTableToExcel(DT, FileName, true);

            if (FileBytes != null)
            {
                try
                {
                    File.WriteAllBytes(PathToSaveFile + @"\ReporteDeRuteo.xlsx", FileBytes);
                }
                catch (Exception e)
                {


                }

            }
        }

        public void GetImportReportDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            var GetRuteoReportData = _reportService.GetImport(CompanyId);

            DataTable DT = new DataTable();
            DT.Columns.Add("Pais | Estado | Ciudad", typeof(string));
            DT.Columns.Add("Grupo", typeof(string));
            DT.Columns.Add("Fecha de creación", typeof(string));
            DT.Columns.Add("Fecha de modificación", typeof(string));
            DT.Columns.Add("Tarifa por carga", typeof(string));

            foreach (var item in GetRuteoReportData)
                DT.Rows.Add(item.City, item.Group, item.Created_Date, item.Modified_Date, item.Payment);

            var FileBytes = _Utils._Utilities.DataTableToExcel(DT, "Importacion", true);
            if (FileBytes != null)
                File.WriteAllBytes(PathToSaveFile + @"\Importacion.xlsx", FileBytes);

            
        }

        public void GetFreightDataDump(string PathToSaveFile)
        {
            string Languaje = "en-us";
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(Languaje);
            var GetFreightReportData = _reportService.GetFreight();

            DataTable DT = new DataTable();
            DT.Columns.Add("Origen Pais | Estado | Ciudad", typeof(string));
            DT.Columns.Add("Destino Pais | Estado | Ciudad", typeof(string));
            DT.Columns.Add("Fecha de creación", typeof(string));
            DT.Columns.Add("Fecha de modificación", typeof(string));
            DT.Columns.Add("Tarifa por carga", typeof(string));
            DT.Columns.Add("Out bound", typeof(string));

            foreach (var item in GetFreightReportData)
                DT.Rows.Add(item.OCity, item.DCity, item.Created_Date, item.Modified_Date, item.Payment, item.Outbound?"Si":"No");

            var FileBytes = _Utils._Utilities.DataTableToExcel(DT, "Flete", true);
            if (FileBytes != null)
                File.WriteAllBytes(PathToSaveFile + @"\Flete.xlsx", FileBytes);


        }

    }
}
