using ExcelDataReader;
using FirebirdSql.Data.FirebirdClient;
using ITNS.ERP.Data;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Services.Stamped.Utilities;
using ITNS.ERP.Synchronizer.ViewModels;
using ITNS.ERP.Synchronizer.ViewModels.HubSpot;
using Microsoft.VisualBasic.FileIO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Transactions;
using System.Xml.Serialization;

namespace ITNS.ERP.Synchronizer
{
    public class Program
    {

        public static string FilesLocation;
        public static bool OnlyFIlesCreate_hubSPot;

        #region Main

        static void Main(string[] args)
        {
            Console.WriteLine("iniciando sincronizacion....");

            Configuration ConfigApp = ConfigurationManager.OpenExeConfiguration(Assembly.GetExecutingAssembly().Location);
            string FileLoc = ConfigApp.AppSettings.Settings["FilesLocation"].Value;
            FilesLocation = FileLoc;

            OnlyFIlesCreate_hubSPot = ConfigApp.AppSettings.Settings["HubSpotOnlyFilesGenerate"].Value == "True";
            string UrlHubSpot = ConfigApp.AppSettings.Settings["HubSpot_Url"].Value, ApiKeyHubSpot = ConfigApp.AppSettings.Settings["HubSpot_Key"].Value;


            GetTCBanxico();
            Console.WriteLine("Empezando Actualizacionde polizas");
            UpdateRecords();///SyncPOL 
            Console.WriteLine("Empezando historico de inventario ");
            AddWarehouseHistorical();
            Console.WriteLine("Empezando estatus del SAT ");
            CheckInvoiceSAT();

            Console.WriteLine("Empezando historico de CXC y CXP");
            AddCXC_CXPHistorical();
            Console.WriteLine("Empezando historico de PO");
            AddPoItemHistorical();
            POExternal();
            Console.WriteLine("Empezando creacion de polizas");
            PPortal_Create_police();
            ////Console.WriteLine("Empezando revision de contraseñas");
            ////Checks_update_password();// se migro a hangfire

        }

        #endregion

        #region Invoice

