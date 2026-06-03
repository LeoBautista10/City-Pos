using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.ETL.DatabaseConfig;
using ITNS.ERP.Services.ReportsServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BenGribaudoLLC.IEnumerableHelpers.DataReaderAdapter;
using System.Diagnostics;

namespace ITNS.ERP.Services.ETL.Services
{
    public interface ILmxETLServices
    {
        void Logistic();
        void Customer();
        void HistoricInvoices();
        void InvoiceiItemSpecificCostLot(int MonthsToDelete = 6);
        void OrderItem(int MonthsToDelete=6);
        void CxC();
        void Sale(int MonthsToDelete = 6);
        void InventoryDetail();
        void Items();
        void InventoryByDate();
        void PurchaseOrderItems();
        //void ResumeLedgerVentas();
        void LedgerAndOtherExpenses();
        void OCByProducto(int MonthsToDelete=12);
        void HistoricMovements();
    }
   public class LmxETLServices : ILmxETLServices
    {
        #region Properties
       private readonly int CompanyId = 1;//lmx
        private string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DB_ETL"].ConnectionString;
        private readonly IReportService _ReportService;
        private readonly IUnitOfWork _unitOfWork;
        public readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly bool _DeleteDataFromPreviousMonths ;
        #endregion

        #region Constructor

        public LmxETLServices(IReportService ReportService,IUnitOfWork unitOfWork, IEntityBaseRepository<Company> CompanyRepository)
        {
            _unitOfWork = unitOfWork;
            _CompanyRepository = CompanyRepository;
            _ReportService = ReportService;
            string DeleteData = System.Configuration.ConfigurationManager.AppSettings["ETL_DeleteDataFromPreviousMonths"] ?? "false";
            _DeleteDataFromPreviousMonths = bool.Parse(DeleteData);
        }
        #endregion

