using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales.POS;
using ITNS.ERP.Services.Stamped.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace ITNS.ERP.Services.Invoices
{
    //Operation to expose
    #region Interfaces
    public interface IInvoiceCancelToProcesService
    {
        void SyncCancelInvoiceSAT(int CompanyId);

        //ValidacionCFDISATService.Acuse GetStatusInvoiceFromSAT(string EmisorRFC, string ReceptorRFC, decimal TotalFactura, string UUIDFactura, string SelloFactura);
    }
    #endregion
    public class InvoiceCancelToProcesService: IInvoiceCancelToProcesService
    {
        #region Properties
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItemTaxes> _InvoiceItemTaxesRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;
        private readonly IEntityBaseRepository<PickingListItem> _PickingListItemRepository;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSItems> _SA_POSItemsRepository;
        private readonly IEntityBaseRepository<SA_POSInvoice> _SA_POSInvoiceRepository;
        private readonly IEntityBaseRepository<SA_POSPayJoyBalance> _SA_POSPayJoyBalanceRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<CFDI_TransactionInvoice> _CFDI_TransactionInvoice;
        protected readonly IUnitOfWork _unitOfWork;

        #endregion

        #region Constructor
        public InvoiceCancelToProcesService(
            IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<CFDI_InvoiceItemTaxes> InvoiceItemTaxesRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SaleItem> SaleItemRepository
             , IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<PickingListItem> PickingListItemRepository
            , IEntityBaseRepository<SA_POS> SA_POSRepository
             , IEntityBaseRepository<SA_POSItems> SA_POSItemsRepository
            , IEntityBaseRepository<SA_POSInvoice> SA_POSInvoiceRepository
            , IEntityBaseRepository<SA_POSPayJoyBalance> SA_POSPayJoyBalanceRepository
             , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<CFDI_TransactionInvoice> CFDI_TransactionInvoice
            , IUnitOfWork unitOfWork
            )
        {
            _unitOfWork = unitOfWork;
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _InvoiceItemTaxesRepository = InvoiceItemTaxesRepository;
            _ParameterRepository = ParameterRepository;
            _CurrencyRepository = CurrencyRepository;
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _PickingListRepository = PickingListRepository;
            _PickingListItemRepository = PickingListItemRepository;

            _SA_POSRepository = SA_POSRepository;
            _SA_POSItemsRepository = SA_POSItemsRepository;
            _SA_POSInvoiceRepository = SA_POSInvoiceRepository;
            _SA_POSPayJoyBalanceRepository = SA_POSPayJoyBalanceRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _CFDI_TransactionInvoice = CFDI_TransactionInvoice;
        }



        #endregion
        #region Actions
        public void SyncCancelInvoiceSAT(int CompanyId)
        {
            var InvoicesToSync = _InvoiceRepository.FindBy(a => a.InvoiceStatusId_FK == 9 && a.Cat_CompanyId_FK == CompanyId).Include(a => a.InvoiceRelationAP).ToList();

            if (InvoicesToSync.Count == 0)
                return;

            var DataPatxml = _ParameterRepository.GetSingle(a => a.Category == "Invoice" && a.Name == "RouteInvoiceFiles");
            string PathXML = "";
            if (DataPatxml == null)
            {
                //AddLog2("No se encontro el parametro RouteInvoiceFiles en la DB");
                return;
            }

            string PathInvoices = AppDomain.CurrentDomain.BaseDirectory;
            PathInvoices = PathInvoices.Replace("bin", "") + DataPatxml.Value.Replace("~", "");

            if (!System.IO.Directory.Exists(PathInvoices))
            {
                //AddLog2("No se econtro la ruta de los archivos: " + PathInvoices);
                return;
            }

            Comprobante comprobante = new Comprobante();


            foreach (var item in InvoicesToSync)
            {
                PathXML = Path.Combine(PathInvoices, item.Cat_CompanyId_FK.ToString(), item.SAT_TypeDocument.Name, item.Folio.ToString(), string.Format("{0}_Timbrado.xml", item.Folio));
                if (!System.IO.File.Exists(PathXML))
                {
                    //AddLog2(String.Format("el sig xml no se puede encuentra en el sistema {0}", PathXML));
                    continue;
                }

                string EmisorRFC = "", ReceptorRFC = "", Sello = "";
                decimal CTotal = 0;

                XMlToClassCFDI _XMlToClassCFDI = new XMlToClassCFDI(item.CurrentCfdiVersion, PathXML, false);

                switch (item.CurrentCfdiVersion)
                {
                    case Model.System.enums.CfdiVersion.cfdi_33:
                        var DataCfdi33 = _XMlToClassCFDI.GetDataCfdi_33();

                        ReceptorRFC = DataCfdi33.Receptor.Rfc;
                        Sello = DataCfdi33.Sello;
                        CTotal = DataCfdi33.Total;
                        EmisorRFC = DataCfdi33.Emisor.Rfc;
                        break;
                    case Model.System.enums.CfdiVersion.cfdi_40:
                        var DataCfdi40 = _XMlToClassCFDI.GetDataCfdi_40();

                        ReceptorRFC = DataCfdi40.Receptor.Rfc;
                        Sello = DataCfdi40.Sello;
                        CTotal = DataCfdi40.Total;
                        EmisorRFC = DataCfdi40.Emisor.Rfc;
                        break;
                }

                //ERP.Services.ValidacionCFDISATService.Acuse acuse = GetStatusInvoiceFromSAT(EmisorRFC, ReceptorRFC, CTotal, item.UUID, Sello);

                //if (acuse == null)
                //    continue;


                //switch (acuse.EstatusCancelacion)
                //{
                //    case "En proceso":
                //        break;

                //    case "Plazo vencido":
                //    case "Solicitud rechazada":
                //    case "Cancelado sin aceptación":
                //    case "Cancelado con aceptación":

                //        if (acuse.Estado == "Vigente")//No se cancelo
                //            ProcesarFacturaNoCancelada(item,out bool Success, out string Message);
                //        else//Cfdi Cancelado
                //            ProcesarFacturaCancelada(item);

                //        break;




                //}


            }
        }

        //public ERP.Services.ValidacionCFDISATService.Acuse GetStatusInvoiceFromSAT(string EmisorRFC, string ReceptorRFC, decimal TotalFactura, string UUIDFactura, string SelloFactura)
        //{
        //    ERP.Services.ValidacionCFDISATService.Acuse acuse = new ERP.Services.ValidacionCFDISATService.Acuse();
        //    try
        //    {
        //        ERP.Services.ValidacionCFDISATService.ConsultaCFDIServiceClient consultaCFDI = new ERP.Services.ValidacionCFDISATService.ConsultaCFDIServiceClient();

        //        StringBuilder sbExpresionImpresa = new StringBuilder();

        //        sbExpresionImpresa.Append("re=");
        //        sbExpresionImpresa.Append(EmisorRFC);
        //        sbExpresionImpresa.Append("&rr=");
        //        sbExpresionImpresa.Append(ReceptorRFC);
        //        sbExpresionImpresa.Append("&tt=");
        //        sbExpresionImpresa.Append(TotalFactura);
        //        sbExpresionImpresa.Append("&id=");
        //        sbExpresionImpresa.Append(UUIDFactura);
        //        sbExpresionImpresa.Append("&fe=");
        //        sbExpresionImpresa.Append(SelloFactura.Substring(SelloFactura.Length - 8));

        //        acuse = consultaCFDI.Consulta(sbExpresionImpresa.ToString());
        //    }
        //    catch(Exception e)
        //    {
        //    }

        //    return acuse;

        //}


        #endregion

        #region Private
        private void ProcesarFacturaCancelada(Model.CFDI_Invoice cFDI)
        {
            cFDI.Modified_Date = DateTime.Now;
            cFDI.Modified_User = 1;



            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    cFDI.InvoiceStatusId_FK = 9;

                    switch (cFDI.Cat_TypeInvoiceId_FK)
                    {
                        case 1:///Cancelacion de factura
                            if (cFDI.ImmediateTaxCancellation == false)
                            {
                                if (cFDI.SA_POSInvoice != null && cFDI.SA_POSInvoice.Count>0)//POS
                                {
                                    var PosInvoicedId = cFDI.SA_POSInvoice.Select(a => a.SA_POSId_FK).ToList();

                                    string QueryUpdateSql = string.Format("UPDATE Tb_SA_POS SET Invoiced=0, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", PosInvoicedId));
                                    Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        { "UserId", 1 },
                                    };


                                    int posInvoiced = _SA_POSRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters);

                                    var PosInvoicedToRemove = cFDI.SA_POSInvoice.ToList();
                                    _SA_POSInvoiceRepository.RemoveRange(PosInvoicedToRemove);

                                    if (cFDI.SA_POSPayJoyBalance != null)//conciliaciopn payjoy
                                    {
                                        foreach (var POSPayJoyBalance in cFDI.SA_POSPayJoyBalance)
                                        {
                                            POSPayJoyBalance.Modified_Date = DateTime.Now;
                                            POSPayJoyBalance.Modified_User = 1;
                                            POSPayJoyBalance.CFDI_InvoiceId_FK = null;
                                            _SA_POSPayJoyBalanceRepository.Edit(POSPayJoyBalance);
                                        }

                                        var FirtsPJBalance = cFDI.SA_POSPayJoyBalance.First();

                                        if (FirtsPJBalance != null)
                                        {
                                            if (FirtsPJBalance.CFDI_InvoiceId_FK == null && FirtsPJBalance.CFDI_InvoicePACComissionId_FK == null && FirtsPJBalance.CFDI_InvoicePOCommisionId_FK == null)
                                                FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.Conciliado;
                                            else
                                                FirtsPJBalance.Status = Model.System.enums.Sales.POS.PayJoyBalanceStatus.FacturadoParcial;

                                            FirtsPJBalance.Modified_Date = DateTime.Now;
                                            FirtsPJBalance.Modified_User = 1;
                                            _SA_POSPayJoyBalanceRepository.Edit(FirtsPJBalance);
                                        }
                                    }
                                    _InvoiceRepository.Edit(cFDI);
                                    _unitOfWork.Commit();
                                }
                                else
                                {
                                    ///ventas por picking, ventas sellercenter,ventas por proyecto
                                    ///

                                    foreach (var cfdiItems in cFDI.CFDI_InvoiceItem)
                                    {

                                        switch (cfdiItems.PickingListItem.SaleItem.Sale.Sys_TypeSaleId_FK)
                                        {
                                            case 1: //venta por producto
                                            case 4://Nota de salida
                                                cfdiItems.PickingListItem.SaleItem.Sale.SA_StatusId_FK = 4;
                                                if (cfdiItems.PickingListItem.Kit)
                                                {
                                                    cfdiItems.PickingListItem.SaleItem.QuantityPickingList = 0;
                                                }
                                                else
                                                {
                                                    cfdiItems.PickingListItem.SaleItem.QuantityPickingList -= cfdiItems.PickingListItem.AssortedQuantity.Value;
                                                }
                                                _SaleRepository.Edit(cfdiItems.PickingListItem.SaleItem.Sale);
                                                _SaleItemRepository.Edit(cfdiItems.PickingListItem.SaleItem);
                                                _unitOfWork.Commit();
                                                #region Inventario
                                                if (cfdiItems.PickingListItem.Kit)
                                                {
                                                    foreach (var itemList in cfdiItems.PickingListItem.PickingList.PickingListItem)
                                                    {
                                                        foreach (var itemLot in itemList.PickingListItemLot)
                                                        {

                                                            #region Inventario Fisico
                                                            var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                                            if (LotFisico != null)
                                                            {
                                                                LotFisico.CurrentQuantity += itemLot.Quantity;
                                                                LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                                                LotFisico.Finished = false;
                                                                _Warehouse_LotItemRepository.Edit(LotFisico);
                                                            }

                                                            #region Historico de movimientos
                                                            decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                                                            Warehouse_Historical _Historical = new Warehouse_Historical();
                                                            
                                                          _Historical.SyncAddWarehouseHistorical( LotFisico, 13, cFDI.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, 1, cFDI.Folio, (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity), AverageCost, AverageCost);
                                                            _Warehouse_HistoricalRepository.Add(_Historical);

                                                            #endregion
                                                            #endregion
                                                            _unitOfWork.Commit();
                                                        }
                                                    }
                                                }
                                                else
                                                if (cfdiItems.PickingListItem.PickingListItemLot != null)
                                                {
                                                    foreach (var itemLot in cfdiItems.PickingListItem.PickingListItemLot)
                                                    {

                                                        #region Inventario Fisico
                                                        var LotFisico = _Warehouse_LotItemRepository.FindBy(a => a.Id == itemLot.WHS_WarehouseLotItemId_FK).FirstOrDefault();
                                                        if (LotFisico != null)
                                                        {
                                                            LotFisico.CurrentQuantity += itemLot.Quantity;
                                                            LotFisico.Warehouse_Lot.WarehouseItem.Quantity += itemLot.Quantity;
                                                            LotFisico.Finished = false;
                                                            _Warehouse_LotItemRepository.Edit(LotFisico);
                                                        }

                                                        #region Historico de movimientos
                                                        decimal AverageCost = LotFisico.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                                        Warehouse_Historical _Historical = new Warehouse_Historical();
                                                        _Historical.SyncAddWarehouseHistorical(LotFisico, 13, cFDI.Id, (LotFisico.CurrentQuantity - itemLot.Quantity), itemLot.Quantity, true, 1, cFDI.Folio, (LotFisico.Warehouse_Lot.WarehouseItem.Quantity - itemLot.Quantity), AverageCost, AverageCost);
                                                        _Warehouse_HistoricalRepository.Add(_Historical);

                                                        #endregion
                                                        #endregion
                                                        _unitOfWork.Commit();
                                                    }
                                                }
                                                #endregion
                                                break;
                                            case 2: //venta por proyecto
                                                cfdiItems.PickingListItem.Invoiced = false;
                                                cfdiItems.PickingListItem.PickingList.Invoiced = false;
                                                _PickingListItemRepository.Edit(cfdiItems.PickingListItem);
                                                _PickingListRepository.Edit(cfdiItems.PickingListItem.PickingList);


                                                break;
                                        }

                                    }
                                }
                            }


                            break;
                        case 2://NOta de Credito Financiera

                            int? InvoiceId_AP_Fi = cFDI.InvoiceRelationNC.FirstOrDefault().InvoiceId_AP;

                            if (InvoiceId_AP_Fi == null)
                                return;


                            var FacturaAP = _InvoiceRepository.GetSingle(a => a.Id == InvoiceId_AP_Fi);

                            if (FacturaAP != null && FacturaAP.Id > 0)
                            {
                                FacturaAP.ToPay += cFDI.Total;

                                if (FacturaAP.BankTransaction.Any())
                                    FacturaAP.InvoiceStatusId_FK = 6; ///se Pasa a Pago parcial
                                else
                                    FacturaAP.InvoiceStatusId_FK = 1;   ///se Pasa a Inicial
                            }
                            _InvoiceRepository.Edit(FacturaAP);
                            break;
                        case 3: //Cancelacion NC devolucion
                        case 4://Cancelacion de Factura de Anticipo
                        case 5://cancelacion de Factura Servicio
                        case 7://FActura de Traslado
                               //para  la Factura manual, solo se le cambia el status a cancelado 

                            //facturas de comision payjoy, se libera y cambia de status de la concliacion
                            if (cFDI.SA_POSPJB_PACommission != null && cFDI.SA_POSPJB_PACommission.Count() > 0)
                            {



                                var FirtsPJBalance = cFDI.SA_POSPJB_PACommission.First();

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

                                    string QueryUpdateSql = string.Format("UPDATE Tb_SA_POSPayJoyBalanceItems SET Status=@StatusId, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));
                                    Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        {"StatusId", (int)PayJoyBalanceItemStatus.Reconciled },
                                        { "UserId", 1 },
                                    };
                                    int ItemsToUpdated = _SA_POSPayJoyBalanceRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters);

                                    FirtsPJBalance.Modified_Date = DateTime.Now;
                                    FirtsPJBalance.Modified_User = 1;
                                    _SA_POSPayJoyBalanceRepository.Edit(FirtsPJBalance);
                                }

                            }

                            if (cFDI.SA_POSPJB_POCommission != null && cFDI.SA_POSPJB_POCommission.Count > 0)
                            {
                                var FirtsPJBalance = cFDI.SA_POSPJB_POCommission.First();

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

                                    string QueryUpdateSql = string.Format("UPDATE Tb_SA_POSPayJoyBalanceItems SET Status=@StatusId, Modified_Date=(SELECT GETDATE()), Modified_User=@UserId WHERE Id IN ({0})", string.Join(", ", ItemsToUpdateStatus));
                                    Dictionary<string, object> Parameters = new Dictionary<string, object>
                                    {
                                        {"StatusId", (int)PayJoyBalanceItemStatus.Reconciled },
                                        { "UserId", 1 },
                                    };
                                    int ItemsToUpdated = _SA_POSRepository.ExecuteSqlCommand(QueryUpdateSql, Parameters);


                                    _SA_POSPayJoyBalanceRepository.Edit(FirtsPJBalance);
                                }
                            }


                            break;
                        case 6: ///cancelacion de Pagos
                            if (cFDI.BankTransaction.Count() > 0)
                            {
                                int IdBanck = cFDI.BankTransaction.FirstOrDefault().Id;
                                BankTransaction BT = _BankTransactionRepository.GetSingle(a => a.Id == IdBanck);

                                BT.CFDI_Invoice.Total = BT.Deposit;
                                BT.CFDI_Invoice.ExchangeRate = BT.CFDI_Invoice.Currency.ExchangeRate == 1 ? 1 : BT.ExchangeRate.Value;

                                foreach (var Inv in BT.TransactionInvoice)
                                {
                                    Inv.Invoice.ToPay = Inv.Invoice.ToPay + Inv.Amount;
                                    if (Inv.Invoice.ToPay >= Inv.Invoice.Total)
                                        Inv.Invoice.InvoiceStatusId_FK = 1;
                                    else
                                        Inv.Invoice.InvoiceStatusId_FK = 6;
                                }

                                BT.Bank.Balance -= BT.Deposit;
                                var RCFDI_TransactionInvoice = _CFDI_TransactionInvoice.FindBy(a => a.Bk_BankTransactionId_FK == BT.Id);

                                // foreach (var itemT in RCFDI_TransactionInvoice)
                                //    context.CFDI_TransactionInvoice.Remove(itemT);

                                _CFDI_TransactionInvoice.RemoveRange(RCFDI_TransactionInvoice);
                                //context.BankTransaction.Remove(BT);
                                _BankTransactionRepository.Delete(BT);

                            }
                            break;
                    }

                    _InvoiceRepository.Edit(cFDI);
                    _unitOfWork.Commit();
                    scope.Complete();
                }

            }
            catch (Exception ex)
            {

                cFDI.InvoiceStatusId_FK = 10;
                _InvoiceRepository.Edit(cFDI);
                _unitOfWork.Commit();
            }

        }

        private void ProcesarFacturaNoCancelada(Model.CFDI_Invoice cfdi, out bool Success, out string Message)
        {
            Message = "";
            try
            {
                switch (cfdi.Cat_TypeInvoiceId_FK)
                {
                    case 1:///Cancelacion de factura
                        if (cfdi.ImmediateTaxCancellation)
                            cfdi.InvoiceStatusId_FK = 15;///no aceptaron la cancelacion pero el producto ya se regreso al alamcen
                        else
                            cfdi.InvoiceStatusId_FK = 1;

                        break;
                    case 2://NOta de Credito Financiera
                    case 3: //Cancelacion NC devolucion
                    case 4://Cancelacion de Factura de Anticipo
                    case 5://cancelacion de Factura Servicio
                    case 6: ///cancelacion de Pagos
                        cfdi.InvoiceStatusId_FK = 1;
                        cfdi.StatusCancelPolicy = null;
                        break;
                }

                cfdi.Modified_Date = DateTime.Now;
                cfdi.Modified_User = 1;//Admin
                _InvoiceRepository.Edit(cfdi);
                Success = true;
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }

        }
      
        #endregion
    }
    public static class EntitiesClass
    {
        public static void SyncAddWarehouseHistorical(this Warehouse_Historical wh, Warehouse_LotItem wli, int TypeMovementId, int OperationId, decimal Initial, decimal Movement, bool Sum, int UserId, int Folio, decimal GeneralInitial, decimal CurrentAverageCost, decimal NewAverageCost, string ExtraInfo = "")
        {
            wh.WHS_WarehouseLotItemId_FK = wli.Id;
            wh.Sys_HistoricalTypeMovementId_FK = TypeMovementId;
            wh.OperationId = OperationId;
            wh.Folio = Folio;
            wh.Initial = Initial;
            wh.GeneralInitial = GeneralInitial;
            wh.CurrentAverageCost = CurrentAverageCost;
            wh.NewAverageCost = NewAverageCost;
            wh.Ubication = wli.Warehouse_Ubication == null ? "" : (wli.Warehouse_Ubication.Ubication_X + wli.Warehouse_Ubication.Ubication_Y + wli.Warehouse_Ubication.Ubication_Z);
            wh.ExtraInfo = ExtraInfo;

            if (Sum)
            {
                wh.Movement = Movement;
                wh.Balance = Initial + Movement;
                wh.GeneralBalance = GeneralInitial + Movement;
            }
            else
            {
                wh.Movement = -(Movement);
                wh.Balance = Initial - Movement;
                wh.GeneralBalance = GeneralInitial - Movement;
            }

            wh.Created_Date = DateTime.Now;
            wh.Created_User = UserId;
        }

    }
}