        public static void CheckInvoiceSAT()
        {
            try
            {
                using (ERPContext context = new ERPContext())
                {

                    var data = context.CFDI_Invoice.Where(a => a.InvoiceStatusId_FK == 8).Include(a => a.InvoiceRelationAP).ToList();



                    if (data == null || data.Count == 0)
                        return;

                    var DataPatxml = context.Parameter.Where(a => a.Category == "Invoice" && a.Name == "RouteInvoiceFiles").FirstOrDefault();
                    string PathXML = "";
                    if (DataPatxml == null)
                    {
                        AddLog2("No se encontro el parametro RouteInvoiceFiles en la DB");
                        return;
                    }

                    //string PathInvoices = Environment.CurrentDirectory.Split(new String[] { "bin" }, StringSplitOptions.None)[0]+""+DataPatxml.Value.Replace("~","");
                    string PathInvoices = AppDomain.CurrentDomain.BaseDirectory;
                    PathInvoices = PathInvoices.Replace("bin", "") + DataPatxml.Value.Replace("~", "");

                    if (!System.IO.Directory.Exists(PathInvoices))
                    {
                        AddLog2("No se econtro la ruta de los archivos: " + PathInvoices);
                        return;
                    }

                    Comprobante comprobante = new Comprobante();



                    ERP.Synchronizer.valida_cfdi_sat.ConsultaCFDIServiceClient validar;
                    foreach (var item in data)
                    {


                        PathXML = Path.Combine(PathInvoices, item.Cat_CompanyId_FK.ToString(), item.SAT_TypeDocument.Name, item.Folio.ToString(), string.Format("{0}_Timbrado.xml", item.Folio));


                        if (!System.IO.File.Exists(PathXML))
                        {
                            AddLog2(String.Format("el sig xml no se puede encuentra en el sistema {0}", PathXML));
                            continue;
                        }



                        //comprobante = XMlToClassSATV3_3(PathXML);

                        string CReceptorRFC = "", CSello = "";
                        decimal CTotal = 0;

                        XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(item.CurrentCfdiVersion, PathXML, false);

                        switch (item.CurrentCfdiVersion)
                        {
                            case Model.System.enums.CfdiVersion.cfdi_33:
                                var DataCfdi33 = _XMlToClassCFDI.GetDataCfdi_33();

                                CReceptorRFC = DataCfdi33.Receptor.Rfc;
                                CSello = DataCfdi33.Sello;
                                CTotal = DataCfdi33.Total;

                                break;
                            case Model.System.enums.CfdiVersion.cfdi_40:
                                var DataCfdi40 = _XMlToClassCFDI.GetDataCfdi_40();

                                CReceptorRFC = DataCfdi40.Receptor.Rfc;
                                CSello = DataCfdi40.Sello;
                                CTotal = DataCfdi40.Total;
                                break;
                        }

                        validar = new valida_cfdi_sat.ConsultaCFDIServiceClient();



                        string expresionImpresa = "";
                        expresionImpresa += "re=";
                        expresionImpresa += item.Company.RFC;
                        expresionImpresa += "&rr=";
                        expresionImpresa += CReceptorRFC;//comprobante.Receptor.Rfc;
                        expresionImpresa += "&tt=";
                        expresionImpresa += CTotal;//comprobante.Total;
                        expresionImpresa += "&id=";
                        expresionImpresa += item.UUID;
                        expresionImpresa += "&fe=";
                        expresionImpresa += CSello.Substring(CSello.Length - 8);
                        //comprobante.Sello.Substring(comprobante.Sello.Length-8);

                        valida_cfdi_sat.Acuse acuse = validar.Consulta(expresionImpresa);

                        Console.WriteLine("Procesando factura: " + item.Folio);
                        Console.WriteLine("Estado de la factura: " + acuse.Estado);
                        Console.WriteLine("Estatus de la cancelacion: " + acuse.EstatusCancelacion);

                        switch (acuse.EstatusCancelacion)
                        {
                            case "En proceso":
                                break;
                            case "Plazo vencido":
                            case "Solicitud rechazada":
                            case "Cancelado sin aceptación":
                            case "Cancelado con aceptación":
                                item.Modified_Date = DateTime.Now;
                                item.Modified_User = 1;

                                if (acuse.Estado == "Vigente")
                                {
                                    switch (item.Cat_TypeInvoiceId_FK)
                                    {
                                        case 1:///Cancelacion de factura
                                            if (item.ImmediateTaxCancellation)
                                                item.InvoiceStatusId_FK = 15;///no aceptaron la cancelacion pero el producto ya se regreso al alamcen
                                            else
                                                item.InvoiceStatusId_FK = 1;

                                            break;
                                        case 2://NOta de Credito Financiera
                                        case 3: //Cancelacion NC devolucion
                                        case 4://Cancelacion de Factura de Anticipo
                                        case 5://cancelacion de Factura Servicio
                                        case 6: ///cancelacion de Pagos
                                            item.InvoiceStatusId_FK = 1;
                                            item.StatusCancelPolicy = null;
                                            break;


                                    }

                                    context.SaveChanges();
                                }
                                else
                                {
                                    //=====================================================================================================================================================
                                    //                                            CFDI Cancelado
                                    //=====================================================================================================================================================
                                    try
                                    {
                                        item.InvoiceStatusId_FK = 9;

                                        using (TransactionScope scope = new TransactionScope())
                                        {
                                            switch (item.Cat_TypeInvoiceId_FK)
                                            {
                                                case 1:///Cancelacion de factura

                                                    if (item.ImmediateTaxCancellation == false)///ImmediateTaxCancellation si es true significa que el producto ya se ha regresado al inventario
                                                    {
                                                        if (item.SA_POSInvoice != null && item.SA_POSInvoice.Count > 0)
                                                        {
                                                            var PosInvoicedId = item.SA_POSInvoice.Select(a => a.SA_POSId_FK).ToList();

                                                            string QueryUpdateSql = string.Format("UPDATE Tb_SA_POS SET Invoiced=0, Modified_Date=(SELECT GETDATE()), Modified_User=1 WHERE Id IN ({0})", string.Join(", ", PosInvoicedId));
                                                            context.Database.ExecuteSqlCommand(QueryUpdateSql);

                                                            foreach (var saPoItemInv in item.SA_POSInvoice)
                                                                context.SA_POSInvoice.Remove(saPoItemInv);

                                                            if (item.SA_POSPayJoyBalance != null && item.SA_POSPayJoyBalance.Count > 0)
                                                            {
                                                                foreach (var POSPayJoyBalance in item.SA_POSPayJoyBalance)
                                                                {
                                                                    POSPayJoyBalance.Modified_Date = DateTime.Now;
                                                                    POSPayJoyBalance.Modified_User = 1;
                                                                    POSPayJoyBalance.CFDI_InvoiceId_FK = null;
                                                                }

                                                                var FirtsPJBalance = item.SA_POSPayJoyBalance.First();

                                                                if (FirtsPJBalance != null)
                                                                {
                                                                    if (FirtsPJBalance.CFDI_InvoiceId_FK == null && FirtsPJBalance.CFDI_InvoicePACComissionId_FK == null && FirtsPJBalance.CFDI_InvoicePOCommisionId_FK == null)
                                                                        FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Conciliado;
                                                                    else
                                                                        FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.FacturadoParcial;

                                                                    FirtsPJBalance.Modified_Date = DateTime.Now;
                                                                    FirtsPJBalance.Modified_User = 1;

                                                                }
                                                            }

                                                        }
                                                        else
                                                        {

                                                            foreach (var item1 in item.CFDI_InvoiceItem)
                                                            {




                                                                if (item1.PickingListItem.Kit)
                                                                {
                                                                    context.Entry(item1.PickingListItem.SaleItem).CurrentValues.SetValues(item1.PickingListItem.SaleItem.QuantityPickingList = 0);
                                                                }
                                                                else
                                                                {
                                                                    context.Entry(item1.PickingListItem.SaleItem).CurrentValues.SetValues(item1.PickingListItem.SaleItem.QuantityPickingList -= item1.PickingListItem.AssortedQuantity.Value);
                                                                }
                                                                context.Entry(item1.PickingListItem.SaleItem.Sale).CurrentValues.SetValues(item1.PickingListItem.SaleItem.Sale.SA_StatusId_FK = 4);

                                                                #region Inventario
                                                                if (item1.PickingListItem.Kit)
                                                                {
                                                                    foreach (var itemList in item1.PickingListItem.PickingList.PickingListItem)
                                                                    {
                                                                        foreach (var itemLot in itemList.PickingListItemLot)
                                                                        {
                                                                            #region Inventario Fisico
                                                                            var LotFisico = context.Warehouse_LotItem.Where(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                                                            if (LotFisico != null)
                                                                            {
                                                                                LotFisico.CurrentQuantity += itemLot.Quantity;
                                                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                                                                LotFisico.Finished = false;
                                                                                context.Entry(LotFisico).CurrentValues.SetValues(LotFisico);
                                                                            }
                                                                            #region Historico de movimientos
                                                                            decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                                            Warehouse_Historical _Historical = new Warehouse_Historical
                                                                            {
                                                                                WHS_WarehouseLotItemId_FK = LotFisico.Id,
                                                                                Sys_HistoricalTypeMovementId_FK = 13,
                                                                                OperationId = item.Id,
                                                                                Folio = item.Folio,
                                                                                Initial = (LotFisico.CurrentQuantity - itemLot.Quantity),
                                                                                GeneralInitial = (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity),
                                                                                CurrentAverageCost = AverageCost,
                                                                                NewAverageCost = AverageCost,
                                                                                Movement = itemLot.Quantity,
                                                                                Balance = (LotFisico.CurrentQuantity - itemLot.Quantity) + itemLot.Quantity,
                                                                                Ubication = LotFisico.Warehouse_Ubication == null ? "" : (LotFisico.Warehouse_Ubication.Ubication_X + LotFisico.Warehouse_Ubication.Ubication_Y + LotFisico.Warehouse_Ubication.Ubication_Z),
                                                                                GeneralBalance = (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity) + itemLot.Quantity,
                                                                                Created_Date = DateTime.Now,
                                                                                Created_User = item.Modified_User == null ? 1 : item.Modified_User.Value
                                                                            };
                                                                            context.Warehouse_Historical.Add(_Historical);
                                                                            #endregion
                                                                            #endregion
                                                                        }
                                                                    }
                                                                }
                                                                else
                                                               if (item1.PickingListItem.PickingListItemLot != null)
                                                                {
                                                                    foreach (var itemLot in item1.PickingListItem.PickingListItemLot)
                                                                    {

                                                                        #region Inventario Fisico
                                                                        var LotFisico = context.Warehouse_LotItem.Where(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                                                        var LotFisicoOriginal = LotFisico;
                                                                        if (LotFisico != null)
                                                                        {
                                                                            LotFisico.CurrentQuantity += itemLot.Quantity;
                                                                            LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                                                            LotFisico.Finished = false;

                                                                            context.Entry(LotFisicoOriginal).CurrentValues.SetValues(LotFisico);

                                                                        }

                                                                        #region Historico de movimientos
                                                                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                                        Warehouse_Historical _Historical = new Warehouse_Historical
                                                                        {
                                                                            WHS_WarehouseLotItemId_FK = LotFisico.Id,
                                                                            Sys_HistoricalTypeMovementId_FK = 13,
                                                                            OperationId = item.Id,
                                                                            Folio = item.Folio,
                                                                            Initial = (LotFisico.CurrentQuantity - itemLot.Quantity),
                                                                            GeneralInitial = (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity),
                                                                            CurrentAverageCost = AverageCost,
                                                                            NewAverageCost = AverageCost,
                                                                            Movement = itemLot.Quantity,
                                                                            Ubication = LotFisico.Warehouse_Ubication == null ? "" : (LotFisico.Warehouse_Ubication.Ubication_X + LotFisico.Warehouse_Ubication.Ubication_Y + LotFisico.Warehouse_Ubication.Ubication_Z),
                                                                            Balance = (LotFisico.CurrentQuantity - itemLot.Quantity) + itemLot.Quantity,
                                                                            GeneralBalance = (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity) + itemLot.Quantity,
                                                                            Created_Date = DateTime.Now,
                                                                            Created_User = item.Modified_User == null ? 1 : item.Modified_User.Value
                                                                        };
                                                                        context.Warehouse_Historical.Add(_Historical);
                                                                        #endregion
                                                                        #endregion
                                                                    }
                                                                }
                                                                #endregion

                                                                #region Limite de credito

                                                                #endregion
                                                            }
                                                        }

                                                    }

                                                    break;
                                                case 2://NOta de Credito Financiera

                                                    CFDI_Invoice FacturaAP = new CFDI_Invoice();
                                                    int? InvoiceId_AP_Fi = item.InvoiceRelationNC.FirstOrDefault().InvoiceId_AP;

                                                    if (InvoiceId_AP_Fi != null)
                                                        FacturaAP = context.CFDI_Invoice.Where(a => a.Id == InvoiceId_AP_Fi).FirstOrDefault(); //item.InvoiceRelationNC.FirstOrDefault().Invoice_AP;

                                                    if (FacturaAP != null && FacturaAP.Id > 0)
                                                    {
                                                        FacturaAP.ToPay += item.Total;

                                                        if (FacturaAP.ToPay > FacturaAP.Total)
                                                            FacturaAP.ToPay = FacturaAP.Total;

                                                            if (FacturaAP.BankTransaction.Any())
                                                            FacturaAP.InvoiceStatusId_FK = 6; ///se Pasa a Pago parcial
                                                        else
                                                            FacturaAP.InvoiceStatusId_FK = 1;   ///se Pasa a Inicial
                                                    }



                                                    break;
                                                case 3: //Cancelacion NC devolucion
                                                    CFDI_Invoice NCD_FacturaAP = new CFDI_Invoice();

                                                    if (item.InvoiceRelationNC.Count() > 0)
                                                    {

                                                        int? InvoiceId_AP = item.InvoiceRelationNC.FirstOrDefault().InvoiceId_AP;
                                                        NCD_FacturaAP = context.CFDI_Invoice.Where(a => a.Id == InvoiceId_AP).FirstOrDefault();

                                                        //NCD_FacturaAP = item.InvoiceRelationNC.FirstOrDefault().Invoice_AP;

                                                        NCD_FacturaAP.ToPay += item.Total;

                                                        if (NCD_FacturaAP.ToPay > NCD_FacturaAP.Total)
                                                            NCD_FacturaAP.ToPay = NCD_FacturaAP.Total;

                                                        foreach (var itemCFDI in item.CFDI_InvoiceItem)
                                                        {

                                                            var Article = NCD_FacturaAP.CFDI_InvoiceItem.Where(a => a.Cat_ArticleId_FK == itemCFDI.Cat_ArticleId_FK).FirstOrDefault();

                                                            if (Article.PickingListItem != null)
                                                            {
                                                                if (Article.PickingListItem.PickingListItemLot != null)
                                                                {
                                                                    decimal Amount = itemCFDI.Quantity;

                                                                    foreach (var itemLot in Article.PickingListItem.PickingListItemLot)
                                                                    {
                                                                        #region Inventario

                                                                        if (Amount <= 0)
                                                                            break;

                                                                        var LotFisico = context.Warehouse_LotItem.Where(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK && !a.Finished).FirstOrDefault();

                                                                        if (LotFisico != null)
                                                                        {
                                                                            if (Amount <= itemLot.Quantity)
                                                                            {
                                                                                Warehouse_Historical _Historical = new Warehouse_Historical();
                                                                                decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                                                                                LotFisico.CurrentQuantity -= Amount;
                                                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity -= Amount;

                                                                                #region Historico de movimientos

                                                                                //_Historical.AddWarehouseHistorical(LotFisico, 14, CreditNote.Id, (LotFisico.CurrentQuantity + Amount), Amount, false, CurrentUserId, CreditNote.Folio, LotFisico.WarehouseLot.WarehouseItem.Quantity + Amount, AverageCost, AverageCost);
                                                                                //_Warehouse_HistoricalRepository.Add(_Historical);
                                                                                Warehouse_Historical wh = new Warehouse_Historical
                                                                                {
                                                                                    WHS_WarehouseLotItemId_FK = LotFisico.Id,
                                                                                    Sys_HistoricalTypeMovementId_FK = 14,
                                                                                    OperationId = item.Id,
                                                                                    Folio = item.Folio,
                                                                                    Initial = LotFisico.CurrentQuantity + Amount,
                                                                                    GeneralInitial = LotFisico.Warehouse_Lot.WarehouseItem.Quantity + Amount,
                                                                                    CurrentAverageCost = AverageCost,
                                                                                    NewAverageCost = AverageCost,
                                                                                    Movement = -Amount,
                                                                                    Ubication = LotFisico.Warehouse_Ubication == null ? "" : (LotFisico.Warehouse_Ubication.Ubication_X + LotFisico.Warehouse_Ubication.Ubication_Y + LotFisico.Warehouse_Ubication.Ubication_Z),
                                                                                    Created_Date = DateTime.Now,
                                                                                    Created_User = 1,
                                                                                };

                                                                                wh.Balance = wh.Initial - Amount;



                                                                                wh.GeneralBalance = (wh.GeneralInitial - (wh.Movement < 0 ? wh.Movement * -1 : wh.Movement));
                                                                                context.Warehouse_Historical.Add(wh);

                                                                                #endregion
                                                                                Article.QuantityReturn -= Amount;

                                                                                //itemCFDI.QuantityReturn -= Amount;
                                                                                Amount -= Amount;
                                                                            }
                                                                            else
                                                                            {
                                                                                Warehouse_Historical _Historical = new Warehouse_Historical();
                                                                                decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                                                LotFisico.CurrentQuantity -= itemLot.Quantity;
                                                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity -= itemLot.Quantity;

                                                                                #region Historico de movimientos



                                                                                Warehouse_Historical wh = new Warehouse_Historical
                                                                                {
                                                                                    WHS_WarehouseLotItemId_FK = LotFisico.Id,
                                                                                    Sys_HistoricalTypeMovementId_FK = 14,
                                                                                    OperationId = item.Id,
                                                                                    Folio = item.Folio,
                                                                                    Initial = LotFisico.CurrentQuantity + Amount,
                                                                                    GeneralInitial = LotFisico.Warehouse_Lot.WarehouseItem.Quantity + Amount,
                                                                                    CurrentAverageCost = AverageCost,
                                                                                    NewAverageCost = AverageCost,
                                                                                    Movement = -Amount,
                                                                                    Ubication = LotFisico.Warehouse_Ubication == null ? "" : (LotFisico.Warehouse_Ubication.Ubication_X + LotFisico.Warehouse_Ubication.Ubication_Y + LotFisico.Warehouse_Ubication.Ubication_Z),
                                                                                    //  Balance = (LotFisico.CurrentQuantity + Amount),
                                                                                    Created_Date = DateTime.Now,
                                                                                    Created_User = 1,
                                                                                };
                                                                                wh.Balance = wh.Initial - Amount;

                                                                                wh.GeneralBalance = (wh.GeneralInitial - (wh.Movement < 0 ? wh.Movement * -1 : wh.Movement));
                                                                                //wh.GeneralBalance = (wh.GeneralInitial - wh.Movement);

                                                                                context.Warehouse_Historical.Add(wh);

                                                                                #endregion

                                                                                Article.QuantityReturn -= itemLot.Quantity;


                                                                                Amount -= itemLot.Quantity;
                                                                            }

                                                                            if (LotFisico.CurrentQuantity <= 0)
                                                                            {
                                                                                LotFisico.Finished = true;
                                                                                if (LotFisico.Warehouse_Ubication != null)
                                                                                    LotFisico.Warehouse_Ubication.In_use = false;
                                                                            }




                                                                        }
                                                                        #endregion

                                                                        context.SaveChanges();
                                                                    }
                                                                }
                                                            }
                                                        }

                                                        if (NCD_FacturaAP.BankTransaction.Any())
                                                            NCD_FacturaAP.InvoiceStatusId_FK = 6;// se pasa a pago parcial
                                                        else
                                                            NCD_FacturaAP.InvoiceStatusId_FK = 1;// se pasa a incial


                                                    }
                                                    break;
                                                case 4://Cancelacion de Factura de Anticipo
                                                case 5://cancelacion de Factura Servicio
                                                case 7://FActura de Traslado
                                                       //para  la Factura manual, solo se le cambia el status a cancelado 


                                                    //facturas de comision payjoy, se libera y cambia de status de la concliacion
                                                    if (item.SA_POSPJB_PACommission != null && item.SA_POSPJB_PACommission.Count() > 0)
                                                    {



                                                        var FirtsPJBalance = item.SA_POSPJB_PACommission.First();

                                                        if (FirtsPJBalance != null)
                                                        {
                                                            FirtsPJBalance.CFDI_InvoicePACComissionId_FK = null;


                                                            if (FirtsPJBalance.CFDI_InvoiceId_FK == null && FirtsPJBalance.CFDI_InvoicePACComissionId_FK == null && FirtsPJBalance.CFDI_InvoicePOCommisionId_FK == null)
                                                                FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Conciliado;
                                                            else
                                                                FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.FacturadoParcial;


                                                            List<int> ItemsToUpdateStatus = FirtsPJBalance.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "paymentCommission" || a.TransactionType == "paymentCommissionRefund"))
                                                                                                                                  .Select(a => a.Id)
                                                                                                                                  .ToList();

                                                            string QueryUpdateSql = string.Format("UPDATE Tb_SA_POSPayJoyBalanceItems SET Status=2, Modified_Date=(SELECT GETDATE()), Modified_User=1 WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));

                                                            int ItemsToUpdated = context.Database.ExecuteSqlCommand(QueryUpdateSql);

                                                            FirtsPJBalance.Modified_Date = DateTime.Now;
                                                            FirtsPJBalance.Modified_User = 1;

                                                        }

                                                    }

                                                    if (item.SA_POSPJB_POCommission != null && item.SA_POSPJB_POCommission.Count > 0)
                                                    {
                                                        var FirtsPJBalance = item.SA_POSPJB_POCommission.First();

                                                        if (FirtsPJBalance != null)
                                                        {
                                                            FirtsPJBalance.CFDI_InvoicePOCommisionId_FK = null;


                                                            if (FirtsPJBalance.CFDI_InvoiceId_FK == null && FirtsPJBalance.CFDI_InvoicePACComissionId_FK == null && FirtsPJBalance.CFDI_InvoicePOCommisionId_FK == null)
                                                                FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Conciliado;
                                                            else
                                                                FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.FacturadoParcial;

                                                            FirtsPJBalance.Modified_Date = DateTime.Now;
                                                            FirtsPJBalance.Modified_User = 1;



                                                            List<int> ItemsToUpdateStatus = FirtsPJBalance.SA_POSPayJoyBalanceItems.Where(a => (a.TransactionType == "purchaseCommission" || a.TransactionType == "purchaseCommissionRefund"))
                                                                                                                                   .Select(a => a.Id)
                                                                                                                                   .ToList();

                                                            string QueryUpdateSql = string.Format("UPDATE Tb_SA_POSPayJoyBalanceItems SET Status=2, Modified_Date=(SELECT GETDATE()), Modified_User=1 WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));
                                                            context.Database.ExecuteSqlCommandAsync(QueryUpdateSql);


                                                        }
                                                    }

                                                    break;
                                                case 6: ///cancelacion de Pagos
                                                    if (item.BankTransaction.Count() > 0)
                                                    {
                                                        int IdBanck = item.BankTransaction.FirstOrDefault().Id;
                                                        BankTransaction BT = context.BankTransaction.Where(a => a.Id == IdBanck).FirstOrDefault();

                                                        BT.CFDI_Invoice.Total = BT.Deposit;
                                                        BT.CFDI_Invoice.ExchangeRate = BT.CFDI_Invoice.Currency.ExchangeRate == 1 ? 1 : BT.ExchangeRate.Value;

                                                        foreach (var Inv in BT.TransactionInvoice)
                                                        {
                                                            Inv.Invoice.ToPay = Inv.Invoice.ToPay + Inv.Amount;

                                                            if (Inv.Invoice.ToPay < 0)
                                                            {
                                                                var total = Inv.Invoice.ToPay;
                                                                Inv.Invoice.ToPay = total * -1;
                                                            }
                                                            if (Inv.Invoice.ToPay > Inv.Invoice.Total)
                                                                Inv.Invoice.ToPay = Inv.Invoice.Total;

                                                            if (Inv.Invoice.ToPay >= Inv.Invoice.Total)
                                                                Inv.Invoice.InvoiceStatusId_FK = 1;
                                                            else
                                                                Inv.Invoice.InvoiceStatusId_FK = 6;
                                                        }

                                                        BT.Bank.Balance -= BT.Deposit;
                                                        var RCFDI_TransactionInvoice = context.CFDI_TransactionInvoice.Where(a => a.Bk_BankTransactionId_FK == BT.Id);

                                                        foreach (var itemT in RCFDI_TransactionInvoice)
                                                            context.CFDI_TransactionInvoice.Remove(itemT);

                                                        context.BankTransaction.Remove(BT);

                                                    }
                                                    break;


                                            }

                                            context.SaveChanges();
                                            scope.Complete();
                                        }
                                    }
                                    catch (Exception ex)
                                    {

                                        item.InvoiceStatusId_FK = 10;
                                        AddLog2(ex.Message);
                                    }

                                    context.SaveChanges();
                                }
                                break;

                            case "":


                                if (acuse.Estado == "Vigente")
                                {
                                    item.Modified_Date = DateTime.Now;
                                    item.Modified_User = 1;

                                    switch (item.Cat_TypeInvoiceId_FK)
                                    {
                                        case 1:///Cancelacion de factura
                                            if (item.ImmediateTaxCancellation)
                                                item.InvoiceStatusId_FK = 15;///no aceptaron la cancelacion pero el producto ya se regreso al alamcen
                                            else
                                                item.InvoiceStatusId_FK = 1;

                                            break;
                                        case 2://NOta de Credito Financiera
                                        case 3: //Cancelacion NC devolucion
                                        case 4://Cancelacion de Factura de Anticipo
                                        case 5://cancelacion de Factura Servicio
                                        case 6: ///cancelacion de Pagos
                                            item.InvoiceStatusId_FK = 1;
                                            item.StatusCancelPolicy = null;
                                            break;


                                    }

                                    context.SaveChanges();
                                }
                                break;
                            default:

                                break;

                        }


                    }

                }

            }
            catch (Exception e)
            {
                AddLog2(e.Message + " " + e.InnerException + " " + e.StackTrace);
            }
        }
        #endregion

        #region SyncPOL

        public static void UpdateGasto()
        {

            Log("Recuperación de facturas pendientes por gasto", true);


            try
            {

                using (ERPContext context = new ERPContext())
                {
                    List<Model.PPInvoice> Invoices = context.PPInvoice.Where(w => w.Complement && w.CreditNote == false && w.PPInvoiceOC.Any(a => a.Expense_Amount == 0)).ToList();

                    Log("Recuperación de facturas pendientes por gasto TOTAL:" + Invoices.Count());
                    foreach (var dr in Invoices)
                    {
                        var Invoice = context.PPInvoice.Where(s => s.Id == dr.Id).Include(i => i.PPInvoiceOC.Select(s2 => s2.PurchaseOrder.PurchaseOrderItem.Select(s3 => s3.UnitOfMeasureConversion)))
                            .Include(i => i.PPTaxs).FirstOrDefault();
                        var Amount = ((Invoice.Amount - Invoice.PPTaxs.Where(s => s.IVA).Sum(s => s.Total) + Invoice.PPTaxs.Where(s => s.Retention).Sum(s => s.Total)) * Invoice.Rate);
                        var KG = Invoice.PPInvoiceOC.Sum(s => s.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent));
                        var Amount_KG = Amount / KG;
                        foreach (var po in Invoice.PPInvoiceOC)
                        {
                            po.Amount = Amount;
                            var KGPO = po.PurchaseOrder.PurchaseOrderItem.Sum(s2 => s2.Quantity / s2.UnitOfMeasureConversion.Equivalent);
                            if (Invoice.Complement)
                                po.Expense_Amount = Amount_KG;
                            Log("Se Afecto la factura " + dr.InvoiceFolio + " por un monto de " + Amount_KG + "...");
                        }
                    }
                    context.SaveChanges();
                }


            }
            catch (Exception ex) { Log("Error - " + ex.Message); }

            Log("Recuperación de status de pólizas. Proceso terminado.");

        }
        public static void UpdateRecords()
        {

            Log("Recuperación de status de pólizas. Iniciando proceso...", true);
            bool fb = true;
            try
            {
                DataSet ds = GetSyncPOLResultsFB();
                if (ds == null)
                {
                    Log("Recuperación de status de pólizas. DataSet SyncPOL nulo.");
                    fb = false;
                }
                else
                {
                    if (ds.Tables.Count == 0)
                    {
                        Log("Recuperación de status de pólizas. DataSet SyncPOL sin registros.");
                        fb = false;
                    }

                    DataTable dt = ds.Tables[0];
                    if (dt == null)
                    {
                        Log("Recuperación de status de pólizas. DataTable SyncPOL nulo.");
                        fb = false;
                    }

                    if (dt.Rows.Count == 0)
                    {
                        Log("Recuperación de status de pólizas. DataTable SyncPOL sin registros.");
                        fb = false;
                    }

                    if (fb)
                    {
                        using (ERPContext context = new ERPContext())
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                int Cat_CompanyId_FK = Convert.ToInt32(dr["idempresa"].ToString());
                                int SyncPOLId = Convert.ToInt32(dr["id"].ToString());
                                int Status = Convert.ToInt32(dr["valor"].ToString());
                                string resultado = dr["resultado"].ToString();
                                DateTime fecha = Convert.ToDateTime(dr["fecha"]);
                                SyncPOL record = context.SyncPOL.FirstOrDefault(a => a.Id == SyncPOLId && ((a.Cat_CompanyId_FK == Cat_CompanyId_FK && (a.Company.Compaqi_Key == "" || a.Company.Compaqi_Key == null)) || (a.Company.Compaqi_Key == Cat_CompanyId_FK + "")));
                                if (record != null)
                                {
                                    record.Status = Status;
                                    record.SyncPOLResult = resultado;
                                    record.Sys_SyncPOLStatusId_FK = Status;
                                    record.Modified_Date = fecha;
                                    record.Modified_User = 1;
                                    Log("Recuperación de status de pólizas. Actualizando póliza Id interno " + SyncPOLId.ToString().Trim() + "...");
                                }
                            }
                            context.SaveChanges();
                        }
                    }
                }

            }
            catch (Exception ex) { Log("Error - " + ex.Message); }