        public void Customer()
        {
         
            int CompanyId = 1;
            var CustomersData = _ReportService.GetCustomers(CompanyId);
            CustomersData.ToList();

            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            var transaction = connection.BeginTransaction();


           


            try
            {

                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlCommand command = new SqlCommand(
                       "DELETE FROM dbo.Customers",
                       connection,
                       transaction))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }
                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, transaction))
                {
                    bulkCopy.ColumnMappings.Add("Code", "Code");
                    bulkCopy.ColumnMappings.Add("RFC", "RFC");
                    bulkCopy.ColumnMappings.Add("Name", "Name");
                    bulkCopy.ColumnMappings.Add("LegalName", "LegalName");
                    bulkCopy.ColumnMappings.Add("Currency", "Currency");
                    bulkCopy.ColumnMappings.Add("Seller", "Seller");
                    bulkCopy.ColumnMappings.Add("PaymentMethodCode", "PaymentMethodCode");
                    bulkCopy.ColumnMappings.Add("PaymentMethod", "PaymentMethod");
                    bulkCopy.ColumnMappings.Add("WayToPayCode", "WayToPayCode");
                    bulkCopy.ColumnMappings.Add("WayToPay", "WayToPay");
                    bulkCopy.ColumnMappings.Add("UseOfCFDICode", "UseOfCFDICode");
                    bulkCopy.ColumnMappings.Add("UseOfCFDI", "UseOfCFDI");
                    bulkCopy.ColumnMappings.Add("TaxRegimeCode", "TaxRegimeCode");
                    bulkCopy.ColumnMappings.Add("TaxRegime", "TaxRegime");
                    bulkCopy.ColumnMappings.Add("CreditDays", "CreditDays");
                    bulkCopy.ColumnMappings.Add("CreditLimit", "CreditLimit");
                    bulkCopy.ColumnMappings.Add("CreditInvoiced", "CreditInvoiced");
                    bulkCopy.ColumnMappings.Add("CreditUsed", "CreditUsed");
                    bulkCopy.ColumnMappings.Add("CreditAvailable", "CreditAvailable");
                    bulkCopy.ColumnMappings.Add("CreditExceeded", "CreditExceeded");
                    bulkCopy.ColumnMappings.Add("Country", "Country");
                    bulkCopy.ColumnMappings.Add("State", "State");
                    bulkCopy.ColumnMappings.Add("City", "City");
                    bulkCopy.ColumnMappings.Add("Street", "Street");
                    bulkCopy.ColumnMappings.Add("OutdoorNumber", "OutdoorNumber");
                    bulkCopy.ColumnMappings.Add("InteriorNumber", "InteriorNumber");
                    bulkCopy.ColumnMappings.Add("Colony", "Colony");
                    bulkCopy.ColumnMappings.Add("PostalCode", "PostalCode");
                    bulkCopy.ColumnMappings.Add("Email", "Email");
                    bulkCopy.ColumnMappings.Add("Foreign", "Foreign");
                    bulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");
                    bulkCopy.ColumnMappings.Add("Region", "Region");
                    bulkCopy.ColumnMappings.Add("CustomerType", "CustomerType");
                    bulkCopy.ColumnMappings.Add("Active", "Active");
                    bulkCopy.ColumnMappings.Add("AutomaticInvoice", "AutomaticInvoice");
                    bulkCopy.ColumnMappings.Add("Suspended", "Suspended");
                    bulkCopy.ColumnMappings.Add("SuspendedOVRequerid", "SuspendedOVRequerid");
                    bulkCopy.ColumnMappings.Add("SuspendedBilling", "SuspendedBilling");


                    bulkCopy.DestinationTableName = "dbo.Customers";
                    var reader = CustomersData.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                transaction.Commit();


               

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                transaction.Rollback();
            }
            finally
            {
                transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }


        }
        public void Logistic()
        {
            string TableName = "dbo.Logistics";
        

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now.AddMonths(2);

          
        
            //var transaction = connection.BeginTransaction();

            try
            {
                var LogisticData = _ReportService.GetLogist(CompanyId, DateStart, DateEnd);
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                      "DELETE FROM " + TableName,
                      connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {

                        bulkCopy.ColumnMappings.Add("Status", "Status");
                        bulkCopy.ColumnMappings.Add("OnTime", "OnTime");
                        bulkCopy.ColumnMappings.Add("PO_Folio", "PO_Folio");
                        bulkCopy.ColumnMappings.Add("Item", "Item");
                        bulkCopy.ColumnMappings.Add("ItemCode", "ItemCode");
                        bulkCopy.ColumnMappings.Add("INC_PO", "INC_PO");
                        bulkCopy.ColumnMappings.Add("SalesOrder", "SalesOrder");
                        bulkCopy.ColumnMappings.Add("SO_CommitmentDate", "SO_CommitmentDate");
                        bulkCopy.ColumnMappings.Add("CustomsAgent", "CustomsAgent");
                        bulkCopy.ColumnMappings.Add("RequiredDate", "RequiredDate");
                        bulkCopy.ColumnMappings.Add("Provider", "Provider");
                        bulkCopy.ColumnMappings.Add("TypeLogistic", "TypeLogistic");
                        bulkCopy.ColumnMappings.Add("PortOrigin", "PortOrigin");
                        bulkCopy.ColumnMappings.Add("Week_ETD", "Week_ETD");
                        bulkCopy.ColumnMappings.Add("ETD_Start", "ETD_Start");
                        bulkCopy.ColumnMappings.Add("ETD_End", "ETD_End");
                        bulkCopy.ColumnMappings.Add("ATD", "ATD");
                        bulkCopy.ColumnMappings.Add("Naviera", "Naviera");
                        bulkCopy.ColumnMappings.Add("PortDestination", "PortDestination");
                        bulkCopy.ColumnMappings.Add("ETAWeek", "ETAWeek");
                        bulkCopy.ColumnMappings.Add("ETA_Start", "ETA_Start");
                        bulkCopy.ColumnMappings.Add("ETA", "ETA");
                        bulkCopy.ColumnMappings.Add("ATA", "ATA");
                        bulkCopy.ColumnMappings.Add("Container", "Container");
                        bulkCopy.ColumnMappings.Add("BL", "BL");
                        bulkCopy.ColumnMappings.Add("Booking", "Booking");
                        bulkCopy.ColumnMappings.Add("Seal_numbers", "Seal_numbers");
                        bulkCopy.ColumnMappings.Add("Destination", "Destination");
                        bulkCopy.ColumnMappings.Add("UserManager", "UserManager");
                        bulkCopy.ColumnMappings.Add("LC_INC", "LC_INC");
                        bulkCopy.ColumnMappings.Add("Comment", "Comment");
                        bulkCopy.ColumnMappings.Add("Date_Delivery", "Date_Delivery");


                        bulkCopy.DestinationTableName = TableName;
                        var reader = LogisticData.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }

                    

              
               
                


            

            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Logistic");
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);
            }
          

          
        }

        public void HistoricInvoices()
        {

            int CompanyId = 1;
            string TableName = "dbo.HistoricInvoices";
            DateTime DateStart = new DateTime(2020, 08, 01);

            if (_DeleteDataFromPreviousMonths)
                DateStart = DateTime.Now.AddMonths(-12);

            DateTime DateEnd = DateTime.Now.AddMonths(2);

            var HistoricInvoicesData = _ReportService.GetHistoricInvoices(CompanyId, DateStart, DateEnd);
            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {
                #region delete Logistic Data
                if (_DeleteDataFromPreviousMonths)
                {
                    DateTime DateStartDelete = DateStart; 
                    DateTime DateEndDelete = DateEnd;

                    DatabaseConnectionManager.Instance.OpenConnection();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM " + TableName + " WHERE BillingDate BETWEEN @DateStartDelete AND @DateEndDelete",
                        connection))
                    {
                        command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                        command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                        var ResultDelete = command.ExecuteNonQuery();
                     
                    }
                }
                else
                {
                    DatabaseConnectionManager.Instance.OpenConnection();
                    using (SqlCommand command = new SqlCommand(
                       "DELETE FROM " + TableName ,
                       connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }
                }



                #endregion

                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {

                    bulkCopy.ColumnMappings.Add("Origin", "Origin");
                    bulkCopy.ColumnMappings.Add("Status", "Status");
                    bulkCopy.ColumnMappings.Add("AnyCreditNote", "AnyCreditNote");
                    bulkCopy.ColumnMappings.Add("UUID", "UUID");
                    bulkCopy.ColumnMappings.Add("Folio", "Folio");
                    bulkCopy.ColumnMappings.Add("Seller", "Seller");
                    bulkCopy.ColumnMappings.Add("BilledBy", "BilledBy");
                    bulkCopy.ColumnMappings.Add("CustomerCode", "CustomerCode");
                    bulkCopy.ColumnMappings.Add("Customer", "Customer");
                    bulkCopy.ColumnMappings.Add("ConsignedTo", "ConsignedTo");
                    bulkCopy.ColumnMappings.Add("BillingDate", "BillingDate");
                    bulkCopy.ColumnMappings.Add("Currency", "Currency");
                    bulkCopy.ColumnMappings.Add("ExchangeRate", "ExchangeRate");
                    bulkCopy.ColumnMappings.Add("AmountUSD", "AmountUSD");
                    bulkCopy.ColumnMappings.Add("AmountMXN", "AmountMXN");
                    bulkCopy.ColumnMappings.Add("PickingList", "PickingList");



                    bulkCopy.DestinationTableName = TableName;
                    var reader = HistoricInvoicesData.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                //transaction.Commit();


                #region example slq command
                ////using (SqlCommand cmd = new SqlCommand("select*From TableName", DatabaseConnectionManager.Instance.GetConnection()))
                ////{


                ////    using (SqlDataReader reader = cmd.ExecuteReader())
                ////    {
                ////        if (reader.HasRows)
                ////        {
                ////            while (reader.Read())
                ////            {
                ////                Console.WriteLine("Hola");
                ////            }
                ////        }
                ////    }


                ////}
                #endregion

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }


        }

        public void InvoiceiItemSpecificCostLot(int MonthsToDelete = 6)
        {
            string TableName = "dbo.InvoiceItemSpecificCost";
            int CompanyId = 1;

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now.AddMonths(2);
            if (_DeleteDataFromPreviousMonths)
                DateStart = DateTime.Now.AddMonths(-MonthsToDelete);

            var InvoiceiItemSpecificCostLotData = _ReportService.GetInvoiceiItemSpecificCostLot(CompanyId, DateStart, DateEnd);
            
       

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    #region delete InvoiceiItemSpecificCostLot Data
                    if (_DeleteDataFromPreviousMonths)
                    {
                        DateTime DateStartDelete = DateStart;
                        DateTime DateEndDelete = DateEnd;
                        DatabaseConnectionManager.Instance.OpenConnection();
                        using (SqlCommand command = new SqlCommand(
                            "DELETE FROM " + TableName + " WHERE Fecha BETWEEN @DateStartDelete AND @DateEndDelete",
                            connection))
                        {
                            command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                            command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                            var ResultDelete = command.ExecuteNonQuery();

                        }
                    }
                    else
                    {
                        DatabaseConnectionManager.Instance.OpenConnection();
                        using (SqlCommand command = new SqlCommand(
                           "DELETE FROM " + TableName,
                           connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }
                    }



                    #endregion

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        bulkCopy.ColumnMappings.Add("Factura", "Factura");
                        bulkCopy.ColumnMappings.Add("Fecha", "Fecha");
                        bulkCopy.ColumnMappings.Add("Pedido", "Pedido");
                        bulkCopy.ColumnMappings.Add("OrdenCompra", "OrdenCompra");
                        bulkCopy.ColumnMappings.Add("Proveedor", "Proveedor");
                        bulkCopy.ColumnMappings.Add("FacturaProveedor", "FacturaProveedor");
                        bulkCopy.ColumnMappings.Add("TotalMXN", "TotalMXN");
                        bulkCopy.ColumnMappings.Add("FechaRequerido", "FechaRequerido");
                        bulkCopy.ColumnMappings.Add("Vendedor", "Vendedor");
                        bulkCopy.ColumnMappings.Add("Cliente", "Cliente");
                        bulkCopy.ColumnMappings.Add("ConsignadoA", "ConsignadoA");
                        bulkCopy.ColumnMappings.Add("Codigo", "Codigo");
                        bulkCopy.ColumnMappings.Add("Articulo", "Articulo");
                        bulkCopy.ColumnMappings.Add("Nombre", "Nombre");
                        bulkCopy.ColumnMappings.Add("MarcaCodigo", "MarcaCodigo");
                        bulkCopy.ColumnMappings.Add("Marca", "Marca");
                        bulkCopy.ColumnMappings.Add("GrupoCodigo", "GrupoCodigo");
                        bulkCopy.ColumnMappings.Add("Grupo", "Grupo");
                        bulkCopy.ColumnMappings.Add("SubgrupoCodigo", "SubgrupoCodigo");
                        bulkCopy.ColumnMappings.Add("Subgrupo", "Subgrupo");
                        bulkCopy.ColumnMappings.Add("ClaseCodigo", "ClaseCodigo");
                        bulkCopy.ColumnMappings.Add("Clase", "Clase");
                        bulkCopy.ColumnMappings.Add("Comprador", "Comprador");
                        bulkCopy.ColumnMappings.Add("Almacen", "Almacen");
                        bulkCopy.ColumnMappings.Add("Lote", "Lote");
                        bulkCopy.ColumnMappings.Add("Cantidad", "Cantidad");
                        bulkCopy.ColumnMappings.Add("Moneda", "Moneda");
                        bulkCopy.ColumnMappings.Add("TipoDeCambio", "TipoDeCambio");
                        bulkCopy.ColumnMappings.Add("PrecioUnitario", "PrecioUnitario");
                        bulkCopy.ColumnMappings.Add("Subtotal", "Subtotal");
                        bulkCopy.ColumnMappings.Add("Iva", "Iva");
                        bulkCopy.ColumnMappings.Add("Total", "Total");
                        bulkCopy.ColumnMappings.Add("Subtotal_USD", "Subtotal_USD");
                        bulkCopy.ColumnMappings.Add("Subtotal_MXN", "Subtotal_MXN");
                        bulkCopy.ColumnMappings.Add("IVA_MXN", "IVA_MXN");
                        bulkCopy.ColumnMappings.Add("PrecioUnitario_MXN", "PrecioUnitario_MXN");
                        bulkCopy.ColumnMappings.Add("CostoEspecifico", "CostoEspecifico");
                        bulkCopy.ColumnMappings.Add("GastosAdicionales_KG_MXN", "GastosAdicionales_KG_MXN");
                        bulkCopy.ColumnMappings.Add("CostoTotal_KG_MXN", "CostoTotal_KG_MXN");
                        bulkCopy.ColumnMappings.Add("CostoUnitarioPromedio", "CostoUnitarioPromedio");
                        bulkCopy.ColumnMappings.Add("CostoEspecifico_KG_MXN_Total", "CostoEspecifico_KG_MXN_Total");
                        bulkCopy.ColumnMappings.Add("GastosAdicionales_KG_MXN_Total", "GastosAdicionales_KG_MXN_Total");
                        bulkCopy.ColumnMappings.Add("CostoTotal", "CostoTotal");
                        bulkCopy.ColumnMappings.Add("Utilidad", "Utilidad");
                        bulkCopy.ColumnMappings.Add("PorcentajeUtilidad", "PorcentajeUtilidad");
                        bulkCopy.ColumnMappings.Add("UtilidadTotal", "UtilidadTotal");
                        bulkCopy.ColumnMappings.Add("Comentarios", "Comentarios");
                        bulkCopy.ColumnMappings.Add("FechaPagoPO", "FechaPagoPO");
                        bulkCopy.ColumnMappings.Add("FechaCobroOV", "FechaCobroOV");
                        bulkCopy.ColumnMappings.Add("DiasTranscurridosPagoPO_CobroOV", "DiasTranscurridosPagoPO_CobroOV");
                        bulkCopy.ColumnMappings.Add("FacturasRelacionadas", "FacturasRelacionadas");
                        bulkCopy.ColumnMappings.Add("FechaVencimiento", "FechaVencimiento");




                        bulkCopy.DestinationTableName = TableName;
                        var reader = InvoiceiItemSpecificCostLotData.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }

                    



            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
          


        }

        public void OrderItem(int MonthsToDelete = 6)
        {
            string TableName = "dbo.OrderItem";
            int CompanyId = 1;
           

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now.AddMonths(2);
            if (_DeleteDataFromPreviousMonths)
                DateStart = DateTime.Now.AddMonths(-MonthsToDelete);

            var CustomersData = _ReportService.GetOrderItem(CompanyId, DateStart, DateEnd);
    

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    #region delete OrderItem Data
                    if (_DeleteDataFromPreviousMonths)
                    {
                        DateTime DateStartDelete = DateStart;
                        DateTime DateEndDelete = DateEnd;

                        using (SqlCommand command = new SqlCommand(
                            "DELETE FROM " + TableName + " WHERE DateOrder BETWEEN @DateStartDelete AND @DateEndDelete",
                            connection))
                        {
                            command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                            command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                            var ResultDelete = command.ExecuteNonQuery();

                        }
                    }
                    else
                    {
                        
                        using (SqlCommand command = new SqlCommand(
                           "DELETE FROM " + TableName,
                           connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }
                    }



                    #endregion

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        bulkCopy.ColumnMappings.Add("StatusSale", "StatusSale");
                        bulkCopy.ColumnMappings.Add("FolioNomenclatura", "FolioNomenclatura");
                        bulkCopy.ColumnMappings.Add("PursherOrderFolio", "PursherOrderFolio");
                        bulkCopy.ColumnMappings.Add("WarehouseName", "WarehouseName");
                        bulkCopy.ColumnMappings.Add("PurchaseOrder", "PurchaseOrder");
                        bulkCopy.ColumnMappings.Add("Comments", "Comments");
                        bulkCopy.ColumnMappings.Add("Custummer", "Custummer");
                        bulkCopy.ColumnMappings.Add("Seller", "Seller");
                        bulkCopy.ColumnMappings.Add("DateOrder", "DateOrder");
                        bulkCopy.ColumnMappings.Add("RequiredDate", "RequiredDate");
                        bulkCopy.ColumnMappings.Add("Code", "Code");
                        bulkCopy.ColumnMappings.Add("ArticleName", "ArticleName");
                        bulkCopy.ColumnMappings.Add("Type", "Type");
                        bulkCopy.ColumnMappings.Add("Class", "Class");
                        bulkCopy.ColumnMappings.Add("Group", "Group");
                        bulkCopy.ColumnMappings.Add("Subgroup", "Subgroup");
                        bulkCopy.ColumnMappings.Add("Brand", "Brand");
                        bulkCopy.ColumnMappings.Add("UnitOfMeasure", "UnitOfMeasure");
                        bulkCopy.ColumnMappings.Add("Amount", "Amount");
                        bulkCopy.ColumnMappings.Add("QuantityPickingList", "QuantityPickingList");
                        bulkCopy.ColumnMappings.Add("PendingAmount", "PendingAmount");
                        bulkCopy.ColumnMappings.Add("Currency", "Currency");
                        bulkCopy.ColumnMappings.Add("UnitPrice", "UnitPrice");
                        bulkCopy.ColumnMappings.Add("SubTotal", "SubTotal");
                        bulkCopy.ColumnMappings.Add("ShipToName", "ShipToName");
                        bulkCopy.ColumnMappings.Add("ShipToStreet", "ShipToStreet");
                        bulkCopy.ColumnMappings.Add("ShipToReferenceStreet", "ShipToReferenceStreet");
                        bulkCopy.ColumnMappings.Add("ShipToAddress", "ShipToAddress");
                        bulkCopy.ColumnMappings.Add("ShipToColony", "ShipToColony");
                        bulkCopy.ColumnMappings.Add("ShipToPostalCode", "ShipToPostalCode");
                        bulkCopy.ColumnMappings.Add("ShipToCity", "ShipToCity");
                        bulkCopy.ColumnMappings.Add("ShipToState", "ShipToState");
                        bulkCopy.ColumnMappings.Add("ShipToCountry", "ShipToCountry");
                        bulkCopy.ColumnMappings.Add("ShipToPhones", "ShipToPhones");
                        bulkCopy.ColumnMappings.Add("InvoiceToName", "InvoiceToName");
                        bulkCopy.ColumnMappings.Add("InvoiceToRFC", "InvoiceToRFC");
                        bulkCopy.ColumnMappings.Add("InvoiceToTaxRegimen", "InvoiceToTaxRegimen");
                        bulkCopy.ColumnMappings.Add("InvoiceToWayToPay", "InvoiceToWayToPay");
                        bulkCopy.ColumnMappings.Add("InvoiceToPaymentMethod", "InvoiceToPaymentMethod");
                        bulkCopy.ColumnMappings.Add("InvoiceToUseCfdi", "InvoiceToUseCfdi");
                        bulkCopy.ColumnMappings.Add("InvoiceToStreet", "InvoiceToStreet");
                        bulkCopy.ColumnMappings.Add("InvoiceToAddress", "InvoiceToAddress");
                        bulkCopy.ColumnMappings.Add("InvoiceToColony", "InvoiceToColony");
                        bulkCopy.ColumnMappings.Add("InvoiceToPostalCode", "InvoiceToPostalCode");
                        bulkCopy.ColumnMappings.Add("InvoiceToCity", "InvoiceToCity");
                        bulkCopy.ColumnMappings.Add("InvoiceToState", "InvoiceToState");
                        bulkCopy.ColumnMappings.Add("InvoiceToCountry", "InvoiceToCountry");
                        bulkCopy.ColumnMappings.Add("InvoiceToPhone", "InvoiceToPhone");




                        bulkCopy.DestinationTableName = TableName;
                        var reader = CustomersData.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("OrderItem");
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);
            }
           

        }

        public void CxC()
        {

            int CompanyId = 1;
            var CxCData = _ReportService.GetCxC(CompanyId);

            string TableName = "dbo.EdoCuentas";
            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {

                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlCommand command = new SqlCommand(
                       "DELETE FROM " + TableName,
                       connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }

                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.ColumnMappings.Add("CustomerCode", "CustomerCode");
                    bulkCopy.ColumnMappings.Add("Customer", "Customer");
                    bulkCopy.ColumnMappings.Add("FolioInvoice", "FolioInvoice");
                    bulkCopy.ColumnMappings.Add("Seller", "Seller");
                    bulkCopy.ColumnMappings.Add("Observation", "Observation");
                    bulkCopy.ColumnMappings.Add("ShipTo", "ShipTo");
                    bulkCopy.ColumnMappings.Add("Sale", "Sale");
                    bulkCopy.ColumnMappings.Add("PaymentDays", "PaymentDays");
                    bulkCopy.ColumnMappings.Add("BillingDate", "BillingDate");
                    bulkCopy.ColumnMappings.Add("CollectionDate", "CollectionDate");
                    bulkCopy.ColumnMappings.Add("CollectionDays", "CollectionDays");
                    bulkCopy.ColumnMappings.Add("Total", "Total");
                    bulkCopy.ColumnMappings.Add("Currency", "Currency");
                    bulkCopy.ColumnMappings.Add("ExchangeRate", "ExchangeRate");
                    bulkCopy.ColumnMappings.Add("ValueMXN", "ValueMXN");
                    bulkCopy.ColumnMappings.Add("PaymentsOnTime", "PaymentsOnTime");
                    bulkCopy.ColumnMappings.Add("Days30", "Days30");
                    bulkCopy.ColumnMappings.Add("Days60", "Days60");
                    bulkCopy.ColumnMappings.Add("Days90", "Days90");
                    bulkCopy.ColumnMappings.Add("PastDuePortfolio", "PastDuePortfolio");
                    bulkCopy.ColumnMappings.Add("CreditUsed", "CreditUsed");




                    bulkCopy.DestinationTableName = TableName;
                    var reader = CxCData.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                //transaction.Commit();




            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }


        }

        public void Sale(int MonthsToDelete = 6)
        {
            string TableName = "dbo.Sales";
            int CompanyId = 1;

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;
            if (_DeleteDataFromPreviousMonths)
                DateStart = DateTime.Now.AddMonths(-6);
            var SalesData = _ReportService.GetSales(CompanyId, DateStart, DateEnd);
         

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    #region delete Sale Data
                    if (_DeleteDataFromPreviousMonths)
                    {
                        DatabaseConnectionManager.Instance.OpenConnection();
                        DateTime DateStartDelete = DateStart;
                        DateTime DateEndDelete = DateEnd;

                        using (SqlCommand command = new SqlCommand(
                            "DELETE FROM " + TableName + " WHERE DateOrder BETWEEN @DateStartDelete AND @DateEndDelete",
                            connection))
                        {
                            command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                            command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                            var ResultDelete = command.ExecuteNonQuery();

                        }
                    }
                    else
                    {
                        DatabaseConnectionManager.Instance.OpenConnection();
                        using (SqlCommand command = new SqlCommand(
                       "DELETE FROM " + TableName,
                       connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }
                    }



                    #endregion
                    DatabaseConnectionManager.Instance.OpenConnection();
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {

                        bulkCopy.ColumnMappings.Add("StatusSale", "StatusSale");
                        bulkCopy.ColumnMappings.Add("FolioNomenclatura", "FolioNomenclatura");
                        bulkCopy.ColumnMappings.Add("WarehouseName", "WarehouseName");
                        bulkCopy.ColumnMappings.Add("TypeSale", "TypeSale");
                        bulkCopy.ColumnMappings.Add("Seller", "Seller");
                        bulkCopy.ColumnMappings.Add("User", "User");
                        bulkCopy.ColumnMappings.Add("Customer", "Customer");
                        bulkCopy.ColumnMappings.Add("PurchaseOrder", "PurchaseOrder");
                        bulkCopy.ColumnMappings.Add("DateOrder", "DateOrder");
                        bulkCopy.ColumnMappings.Add("CommitmentDate", "CommitmentDate");
                        bulkCopy.ColumnMappings.Add("DateAuthorization", "DateAuthorization");
                        bulkCopy.ColumnMappings.Add("Currency_1", "Currency_1");
                        bulkCopy.ColumnMappings.Add("Total", "Total");
                        bulkCopy.ColumnMappings.Add("TotalPesos", "TotalPesos");
                        bulkCopy.ColumnMappings.Add("TotalDolar", "TotalDolar");
                        bulkCopy.ColumnMappings.Add("Observations", "Observations");
                        bulkCopy.ColumnMappings.Add("PursherOrderFolio", "PursherOrderFolio");
                        bulkCopy.ColumnMappings.Add("InvoicesFolio", "InvoicesFolio");

                        bulkCopy.DestinationTableName = TableName;
                        var reader = SalesData.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }
                    
                

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
           


        }

        public void InventoryDetail()
        {

            int CompanyId = 1;
            var CustomersData = _ReportService.GetInventoryDetail(CompanyId);

            string TableName = "dbo.InventoryDetail";
            

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(
                               "DELETE FROM " + TableName,
                               connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        bulkCopy.ColumnMappings.Add("Warehouse", "Warehouse");
                        bulkCopy.ColumnMappings.Add("ProviderName", "ProviderName");
                        bulkCopy.ColumnMappings.Add("ItemCode", "ItemCode");
                        bulkCopy.ColumnMappings.Add("Article", "Article");
                        bulkCopy.ColumnMappings.Add("Brand", "Brand");
                        bulkCopy.ColumnMappings.Add("Group", "Group");
                        bulkCopy.ColumnMappings.Add("SubGroup", "SubGroup");
                        bulkCopy.ColumnMappings.Add("Class", "Class");
                        bulkCopy.ColumnMappings.Add("UnitOfMeasure", "UnitOfMeasure");
                        bulkCopy.ColumnMappings.Add("Folio", "Folio");
                        bulkCopy.ColumnMappings.Add("Lot", "Lot");
                        bulkCopy.ColumnMappings.Add("ConsolidatedFolio", "ConsolidatedFolio");
                        bulkCopy.ColumnMappings.Add("Shelf", "Shelf");
                        bulkCopy.ColumnMappings.Add("PO", "PO");
                        bulkCopy.ColumnMappings.Add("NoSerie", "NoSerie");
                        bulkCopy.ColumnMappings.Add("Reception", "Reception");
                        bulkCopy.ColumnMappings.Add("ReceptionDate", "ReceptionDate");
                        bulkCopy.ColumnMappings.Add("DaysPassed", "DaysPassed");
                        bulkCopy.ColumnMappings.Add("Order", "Order");
                        bulkCopy.ColumnMappings.Add("Planning", "Planning");
                        bulkCopy.ColumnMappings.Add("PlanningDate", "PlanningDate");
                        bulkCopy.ColumnMappings.Add("PlanningDay", "PlanningDay");
                        bulkCopy.ColumnMappings.Add("TemporaryImport", "TemporaryImport");
                        bulkCopy.ColumnMappings.Add("IntegratedCost", "IntegratedCost");
                        bulkCopy.ColumnMappings.Add("PackingDate", "PackingDate");
                        bulkCopy.ColumnMappings.Add("ExpireDate", "ExpireDate");
                        bulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                        bulkCopy.ColumnMappings.Add("CurrentQuantity", "CurrentQuantity");
                        bulkCopy.ColumnMappings.Add("Reserved", "Reserved");
                        bulkCopy.ColumnMappings.Add("TotalCurrentQuantity", "TotalCurrentQuantity");
                        bulkCopy.ColumnMappings.Add("PalletDescription", "PalletDescription");
                        bulkCopy.ColumnMappings.Add("UnitCost", "UnitCost");
                        bulkCopy.ColumnMappings.Add("AverageCost", "AverageCost");
                        bulkCopy.ColumnMappings.Add("SubTotal", "SubTotal");
                        bulkCopy.ColumnMappings.Add("SubTotalUnitCost", "SubTotalUnitCost");




                        bulkCopy.DestinationTableName = TableName;
                        var reader = CustomersData.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }
            
                //transaction.Commit();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
           


        }

        public void Items()
        {

            int CompanyId = 1;
            var ItemsData = _ReportService.GetItems(CompanyId);


            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            string TableName = "dbo.Items";

            try
            {
                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlCommand command = new SqlCommand(
                  "DELETE FROM " + TableName,
                  connection))
                {
                    var ResultDelete = command.ExecuteNonQuery();
                }
                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection ))
                {
                    bulkCopy.ColumnMappings.Add("Code", "Code");
                    bulkCopy.ColumnMappings.Add("Name", "Name");
                    bulkCopy.ColumnMappings.Add("Description", "Description");
                    bulkCopy.ColumnMappings.Add("DescriptionUS", "DescriptionUS");
                    bulkCopy.ColumnMappings.Add("Brand", "Brand");
                    bulkCopy.ColumnMappings.Add("AverageCost", "AverageCost");
                    bulkCopy.ColumnMappings.Add("UnitOfMeasure", "UnitOfMeasure");
                    bulkCopy.ColumnMappings.Add("Type", "Type");
                    bulkCopy.ColumnMappings.Add("Class", "Class");
                    bulkCopy.ColumnMappings.Add("Group", "Group");
                    bulkCopy.ColumnMappings.Add("Subgroup", "Subgroup");
                    bulkCopy.ColumnMappings.Add("TypeProducts", "TypeProducts");
                    bulkCopy.ColumnMappings.Add("Active", "Active");
                    bulkCopy.ColumnMappings.Add("SAT_ProdServ_Key", "SAT_ProdServ_Key");
                    bulkCopy.ColumnMappings.Add("SAT_ProdServ_KeyDescription", "SAT_ProdServ_KeyDescription");
                    bulkCopy.ColumnMappings.Add("CreateDate", "CreateDate");
                    bulkCopy.DestinationTableName = TableName;
                    var reader = ItemsData.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                ///transaction.Commit();




            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                ///transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }


        }

        public void InventoryByDate()
        {
        
            string TableName = "dbo.InventoryByDate";
            int CompanyId = 1;

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;
            if (_DeleteDataFromPreviousMonths)
                DateStart = DateTime.Now.AddMonths(-6);
            var ItemsData = _ReportService.GetInventoryByDate(CompanyId, DateStart, DateEnd);
            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {

                #region delete Logistic Data
                if (_DeleteDataFromPreviousMonths)
                {
                    DateTime DateStartDelete = DateStart;
                    DateTime DateEndDelete = DateEnd;
                    DatabaseConnectionManager.Instance.OpenConnection();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM " + TableName + " WHERE Date BETWEEN @DateStartDelete AND @DateEndDelete",
                        connection))
                    {
                        command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                        command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                        var ResultDelete = command.ExecuteNonQuery();

                    }
                }
                else
                {
                    DatabaseConnectionManager.Instance.OpenConnection();
                    using (SqlCommand command = new SqlCommand(
                  "DELETE FROM " + TableName,
                  connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }
                }



                #endregion

                DatabaseConnectionManager.Instance.OpenConnection();

                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.ColumnMappings.Add("Date", "Date");
                    bulkCopy.ColumnMappings.Add("Warehouse", "Warehouse");
                    bulkCopy.ColumnMappings.Add("ArticleCode", "ArticleCode");
                    bulkCopy.ColumnMappings.Add("ArticleName", "ArticleName");
                    bulkCopy.ColumnMappings.Add("Brand", "Brand");
                    bulkCopy.ColumnMappings.Add("Group", "Group");
                    bulkCopy.ColumnMappings.Add("SubGroup", "SubGroup");
                    bulkCopy.ColumnMappings.Add("UM", "UM");
                    bulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                    bulkCopy.ColumnMappings.Add("Reserved", "Reserved");
                    bulkCopy.ColumnMappings.Add("Total", "Total");
                    bulkCopy.ColumnMappings.Add("AverageCost", "AverageCost");
                    bulkCopy.ColumnMappings.Add("Amount", "Amount");
                    bulkCopy.ColumnMappings.Add("ID_Lot", "ID_Lot");
                    bulkCopy.ColumnMappings.Add("Lot", "Lot");
                    bulkCopy.ColumnMappings.Add("SpecificCost", "SpecificCost");
                    bulkCopy.ColumnMappings.Add("TotalXSpecificCost", "TotalXSpecificCost");
                    bulkCopy.ColumnMappings.Add("PO_Folio", "PO_Folio");
                    bulkCopy.ColumnMappings.Add("ReceptionDate", "ReceptionDate");
                    bulkCopy.ColumnMappings.Add("DaysPassed", "DaysPassed");
                    bulkCopy.ColumnMappings.Add("Provider", "Provider");
                    bulkCopy.ColumnMappings.Add("TypeProduct", "TypeProduct");
                    bulkCopy.ColumnMappings.Add("Country", "Country");
                    bulkCopy.ColumnMappings.Add("Cost", "Cost");

                    bulkCopy.DestinationTableName = TableName;
                    var reader = ItemsData.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }
                //transaction.Commit();




            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
                
            }


        }
        public void PurchaseOrderItems()
        {
            string TableName = "dbo.PurchaseOrderItems";
            int CompanyId = 1;
            var CustomersData = _ReportService.GetPurchaseOrderItems(CompanyId);
          

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    #region delete PurchaseOrderItems data
                  
                        using (SqlCommand command = new SqlCommand(
                      "DELETE FROM " + TableName,
                      connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }
                    #endregion

                    
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        bulkCopy.ColumnMappings.Add("Folio", "Folio");
                        bulkCopy.ColumnMappings.Add("OV", "OV");
                        bulkCopy.ColumnMappings.Add("DateOC", "DateOC");
                        bulkCopy.ColumnMappings.Add("DateRec", "DateRec");
                        bulkCopy.ColumnMappings.Add("ProviderName", "ProviderName");
                        bulkCopy.ColumnMappings.Add("ArticleCode", "ArticleCode");
                        bulkCopy.ColumnMappings.Add("ArticleName", "ArticleName");
                        bulkCopy.ColumnMappings.Add("Group", "Group");
                        bulkCopy.ColumnMappings.Add("SubGroup", "SubGroup");
                        bulkCopy.ColumnMappings.Add("Class", "Class");
                        bulkCopy.ColumnMappings.Add("Brand", "Brand");
                        bulkCopy.ColumnMappings.Add("Buyer", "Buyer");
                        bulkCopy.ColumnMappings.Add("Kg", "Kg");
                        bulkCopy.ColumnMappings.Add("Origen", "Origen");
                        bulkCopy.ColumnMappings.Add("Destiny", "Destiny");
                        bulkCopy.ColumnMappings.Add("Wharehouse", "Wharehouse");
                        bulkCopy.ColumnMappings.Add("ReceptionDate", "ReceptionDate");
                        bulkCopy.ColumnMappings.Add("DayInventory", "DayInventory");
                        bulkCopy.ColumnMappings.Add("UnitCost", "UnitCost");
                        bulkCopy.ColumnMappings.Add("Import", "Import");
                        bulkCopy.ColumnMappings.Add("Tariff", "Tariff");
                        bulkCopy.ColumnMappings.Add("Freight", "Freight");
                        bulkCopy.ColumnMappings.Add("Warehouse", "Warehouse");
                        bulkCopy.ColumnMappings.Add("Financia", "Financia");
                        bulkCopy.ColumnMappings.Add("Custody", "Custody");
                        bulkCopy.ColumnMappings.Add("TotalGP", "TotalGP");
                        bulkCopy.ColumnMappings.Add("TotalGRL", "TotalGRL");
                        bulkCopy.ColumnMappings.Add("IntegralCost", "IntegralCost");
                        bulkCopy.ColumnMappings.Add("ZMTY", "ZMTY");
                        bulkCopy.ColumnMappings.Add("IntegralCost_ZMTY", "IntegralCost_ZMTY");
                        bulkCopy.ColumnMappings.Add("ZMEX", "ZMEX");
                        bulkCopy.ColumnMappings.Add("IntegralCost_ZMEX", "IntegralCost_ZMEX");
                        bulkCopy.ColumnMappings.Add("ZGDL", "ZGDL");
                        bulkCopy.ColumnMappings.Add("IntegralCost_ZGDL", "IntegralCost_ZGDL");
                        bulkCopy.ColumnMappings.Add("Markup", "Markup");




                        bulkCopy.DestinationTableName = TableName;
                        var reader = CustomersData.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }
                   
                //transaction.Commit();




            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
         


        }

   
        public void LedgerAndOtherExpenses()
        {
            int CompanyId = 1;
            string TableName = "dbo.Ledger";
            string TableName2 = "dbo.OtherExpensesList";
            string TableName3 = "dbo.ResumeLedgerVentas";
            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;
            if (_DeleteDataFromPreviousMonths)
                DateStart = DateTime.Now.AddMonths(-18);

            // Obtener los datos de ambas listas
            var LedgerAndOtherExpensesData = _ReportService.GetLedgerAndOtherExpenses(CompanyId, DateStart, DateEnd);
            var dtLedgerList = LedgerAndOtherExpensesData.DT_Ledger;
            var dtOnlyOtherExpensesList = LedgerAndOtherExpensesData.DT_OnlyOtherExpenses;

            var dtResumeLedger = LedgerAndOtherExpensesData.DT_LedgerResume;

            var connection = DatabaseConnectionManager.Instance.GetConnection();
            DatabaseConnectionManager.Instance.OpenConnection();
            //var transaction = connection.BeginTransaction();

            try
            {

                #region delete LedgerAndOtherExpensesData
          
                if (_DeleteDataFromPreviousMonths)
                {
                    DateTime DateStartDelete = DateStart;
                    DateTime DateEndDelete = DateEnd;
                    DatabaseConnectionManager.Instance.OpenConnection();
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM " + TableName + " WHERE DeliveryDate BETWEEN @DateStartDelete AND @DateEndDelete",
                        connection))
                    {
                        command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                        command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                        var ResultDelete = command.ExecuteNonQuery();

                    }

                    using (SqlCommand command = new SqlCommand(
                       "DELETE FROM " + TableName2 + " WHERE DeliveryDate BETWEEN @DateStartDelete AND @DateEndDelete",
                       connection))
                    {
                        command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                        command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                        var ResultDelete = command.ExecuteNonQuery();

                    }

                    using (SqlCommand command = new SqlCommand(
                       "DELETE FROM " + TableName3 + " WHERE DeliveryDate BETWEEN @DateStartDelete AND @DateEndDelete",
                       connection))
                    {
                        command.Parameters.Add("@DateStartDelete", SqlDbType.DateTime).Value = DateStartDelete;
                        command.Parameters.Add("@DateEndDelete", SqlDbType.DateTime).Value = DateEndDelete;

                        var ResultDelete = command.ExecuteNonQuery();

                    }

                }
                else
                {
                    DatabaseConnectionManager.Instance.OpenConnection();
                    using (SqlCommand command = new SqlCommand(
                  "DELETE FROM " + TableName,
                  connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(
              "DELETE FROM " + TableName2,
              connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }

                    using (SqlCommand command = new SqlCommand(
           "DELETE FROM " + TableName3,
           connection))
                    {
                        var ResultDelete = command.ExecuteNonQuery();
                    }
                }



                #endregion

                DatabaseConnectionManager.Instance.OpenConnection();
                using (var bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.DestinationTableName = TableName;


                    bulkCopy.ColumnMappings.Add("PrefixFolio", "PrefixFolio");
                    bulkCopy.ColumnMappings.Add("Article", "Article");
                    bulkCopy.ColumnMappings.Add("PurchaseOrder", "PurchaseOrder");
                    bulkCopy.ColumnMappings.Add("FolioOperation", "FolioOperation");
                    bulkCopy.ColumnMappings.Add("TypeInvoice", "TypeInvoice");
                    bulkCopy.ColumnMappings.Add("Provider", "Provider");
                    bulkCopy.ColumnMappings.Add("DeliveryDate", "DeliveryDate");
                    bulkCopy.ColumnMappings.Add("Currency", "Currency");
                    bulkCopy.ColumnMappings.Add("UnitValue", "UnitValue");
                    bulkCopy.ColumnMappings.Add("Subtotal", "Subtotal");
                    bulkCopy.ColumnMappings.Add("TotalIVA", "TotalIVA");
                    bulkCopy.ColumnMappings.Add("Total", "Total");
                    bulkCopy.ColumnMappings.Add("ExchangeRate", "ExchangeRate");
                    bulkCopy.ColumnMappings.Add("SubtotalMXN", "SubtotalMXN");
                    bulkCopy.ColumnMappings.Add("TotalIVA_MXN", "TotalIVA_MXN");
                    bulkCopy.ColumnMappings.Add("TotalMXN", "TotalMXN");


                    var reader = dtLedgerList.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);
                }

                DatabaseConnectionManager.Instance.OpenConnection();
                using (var bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.DestinationTableName = TableName2;


                    bulkCopy.ColumnMappings.Add("PrefixFolio", "PrefixFolio");
                    bulkCopy.ColumnMappings.Add("Article", "Article");
                    bulkCopy.ColumnMappings.Add("PurchaseOrder", "PurchaseOrder");
                    bulkCopy.ColumnMappings.Add("FolioOperation", "FolioOperation");
                    bulkCopy.ColumnMappings.Add("TypeInvoice", "TypeInvoice");
                    bulkCopy.ColumnMappings.Add("Provider", "Provider");
                    bulkCopy.ColumnMappings.Add("DeliveryDate", "DeliveryDate");
                    bulkCopy.ColumnMappings.Add("Currency", "Currency");
                    bulkCopy.ColumnMappings.Add("UnitValue", "UnitValue");
                    bulkCopy.ColumnMappings.Add("Subtotal", "Subtotal");
                    bulkCopy.ColumnMappings.Add("TotalIVA", "TotalIVA");
                    bulkCopy.ColumnMappings.Add("Total", "Total");
                    bulkCopy.ColumnMappings.Add("ExchangeRate", "ExchangeRate");
                    bulkCopy.ColumnMappings.Add("SubtotalMXN", "SubtotalMXN");
                    bulkCopy.ColumnMappings.Add("TotalIVA_MXN", "TotalIVA_MXN");
                    bulkCopy.ColumnMappings.Add("TotalMXN", "TotalMXN");

                    var reader = dtOnlyOtherExpensesList.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);
                }
                DatabaseConnectionManager.Instance.OpenConnection();
                using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                {
                    bulkCopy.ColumnMappings.Add("StatustLedger_Txt", "StatustLedger_Txt");
                    bulkCopy.ColumnMappings.Add("PrefixFolio", "PrefixFolio");
                    bulkCopy.ColumnMappings.Add("CreateDate", "CreateDate");
                    bulkCopy.ColumnMappings.Add("Provider", "Provider");
                    bulkCopy.ColumnMappings.Add("Article", "Article");
                    bulkCopy.ColumnMappings.Add("Group", "Group");
                    bulkCopy.ColumnMappings.Add("Brand", "Brand");
                    bulkCopy.ColumnMappings.Add("BuyerInitials", "BuyerInitials");
                    bulkCopy.ColumnMappings.Add("ExchangeRatePO", "ExchangeRatePO");
                    bulkCopy.ColumnMappings.Add("ExchangeRateInvoicePP", "ExchangeRateInvoicePP");
                    bulkCopy.ColumnMappings.Add("UnitCostMNXKG", "UnitCostMNXKG");
                    bulkCopy.ColumnMappings.Add("OtherCost", "OtherCost");
                    bulkCopy.ColumnMappings.Add("OtherCostUnitCostMNXKG", "OtherCostUnitCostMNXKG");
                    bulkCopy.ColumnMappings.Add("AmountWarehouse", "AmountWarehouse");
                    bulkCopy.ColumnMappings.Add("QuantitySold", "QuantitySold");
                    bulkCopy.ColumnMappings.Add("ProfitPertsentage", "ProfitPertsentage");
                    bulkCopy.ColumnMappings.Add("ProfitKG", "ProfitKG");
                    bulkCopy.ColumnMappings.Add("EstimatedProfit", "EstimatedProfit");
                    bulkCopy.ColumnMappings.Add("CommentsReject", "CommentsReject");
                    bulkCopy.ColumnMappings.Add("DateClosePO", "DateClosePO");
                    bulkCopy.ColumnMappings.Add("_cfdisAdvanced", "_cfdisAdvanced");






                    bulkCopy.DestinationTableName = TableName3;
                    var reader = dtResumeLedger.AsDataReaderOfObjects();
                    bulkCopy.WriteToServer(reader);

                }

                // transaction.Commit();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
            finally
            {
                //transaction.Dispose();
                DatabaseConnectionManager.Instance.CloseConnection();
            }
        }

        public void OCByProducto(int MonthsToDelete = 6)
        {

            int CompanyId = 1;

            DateTime DateStart = new DateTime(2020, 08, 01);
            DateTime DateEnd = DateTime.Now;


            
            if (_DeleteDataFromPreviousMonths)
                DateStart = DateTime.Now.AddMonths(-MonthsToDelete);



            var OCByProductoData = _ReportService.GetOCByProducto(CompanyId, DateStart, DateEnd);

            
            var ProductNoReception = OCByProductoData.Where(a => a.ReceptionDate == null);

            string TableName = "dbo.OC_Por_Producto";
            string TableName2 = "dbo.OC_No_Fechas_Recepcion";
      
            //var transaction = connection.BeginTransaction();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    if (_DeleteDataFromPreviousMonths)
                    {
                        DateTime DateStartDelete = DateStart;
                        DateTime DateEndDelete = DateEnd;
                        using (SqlCommand command = new SqlCommand(
                          "DELETE FROM " + TableName + "WHERE CreatedDate BETWEEN @DateStartDelete AND @DateEndDelete",
                          connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }


                        using (SqlCommand command = new SqlCommand(
                           "DELETE FROM " + TableName2 + "WHERE CreatedDate BETWEEN @DateStartDelete AND @DateEndDelete",
                           connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }

                    }
                    else
                    {
                        using (SqlCommand command = new SqlCommand(
                        "DELETE FROM " + TableName, connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }


                        using (SqlCommand command = new SqlCommand(
                           "DELETE FROM " + TableName2, connection))
                        {
                            var ResultDelete = command.ExecuteNonQuery();
                        }
                    }



                    
                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {

                        bulkCopy.ColumnMappings.Add("StatusRow", "StatusRow");
                        bulkCopy.ColumnMappings.Add("Folio", "Folio");
                        bulkCopy.ColumnMappings.Add("RequiredDate", "RequiredDate");
                        bulkCopy.ColumnMappings.Add("ReceptionDate", "ReceptionDate");
                        bulkCopy.ColumnMappings.Add("Provider", "Provider");
                        bulkCopy.ColumnMappings.Add("Group", "Group");
                        bulkCopy.ColumnMappings.Add("SubGroup", "SubGroup");
                        bulkCopy.ColumnMappings.Add("Class", "Class");
                        bulkCopy.ColumnMappings.Add("ArticleCode", "ArticleCode");
                        bulkCopy.ColumnMappings.Add("ArticleName", "ArticleName");
                        bulkCopy.ColumnMappings.Add("Brand", "Brand");
                        bulkCopy.ColumnMappings.Add("Buyer2", "Buyer2");
                        bulkCopy.ColumnMappings.Add("UM", "UM");
                        bulkCopy.ColumnMappings.Add("Currency", "Currency");
                        bulkCopy.ColumnMappings.Add("ExchangeRate", "ExchangeRate");
                        bulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                        bulkCopy.ColumnMappings.Add("QuantityKG", "QuantityKG");
                        bulkCopy.ColumnMappings.Add("UnitCost", "UnitCost");
                        bulkCopy.ColumnMappings.Add("Subtotal", "Subtotal");
                        bulkCopy.ColumnMappings.Add("Total", "Total");
                        bulkCopy.ColumnMappings.Add("UnitCostMXN", "UnitCostMXN");
                        bulkCopy.ColumnMappings.Add("SubtotalMXN", "SubtotalMXN");
                        bulkCopy.ColumnMappings.Add("Incoterm", "Incoterm");
                        bulkCopy.ColumnMappings.Add("CityIncoterm", "CityIncoterm");
                        bulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");
                        bulkCopy.ColumnMappings.Add("Observations", "Observations");


                        bulkCopy.DestinationTableName = TableName;
                        var reader = OCByProductoData.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {

                        bulkCopy.ColumnMappings.Add("StatusRow", "StatusRow");
                        bulkCopy.ColumnMappings.Add("Folio", "Folio");
                        bulkCopy.ColumnMappings.Add("RequiredDate", "RequiredDate");
                        bulkCopy.ColumnMappings.Add("ReceptionDate", "ReceptionDate");
                        bulkCopy.ColumnMappings.Add("Provider", "Provider");
                        bulkCopy.ColumnMappings.Add("Group", "Group");
                        bulkCopy.ColumnMappings.Add("SubGroup", "SubGroup");
                        bulkCopy.ColumnMappings.Add("Class", "Class");
                        bulkCopy.ColumnMappings.Add("ArticleCode", "ArticleCode");
                        bulkCopy.ColumnMappings.Add("ArticleName", "ArticleName");
                        bulkCopy.ColumnMappings.Add("Brand", "Brand");
                        bulkCopy.ColumnMappings.Add("Buyer2", "Buyer2");
                        bulkCopy.ColumnMappings.Add("UM", "UM");
                        bulkCopy.ColumnMappings.Add("Currency", "Currency");
                        bulkCopy.ColumnMappings.Add("ExchangeRate", "ExchangeRate");
                        bulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                        bulkCopy.ColumnMappings.Add("QuantityKG", "QuantityKG");
                        bulkCopy.ColumnMappings.Add("UnitCost", "UnitCost");
                        bulkCopy.ColumnMappings.Add("Subtotal", "Subtotal");
                        bulkCopy.ColumnMappings.Add("Total", "Total");
                        bulkCopy.ColumnMappings.Add("UnitCostMXN", "UnitCostMXN");
                        bulkCopy.ColumnMappings.Add("SubtotalMXN", "SubtotalMXN");
                        bulkCopy.ColumnMappings.Add("Incoterm", "Incoterm");
                        bulkCopy.ColumnMappings.Add("CityIncoterm", "CityIncoterm");
                        bulkCopy.ColumnMappings.Add("CreatedDate", "CreatedDate");



                        bulkCopy.DestinationTableName = TableName2;
                        var reader = ProductNoReception.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }
                  

                //transaction.Commit();


           

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
          


        }


        public void HistoricMovements()
        {
            string TableName = "dbo.Historic_Movements";
            


            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;
          
            
            try
            {

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    DateTime LastDateSync = DateTime.Now; ;
                    using (SqlCommand command = new SqlCommand(
                       "SELECT MAX(Date) as LastDateSync FROM " + TableName, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                LastDateSync = (DateTime)reader["LastDateSync"];
                            }

                        }
                    }

                    //DateStart = new DateTime(2020, 08, 01);
                    DateStart = LastDateSync;

                    var Data = _ReportService.GetHistoricMovements(CompanyId, DateStart, DateEnd);

                    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
                    {
                        bulkCopy.ColumnMappings.Add("Warehouse", "Warehouse");
                        bulkCopy.ColumnMappings.Add("Article", "Article");
                        bulkCopy.ColumnMappings.Add("UnitOfMeasure", "UM");
                        bulkCopy.ColumnMappings.Add("TypeMovement", "TypeMovement");
                        bulkCopy.ColumnMappings.Add("UserThatCreate", "User");
                        bulkCopy.ColumnMappings.Add("Folio", "Id_");
                        bulkCopy.ColumnMappings.Add("Lot", "Lote");
                        bulkCopy.ColumnMappings.Add("NoSerie", "NoSerie");
                        bulkCopy.ColumnMappings.Add("Ubication", "Ubication");
                        bulkCopy.ColumnMappings.Add("PO", "PO");
                        bulkCopy.ColumnMappings.Add("Date", "Date");
                        bulkCopy.ColumnMappings.Add("Inicial", "Initial");
                        bulkCopy.ColumnMappings.Add("Movement", "Movement");
                        bulkCopy.ColumnMappings.Add("Balance", "Balance");
                        bulkCopy.ColumnMappings.Add("CurrentAverageCost", "AverangeCost");
                        bulkCopy.ColumnMappings.Add("NewAverageCost", "NewAverangeCost");
                        bulkCopy.ColumnMappings.Add("SpecificCost", "SpecificCost");
                        bulkCopy.ColumnMappings.Add("Total", "Total");
                        bulkCopy.ColumnMappings.Add("Saldos", "Saldos");
                        bulkCopy.ColumnMappings.Add("Group", "Group");

                        bulkCopy.DestinationTableName = TableName;
                        var reader = Data.AsDataReaderOfObjects();
                        bulkCopy.WriteToServer(reader);

                    }
                    connection.Close();
                }
               

                

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //transaction.Rollback();
            }
           


        }

    }
}