            Log("Recuperación de status de pólizas. Proceso terminado.");

        }

        public static DataSet GetSyncPOLResults()
        {
            DataSet ds = new DataSet();
            //string lastDate = lastRecordDate();
            string dbPath = SyncPOLDb();
            string ids = idList();

            //iddocumento = Folio de la poliza.
            //estado = Estatus de la poliza 1 (Si paso ), 2(Eliminada), 3(Error).
            //mensaje = mensaje de error. 
            //fecha = Fecha de la poliza.  

            string sql = @"SELECT idempresa, iddocumento as id, estado as valor, mensaje as resultado, fecha FROM procesados WHERE iddocumento IN (" + ids + ")";
            string sqliteConnection = @"Data Source=" + dbPath;
            try
            {
                using (SQLiteConnection connect = new SQLiteConnection(sqliteConnection))
                {
                    connect.Open();
                    using (SQLiteCommand fmd = connect.CreateCommand())
                    {
                        fmd.CommandText = sql;
                        fmd.CommandType = CommandType.Text;

                        SQLiteDataAdapter da = new SQLiteDataAdapter(fmd);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex) { Log(ex.Message); return null; }

            return ds;
        }

        private static string SyncPOLDb()
        {
            string syncPOLDbPath = "";
            try
            {
                using (ERPContext context = new ERPContext())
                {
                    var record = context.Parameter.FirstOrDefault(a => a.Category == "SyncPOL" && a.Name == "Db");
                    if (record != null)
                        syncPOLDbPath = record.Value.ToString().Trim();
                }

            }
            catch (Exception ex) { Log("Error - " + ex.Message); }

            return syncPOLDbPath;
        }


        public static DataSet GetSyncPOLResultsFB()
        {
            DataSet ds = new DataSet();
            string dbPath = SyncPOLDb();
            string ids = idList();
            string cadena = @"User = sysdba; Password = excelencia; Database = " + dbPath + "; Datasource = localhost; Port = 3050; Dialect = 3";
            string sql = @"SELECT idempresa, iddocumento as id, estado as valor, mensaje as resultado, fecha FROM procesados WHERE iddocumento IN (" + ids + ")";

            try
            {
                using (FbConnection connect = new FbConnection(cadena))
                {
                    connect.Open();
                    using (FbCommand fmd = connect.CreateCommand())
                    {
                        fmd.CommandText = sql;
                        fmd.CommandType = CommandType.Text;

                        FbDataAdapter da = new FbDataAdapter(fmd);
                        da.Fill(ds);
                    }
                }
            }
            catch (Exception ex) { Log(ex.Message); return null; }

            return ds;
        }

        #endregion

        #region WareHouse

        public static bool AddWarehouseHistorical()
        {
            Notification _Notification = new Notification();
            try
            {
                ICollection<WarehouseItem_Historical> NewHistoricals = new List<WarehouseItem_Historical>();

                bool ToRegister = false;
                bool Notification = false;
                using (var _context = new ERPContext())
                {
                    var companies = _context.Company.Where(a => a.Active);
                    foreach (var CompanyItem in companies)
                    {
                        if (_context.WarehouseItem_Historical.Any(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id))
                        {
                            int Year = _context.WarehouseItem_Historical.Where(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Year).Max();
                            int Month = _context.WarehouseItem_Historical.Where(a => a.Year == Year && a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Month).Max();
                            int Day = _context.WarehouseItem_Historical.Where(a => a.Year == Year && a.Month == Month && a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Day).Max();

                            string LastBackup = new DateTime(Year, Month, Day).ToString("yyyy-MM-dd");
                            string Current = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                            Log(Current);

                            if (LastBackup != Current)
                                ToRegister = true;
                        }
                        else
                            ToRegister = true;

                        if (ToRegister)
                        {
                            var Yesterday = DateTime.Now.AddDays(-1);
                            int Year = Yesterday.Year;
                            int Month = Yesterday.Month;
                            int Day = Yesterday.Day;
                            #region Quantity > 0

                            var WarehouseItems = _context.WarehouseItem
                                .Where(a => a.Quantity > 0 && a.Warehouse.Cat_CompanyId_FK == CompanyItem.Id)
                                .Include(a => a.Article)
                                .Include(a => a.Warehouse_Lot.Select(b => b.Warehouse_LotItem.Select(c => c.Warehouse_Reserved)));

                            var Reserveds = _context.Warehouse_Reserved
                                .Where(a =>
                                    a.Quantity > 0
                                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity == 0
                                    && a.Warehouse_LotItem.Warehouse_Lot.UnitCost != 0
                                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id
                                )
                                .Include(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article)
                                .GroupBy(a => new
                                {
                                    a.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK
                                    ,
                                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost
                                });

                            if (WarehouseItems.Count() == 0 && Reserveds.Count() == 0)
                                ToRegister = false;
                            if (WarehouseItems.Count() != 0 || Reserveds.Count() != 0)
                                Notification = true;

                            if (CompanyItem.CompanySystemAlteration.HistoricGeneral == true) //HISTORICO GENERAL 
                            {
                                foreach (var item in WarehouseItems)
                                {
                                    var Historical_gral = new WarehouseItem_Historical
                                    {
                                        Year = Year,
                                        Month = Month,
                                        Day = Day,
                                        WHS_WarehouseItemId_FK = item.Id,
                                        Quantity = item.Quantity,
                                        Reserved = 0,
                                        Created_User = 1,
                                        Created_Date = DateTime.Now,
                                        AverageCost = _context.Article.Where(a => a.Id == item.Cat_ArticleId_FK && a.Cat_CompanyId_FK == CompanyItem.Id).FirstOrDefault().AverageCost,
                                        HistoricGeneral = true
                                    };

                                    Historical_gral.Reserved = _context.Warehouse_Reserved
                                            .Where(a =>
                                                a.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK == item.Id &&
                                                a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id
                                            )
                                            .Select(a => a.Quantity)
                                            .DefaultIfEmpty(0)
                                            .Sum();

                                    Historical_gral.Total = Historical_gral.Quantity + Historical_gral.Reserved;

                                    _context.WarehouseItem_Historical.Add(Historical_gral);

                                }


                                foreach (var reserv in Reserveds)
                                {
                                    var Historical_reserved_gral = new WarehouseItem_Historical
                                    {
                                        Year = Year,
                                        Month = Month,
                                        Day = Day,
                                        WHS_WarehouseItemId_FK = reserv.Key.WHS_WarehouseItemId_FK,
                                        Quantity = 0,
                                        Reserved = reserv.Sum(a => a.Quantity),
                                        AverageCost = reserv.Key.AverageCost,
                                        Created_User = 1,
                                        Created_Date = DateTime.Now,
                                        HistoricGeneral = true
                                    };

                                    Historical_reserved_gral.Total = Historical_reserved_gral.Quantity + Historical_reserved_gral.Reserved;
                                    //NewHistoricals.Add(Historical);
                                    _context.WarehouseItem_Historical.Add(Historical_reserved_gral);
                                }
                            }
                            else
                            {
                                //HISTORICO DETALLE
                                foreach (var item in WarehouseItems)
                                {
                                    foreach (var Lot_Item in item.Warehouse_Lot)
                                    {
                                        foreach (var LotItem_item in Lot_Item.Warehouse_LotItem.Where(a => (!a.Finished && a.CurrentQuantity > 0 || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0))))
                                        {
                                            var LotParent = GetLotItemParent(LotItem_item);

                                            if (LotParent.ReceptionItem.Count() != 0)
                                            {
                                                int POId = LotParent.ReceptionItem.FirstOrDefault().Reception.PO_PurchaseOrderId_FK;

                                                var Historical_detail = new WarehouseItem_Historical
                                                {
                                                    Year = Year,
                                                    Month = Month,
                                                    Day = Day,
                                                    WHS_WarehouseItemId_FK = item.Id,
                                                    Quantity = LotItem_item.CurrentQuantity,
                                                    Reserved = 0,
                                                    Created_User = 1,
                                                    Created_Date = DateTime.Now,
                                                    ID_Lot = LotParent.Folio,//Datos agregados para detalle
                                                    Lot = LotParent.Warehouse_Lot.Lot,
                                                    PurchaseOrderId_FK = POId,
                                                    SpecificCost = LotItem_item.Warehouse_Lot.UnitCost,
                                                    Subtotal = Lot_Item.UnitCost * LotItem_item.CurrentQuantity,
                                                    AverageCost = _context.Article.Where(a => a.Id == item.Cat_ArticleId_FK).FirstOrDefault().AverageCost,
                                                    HistoricGeneral = false
                                                };

                                                Historical_detail.Reserved = _context.Warehouse_Reserved
                                                        .Where(a =>
                                                            a.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK == item.Id
                                                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id
                                                            && a.WHS_WarehouseLotItemId_FK == LotItem_item.Id
                                                            && a.Quantity > 0
                                                        )
                                                        .Select(a => a.Quantity)
                                                        .DefaultIfEmpty(0)
                                                        .Sum();

                                                Historical_detail.Total = Historical_detail.Quantity + Historical_detail.Reserved;
                                                //NewHistoricals.Add(Historical);
                                                _context.WarehouseItem_Historical.Add(Historical_detail);
                                            }
                                            else
                                            {

                                                int? POId = null;
                                                if (LotParent.TransformationMaterialItemLot.Count() != 0 && LotParent.ReceptionItem.Count == 0)
                                                {
                                                    var WITEM = LotParent.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                                                    var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                                                    var LotItemOriginal2 = GetLotItemParent(WI);
                                                    POId = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                                                }
                                                else
                                                if (LotParent.TransformationMaterialItemLot.Count() != 0)
                                                {
                                                    var WITEM = LotParent.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                                                    var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                                                    var LotItemOriginal2 = GetLotItemParent(WI);
                                                    POId = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                                                }

                                                if (!_context.PurchaseOrder.Any(a => a.Id == POId))
                                                    POId = null;

                                                var Historical_detail = new WarehouseItem_Historical
                                                {
                                                    Year = Year,
                                                    Month = Month,
                                                    Day = Day,
                                                    WHS_WarehouseItemId_FK = item.Id,
                                                    Quantity = LotItem_item.CurrentQuantity,
                                                    Reserved = 0,
                                                    Created_User = 1,
                                                    Created_Date = DateTime.Now,
                                                    ID_Lot = LotParent.Folio,//Datos agregados para detalle
                                                    Lot = LotParent.Warehouse_Lot.Lot,
                                                    SpecificCost = LotItem_item.Warehouse_Lot.UnitCost,
                                                    Subtotal = Lot_Item.UnitCost * LotItem_item.CurrentQuantity,
                                                    AverageCost = _context.Article.Where(a => a.Id == item.Cat_ArticleId_FK).FirstOrDefault().AverageCost,
                                                    HistoricGeneral = false,
                                                    PurchaseOrderId_FK = POId
                                                };

                                                Historical_detail.Reserved = _context.Warehouse_Reserved
                                                        .Where(a =>
                                                            a.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK == item.Id
                                                            && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id
                                                            && a.WHS_WarehouseLotItemId_FK == LotItem_item.Id
                                                            && a.Quantity > 0
                                                        )
                                                        .Select(a => a.Quantity)
                                                        .DefaultIfEmpty(0)
                                                        .Sum();

                                                Historical_detail.Total = Historical_detail.Quantity + Historical_detail.Reserved;
                                                //NewHistoricals.Add(Historical);
                                                _context.WarehouseItem_Historical.Add(Historical_detail);

                                            }


                                        }
                                    }
                                }


                                var Reserveds2 = _context.Warehouse_Reserved
                                    .Where(a =>
                                          a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Quantity == 0
                                        && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyItem.Id
                                         && a.Quantity > 0
                                    )
                                    .Include(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article).ToList();

                                if (Reserveds2 != null)
                                {
                                    List<WarehouseItem_Historical> WarehouseItem_Historical = new List<WarehouseItem_Historical>();
                                    foreach (var reserv in Reserveds2)
                                    {
                                        var LotParent = GetLotItemParent(reserv.Warehouse_LotItem);
                                        int? POId = null;
                                        if (LotParent.TransformationMaterialItemLot.Count() != 0 && LotParent.ReceptionItem.Count == 0)
                                        {
                                            var WITEM = LotParent.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                                            var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                                            var LotItemOriginal2 = GetLotItemParent(WI);
                                            POId = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                                        }
                                        else
                                        if (LotParent.TransformationMaterialItemLot.Count() != 0)
                                        {
                                            var WITEM = LotParent.TransformationMaterialItemLot.Select(w => w.TransformationMaterialItem.TransformationMaterial).FirstOrDefault();
                                            var WI = WITEM.TransformationMaterialItem.Where(w => w.ItIsMaterialRaw == true).FirstOrDefault().TransformationMaterialItemLot.FirstOrDefault().Warehouse_LotItem;
                                            var LotItemOriginal2 = GetLotItemParent(WI);
                                            POId = (LotItemOriginal2.ReceptionItem.Count > 0 ? LotItemOriginal2.ReceptionItem.FirstOrDefault().Reception.PurchaseOrder.Id : 0);
                                        }
                                        if (!_context.PurchaseOrder.Any(a => a.Id == POId))
                                            POId = null;

                                        var Historical_reserved_detail = new WarehouseItem_Historical
                                        {
                                            Year = Year,
                                            Month = Month,
                                            Day = Day,
                                            WHS_WarehouseItemId_FK = reserv.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK,
                                            Quantity = 0,
                                            Reserved = reserv.Quantity,
                                            AverageCost = reserv.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost,
                                            Created_User = 1,
                                            Created_Date = DateTime.Now,
                                            ID_Lot = LotParent.Folio,
                                            Lot = LotParent.Warehouse_Lot.Lot,//Lot_Item.Lot;
                                            PurchaseOrderId_FK = POId,
                                            SpecificCost = reserv.Warehouse_LotItem.Warehouse_Lot.UnitCost,
                                            Subtotal = reserv.Warehouse_LotItem.Warehouse_Lot.UnitCost * reserv.Quantity,
                                            HistoricGeneral = false
                                        };

                                        Historical_reserved_detail.Total = Historical_reserved_detail.Quantity + Historical_reserved_detail.Reserved;
                                        //NewHistoricals.Add(Historical);|
                                        _context.WarehouseItem_Historical.Add(Historical_reserved_detail);
                                    }
                                }
                            }

                            #endregion

                        }
                    }
                    _context.SaveChanges();
                }
                if (Notification)
                {
                    _Notification.WarehouseHistorical(true);
                    _Notification.SyncPOLPrndyng(true);
                }

                return true;
            }
            catch (Exception ex)
            {
                AddLog2(ex.Message);
                AddLog2(ex.StackTrace);
                Log(ex.Message);
                _Notification.WarehouseHistorical(false);
                //_Notification.SyncPOLPrndyng(true);
                return false;
            }
        }

        public static bool AddPoItemHistorical()
        {
            Notification _Notification = new Notification();
            try
            {
                ICollection<WarehousePOItem_Historical> NewHistoricals = new List<WarehousePOItem_Historical>();

                bool ToRegister = false;
                Console.WriteLine("Empezando historico de invenatario en transito");
                using (var _context = new ERPContext())
                {
                    var companies = _context.Company.Where(a => a.Active);
                    foreach (var CompanyItem in companies)
                    {
                        if (_context.WarehousePOItem_Historical.Any(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id))
                        {
                            int Year = _context.WarehousePOItem_Historical.Where(a => a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Year).Max();
                            int Month = _context.WarehousePOItem_Historical.Where(a => a.Year == Year && a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Month).Max();
                            int Day = _context.WarehousePOItem_Historical.Where(a => a.Year == Year && a.Month == Month && a.PurchaseOrder.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Day).Max();

                            string LastBackup = new DateTime(Year, Month, Day).ToString("yyyy-MM-dd");
                            string Current = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

                            if (LastBackup != Current)
                                ToRegister = true;
                        }
                        else
                            ToRegister = true;

                        if (ToRegister)
                        {
                            var Yesterday = DateTime.Now.AddDays(-1);
                            int Year = Yesterday.Year;
                            int Month = Yesterday.Month;
                            int Day = Yesterday.Day;
                            #region  

                            var WarehouseItems = _context.PurchaseOrder.Where(w =>
                                                       w.Cat_CompanyId_FK == CompanyItem.Id
                                                    && w.Received != true
                                                    && w.Sys_PurchaseStatusId_FK == 24
                                                    && w.PPInvoiceOC.Where(a => a.PPInvoice.Complement != true
                                                    && a.PPInvoice.Advance != true
                                                    && a.PPInvoice.CreditNote != true
                                                    && a.PPInvoice.Third_Parties != true
                                                    && a.PPInvoice.Pedimento != true
                                                    && a.PPInvoice.PP_InvoiceStatusID_FK != 9
                                                    ).Count() != 0)
                                .Include(a => a.PurchaseOrderItem);


                            //HISTORICO DETALLE
                            foreach (var item in WarehouseItems)
                            {
                                Console.WriteLine("Orden de compra procesada" + item.Folio);
                                foreach (var Lot_Item in item.PurchaseOrderItem)
                                {

                                    var Historical_detail = new WarehousePOItem_Historical
                                    {
                                        Year = Year,
                                        Month = Month,
                                        Day = Day,
                                        Quantity = Lot_Item.Quantity,
                                        UnitCost = Lot_Item.UnitCost,
                                        ExchangeRate = item.ExchangeRate,
                                        PurchaseOrderId_FK = item.Id,
                                        PurchaseOrderItemId_FK = Lot_Item.Id,
                                        Cat_ArticleId_FK = Lot_Item.Cat_ArticleId_FK,
                                        Created_User = 1,
                                        Created_Date = DateTime.Now,

                                    };

                                    _context.WarehousePOItem_Historical.Add(Historical_detail);
                                }
                            }


                            DateTime FirDay = new DateTime(2021, 1, 1);

                            var PPInvoice = _context.PPInvoice.Where(w =>
                                                       w.Cat_CompanyId_FK == CompanyItem.Id
                                                    && w.Advance != true
                                                    && w.CreditNote != true
                                                    && w.Third_Parties != true
                                                    && w.Complement != true
                                                    && w.Pedimento != true
                                                    && w.PPInvoiceOC.Count() == 0
                                                    && w.InvoiceDate.Value >= FirDay
                                                    && w.PP_InvoiceStatusID_FK != 9)
                                .Include(a => a.WinLostHistoryItem);


                            //HISTORICO DETALLE
                            foreach (var item in PPInvoice)
                            {
                                Console.WriteLine("Orden de compra procesada" + item.InvoiceFolio);

                                var Historical_detail = new WarehousePOItem_Historical
                                {
                                    Year = Year,
                                    Month = Month,
                                    Day = Day,
                                    Quantity = item.TotalProduct,
                                    UnitCost = item.Amount / (item.TotalProduct == 0 ? 1 : item.TotalProduct),
                                    ExchangeRate = item.Rate,
                                    PPInvoiceId_FK = item.Id,
                                    Created_User = 1,
                                    Created_Date = DateTime.Now,

                                };

                                _context.WarehousePOItem_Historical.Add(Historical_detail);
                            }

                            #endregion

                        }
                    }
                    _context.SaveChanges();
                    Console.WriteLine("Guardado con exito");
                }
                if (ToRegister)
                {
                    //_Notification.PoitemHistorical(true); 
                }

                return true;
            }
            catch (Exception ex)
            {
                AddLog2(ex.Message);
                AddLog2(ex.InnerException.Message);
                AddLog2(ex.StackTrace);
                //_Notification.PoitemHistorical(false); 
                return false;
            }
        }

        #endregion

        #region ERP

        private static string idList()
        {
            string list = "";
            try
            {
                DateTime Start = new DateTime(2025, 01, 1);
                DateTime End = new DateTime(2025, 06, 01);

                using (ERPContext context = new ERPContext())
                {
                    if (context.SyncPOL.Count() > 0)
                    {
                        var ids = context.SyncPOL.Where(a => a.Sys_SyncPOLStatusId_FK == 100
                        && a.Company.Active==true
                        && a.Record_Original_Date >= Start
                        //&& a.Record_Original_Date <= End
                        ).Select(a => a.Id).ToList();
                        if (ids != null)
                            list = JsonConvert.SerializeObject(ids);
                    }
                }
            }
            catch (Exception ex) { Log("Error - " + ex.Message); }
            list = list.Replace("[", "");
            list = list.Replace("]", "");
            return list;
        }

        private static string lastRecordDate()
        {
            string lastDate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
            try
            {
                using (ERPContext context = new ERPContext())
                {
                    if (context.SyncPOL.Count() > 0)
                    {
                        var maxDate = context.SyncPOL.Where(a => a.Sys_SyncPOLStatusId_FK == 100).Max(a => a.Created_Date);
                        if (maxDate != null)
                            lastDate = maxDate.ToString("yyyy-MM-dd 00:00:00");
                    }
                }

            }
            catch (Exception ex) { Log("Error - " + ex.Message); }

            return lastDate;
        }

        public static void UpdateAccountingAccountCatalog(string excelFilePath, int CurrentCompanyId, string ConnectionString)
        {
            if (excelFilePath != "")
            {
                using (var stream = System.IO.File.Open(excelFilePath, FileMode.Open, FileAccess.Read))
                {
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var result = ExcelReaderDataSet(reader);
                        if (result != null)
                        {
                            DataTable dt = result.Tables[0];
                            if (dt != null)
                            {
                                DataView dv = new DataView(dt);
                                dv.RowFilter = "CtaSup = '00000000000'";
                                UpdateCatalog(dv, ConnectionString, CurrentCompanyId);
                                dv.RowFilter = "CtaSup <> '00000000000'";
                                UpdateCatalog(dv, ConnectionString, CurrentCompanyId);
                            }
                        }
                    }
                }
            }
        }

        private static void UpdateCatalog(DataView dv, string ConnectionString, int CurrentCompanyId)
        {
            using (ERPContext context = new ERPContext())
            {
                using (SqlConnection openCon = new SqlConnection(ConnectionString))
                {
                    if (dv != null)
                    {
                        openCon.Open();
                        foreach (DataRowView dr in dv)
                        {
                            string cuenta = dr["Codigo"].ToString().Trim();
                            string nombre = dr["Nombre"].ToString().Trim();
                            string subcuenta = dr["CtaSup"].ToString().Trim();
                            //string tipo = dr["tipo"].ToString().Trim();
                            //string naturaleza = dr["naturaleza"].ToString().Trim();
                            //string afectable = dr["afectable"].ToString().Trim();
                            string agrsat = dr["IdAgrupadorSAT"].ToString().Trim();
                            //string tipo_cta = dr["tipo_cta"].ToString().Trim();
                            string CtaMayor = dr["CtaMayor"].ToString().Trim();

                            //naturaleza = naturaleza.Trim().Length == 0 ? "1" : naturaleza;
                            //tipo = tipo.Trim().Length == 0 ? "1" : tipo;

                            //bool Afectable = afectable == "V";
                            //int Naturaleza = Convert.ToInt32(naturaleza);

                            //int TipoCuenta = 0;
                            //var AccountType = context.AccountType.Where(a => a.Code == tipo_cta).FirstOrDefault();
                            //if (AccountType != null)
                            //    TipoCuenta = AccountType.Id;

                            int ParentAccountId = 0;
                            var ParentAccount = context.Account.FirstOrDefault(a => a.Cat_CompanyId_FK == CurrentCompanyId && (a.Position1.Trim() + a.Position2.Trim() + a.Position3.Trim() == subcuenta));
                            if (ParentAccount != null)
                                ParentAccountId = ParentAccount.Id;

                            bool New = false;
                            //var Account = context.Account.FirstOrDefault(a => a.Cat_CompanyId_FK == CurrentCompanyId && (a.Position1.Trim() + "-" + a.Position2.Trim() + "-" + a.Position3.Trim() == cuenta));
                            var Account = context.Account.FirstOrDefault(a => a.Cat_CompanyId_FK == CurrentCompanyId && (a.Position1.Trim() + a.Position2.Trim() + a.Position3.Trim() == cuenta));
                            if (Account == null)
                            {
                                Account = new Account();
                                New = true;
                            }

                            Account.Description = nombre;
                            Account.AgrSat = agrsat;
                            Account.CtaMayor = Convert.ToInt32(CtaMayor);
                            //Account.Cat_AccountType_ParentId_FK = TipoCuenta;

                            Account.Type = 0;
                            Account.Nature = 1;
                            Account.Affectable = true;

                            if (ParentAccountId != 0)
                                Account.Cat_Account_ParentId_FK = ParentAccountId;

                            if (New)
                            {
                                double dAccount = Convert.ToInt64(cuenta);
                                string mask = dAccount.ToString("0000-000-0000");
                                string[] positions = mask.Split('-');
                                //string[] positions = cuenta.Split('-');
                                string position1 = positions[0].ToString().Trim();
                                string position2 = positions[1].ToString().Trim();
                                string position3 = positions[2].ToString().Trim();

                                Account.Cat_CompanyId_FK = CurrentCompanyId;
                                Account.Position1 = position1;
                                Account.Position2 = position2;
                                Account.Position3 = position3;
                                Account.Position4 = "";
                                Account.Created_Date = DateTime.Now;
                                Account.Created_User = 1;
                                Account.Active = true;
                            }
                            else
                            {
                                Account.Modified_Date = DateTime.Now;
                                Account.Modified_User = 1;
                            }

                            UpdateDatabase(New, Account, openCon);
                        }
                    }
                }
            }
        }

        private static void UpdateDatabase(bool IsNew, Account Account, SqlConnection Connection)
        {

            try
            {
                switch (IsNew)
                {
                    case true:
                        using (SqlCommand SqlCommand = new SqlCommand(SQL(IsNew)))
                        {
                            SqlCommand.Parameters.Add("@Cat_CompanyId_FK", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Cat_Account_ParentId_FK", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Position1", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@Position2", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@Position3", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@Position4", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@Description", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@Active", SqlDbType.Bit);
                            SqlCommand.Parameters.Add("@Created_User", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime);
                            SqlCommand.Parameters.Add("@AgrSat", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@CtaMayor", SqlDbType.Int);

                            SqlCommand.Parameters.Add("@Type", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Nature", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Affectable", SqlDbType.Bit);

                            SqlCommand.Connection = Connection;
                            if (Connection.State != ConnectionState.Open)
                                Connection.Open();

                            SqlCommand.Parameters["@Cat_CompanyId_FK"].Value = Account.Cat_CompanyId_FK;
                            SqlCommand.Parameters["@Cat_Account_ParentId_FK"].Value = (object)Account.Cat_Account_ParentId_FK ?? DBNull.Value;
                            SqlCommand.Parameters["@Position1"].Value = Account.Position1;
                            SqlCommand.Parameters["@Position2"].Value = Account.Position2;
                            SqlCommand.Parameters["@Position3"].Value = Account.Position3;
                            SqlCommand.Parameters["@Position4"].Value = "";
                            SqlCommand.Parameters["@Description"].Value = Account.Description;
                            SqlCommand.Parameters["@Active"].Value = Account.Active;
                            SqlCommand.Parameters["@Created_User"].Value = 1;
                            SqlCommand.Parameters["@Created_Date"].Value = DateTime.Now;
                            SqlCommand.Parameters["@AgrSat"].Value = Account.AgrSat;
                            SqlCommand.Parameters["@CtaMayor"].Value = Account.CtaMayor;

                            SqlCommand.Parameters["@Type"].Value = Account.Type;
                            SqlCommand.Parameters["@Nature"].Value = Account.Nature;
                            SqlCommand.Parameters["@Affectable"].Value = Account.Affectable;

                            SqlCommand.ExecuteNonQuery();

                        }
                        break;
                    case false:
                        using (SqlCommand SqlCommand = new SqlCommand(SQL(IsNew)))
                        {
                            SqlCommand.Parameters.Add("@Cat_CompanyId_FK", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Cat_Account_ParentId_FK", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Description", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@Active", SqlDbType.Bit);
                            SqlCommand.Parameters.Add("@Modified_User", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime);
                            SqlCommand.Parameters.Add("@AgrSat", SqlDbType.VarChar);
                            SqlCommand.Parameters.Add("@CtaMayor", SqlDbType.Int);
                            SqlCommand.Parameters.Add("@Id", SqlDbType.Int);

                            SqlCommand.Connection = Connection;
                            if (Connection.State != ConnectionState.Open)
                                Connection.Open();

                            SqlCommand.Parameters["@Cat_CompanyId_FK"].Value = Account.Cat_CompanyId_FK;
                            SqlCommand.Parameters["@Cat_Account_ParentId_FK"].Value = (object)Account.Cat_Account_ParentId_FK ?? DBNull.Value;
                            SqlCommand.Parameters["@Description"].Value = Account.Description;
                            SqlCommand.Parameters["@Active"].Value = Account.Active;
                            SqlCommand.Parameters["@Modified_User"].Value = 1;
                            SqlCommand.Parameters["@Modified_Date"].Value = DateTime.Now;
                            SqlCommand.Parameters["@AgrSat"].Value = Account.AgrSat;
                            SqlCommand.Parameters["@CtaMayor"].Value = Account.CtaMayor;
                            SqlCommand.Parameters["@Id"].Value = Account.Id;

                            SqlCommand.ExecuteNonQuery();
                        }
                        break;
                }

            }
            catch { }
        }

        private static string SQL(bool IsNew)
        {
            string SQL = "";

            switch (IsNew)
            {
                case true:
                    SQL =
                    @"INSERT INTO Tb_Cat_Account (
                      [Cat_CompanyId_FK]
                      ,[Cat_Account_ParentId_FK]
                      ,[Position1]
                      ,[Position2]
                      ,[Position3]
                      ,[Position4]
                      ,[Description]
                      ,[Active]
                      ,[Created_User]
                      ,[Created_Date]
                      ,[AgrSat]
                      ,[CtaMayor]
                      ,[Type]
                      ,[Nature]
                      ,[Affectable]
                      ) VALUES (
                      @Cat_CompanyId_FK
                      ,@Cat_Account_ParentId_FK
                      ,@Position1
                      ,@Position2
                      ,@Position3
                      ,@Position4
                      ,@Description
                      ,@Active
                      ,@Created_User
                      ,@Created_Date
                      ,@AgrSat
                      ,@CtaMayor
                      ,@Type
                      ,@Nature
                      ,@Affectable
                        
                ); ";
                    break;
                case false:
                    SQL =
                    @"UPDATE Tb_Cat_Account SET
                      [Cat_CompanyId_FK] = @Cat_CompanyId_FK
                      ,[Cat_Account_ParentId_FK] = @Cat_Account_ParentId_FK
                      ,[Description] = @Description
                      ,[Active] = @Active
                      ,[Modified_User] = @Modified_User
                      ,[Modified_Date] = @Modified_Date
                      ,[AgrSat] = @AgrSat
                      ,[CtaMayor] = @CtaMayor
					    WHERE [Id] = @Id
                ;";
                    break;
                default:
                    break;
            }


            return SQL;
        }

        private static DataSet ExcelReaderDataSet(IExcelDataReader reader)
        {
            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
            {
                UseColumnDataType = true,
                ConfigureDataTable = (tableReader) => new ExcelDataTableConfiguration()
                {
                    UseHeaderRow = true,
                    ReadHeaderRow = (rowReader) => {
                    },
                    FilterRow = (rowReader) => {
                        return true;
                    },
                    FilterColumn = (rowReader, columnIndex) => {
                        return true;
                    }
                }
            });
            return result;
        }

        private static void UpdateInvoicesPreCancel(int InvoiceId)
        {
            try
            {


            }
            catch (Exception)
            {

                throw;
            }
        }

        #endregion

        #region PO_External

        public static void POExternal()
        {
            try
            {
                ERPContext eRPContext = new ERPContext();

                var Company = eRPContext.Company.Where(a => a.CompanySystemAlteration.PurchaseOrderExternal);

                if (Company == null)
                    return;

                foreach (var item in Company)
                {
                    if (item.CompanySystemAlteration.CSVPathFile == "" || item.CompanySystemAlteration.CSVPathFile == null)
                        continue;


                    if (!Directory.Exists(item.CompanySystemAlteration.CSVPathFile))
                        continue;

                    string[] Entries = Directory.GetFileSystemEntries(item.CompanySystemAlteration.CSVPathFile, "*.csv", System.IO.SearchOption.TopDirectoryOnly);
                    List<PO_External> lstData = new List<PO_External>();
                    bool firts = true;

                    if (Entries.Count() > 0)
                    {
                        foreach (string PathFileSpecific in Entries)
                        {

                            using (TextFieldParser csvReader = new TextFieldParser(PathFileSpecific))
                            {
                                csvReader.CommentTokens = new string[] { "#" };
                                csvReader.SetDelimiters(new string[] { "," });
                                csvReader.HasFieldsEnclosedInQuotes = true;

                                // Skip the row with the column names
                                csvReader.ReadLine();

                                while (!csvReader.EndOfData)
                                {
                                    string[] fields = csvReader.ReadFields();
                                    try
                                    {
                                        if (fields[0] == null || fields[0] == "" || fields[1] == null || fields[1] == "")
                                            continue;
                                        try
                                        {

                                            DateTime? ContractDate = DateTime.Parse(fields[1], new CultureInfo("en-US", true));

                                            if (ContractDate != null)
                                            {
                                                int ValidYear = DateTime.Now.AddYears(-1).Year;
                                                if (ContractDate.Value.Year <= ValidYear)
                                                    continue;
                                            }
                                        }
                                        catch
                                        {
                                        }





                                        string _folio = "";
                                        string[] _folios = fields[0].ToString().Split('-');


                                        if (_folios.Count() >= 1)
                                        {

                                            string Folio_part1 = _folios[0].Replace(" ", "");

                                            if (Folio_part1.Length < 6)
                                            {
                                                while (Folio_part1.Length < 6)
                                                {
                                                    Folio_part1 = "0" + Folio_part1;
                                                }
                                            }
                                            if (_folios.Length >= 2)
                                                _folio = string.Format("1{0}{1}", Folio_part1, _folios[1].Length >= 2 ? _folios[1] : "0" + _folios[1]);
                                            else
                                                _folio = string.Format("1{0}{1}", Folio_part1, "00");
                                        }
                                        else
                                        {
                                            AddLog2("Po_Exernal: " + fields + " Error: NO contiene el patron correcto ");
                                            continue;
                                        }

                                        PO_External PO = new PO_External()
                                        {
                                            ContractOriginal = fields[0],
                                            Contract = int.Parse(_folio),
                                            ContractDate = fields[1],
                                            BookingsTrafficDepartment = fields[2],
                                            PurchasescPrintSymb = fields[3],
                                            PurchaseINCOTermCode = fields[4],
                                            DealCardLine = fields[5],
                                            CasesLoaded = decimal.Parse(fields[6]),
                                            NetWeightLoaded = decimal.Parse(fields[7]),
                                            NetWeightLoadedUnit = fields[8],
                                            PurchasePrice = decimal.Parse(fields[9]),
                                            PurchasePriceUnit = fields[10],
                                            PurchaseQuantity = decimal.Parse(fields[11]),
                                            PurchaseQuantityUnit = fields[12],

                                        };

                                        bool AddData = true, AddData1 = true, valid = true;

                                        valid = ValidatePOExternal(PO);

                                        if (!firts)
                                        {
                                            if (lstData.Any(a => a.ContractOriginal == PO.ContractOriginal || a.Contract == PO.Contract))
                                            {
                                                AddLog2("Po_Exernal: " + PO.ContractOriginal + " Error: Repetido");
                                                AddData = false;
                                            }

                                        }

                                        var dataexist = eRPContext.PurchaseOrderExternal.Where(a => a.FolioOriginal == PO.ContractOriginal || a.Folio == PO.Contract).Count();
                                        if (dataexist >= 1)
                                        {
                                            AddLog2("Po_Exernal: " + PO.ContractOriginal + " Error: Repetido");
                                            AddData1 = false;
                                        }


                                        if (AddData && AddData1 && valid)
                                        {
                                            lstData.Add(PO);
                                            firts = false;
                                        }
                                    }
                                    catch (Exception e)
                                    {

                                        AddLog2("Po_Exernal: " + fields[0] + " Error:" + e.Message);
                                        // int linenum = Convert.ToInt32(e.StackTrace.Substring(e.StackTrace.LastIndexOf(' ')));
                                    }
                                }
                            }

                            #region processed
                            try
                            {
                                string PathProcessed = Path.Combine(item.CompanySystemAlteration.CSVPathFile, "Processed");
                                DateTime DateNow = DateTime.Now;
                                Directory.CreateDirectory(PathProcessed);
                                File.Move(PathFileSpecific, Path.Combine(PathProcessed, DateNow.Day + "_" + DateNow.Month + "_" + DateNow.Year + "_" + DateNow.Hour + "_" + DateNow.Minute + "_Processed.csv"));
                            }
                            catch
                            {
                                AddLog2("Po_Exernal: error al mover el archivo de PO lAA : " + PathFileSpecific);
                            }


                            #endregion
                        }
                    }

                    if (lstData.Any())
                    {
                        foreach (var vm in lstData.AsParallel())
                        {
                            try
                            {
                                PurchaseOrderExternal po = new PurchaseOrderExternal
                                {
                                    Folio = vm.Contract,
                                    FolioOriginal = vm.ContractOriginal,
                                    ContractDate = vm.ContractDate,
                                    BookingsTrafficDepartment = vm.BookingsTrafficDepartment,
                                    PurchasescPrintSymb = vm.PurchasescPrintSymb,
                                    PurchaseIncotermCode = vm.PurchaseINCOTermCode,
                                    DealCardLine = vm.DealCardLine,
                                    CasesLoaded = vm.CasesLoaded,
                                    NetWeightLoaded = vm.NetWeightLoaded,
                                    NetWeightLoadedUnit = vm.NetWeightLoadedUnit,
                                    PurchasePrice = vm.PurchasePrice,
                                    PurchasePriceUnit = vm.PurchasePriceUnit,
                                    PurchaseQuantity = vm.PurchaseQuantity,
                                    PurchaseQuantityUnit = vm.PurchaseQuantityUnit,
                                    Used = false,
                                    Cat_CompanyId_FK = item.Id,
                                    Active = true,
                                    Created_User = 1,
                                    Created_Date = DateTime.Now,
                                    INC_PO = (vm.BookingsTrafficDepartment == "Mexico-Trucks" || vm.BookingsTrafficDepartment == "Mexico - Trucks")
                                };
                                using (var context = new ERPContext())
                                {
                                    context.PurchaseOrderExternal.Add(po);
                                    context.SaveChanges();
                                }
                            }
                            catch (Exception e)
                            {

                                AddLog2("Po_Exernal: error al guardar la PO : " + vm.ContractOriginal + " error: " + e.Message);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                AddLog2("Po_Exernal:PO externo error gral " + e.Message);
            }
        }

        #endregion

        #region Checks_update_password
        public static void Checks_update_password()
        {
            try
            {
                ERPContext eRPContext = new ERPContext();

                var Company = eRPContext.Company.Where(a => a.CompanySystemAlteration.ChangePasswordsFromTimeToTime).ToList();

                if (Company == null)
                    return;

                foreach (var item in Company)
                {
                    bool findUsers = (item.CompanySystemAlteration.LastPasswordUpdateDate == null);


                    if (!findUsers)
                    {
                        int Days = item.CompanySystemAlteration.NumberOfDaysToChangePassword ?? 0;
                        findUsers = (item.CompanySystemAlteration.LastPasswordUpdateDate.Value.AddDays(Days).Date == DateTime.Now.Date);
                    }



                    if (findUsers)
                    {
                        var users = eRPContext.User.Where(a => a.Locked == false && a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == item.Id)).ToList();


                        if (users != null)
                        {
                            foreach (var user in users)
                            {
                                user.PasswordChangeRequired = true;

                            }
                        }

                        item.CompanySystemAlteration.LastPasswordUpdateDate = DateTime.Now;
                        eRPContext.SaveChanges();
                    }
                }



            }
            catch (Exception)
            {

                return;
            }
        }

        #endregion

        #region Log

        private static void Log(string logMessage, bool Delete = false)
        {
            try
            {
                string LogPath = System.IO.Path.GetDirectoryName("Log");
                string LogName = "Synchronizer.log";

                string FullPath = Path.Combine(LogPath, LogName);

                if (File.Exists(FullPath) && (bool)Delete)
                {
                    File.Delete(FullPath);
                }

                if (!File.Exists(FullPath))
                {
                    using (StreamWriter sw = File.CreateText(FullPath))
                        sw.WriteLine("");
                }

                using (StreamWriter w = File.AppendText(FullPath))
                    Log(logMessage, w);

                using (StreamReader r = File.OpenText(FullPath))
                    DumpLog(r);
            }
            catch { }
        }

        private static void Log(string logMessage, TextWriter w)
        {
            w.WriteLine("{0} {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), logMessage);
        }

        private static void DumpLog(StreamReader r)
        {
            string line;
            while ((line = r.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }

        #endregion

        #region Log2

        public static void AddLog2(string logMessage)
        {
            try
            {
                string LogPath = @"C:\WebApps\ERP\Prod\";
                string LogName = "SynchronizerError.txt";
                //using (var _context = new IRGContext())
                //{
                //    var _logPath = _context.Parameters.FirstOrDefault(a => a.Category == "Log" && a.Name == "FileSource");
                //    if (_logPath != null)
                //        LogPath = _logPath.Value;
                //}

                Directory.CreateDirectory(LogPath);

                string FullPath = Path.Combine(LogPath, LogName);
                if (!File.Exists(FullPath))
                {
                    using (StreamWriter sw = File.CreateText(FullPath))
                        sw.WriteLine("");
                }

                using (StreamWriter w = File.AppendText(FullPath))
                    Log2(logMessage, w);

                //using (StreamReader r = File.OpenText(FullPath))
                //     DumpLog2(r);

                Console.WriteLine(logMessage);

            }
            catch (Exception e)
            {


            }


        }

        private static void Log2(string logMessage, TextWriter w)
        {
            w.Write("\r\nLog Entry : ");
            w.WriteLine("{0} {1}", DateTime.Now.ToLongTimeString(),
                DateTime.Now.ToLongDateString());
            w.WriteLine("  :");
            w.WriteLine("  :{0}", logMessage);
            w.WriteLine("-------------------------------");
        }

        //private static void DumpLog2(StreamReader r)
        //{
        //    string line;
        //    while ((line = r.ReadLine()) != null)
        //    {
        //        Console.WriteLine(line);
        //    }
        //}

        #endregion

        #region Private

        private class PO_External
        {

            public string ContractOriginal { get; set; }
            public int Contract { get; set; }
            public string ContractDate { get; set; }
            public string BookingsTrafficDepartment { get; set; }
            public string PurchasescPrintSymb { get; set; }
            public string PurchaseINCOTermCode { get; set; }
            public string DealCardLine { get; set; }
            public decimal CasesLoaded { get; set; }
            public decimal NetWeightLoaded { get; set; }
            public string NetWeightLoadedUnit { get; set; }
            public decimal PurchasePrice { get; set; }
            public string PurchasePriceUnit { get; set; }
            public decimal PurchaseQuantity { get; set; }
            public string PurchaseQuantityUnit { get; set; }

        }

        private static bool ValidatePOExternal(PO_External vm)
        {
            bool add = true;
            try
            {


                if (vm.ContractOriginal == "" || vm.ContractOriginal == null)
                    add = false;

                if (vm.Contract == 0)
                    add = false;

                if (vm.ContractDate == "" || vm.ContractDate == null)
                    add = false;

                if (vm.BookingsTrafficDepartment == "" || vm.BookingsTrafficDepartment == null)
                    add = false;

                if (vm.PurchasescPrintSymb == "" || vm.PurchasescPrintSymb == null)
                    add = false;

                if (vm.PurchaseINCOTermCode == "" || vm.PurchaseINCOTermCode == null)
                    add = false;

                if (vm.DealCardLine == "" || vm.DealCardLine == null)
                    add = false;

                //if (vm.CasesLoaded <= 0)
                //    add = false;

                //if (vm.NetWeightLoaded <= 0)
                //    add = false;

                if (vm.NetWeightLoadedUnit == "" || vm.NetWeightLoadedUnit == null)
                    add = false;
                if (vm.PurchasePriceUnit == "" || vm.PurchasePriceUnit == null)
                    add = false;
                if (vm.PurchaseQuantityUnit == "" || vm.PurchaseQuantityUnit == null)
                    add = false;

                if (vm.PurchasePrice <= 0)
                    add = false;

                if (vm.PurchaseQuantity <= 0)
                    add = false;


                if (!add)
                    AddLog2("Po_Exernal: error Po_externo:Datos no validos: " + vm.ContractOriginal);


                return add;
            }
            catch (Exception e)
            {
                AddLog2("Po_Exernal: Error Po_externo al validar: " + vm.ContractOriginal + " error: " + e.Message);
                return false;
            }
        }

        public static Warehouse_LotItem GetLotItemParent(Warehouse_LotItem LotItem)
        {
            if (LotItem.Warehouse_LotItem_Parent != null)
            {
                var LotItemParent = GetLotItemParent(LotItem.Warehouse_LotItem_Parent);
                return LotItemParent;
            }
            else
                return LotItem;
        }

        public static Comprobante XMlToClassSATV3_3(string fullPathXML)
        {
            Comprobante oComprobante;
            try
            {
                //string fullPath = pathXML;//HttpContext.Current.Server.MapPath(pathXML);

                XmlSerializer oSerializer = new XmlSerializer(typeof(Comprobante));

                using (StreamReader reader = new StreamReader(fullPathXML))
                {
                    //aqui deserializamos
                    oComprobante = (Comprobante)oSerializer.Deserialize(reader);

                    //complementos
                    foreach (var oComplemento in oComprobante.Complemento)
                    {
                        foreach (var oComplementoInterior in oComplemento.Any)
                        {
                            if (oComplementoInterior.Name.Contains("TimbreFiscalDigital"))
                            {

                                XmlSerializer oSerializerComplemento = new XmlSerializer(typeof(TimbreFiscalDigital));
                                using (var readerComplemento = new StringReader(oComplementoInterior.OuterXml))
                                {

                                    oComprobante.TimbreFiscalDigital =
                                          (TimbreFiscalDigital)oSerializerComplemento.Deserialize(readerComplemento);
                                }

                            }
                        }
                    }

                    return oComprobante;
                }
            }
            catch (Exception e)
            {
                return null;
            }


        }

        #endregion

        #region Finance

        public static bool AddCXC_CXPHistorical()
        {
            Notification _Notification = new Notification();
            try
            {
                ICollection<CXCCXPHistory> NewHistoricals = new List<CXCCXPHistory>();

                bool ToRegister = false;
                using (var _context = new ERPContext())
                {
                    var companies = _context.Company.Where(a => a.Active);
                    foreach (var CompanyItem in companies)
                    {
                        if (_context.CXCCXPHistory.Count() == 0)
                            ToRegister = true;

                        if (DateTime.Now.DayOfWeek == DayOfWeek.Monday)
                        {
                            string LastBackup = _context.CXCCXPHistory.Where(a => a.CFDI_Invoice.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Created_Date).Max().Date.ToString("yyyy-MM-dd");
                            string Current = DateTime.Now.ToString("yyyy-MM-dd");

                            if (LastBackup != Current && DateTime.Now.DayOfWeek == DayOfWeek.Monday)
                                ToRegister = true;
                        }
                        else
                        if (DateTime.Now.Date == new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1))
                        {
                            string LastBackup = _context.CXCCXPHistory.Where(a => a.CFDI_Invoice.Cat_CompanyId_FK == CompanyItem.Id).Select(a => a.Created_Date).Max().Date.ToString("yyyy-MM-dd");
                            string Current = DateTime.Now.ToString("yyyy-MM-dd");

                            if (LastBackup != Current)
                                ToRegister = true;

                        }

                        if (ToRegister)
                        {
                            #region CXC
                            foreach (var inv in _context.CFDI_Invoice.Where(a => a.Cat_CompanyId_FK == CompanyItem.Id
                                                                         && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5 || a.Cat_TypeInvoiceId_FK == 8)
                                                                         && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6)))
                            {
                                CXCCXPHistory CXC = new CXCCXPHistory();
                                CXC.ExchangeRate = inv.ExchangeRate;
                                CXC.CurrencyId_FK = inv.Cat_CurrencyId_FK;
                                CXC.ToPaid = inv.ToPay;
                                CXC.CFDI_InvoiceId_FK = inv.Id;
                                CXC.Created_User = 1;
                                CXC.Created_Date = DateTime.Now.Date;
                                CXC.Modified_Date = DateTime.Now.Date;
                                _context.CXCCXPHistory.Add(CXC);
                            }
                            #endregion

                            #region CXP
                            foreach (var inv in _context.PPInvoice.Where(a => a.Cat_CompanyId_FK == CompanyItem.Id
                                                                     && (a.CreditNote == false)
                                                                     && (a.InvoiceCP == false)
                                                                     && (a.Advance == false)
                                                                     && (a.PP_InvoiceStatusID_FK != 3 
                                                                     && a.PP_InvoiceStatusID_FK != 5 
                                                                     && a.PP_InvoiceStatusID_FK != 9 
                                                                     && a.PP_InvoiceStatusID_FK != 7)))
                            {
                                CXCCXPHistory CXC = new CXCCXPHistory();
                                CXC.ExchangeRate = inv.Rate;
                                CXC.CurrencyId_FK = inv.Cat_CurrencyId_FK;
                                CXC.ToPaid = inv.ToPay;
                                CXC.PP_InvoceId_FK = inv.Id;
                                CXC.Created_User = 1;
                                CXC.Created_Date = DateTime.Now.Date;
                                CXC.Modified_Date = DateTime.Now.Date;
                                _context.CXCCXPHistory.Add(CXC);
                                Console.WriteLine(inv.InvoiceFolio);
                            }
                            #endregion

                        }
                    }
                    _context.SaveChanges();
                }
                if (ToRegister)
                {
                    //_Notification.WarehouseHistorical(true);
                    //_Notification.SyncPOLPrndyng(true);
                }

                return true;
            }
            catch (Exception ex)
            {
                //AddLog2(ex.Message);
                //AddLog2(ex.InnerException.Message);
                //AddLog2(ex.StackTrace);
                //Console.ReadKey();
                //_Notification.WarehouseHistorical(false);
                //_Notification.SyncPOLPrndyng(true);
                return false;
            }
        }
        #endregion

        #region TC
        public static void GetTCBanxico()
        {
            #region tipoCambio 
            using (var _context = new ERPContext())
            {
                var ListC = _context.Currency.Where(s => s.Code != "MXN").ToList();
                foreach (var currency in ListC)
                {
                    bool ActEx = currency.Modified_Date == null ? true : currency.Modified_Date.Value.ToShortDateString() != DateTime.Now.ToShortDateString() ? true : false;
                    decimal USD = 0;
                    if (ActEx)
                    {
                        #region Actualizacion Moneda
                        try
                        {
                            Response result = Get_TC_FIX(currency.Code, 0);
                            Serie serie = result.SeriesResponse.series[0];
                            foreach (DataSerie dataSerie in serie.Data)
                            {
                                if (dataSerie.Data.Equals("N/E")) continue;
                                USD = Convert.ToDecimal(dataSerie.Data);
                            }
                            if (USD != 0)
                            {
                                ExchangeRateHistoric ER = new ExchangeRateHistoric();

                                ER.ExchangeRate = USD;
                                ER.Created_Date = DateTime.Now.Date;
                                ER.Created_User = 1;

                                currency.ExchangeRateHistoric.Add(ER);
                                currency.ExchangeRate = USD;
                                currency.Modified_Date = DateTime.Now;

                                _context.SaveChanges();
                            }
                        }
                        catch (Exception e)
                        {
                        }
                        #endregion


                    }
                }
            }
            #endregion
        }
        #region GetInfo
        static Response Get_TC_FIX(string Type, int Asueto)
        {
            Response jsonResponse = new Response();
            try
            {
                string url = "";
                if (Type == "USD")
                {
                    if (DateTime.Now.DayOfWeek == DayOfWeek.Monday || DateTime.Now.DayOfWeek == DayOfWeek.Tuesday)
                    {
                        url = ConfigurationManager.AppSettings["BMX_GET_FIX"] + DateTime.Now.AddDays(-(4 + Asueto)).ToString("yyy-MM-dd") + "/" + DateTime.Now.AddDays(-(4 + Asueto)).ToString("yyy-MM-dd");
                    }
                    else
                    if (DateTime.Now.DayOfWeek == DayOfWeek.Sunday)
                    {
                        url = ConfigurationManager.AppSettings["BMX_GET_FIX"] + DateTime.Now.AddDays(-(3 + Asueto)).ToString("yyy-MM-dd") + "/" + DateTime.Now.AddDays(-(3 + Asueto)).ToString("yyy-MM-dd");
                    }
                    else
                    {
                        url = ConfigurationManager.AppSettings["BMX_GET_FIX"] + DateTime.Now.AddDays(-(2 + Asueto)).ToString("yyy-MM-dd") + "/" + DateTime.Now.AddDays(-(2 + Asueto)).ToString("yyy-MM-dd");
                    }
                }
                else if (Type == "EUR")
                {
                    url = ConfigurationManager.AppSettings["BMX_GET_FIX_EUR"];
                }
                string Webkey = ConfigurationManager.AppSettings["BMX_Token"];
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpWebRequest request = WebRequest.Create(url) as HttpWebRequest;
                request.Accept = "application/json";
                request.Headers["Bmx-Token"] = Webkey;
                HttpWebResponse response = request.GetResponse() as HttpWebResponse;
                if (response.StatusCode == HttpStatusCode.OK)
                {

                    DataContractJsonSerializer jsonSerializer = new DataContractJsonSerializer(typeof(Response));
                    object objResponse = jsonSerializer.ReadObject(response.GetResponseStream());
                    jsonResponse = objResponse as Response;

                    Serie serie = jsonResponse.SeriesResponse.series[0];
                    if (serie.Data == null)
                        jsonResponse = Get_TC_FIX(Type, Asueto + 2);
                }
                return jsonResponse;
            }
            catch (Exception e)
            {
                return new Response();
            }
        }

        #endregion
        #endregion

        #region Police 
        public static void PPortal_Create_police()
        {
            try
            {
                using (ERPContext context = new ERPContext())
                {
                    Console.WriteLine("Iniciamos Reclasificacion");
                    PolicyCreate PP = new PolicyCreate(context);

                    Console.WriteLine("Iniciamos Invoices");
                    var Invoices = context.PPInvoice.Where(w => w.Third_Parties == true
                                                               && w.Cat_TypeInvoiceId_FK != null
                                                               && (w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 5)
                                                               && w.UUID != null
                                                               && w.FromPortalP == true
                                                               && w.Synchronized != true
                                                               && w.InvoiceDate.Value > new DateTime(2023, 11, 30)).ToList();
                    Console.WriteLine("finalizamos Invoices");

                    Console.WriteLine("Facturas:" + Invoices.Count().ToString());
                    foreach (var i in Invoices)
                    {

                        if (i.UUID != null)
                        {
                            if (context.PPInvoice.Any(a => a.UUID == i.UUID && a.Id != i.Id && a.PP_InvoiceStatusID_FK != 9))
                            {
                                Console.WriteLine("Reclasificación automatica");
                                PPInvoice NewInvoice = context.PPInvoice.Where(a => a.UUID == i.UUID && a.Id != i.Id && a.PP_InvoiceStatusID_FK != 9).FirstOrDefault();
                                if (NewInvoice.PP_InvoiceStatusID_FK != 5)
                                {
                                    NewInvoice.Third_Parties = true;
                                    NewInvoice.Complement = true;
                                    NewInvoice.Cat_ProviderId_FK = i.Cat_ProviderId_FK;

                                    PPInvoiceHistorical NewlogRE = new PPInvoiceHistorical
                                    {
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Comments = "Reclasificación automatica",
                                        PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK,
                                        PP_InvoiceId_FK = NewInvoice.Id
                                    };
                                    context.PPInvoiceHistorical.Add(NewlogRE);
                                }
                                i.PP_InvoiceStatusID_FK = 9;
                                i.Synchronized = true;
                                if (i.PPInvoiceOC.Count > 0 && NewInvoice.PPInvoiceOC.Count == 0)
                                {
                                    foreach (var po in i.PPInvoiceOC)
                                    {
                                        if (po.PO_PurchaseOrderId_FK != 0)
                                        {
                                            PPInvoiceOC POID = new PPInvoiceOC();
                                            POID.PP_CN_InvoiceId_FK = NewInvoice.Id;
                                            POID.PO_PurchaseOrderId_FK = po.PO_PurchaseOrderId_FK;
                                            POID.Amount = 0;
                                            POID.Expense_Amount = 0;
                                            context.PPInvoiceOC.Add(POID);
                                        }
                                    }
                                }
                                context.SaveChanges();
                                if (NewInvoice.PP_InvoiceStatusID_FK != 5)
                                {
                                    var R = PP.CreatePolicy227(NewInvoice.Id);
                                    Console.WriteLine("Id Poliza:" + R);
                                }
                            }
                            else
                            {
                                var R = 0;
                                if (i.CreditNote)
                                    R = PP.CreatePolicy224(i.Id);
                                else
                                    R = PP.CreatePolicy220(i.Id, true);
                                Console.WriteLine("Id Poliza:" + R);

                                if (R != 0)
                                {
                                    var PPinvoice = context.PPInvoice.Where(a => a.Id == i.Id).FirstOrDefault();
                                    if (PPinvoice != null)
                                    {
                                        if (PPinvoice.CreditNote)
                                            PPinvoice.Complement = false;
                                        PPinvoice.Synchronized = true;
                                        context.SaveChanges();
                                    }
                                }
                            }
                        }
                        else
                        {
                            var R = 0;
                            if (i.CreditNote)
                                R = PP.CreatePolicy224(i.Id);
                            else
                                R = PP.CreatePolicy220(i.Id, true);
                            Console.WriteLine("Id Poliza:" + R);

                            if (R != 0)
                            {
                                var PPinvoice = context.PPInvoice.Where(a => a.Id == i.Id).FirstOrDefault();
                                if (PPinvoice != null)
                                {
                                    if (PPinvoice.CreditNote)
                                        PPinvoice.Complement = false;
                                    PPinvoice.Synchronized = true;
                                    context.SaveChanges();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.InnerException.StackTrace);
                Console.WriteLine(ex.InnerException.Message);
            }

        }
        #endregion

        #region SyncHubSpot

        public static void SyncHubSpot(string UrlHubSpot, string ApiKeyHubSpot)
        {

            //string UrlHubSpot = "https://micamsalud.com.ar/lamex_api2/lamex_api2/";
            //string ApiKeyHubSpot = "aHVic3BvdGFwcCM3NjU5NWYzYWIzMWY4NGQ1ZTZmNzZjZTMxYTc1MThjOA";


            List<DataToSync> dataToProcess = new List<DataToSync>();

            using (ERPContext context = new ERPContext())
            {
                dataToProcess = context.DataToSync.Where(a => a.Syncronized != true).ToList();
            }

            var items = dataToProcess.Where(a => a.ModelToSync == Model.System.enums.ModelsToSync.Article)
                .Select(b => new DataToSyncVM() { DataToSync_Id = b.Id, OperationId = b.OperatioId }).Distinct().ToList();

            if (items.Count > 0)
                ProcessArticle(items, UrlHubSpot + "products", ApiKeyHubSpot).Wait();


            var Customers = dataToProcess.Where(a => a.ModelToSync == Model.System.enums.ModelsToSync.Customer)
                .Select(b => new DataToSyncVM() { DataToSync_Id = b.Id, OperationId = b.OperatioId }).Distinct().ToList();
            if (Customers.Count > 0)
                ProcessCustomer(Customers, UrlHubSpot + "companies", ApiKeyHubSpot).Wait();


            var Sales = dataToProcess.Where(a => a.ModelToSync == Model.System.enums.ModelsToSync.Sale)
                .Select(b => new DataToSyncVM() { DataToSync_Id = b.Id, OperationId = b.OperatioId }).Distinct().ToList();
            if (Sales.Count > 0)
                SendSalesToHubSpot(Sales, UrlHubSpot + "deals", ApiKeyHubSpot).Wait();

            var pickingList = dataToProcess.Where(a => a.ModelToSync == Model.System.enums.ModelsToSync.PickingList)
               .Select(b => new DataToSyncVM() { DataToSync_Id = b.Id, OperationId = b.OperatioId }).Distinct().ToList();

            if (pickingList.Count > 0)
                SendPickingList(pickingList, UrlHubSpot + "picking", ApiKeyHubSpot).Wait();


            var facturacion = dataToProcess.Where(a => a.ModelToSync == Model.System.enums.ModelsToSync.CFDI_Invoice)
                .Select(b => new DataToSyncVM() { DataToSync_Id = b.Id, OperationId = b.OperatioId }).Distinct().ToList();

            if (facturacion.Count > 0)
                ProcessFacturas(facturacion, UrlHubSpot + "facturacion", ApiKeyHubSpot).Wait();



            var nc = dataToProcess.Where(a => a.ModelToSync == Model.System.enums.ModelsToSync.CFDI_Invoice)
                .Select(b => new DataToSyncVM() { DataToSync_Id = b.Id, OperationId = b.OperatioId }).Distinct().ToList();

            if (nc.Count > 0)
                ProcessNotaCredito(nc, UrlHubSpot + "CreditNote", ApiKeyHubSpot).Wait();








        }
        public static async Task SendSalesToHubSpot(List<DataToSyncVM> IdsToSync, string url, string apikey)
        {
            Console.WriteLine("Empieza la sincronizacion de Ventas....");
            if (IdsToSync == null || IdsToSync.Count <= 0)
                return;

            ERPContext __context = new ERPContext();
            var _IdsToSync = IdsToSync.Select(b => b.OperationId).ToList();
            IEnumerable<Sale> ovData = __context.Sale.Where(a => _IdsToSync.Contains(a.Id))
                .Include(a => a.Company)
                .Include(a => a.Company.CompanyStartFolio)
                .Include(a => a.Warehouse)
                .Include(a => a.User_Seller)
                .Include(a => a.Customer)
                                                    .OrderByDescending(a => a.Folio);
            var Currency = __context.Currency.ToList();


            if (ovData != null && OnlyFIlesCreate_hubSPot)
            {
                try
                {
                    List<SaleOrderVM> ventas = new List<SaleOrderVM>();

                    foreach (var item in ovData.AsParallel())
                        ventas.Add(new SaleOrderVM(item, Currency));



                    string JsonItems = JsonConvert.SerializeObject(ventas, Formatting.Indented);
                    File.WriteAllText(System.IO.Path.Combine(FilesLocation, string.Format("{0:MM_dd_yyyy_H_mm}_Ventas_json.txt", DateTime.Now)), JsonItems);

                    //DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
                }
                catch (Exception e)
                {


                }


                await DeleteDataToSyncAsync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
                //_ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(IdsToSync.Select(a => a.DataToSync_Id).ToList())));
                return;

            }





            //var requestUri = UrlHubSpot+"/deals";
            using (var httpClient = new HttpClient())
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
                      (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                { return true; };
                //var apiKey = "aa8e6670-dd5d-460b-aba5-c40b174fb9a7";

                foreach (var ordenVenta in ovData.AsParallel())
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        try
                        {

                            Console.WriteLine("Procesando venta: " + ordenVenta.Folio);
                            SaleOrderVM SA = new SaleOrderVM(ordenVenta, Currency);
                            string ordenJson = JsonConvert.SerializeObject(SA);

                            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                            {
                                request.Headers.Add("XApiKey", apikey);
                                request.Content = new StringContent(ordenJson, System.Text.Encoding.UTF8, "application/json");

                                using (var response = await httpClient.SendAsync(request))
                                {
                                    var responseContent = await response.Content.ReadAsStringAsync();


                                    _context.DataToSyncLog.Add(new DataToSyncLog()
                                    {
                                        Cat_CompanyId_FK = ordenVenta.Cat_CompanyId_FK,
                                        Success = response.IsSuccessStatusCode,
                                        ModelToSync = Model.System.enums.ModelsToSync.Sale,
                                        OperatioId = ordenVenta.Id,
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Comments = responseContent,
                                        Folio = ordenVenta.Folio.ToString(),
                                        Reprocessed = false

                                    });
                                    Console.WriteLine(responseContent);
                                }
                            }
                        }
                        catch (Exception e)
                        {

                            Console.WriteLine("ocurrio un error " + e.Message);
                            _context.DataToSyncLog.Add(new DataToSyncLog()
                            {
                                Cat_CompanyId_FK = ordenVenta.Cat_CompanyId_FK,
                                Success = false,
                                ModelToSync = Model.System.enums.ModelsToSync.Sale,
                                OperatioId = ordenVenta.Id,
                                Created_Date = DateTime.Now,
                                Created_User = 1,
                                Comments = e.Message,
                                Folio = ordenVenta.Folio.ToString(),
                                Reprocessed = false

                            });
                        }
                        _context.SaveChanges();

                    };
                    await DeleteDataToSyncAsync(ordenVenta.Id);
                    //_ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(ordenVenta.Id)));
                }
            }
            //if (IdsToSync != null)
            //    DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
            // _ = Task.Run(() => Task.FromResult(DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList())));
            if (_IdsToSync.Count < 10)
                await Task.Delay(15000);

        }

        public static async Task SendPickingList(List<DataToSyncVM> IdsToSync, string url, string apikey)
        {

            Console.WriteLine("Empieza la sincronizacion de PickingList....");
            var _IdsToSync = IdsToSync.Select(b => b.OperationId).ToList();
            ERPContext __context = new ERPContext();
            IEnumerable<PickingList> PickingData = __context.PickingList.Where(a =>
           _IdsToSync.Contains(a.Id)).ToList();

            //ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);

            if (PickingData != null && OnlyFIlesCreate_hubSPot)
            {
                try
                {
                    List<PickingVM> pickingVm = new List<PickingVM>();

                    foreach (var item in PickingData.Distinct().AsParallel())
                        pickingVm.Add(new PickingVM(item));

                    string pickingJson = JsonConvert.SerializeObject(pickingVm.Where(a => !string.IsNullOrEmpty(a.Factura)), Formatting.Indented);

                    File.WriteAllText(System.IO.Path.Combine(FilesLocation, string.Format("{0:MM_dd_yyyy_H_mm}_Picking_json.txt", DateTime.Now)), pickingJson);
                }
                catch (Exception e)
                {


                }

                _ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(IdsToSync.Select(a => a.DataToSync_Id).ToList())));
                return;


            }





            using (var httpClient = new HttpClient())
            {
                //var requestUri = "https://micamsalud.com.ar/lamex_api/picking";
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
                   (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                { return true; };

                foreach (var picking in PickingData.AsParallel())
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        try
                        {

                            Console.WriteLine("Procesando Picking: " + picking.Folio);
                            PickingVM pickingVm = new PickingVM(picking);

                            if (string.IsNullOrEmpty(pickingVm.Factura))
                            {
                                Console.WriteLine("picking no tiene factura, se omite la sincronizacion " + pickingVm.FolioPickingList);
                                _context.DataToSyncLog.Add(new DataToSyncLog()
                                {
                                    Cat_CompanyId_FK = picking.Sale.Cat_CompanyId_FK,
                                    Success = false,
                                    ModelToSync = Model.System.enums.ModelsToSync.PickingList,
                                    OperatioId = picking.Id,
                                    Created_Date = DateTime.Now,
                                    Created_User = 1,
                                    Comments = "No cuenta con una Factura, hubspot no aceptan picking list sin factura, se omite la suincronizacion",
                                    Folio = picking.Folio.ToString(),
                                    Reprocessed = false

                                });
                                continue;
                            }

                            // Convertir el objeto PickingVM a JSON individual
                            string pickingObjectJson = JsonConvert.SerializeObject(pickingVm);

                            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                            {

                                request.Headers.Add("XApiKey", apikey);
                                request.Content = new StringContent(pickingObjectJson, System.Text.Encoding.UTF8, "application/json");

                                using (var response = await httpClient.SendAsync(request))
                                {
                                    var responseContent = await response.Content.ReadAsStringAsync();

                                    _context.DataToSyncLog.Add(new DataToSyncLog()
                                    {
                                        Cat_CompanyId_FK = picking.Sale.Cat_CompanyId_FK,
                                        Success = response.IsSuccessStatusCode,
                                        ModelToSync = Model.System.enums.ModelsToSync.PickingList,
                                        OperatioId = picking.Id,
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Comments = responseContent,
                                        Folio = picking.Folio.ToString(),
                                        Reprocessed = false
                                    });
                                    Console.WriteLine(responseContent);
                                    _context.SaveChanges();


                                }
                            }
                        }
                        catch (Exception e)
                        {

                            Console.WriteLine("ocurrio un error " + e.Message);
                            _context.DataToSyncLog.Add(new DataToSyncLog()
                            {
                                Cat_CompanyId_FK = picking.Sale.Cat_CompanyId_FK,
                                Success = false,
                                ModelToSync = Model.System.enums.ModelsToSync.PickingList,
                                OperatioId = picking.Id,
                                Created_Date = DateTime.Now,
                                Created_User = 1,
                                Comments = e.Message,
                                Folio = picking.Folio.ToString(),
                                Reprocessed = false

                            });
                        }
                        _context.SaveChanges();
                    }


                    //_ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(picking.Id)));
                    await DeleteDataToSyncAsync(picking.Id);
                }

            }

            // _ = Task.Run(() => Task.FromResult(DeleteDataToSync( picking.Id)));

            if (_IdsToSync.Count < 10)
                await Task.Delay(15000);

        }

        //credit note
        private static async Task ProcessNotaCredito(List<DataToSyncVM> IdsToSync, string url, string apikey)
        {
            Console.WriteLine("Empieza la sincronizacion de Notas de credito....");

            var _IdsToSync = IdsToSync.Select(b => b.OperationId).Distinct().ToList();


            IEnumerable<CFDI_Invoice> CustomerData = new List<CFDI_Invoice>();
            List<ExchangeRateHistoric> USD = new List<ExchangeRateHistoric>();

            ERPContext _context1 = new ERPContext();

            CustomerData = _context1.CFDI_Invoice.Where(a =>
               a.Cat_SAT_TypeDocumentId_FK == 2 &&
                (a.Cat_SAT_TypeRelationId_FK == 3 || a.Cat_SAT_TypeRelationId_FK == 1)
                && _IdsToSync.Contains(a.Id))
                .ToList();
            USD = _context1.ExchangeRateHistoric.Where(a => a.CurrencyId_FK == 2).ToList();

            if (CustomerData != null && OnlyFIlesCreate_hubSPot)
            {
                try
                {
                    List<int> idsTodelete = new List<int>();
                    List<CreditNoteVM> Lst_creditNoteVM = new List<CreditNoteVM>();

                    foreach (var NotaCredito in CustomerData.Distinct().AsParallel())
                    {
                        List<int> InvoiceIdAPP = NotaCredito.InvoiceRelationNC.Where(w => w.InvoiceId_AP != null).Select(s => s.InvoiceId_AP.Value).ToList();
                        var InvoiceAPP = _context1.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();
                        var InvoiceOri = _context1.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();

                        CreditNoteVM CreditNote = new CreditNoteVM(NotaCredito, USD, InvoiceAPP, InvoiceOri);
                        Lst_creditNoteVM.Add(CreditNote);
                        idsTodelete.Add(NotaCredito.Id);
                    }

                    string notCreditJson = JsonConvert.SerializeObject(Lst_creditNoteVM);

                    File.WriteAllText(System.IO.Path.Combine(FilesLocation, string.Format("{0:MM_dd_yyyy_H_mm}_Nota_credito_json.txt", DateTime.Now)), notCreditJson);
                    DeleteDataToSync(idsTodelete);
                    return;
                }
                catch (Exception e)
                {


                }

                // _ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(IdsToSync.Select(a => a.DataToSync_Id).ToList())));
                return;


            }

            using (var httpClient = new HttpClient())
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
                   (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                { return true; };

                foreach (var NotaCredito in CustomerData.AsParallel())
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        try
                        {
                            Console.WriteLine("Sincronizando NC " + NotaCredito.Folio);
                            List<int> InvoiceIdAPP = NotaCredito.InvoiceRelationNC.Where(w => w.InvoiceId_AP != null).Select(s => s.InvoiceId_AP.Value).ToList();
                            var InvoiceAPP = _context.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();
                            var InvoiceOri = _context.CFDI_Invoice.Where(a => InvoiceIdAPP.Contains(a.Id)).Select(a => a.Company.CompanyStartFolio.PrefixInvoice + a.Folio).FirstOrDefault();

                            CreditNoteVM CreditNote = new CreditNoteVM(NotaCredito, USD, InvoiceAPP, InvoiceOri);

                            string notCreditJson = JsonConvert.SerializeObject(CreditNote);

                            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                            {
                                request.Headers.Add("XApiKey", apikey);
                                request.Content = new StringContent(notCreditJson, System.Text.Encoding.UTF8, "application/json");

                                using (var response = await httpClient.SendAsync(request))
                                {
                                    var responseContent = await response.Content.ReadAsStringAsync();
                                    _context.DataToSyncLog.Add(new DataToSyncLog()
                                    {
                                        Cat_CompanyId_FK = NotaCredito.Cat_CompanyId_FK,
                                        Success = response.IsSuccessStatusCode,
                                        ModelToSync = Model.System.enums.ModelsToSync.CFDI_Invoice,
                                        OperatioId = NotaCredito.Id,
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Comments = responseContent,
                                        Folio = NotaCredito.Folio.ToString(),
                                        Reprocessed = false
                                    });
                                    Console.WriteLine(responseContent);
                                }

                            }
                        }
                        catch (Exception e)
                        {

                            Console.WriteLine("ocurrio un error " + e.Message);
                            _context.DataToSyncLog.Add(new DataToSyncLog()
                            {
                                Cat_CompanyId_FK = NotaCredito.Cat_CompanyId_FK,
                                Success = false,
                                ModelToSync = Model.System.enums.ModelsToSync.CFDI_Invoice,
                                OperatioId = NotaCredito.Id,
                                Created_Date = DateTime.Now,
                                Created_User = 1,
                                Comments = e.Message,
                                Folio = NotaCredito.Folio.ToString(),
                                Reprocessed = false

                            });
                        }
                        // _ = Task.Run(() => Task.FromResult(DeleteDataToSync(NotaCredito.Id)));
                        //_context.DataToSync.Remove(_context.DataToSync.Where(a => a.OperatioId == NotaCredito.Id).FirstOrDefault());
                        _context.SaveChanges();

                        //DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
                    }

                    //_ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(NotaCredito.Id)));
                    await DeleteDataToSyncAsync(NotaCredito.Id);


                }
            }

            //if (IdsToSync != null)
            //{
            //    _ = Task.Run(() => Task.FromResult(DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList())));
            //    _context.SaveChanges();
            //}

            if (_IdsToSync.Count < 10)
                await Task.Delay(15000);
        }

        private static async Task ProcessFacturas(List<DataToSyncVM> IdsToSync, string url, string apikey)
        {
            Console.WriteLine("Empieza la sincronizacion FActuras....");


            var _idsToSync = IdsToSync.Select(b => b.OperationId).ToList();

            IEnumerable<CFDI_Invoice> Cfdi_invoiceData = new List<CFDI_Invoice>();
            decimal MNX = 0, USD = 0;

            ERPContext __context = new ERPContext();
            Cfdi_invoiceData = __context.CFDI_Invoice.Where(a =>
             a.Cat_SAT_TypeDocumentId_FK == 1
               && a.Cat_SAT_TypeRelationId_FK == 6
                 && a.Cat_TypeInvoiceId_FK == 1
                 && ((a.Folio >= 1000 && (a.FromPortalC == false || a.FromPortalC == null)) || a.FromPortalC == true)
             && _idsToSync.Contains(a.Id))
                .Include(a => a.InvoiceRelationAP.Select(s => s.Invoice_NC))
                .Include(a => a.InvoiceStatus)
                .Include(a => a.Customer)
                .Include(a => a.Customer.PaymentTerms)
                .Include(a => a.Company.CompanyStartFolio)
                .Include(a => a.CFDI_InvoiceItem)

                .ToList();

            MNX = __context.Currency.Where(a => a.Id == 1).Select(a => a.ExchangeRate).FirstOrDefault();
            USD = __context.Currency.Where(a => a.Id == 2).Select(a => a.ExchangeRate).FirstOrDefault();




            if (Cfdi_invoiceData != null && OnlyFIlesCreate_hubSPot)
            {
                try
                {
                    List<int> idsTodelete = new List<int>();

                    List<InvoicVM> Lst_InvoicVM = new List<InvoicVM>();

                    foreach (var item in Cfdi_invoiceData.AsParallel())
                    {
                        try
                        {
                            Lst_InvoicVM.Add(new InvoicVM(item, USD, MNX, null, true));
                            idsTodelete.Add(item.Id);
                        }
                        catch (Exception)
                        {

                        }


                    }



                    string JsonItems = JsonConvert.SerializeObject(Lst_InvoicVM, Formatting.Indented);
                    File.WriteAllText(System.IO.Path.Combine(FilesLocation, string.Format("{0:MM_dd_yyyy_H_mm}_Factura_json.txt", DateTime.Now)), JsonItems);
                    DeleteDataToSync(idsTodelete);
                    return;

                }
                catch (Exception e)
                {


                }

            }




            using (var httpClient = new HttpClient())
            {

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
                   (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                { return true; };
                foreach (var invoice in Cfdi_invoiceData.AsParallel())
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        try
                        {
                            Console.WriteLine("Sincronizando factura: " + invoice.Folio);
                            InvoicVM invoiceVM = new InvoicVM(invoice, USD, MNX, null, true);

                            string invoiceJson = JsonConvert.SerializeObject(invoiceVM);

                            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                            {
                                request.Headers.Add("XApiKey", apikey);
                                request.Content = new StringContent(invoiceJson, System.Text.Encoding.UTF8, "application/json");

                                using (var response = await httpClient.SendAsync(request))
                                {
                                    var responseContent = await response.Content.ReadAsStringAsync();

                                    _context.DataToSyncLog.Add(new DataToSyncLog()
                                    {
                                        Cat_CompanyId_FK = invoice.Cat_CompanyId_FK,
                                        Success = response.IsSuccessStatusCode,
                                        ModelToSync = Model.System.enums.ModelsToSync.CFDI_Invoice,
                                        OperatioId = invoice.Id,
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Comments = responseContent,
                                        Folio = invoice.Folio.ToString(),
                                        Reprocessed = false

                                    });
                                    Console.WriteLine(responseContent);
                                }

                            }
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine("ocurrio un error " + e.Message);
                            _context.DataToSyncLog.Add(new DataToSyncLog()
                            {
                                Cat_CompanyId_FK = invoice.Cat_CompanyId_FK,
                                Success = false,
                                ModelToSync = Model.System.enums.ModelsToSync.CFDI_Invoice,
                                OperatioId = invoice.Id,
                                Created_Date = DateTime.Now,
                                Created_User = 1,
                                Comments = e.Message,
                                Folio = invoice.Folio.ToString(),
                                Reprocessed = false

                            });

                        }

                        //_context.DataToSync.Remove(_context.DataToSync.Where(a => a.OperatioId == invoice.Id).FirstOrDefault());

                        _context.SaveChanges();
                    }
                    await DeleteDataToSyncAsync(invoice.Id);
                }
            }

            //if (IdsToSync != null)
            //    DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
            //    _ = Task.Run(() => Task.FromResult(DeleteDataToSync(IdsToSync.Select(a=>a.DataToSync_Id).ToList())));


            if (_idsToSync.Count < 10)
                await Task.Delay(15000);
        }

        private static async Task ProcessArticle(List<DataToSyncVM> IdsToSync, string url, string apikey)
        {
            Console.WriteLine("sincronizando articulos");

            //ERPContext _context = new ERPContext();

            var _IdsToSync = IdsToSync.Select(b => b.OperationId).ToList();

            IEnumerable<Article> aticleData = new List<Article>();

            //ERPContext _Dbcontext = new ERPContext();

            using (ERPContext _Dbcontext = new ERPContext())
            {
                aticleData = _Dbcontext.Article.Where(a => _IdsToSync.Contains(a.Id))
                                            .Include(a => a.Class)
                                            .Include(b => b.SubGroup)
                                            .Include(c => c.SubGroup.Group)
                                            .ToList();
            }







            if (aticleData != null && OnlyFIlesCreate_hubSPot)
            {
                try
                {
                    List<ArticleVM> Lst_ArticleVM = new List<ArticleVM>();

                    foreach (var item in aticleData.AsParallel())
                    {
                        Lst_ArticleVM.Add(new ArticleVM(item));
                    }



                    string JsonItems = JsonConvert.SerializeObject(Lst_ArticleVM, Formatting.Indented);
                    File.WriteAllText(System.IO.Path.Combine(FilesLocation, string.Format("{0:MM_dd_yyyy_H_mm}_Articulo_json.txt", DateTime.Now)), JsonItems);
                    DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
                    return;
                }
                catch (Exception e)
                {


                }


            }


            try
            {
                using (var httpClient = new HttpClient())
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
                   (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                    { return true; };

                    foreach (var article in aticleData.AsParallel())
                    {
                        try
                        {
                            Console.WriteLine("Procesando " + article.Name);
                            string articlJson = JsonConvert.SerializeObject(new ArticleVM(article));

                            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                            {
                                request.Headers.Add("XApiKey", apikey);
                                request.Content = new StringContent(articlJson, System.Text.Encoding.UTF8, "application/json");

                                using (var response = await httpClient.SendAsync(request))
                                {
                                    var responseContent = await response.Content.ReadAsStringAsync();

                                    using (ERPContext _context = new ERPContext())
                                    {
                                        _context.DataToSyncLog.Add(new DataToSyncLog()
                                        {
                                            Cat_CompanyId_FK = article.Cat_CompanyId_FK,
                                            Success = response.IsSuccessStatusCode,
                                            ModelToSync = Model.System.enums.ModelsToSync.Article,
                                            OperatioId = article.Id,
                                            Created_Date = DateTime.Now,
                                            Created_User = 1,
                                            Comments = responseContent,
                                            Folio = article.Code.ToString(),
                                            Reprocessed = false

                                        });



                                    };



                                    Console.WriteLine(responseContent);

                                }
                            }
                        }
                        catch (Exception e)
                        {

                            Console.WriteLine("ocurrio un error " + e.Message);
                            using (ERPContext _context = new ERPContext())
                            {
                                _context.DataToSyncLog.Add(new DataToSyncLog()
                                {
                                    Cat_CompanyId_FK = article.Cat_CompanyId_FK,
                                    Success = false,
                                    ModelToSync = Model.System.enums.ModelsToSync.Article,
                                    OperatioId = article.Id,
                                    Created_Date = DateTime.Now,
                                    Created_User = 1,
                                    Comments = e.Message,
                                    Folio = article.Code.ToString(),
                                    Reprocessed = false

                                });
                            };

                        }
                        //_ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(article.Id)));
                        await DeleteDataToSyncAsync(article.Id);

                    }
                    //_context.SaveChanges();
                }
                //if (IdsToSync != null)
                //    DeleteDataToSync((IdsToSync.Select(a => a.DataToSync_Id).ToList()));
                //_ = Task.Run(() => Task.FromResult(DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList())));
            }
            catch (Exception e)
            {


            }

            if (_IdsToSync.Count < 10)
                await Task.Delay(15000);

        }
        //company
        private static async Task ProcessCustomer(List<DataToSyncVM> IdsToSync, string url, string apikey)
        {


            Console.WriteLine("Empieza la sincronizacion de Clientes....");
            IEnumerable<Customer> CustomerData = new List<Customer>();
            var _IdsToSync = IdsToSync.Select(b => b.OperationId).ToList();

            using (ERPContext _context = new ERPContext())
            {
                CustomerData = _context.Customer.Where(a => _IdsToSync.Contains(a.Id))
                    .Include(a => a.PaymentTerms)
                    .Include(a => a.City)
                    .Include(a => a.City.State)
                    .Include(a => a.City.State.Country)
                    .Include(a => a.CustomerType)
                    .Include(a => a.User)
                    .Include(a => a.Region)
                    .ToList();
            };





            if (CustomerData != null && OnlyFIlesCreate_hubSPot)
            {
                try
                {
                    List<CustomerVM> Lst_CustomerVM = new List<CustomerVM>();

                    foreach (var item in CustomerData.AsParallel())
                    {
                        Lst_CustomerVM.Add(new CustomerVM(item));
                    }


                    string JsonItems = JsonConvert.SerializeObject(Lst_CustomerVM, Formatting.Indented);
                    File.WriteAllText(System.IO.Path.Combine(FilesLocation, string.Format("{0:MM_dd_yyyy_H_mm}_CLiente_json.txt", DateTime.Now)), JsonItems);
                    DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
                    return;
                }
                catch (Exception e)
                {


                }

            }




            using (var httpClient = new HttpClient())
            {
                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
                   (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                { return true; };
                foreach (var customer in CustomerData.AsParallel())
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        try
                        {
                            Console.WriteLine("sincronizando cliente " + customer.Name);
                            string csutomerJson = JsonConvert.SerializeObject(new CustomerVM(customer));


                            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                            {
                                request.Headers.Add("XApiKey", apikey);
                                request.Content = new StringContent(csutomerJson, System.Text.Encoding.UTF8, "application/json");

                                using (var response = await httpClient.SendAsync(request))
                                {
                                    var responseContent = await response.Content.ReadAsStringAsync();
                                    _context.DataToSyncLog.Add(new DataToSyncLog()
                                    {
                                        Cat_CompanyId_FK = customer.Cat_CompanyId_FK,
                                        Success = response.IsSuccessStatusCode,
                                        ModelToSync = Model.System.enums.ModelsToSync.Customer,
                                        OperatioId = customer.Id,
                                        Created_Date = DateTime.Now,
                                        Created_User = 1,
                                        Comments = responseContent,
                                        Folio = customer.Code,
                                        Reprocessed = false

                                    });
                                    Console.WriteLine(responseContent);
                                }
                            }
                        }
                        catch (Exception e)
                        {

                            Console.WriteLine("ocurrio un error " + e.Message);
                            _context.DataToSyncLog.Add(new DataToSyncLog()
                            {
                                Cat_CompanyId_FK = customer.Cat_CompanyId_FK,
                                Success = false,
                                ModelToSync = Model.System.enums.ModelsToSync.Customer,
                                OperatioId = customer.Id,
                                Created_Date = DateTime.Now,
                                Created_User = 1,
                                Comments = e.Message,
                                Folio = customer.Code.ToString(),
                                Reprocessed = false

                            });
                        }
                        _context.SaveChanges();
                    }
                    //_ = Task.Run(() => Task.FromResult(DeleteDataToSyncAsync(customer.Id)));
                    await DeleteDataToSyncAsync(customer.Id);
                }
            }
            //if (IdsToSync != null)
            //     DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList());
            //_ = Task.Run(() => Task.FromResult(DeleteDataToSync(IdsToSync.Select(a => a.DataToSync_Id).ToList())));
            if (_IdsToSync.Count < 10)
                await Task.Delay(15000);
        }

        private static void DeleteDataToSync(List<int> DataToSyncId)
        {

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var dataTodelete = _context.DataToSync.Where(a => DataToSyncId.Contains(a.Id)).ToList();

                    if (dataTodelete != null && dataTodelete.Count > 0)
                    {
                        _context.DataToSync.RemoveRange(dataTodelete);
                        _context.SaveChanges();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error al eliminar");
                Console.WriteLine(e.Message);
            }



        }

        private static async Task DeleteDataToSyncAsync(List<int> DataToSyncId)
        {

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var dataTodelete = _context.DataToSync.Where(a => DataToSyncId.Contains(a.Id)).ToList();

                    if (dataTodelete != null && dataTodelete.Count > 0)
                    {
                        _context.DataToSync.RemoveRange(dataTodelete);
                        _context.SaveChanges();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error al eliminar");
                Console.WriteLine(e.Message);
            }



        }

        private static async Task DeleteDataToSyncAsync(int OperatioId)
        {

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var dataTodelete = _context.DataToSync.Where(a => a.OperatioId == OperatioId).ToList();

                    if (dataTodelete != null && dataTodelete.Count > 0)
                    {
                        _context.DataToSync.RemoveRange(dataTodelete);
                        _context.SaveChanges();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error al eliminar");
                Console.WriteLine(e.Message);
            }



        }
        #endregion

        #region private 

        public class DataToSyncVM
        {
            public int DataToSync_Id { get; set; }
            public int OperationId { get; set; }

            public DataToSyncVM() { }
        }

        public static bool AcceptAllCertifications(object sender, X509Certificate certification, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
        #endregion

    }
}
