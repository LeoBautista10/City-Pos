using ITNS.ERP.Data;
using ITNS.ERP.Web.ViewModels;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Admin.Log.SellerCenter;
using ITNS.ERP.Model.System.enums;
using System.Configuration;
using ITNS.ERP.Web.ViewModels.NetSuite;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;

namespace ITNS.ERP.Web.Helpers
{
    public class Zoho
    {
        public static string Token { get; set; }
        public static void ZohoCRM(int CurrentCompanyId, int CurrentUserId)
        {
            try
            {
                if (string.IsNullOrEmpty(Token))
                {
                    Token = RefreshAccessToken();
                }
                var options = new RestClient(ConfigurationManager.AppSettings["Zoho_URL"]);
                options.Timeout = -1;
                //var request = new RestRequest("/crm/v5/Contratos_legales1?fields=Autonumber,Cliente,Fecha_de_firma,Vigencia,Estatus,No_Serie,Equipo,Ubicaci_n_del_equipo,Marca", Method.GET);
                var request = new RestRequest("/crm/v5/Contratos_legales1?fields=Id", Method.GET);
                request.AddHeader("Authorization", $"Bearer {Token}");
                request.AddHeader("Cookie", "0afdefadc8=db7b360f737a64f6b1939c7719830dd7; _zcsr_tmp=941be162-eaca-4118-8efb-b97b22136eef; crmcsr=941be162-eaca-4118-8efb-b97b22136eef");

                IRestResponse response = options.Execute(request);
                string responseBody = "";
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {

                    Token = RefreshAccessToken();
                    if (!string.IsNullOrEmpty(Token))
                    {
                        request.Parameters.RemoveAll(p => p.Name.Equals("Authorization"));

                        request.AddHeader("Authorization", $"Bearer {Token}");
                        response = options.Execute(request);
                    }
                }
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Console.WriteLine(response.Content);
                    responseBody = response.Content;
                    var jsonObject = JObject.Parse(response.Content);
                    var ids = jsonObject["data"].Select(id => id["id"].ToString()).ToList();

                    foreach (var id in ids)
                    {
                        var req = new RestClient(ConfigurationManager.AppSettings["Zoho_URL"]);
                        req.Timeout = -1;
                        var requestContract = new RestRequest($"/crm/v5/Contratos_legales1/{id}", Method.GET);
                        requestContract.AddHeader("Authorization", $"Bearer {Token}");
                        requestContract.AddHeader("Cookie", "0afdefadc8=db7b360f737a64f6b1939c7719830dd7; JSESSIONID=F42C17342A0659AAF067BAC09254F35B; _zcsr_tmp=f4710d92-917a-47d4-ab94-7675ce1f353e; crmcsr=f4710d92-917a-47d4-ab94-7675ce1f353e");

                        IRestResponse responseContract = req.Execute(requestContract);

                        if (responseContract.StatusCode == HttpStatusCode.OK)
                        {
                            Console.WriteLine(responseContract.Content);
                            var contrat = responseContract.Content;

                            Root contratosRoot = Newtonsoft.Json.JsonConvert.DeserializeObject<Root>(contrat);
                            if (contratosRoot != null)
                            {
                                foreach (var contract in contratosRoot.data)
                                {

                                    using (ERPContext _context = new ERPContext())
                                    {
                                        CustumerNSVM CustumerModel = new CustumerNSVM();
                                        TypeContract type = new TypeContract();
                                        var ContractId = _context.Contract.Any(x => x.NoContract == contract.Autonumber);
                                        if (ContractId)
                                        {
                                            AddLog(new LogVM(contract.Autonumber, false, false, "El Contrato ya existe", LogType.Contract), CurrentCompanyId, CurrentUserId);
                                            continue;
                                        }



                                        bool customerValid = _context.Customer.Any(x => x.Name == contract.Cliente.name);

                                        if (customerValid == false)
                                        {
                                            AddLog(new LogVM(contract.Autonumber, false, false, "El Cliente no existe en el ERP, se agregará al catalogo.", LogType.Contract), CurrentCompanyId, CurrentUserId);
                                            ////el cliente no existe se pasa a agergar a la tabla 
                                            var customerModel = CustumerModel.rows.FirstOrDefault();


                                            var company = _context.Company.Single(a => a.Id == CurrentCompanyId);
                                            var newCustomer = new Customer();
                                            newCustomer.AddCustomerWithCode(company, CurrentUserId);
                                            newCustomer.Cat_PaymentTermsId_FK = _context.PaymentTerms.FirstOrDefault(w => w.Cat_CompanyId_FK == CurrentCompanyId)?.Id ?? 0;
                                            newCustomer.Cat_CurrencyId_FK = _context.Currency.FirstOrDefault()?.Id ?? 0;
                                            newCustomer.Cat_SAT_PaymentMethodId_FK = _context.SAT_PaymentMethod.FirstOrDefault()?.Id ?? 0;
                                            newCustomer.Cat_SAT_WayToPayId_FK = _context.SAT_WayToPay.FirstOrDefault()?.Id ?? 0;
                                            newCustomer.Cat_SAT_UseCFDIId_FK = _context.SAT_UseCFDI.FirstOrDefault()?.Id ?? 0;
                                            newCustomer.Admin_UserManagerId_FK = _context.UserCompanyStructure.FirstOrDefault(w => w.CompanyStructure.Cat_CompanyId_FK == CurrentCompanyId)?.Admin_UserId_FK ?? 0;
                                            newCustomer.Cat_IncotermId_FK = _context.Incoterm.FirstOrDefault()?.Id ?? 0;
                                            newCustomer.Code = !_context.Customer.Any() ? "1" : (_context.Customer.Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1).ToString();
                                            newCustomer.RFC = "XAXX010101000";//contract.Cliente.name.Substring(0, Math.Min(5, contract.Cliente.name.Length)).Replace(" ", "");
                                            newCustomer.Name = contract.Cliente.name;
                                            newCustomer.Active = true;

                                            _context.Customer.Add(newCustomer);
                                            _context.Commit();
                                            AddLog(new LogVM(contract.Autonumber, true, true, "El Cliente SE AGREGO CORRECTAMENMTE, VISUALIZAR CATALOGO DE CLIENTES", LogType.Contract), CurrentCompanyId, CurrentUserId);


                                        }
                                        int customerId = _context.Customer.Single(x => x.Name == contract.Cliente.name).Id;
                                        //var typeId = _context.TypeContract.Single(x => x.Name == contract.Layout.name).Id;
                                        bool typeValid = _context.TypeContract.Any(x => x.Name == contract.Layout.name);
                                        if (typeValid == false)
                                        {
                                            // Crear un nuevo objeto TypeContract
                                            type = new TypeContract
                                            {
                                                Cat_CompanyId_FK = CurrentCompanyId, // Asignar el Id de la compañía actual
                                                Code = !_context.Customer.Any() ? "1" : (_context.TypeContract.Select(x => x.Code).ToList().Select(n => int.TryParse(n, out int temp2) ? temp2 : 0).Max() + 1).ToString(),
                                                Name = contract.Layout.name,
                                                Description = "",
                                                Active = true,
                                                Created_User = CurrentUserId,
                                                Created_Date = DateTime.Now
                                            };



                                            // Agregar el nuevo tipo de contrato al contexto
                                            _context.TypeContract.Add(type);
                                            // Guardar los cambios en la base de datos
                                            _context.Commit();
                                        }
                                        int typeId = _context.TypeContract.Single(x => x.Name == contract.Layout.name).Id;
                                        //Model.Contract newContract = new Model.Contract()
                                        //{


                                        //    NoContract = contract.Autonumber,
                                        //    StartDate = DateTime.Parse(contract.Fecha_de_firma),
                                        //    EndDate = contract.Vigencia != null ? DateTime.Parse((string)contract.Vigencia) : DateTime.Now,
                                        //    CustomerId_FK = customerId,//int.Parse(contract.Cliente.id),// si el cliente no existe?
                                        //    PreventiveVisits = 0,
                                        //    CorrectVisits = 0,
                                        //    TypeContractId_FK = typeId,// 1,  //aqui
                                        //    Created_User = CurrentUserId,
                                        //    Companyd_FK = CurrentCompanyId,
                                        //    Created_Date = DateTime.Now


                                        //};
                                        //switch (contract.Status_de_vigencia)
                                        //{
                                        //    case "Vigente":
                                        //        newContract.ContractStatusId_FK = 1;
                                        //        break;
                                        //    default:
                                        //        newContract.ContractStatusId_FK = 2;
                                        //        break;
                                        //}
                                        //_context.Contract.Add(newContract);
                                        //puede que traiga mas series, hay que recorrer Informaci_n_de_equipos y recuerar los SKU y hacer la busqueeda en inventario?
                                        // y despues llenar esta tabla

                                        bool itemNotFound = false;
                                        bool serieNUll = false;
                                        bool codeExcede = false;
                                        if (contract.Informaci_n_de_equipos != null)
                                        {
                                            List<int> LstFKSeries = new List<int>();
                                            foreach (var equipo in contract.Informaci_n_de_equipos)
                                            {
                                                itemNotFound = false;
                                                serieNUll = false;
                                                codeExcede = false;
                                                var Code = equipo.SKU;//este es el code que se necesita parA LA BUSQUEEDA


                                                ///verifcar que el articulo existga y si no existe se agrega al catalogo
                                                ///

                                                if (Code==null)
                                                {
                                                    AddLog(new LogVM(contract.Autonumber, false, false, "SKU vacio desde API", LogType.Contract), CurrentCompanyId, CurrentUserId);
                                                    codeExcede = true;
                                                    continue;
                                                }
                                                if (Code.Length > 50)
                                                {
                                                    AddLog(new LogVM(contract.Autonumber, false, false, "El código excede los 50 caracteres", LogType.Contract), CurrentCompanyId, CurrentUserId);
                                                    codeExcede = true;
                                                    continue;
                                                }


                                                bool ItemExist = _context.Article.Any(x => x.Code == equipo.SKU);
                                                if (!ItemExist)
                                                {
                                                    Model.Article newArticle = new Model.Article()
                                                    {
                                                        Code = equipo.SKU,
                                                        Name = equipo.Equipo.name,
                                                        AverageCost = 1,
                                                        Active = true,
                                                        SAT_ProdServ_KeyDescription = "1",
                                                        Lot = true,
                                                        Serialized = true,
                                                        Expire = false,
                                                        Inventory = true,
                                                        Cat_UnitOfMeasureId_FK = 1,
                                                        Cat_TypeId_FK = 2,
                                                        Cat_ClassId_FK = 1,
                                                        Cat_SubgroupId_FK = 1,
                                                        Created_Date = DateTime.Now,
                                                        Created_User = CurrentUserId,
                                                        SAT_ProdServ_Key = "1",
                                                        Cat_CompanyId_FK = CurrentCompanyId

                                                    };
                                                    _context.Article.Add(newArticle);



                                                    ///tuipo de producto
                                                    ///


                                                    Model.ArticleTypeProduct newArtiTypeProduct = new Model.ArticleTypeProduct()
                                                    {
                                                        Cat_ArticleId_FK = newArticle.Id,
                                                        Sys_TypeProductId_FK = newArticle.Cat_TypeId_FK,
                                                        Created_Date = DateTime.Now,
                                                        Created_User = CurrentUserId
                                                    };
                                                    _context.ArticleTypeProduct.Add(newArtiTypeProduct);
                                                    //agregar a almacen default
                                                    Model.WarehouseItem newWarehoueItem = new Model.WarehouseItem()
                                                    {
                                                        WHS_WarehouseId_FK = 3, ///almcen con Id 3 linda vista
                                                        Cat_ArticleId_FK = newArticle.Id,
                                                        Quantity = 0,
                                                        Active = true,
                                                        Created_User = CurrentUserId,
                                                        Created_Date = DateTime.Now
                                                    };
                                                    _context.WarehouseItem.Add(newWarehoueItem);

                                                    _context.Commit();
                                                }

                                                ////ageregar la entrada de inventario 
                                                if (equipo.No_Serie == null)
                                                {
                                                    AddLog(new LogVM(contract.Autonumber, false, false, "La serie viene null desde API", LogType.Contract), CurrentCompanyId, CurrentUserId);
                                                    serieNUll = true;
                                                    continue;
                                                }


                                                int ArtId = _context.Article.Single(x => x.Code == Code).Id;

                                                var _WarehouseItem = _context.WarehouseItem.Single(a => a.WHS_WarehouseId_FK == 3 && a.Cat_ArticleId_FK == ArtId);
                                                if (_WarehouseItem != null)
                                                {
                                                    _WarehouseItem.Quantity += 1;
                                                    _WarehouseItem.Modified_Date = DateTime.Now;
                                                    _WarehouseItem.Modified_User = CurrentUserId;
                                                }


                                                int Folio = (int)(_context.Warehouse_LotItem
                                                             .Select(a => (int?)a.Folio)
                                                             .DefaultIfEmpty(0)
                                                             .Max() + 1);

                                                int NextLot = (int)(_context.Warehouse_Lot
                                                                .Where(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId)
                                                                .Select(a => (int?)a.Lot)
                                                                .DefaultIfEmpty(0)
                                                                .Max() + 1);


                                                #region Lot an LotItem

                                                Model.Warehouse_Lot newLot = new Model.Warehouse_Lot()
                                                {
                                                    WHS_WarehouseItemId_FK = _WarehouseItem.Id,
                                                    Lot = NextLot,
                                                    TemporaryImport = false,
                                                    UnitCost = 1,
                                                    IntegratedCost = true,
                                                    Created_User = CurrentUserId,
                                                    Created_Date = DateTime.Now
                                                };


                                                Model.Warehouse_LotItem NewLotItem = new Model.Warehouse_LotItem()
                                                {
                                                    WHS_WarehouseLotId_FK = newLot.Id,
                                                    Folio = Folio,
                                                    Quantity = 1,
                                                    CurrentQuantity = _WarehouseItem.Quantity,
                                                    ExpireDate = null,
                                                    Shelf = "A1",
                                                    Finished = false,
                                                    Created_User = CurrentUserId,
                                                    Created_Date = DateTime.Now,
                                                    NoSerie = equipo.No_Serie

                                                };



                                                newLot.Warehouse_LotItem.Add(NewLotItem);
                                                _context.Warehouse_Lot.Add(newLot);
                                                #endregion






                                                #region Hisorical

                                                var GeneralQuantity = _WarehouseItem.Quantity - NewLotItem.Quantity;

                                                Model.Warehouse_Historical NewHistorical = new Model.Warehouse_Historical();
                                                NewHistorical.AddWarehouseHistorical(NewLotItem, 12, 0, 0, _WarehouseItem.Quantity, true, CurrentUserId, 0, GeneralQuantity, _context.Article.Single(x => x.Code == Code).AverageCost, _context.Article.Single(x => x.Code == Code).AverageCost);
                                                _context.Warehouse_Historical.Add(NewHistorical);

                                                #endregion
                                                _context.Commit();

                                                /////


                                                var WarehouseLotItemId_FKVallid = _context.Warehouse_LotItem.Any(x => x.NoSerie == equipo.No_Serie && x.Warehouse_Lot.WarehouseItem.Article.Code == equipo.SKU);//&& x.Warehouse_Lot.WarehouseItem.Warehouse.Customer.Id == CurrentUserId
                                                if (WarehouseLotItemId_FKVallid == false)
                                                {

                                                    var logDetails = new List<LogItem>
                                                    {
                                                        new LogItem
                                                        {
                                                            SKU = equipo.SKU,
                                                            ItemId=equipo.id,
                                                            OperationSuccessful = false,
                                                            Comments = "El artículo no se encuentra en el almacén"
                                                        }
                                                     };

                                                    var logEntry = new LogVM(contract.Autonumber, false, false, "Las series no se encuentran en el almacén", LogType.Contract, logDetails);







                                                    AddLog(logEntry, CurrentCompanyId, CurrentUserId);
                                                    itemNotFound = true;
                                                    break;

                                                }


                                                var warehouseLotItem = _context.Warehouse_LotItem.FirstOrDefault(x => x.NoSerie == equipo.No_Serie && x.Warehouse_Lot.WarehouseItem.Article.Code == equipo.SKU);

                                                if (warehouseLotItem != null)
                                                {
                                                    LstFKSeries.Add(warehouseLotItem.Id);
                                                }






                                            }
                                            if (contract.Informaci_n_de_equipos == null)
                                            {

                                                AddLog(new LogVM(contract.Autonumber, false, false, "La API ESTA REGRESANDO EL CAMPO Informaci_n_de_equipos EN NULL " + contract.Autonumber, LogType.Contract), CurrentCompanyId, CurrentUserId);

                                            }

                                            if (itemNotFound || contract.Informaci_n_de_equipos == null || serieNUll || codeExcede)
                                            {

                                                continue;
                                            }

                                            Model.Contract newContract = new Model.Contract()
                                            {


                                                NoContract = contract.Autonumber,
                                                StartDate = DateTime.Parse(contract.Fecha_de_firma),
                                                EndDate = contract.Vigencia != null ? DateTime.Parse((string)contract.Vigencia) : DateTime.Now,
                                                CustomerId_FK = customerId,//int.Parse(contract.Cliente.id),// si el cliente no existe?
                                                PreventiveVisits = 0,
                                                CorrectVisits = 0,
                                                TypeContractId_FK = typeId,// 1,  //aqui
                                                Created_User = CurrentUserId,
                                                Companyd_FK = CurrentCompanyId,
                                                Created_Date = DateTime.Now


                                            };
                                            switch (contract.Status_de_vigencia)
                                            {
                                                case "Vigente":
                                                    newContract.ContractStatusId_FK = 1;
                                                    break;
                                                default:
                                                    newContract.ContractStatusId_FK = 2;
                                                    break;
                                            }
                                            _context.Contract.Add(newContract);
                                          

                                            foreach (var item in LstFKSeries)
                                            {
                                                Model.Contract_Series newContract_Series = new Model.Contract_Series()
                                                {
                                                    ContractIf_Fk = newContract.Id,
                                                    WarehouseLotItemId_FK = item,
                                                    Created_User = CurrentUserId,
                                                    Created_Date = DateTime.Now
                                                };
                                                _context.Contract_Series.Add(newContract_Series);
                                            }

                                            Model.Contract_Contact Contract_Contact = new Model.Contract_Contact()
                                            {
                                                ContractId_FK = newContract.Id,
                                                Phone = "NA",
                                                Emails = contract.Email,
                                                Created_User = CurrentUserId,
                                                Created_Date = DateTime.Now
                                            };

                                            if (contract.Tipo_de_Persona1 == "Moral")
                                            {
                                                Contract_Contact.Name = contract.Nombre_s + " " + contract.Apellido_Paterno + " " + contract.Apellido_Materno;
                                            }
                                            else // Cuando es persona física
                                            {
                                                Contract_Contact.Name = contract.Nombre_fiscal;
                                            }
                                            _context.Contract_Contact.Add(Contract_Contact);

                                            _context.Commit();
                                            AddLog(new LogVM(contract.Autonumber, true, true, "El Contrato se registro con éxito", LogType.Contract), CurrentCompanyId, CurrentUserId);

                                        }



                                    }
                                }

                            }


                        }
                        else
                        {
                            Console.WriteLine("Error de ID");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Error al obtener la respuesta de la API.");
                }
            }
            catch (Exception ex)
            {

                throw;
            }


            //return responseBody;

        }


        private static string RefreshAccessToken()
        {


            var options = new RestClient("https://accounts.zoho.com");

            options.Timeout = -1;

            var request = new RestRequest("/oauth/v2/token", Method.POST);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddHeader("Cookie", "_zcsr_tmp=f4104bcb-99f6-4893-a533-8b9c4a6b33b6; b266a5bf57=9f371135a524e2d1f51eb9f41fa26c60; iamcsr=f4104bcb-99f6-4893-a533-8b9c4a6b33b6");
            request.AddParameter("refresh_token", ConfigurationManager.AppSettings["Zoho_RefreshToken"]);
            request.AddParameter("client_id", ConfigurationManager.AppSettings["Zoho_Client_Id"]);
            request.AddParameter("client_secret", ConfigurationManager.AppSettings["Zoho_client_secret"]);
            request.AddParameter("grant_type", "refresh_token");
            IRestResponse response = options.Execute(request);
            Console.WriteLine(response.Content);

            var jsonResponse = JObject.Parse(response.Content);
            var accessToken = jsonResponse["access_token"].ToString();

            return accessToken;
        }


        public static void AddLog(LogVM log, int CompanyId, int UserId)
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    Model.Log NewLog = new Model.Log()
                    {
                        Cat_CompanyId_FK = CompanyId,
                        Folio = log.Folio,
                        AddModify = log.AddModify,
                        OperationSuccessful = log.OperationSuccessful,
                        Comments = log.Comments,
                        LogType = log.LogType,
                        Created_Date = DateTime.Now,
                        Created_User = UserId
                    };
                    ICollection<LogItem> LogItems = new List<LogItem>();
                    if (log.Items != null)
                    {
                        foreach (var item in log.Items)
                        {
                            LogItems.Add(new LogItem()
                            {
                                LogId_FK = NewLog.Id,
                                ItemId = item.ItemId,
                                SKU = item.SKU,
                                OperationSuccessful = item.OperationSuccessful,
                                Comments = item.Comments,
                                Created_Date = DateTime.Now,
                                Created_User = UserId
                            });
                        }
                    }
                    NewLog.LogItem = LogItems;
                    _context.Log.Add(NewLog);
                    _context.Commit();
                }

            }
            catch (Exception e)
            {
                throw;
            }


        }






        public class Approval
        {
            public bool @delegate { get; set; }
            public bool approve { get; set; }
            public bool reject { get; set; }
            public bool resubmit { get; set; }
        }

        public class Cliente
        {
            public string name { get; set; }
            public string id { get; set; }
        }

        public class CreatedBy
        {
            public string name { get; set; }
            public string id { get; set; }
            public string email { get; set; }
        }

        public class Datum
        {
            public Owner Owner { get; set; }

            [JsonProperty("$field_states")]
            public object field_states { get; set; }
            public int? Porcentaje_de_enganche { get; set; }
            public string Nivel_de_precio { get; set; }
            public object Valor_del_equipo { get; set; }

            [JsonProperty("$sharing_permission")]
            public string sharing_permission { get; set; }

            [JsonProperty("$state")]
            public string state { get; set; }
            public string Fecha_exigible_de_pago { get; set; }

            [JsonProperty("$process_flow")]
            public bool process_flow { get; set; }
            public string Currency { get; set; }
            public object Billing_Country { get; set; }
            public object Vigencia_en_meses { get; set; }
            public object Total_de_consumo_mensual { get; set; }
            public string id { get; set; }
            public string Fecha_Escritura_P_blica { get; set; }
            public string Tipo_de_Persona1 { get; set; }

            [JsonProperty("$approval")]
            public Approval approval { get; set; }
            public double? Precio_de_equipo_antes_IVA1 { get; set; }
            public DateTime? Created_Time { get; set; }
            public object Ciudad { get; set; }
            public object Lista_de_precios { get; set; }
            public object Billing_City { get; set; }
            public double? Saldo_Restante_IVA_incluido1 { get; set; }
            public string No_Escritura_P_blica { get; set; }
            public object Sesiones_de_capacitaci_n { get; set; }
            public bool Informaci_n_Completa_en_Cuenta { get; set; }
            public CreatedBy Created_By { get; set; }
            public object Descripci_n_de_equipo { get; set; }
            public object Compra_M_nima_Anual { get; set; }
            public object Movimiento { get; set; }
            public object Colonia { get; set; }

            [JsonProperty("$review_process")]
            public ReviewProcess review_process { get; set; }
            public object Mantenimiento { get; set; }
            public object Record_Image { get; set; }
            public object Estatus_Doc2Sign { get; set; }
            public object Contrato_Firmado { get; set; }
            public object Tipo_de_capacitaci_n { get; set; }
            public object C_digo_Postal { get; set; }
            public Cliente Cliente { get; set; }
            public List<TablaDeAmortizaciN> Tabla_de_amortizaci_n { get; set; }
            public object Total_consumo_anual { get; set; }
            public bool Tabla { get; set; }
            public string Vigencia { get; set; }
            public NombreDeEquipo Nombre_de_equipo { get; set; }
            public object Accesorio_adicional { get; set; }
            public int? Plazo_de_pago { get; set; }

            [JsonProperty("$orchestration")]
            public bool orchestration { get; set; }
            public string Folio_Mercantil { get; set; }
            public string Fecha_limite_de_firma { get; set; }
            public object Renta_mensual { get; set; }
            public Layout Layout { get; set; }
            public string Apellido_Paterno { get; set; }
            public string Numero_de_Orden_de_venta { get; set; }
            public bool Locked__s { get; set; }
            public object Calle { get; set; }
            public List<object> Tag { get; set; }

            [JsonProperty("$pathfinder")]
            public object pathfinder { get; set; }
            public object ID_Contrato_Doc2Sign { get; set; }
            public string Email { get; set; }

            [JsonProperty("$currency_symbol")]
            public string currency_symbol { get; set; }
            public double? Precio_del_equipo { get; set; }
            public string Gastos_de_instalaci_n { get; set; }
            public string No_de_serie { get; set; }
            public object RFC { get; set; }
            public string Name { get; set; }
            public DateTime? Last_Activity_Time { get; set; }
            public string Excepciones_comerciales { get; set; }
            public object Unsubscribed_Mode { get; set; }
            public string Nombre_s { get; set; }
            public int? Exchange_Rate { get; set; }

            [JsonProperty("$locked_for_me")]
            public bool locked_for_me { get; set; }
            public object D_posito { get; set; }
            public object Contrato_sin_Firmar { get; set; }
            public object ID_Firmante_Doc2Sign { get; set; }
            public string Status_de_vigencia { get; set; }
            public object Billing_Street { get; set; }
            public string Fecha_de_firma { get; set; }
            public bool Renovaci_n { get; set; }

            [JsonProperty("$wizard_connection_path")]
            public object wizard_connection_path { get; set; }

            [JsonProperty("$editable")]
            public bool editable { get; set; }
            public object Billing_Code { get; set; }
            public object Estatus { get; set; }
            public object No_de_serie_del_accesorio { get; set; }
            public string Fecha_Escritura_P_blica_de_Rep_Legal { get; set; }
            public object IVA_de_renta_mensual { get; set; }
            public double? IVA { get; set; }
            public object Capacitaci_n { get; set; }
            public double? Total_de_valor_de_equipos { get; set; }

            [JsonProperty("$zia_owner_assignment")]
            public string zia_owner_assignment { get; set; }
            public object Total_de_renta_mensual { get; set; }
            public object Estado { get; set; }
            public ModifiedBy Modified_By { get; set; }

            [JsonProperty("$review")]
            public object review { get; set; }
            public string No_Escritura_P_blica_Rep_Legal { get; set; }

            [JsonProperty("$zia_visions")]
            public object zia_visions { get; set; }
            public object Pa_s { get; set; }
            public DateTime? Modified_Time { get; set; }
            public object Folio_cotizaci_n { get; set; }
            public object Unsubscribed_Time { get; set; }
            public string Gastos_de_env_o { get; set; }
            public string Nombre_fiscal { get; set; }
            public double? Mensualidad { get; set; }

            [JsonProperty("$in_merge")]
            public bool in_merge { get; set; }
            public string Tipo_de_documento { get; set; }
            public string Autonumber { get; set; }
            public object Billing_State { get; set; }
            public double? Formula_4 { get; set; }

            [JsonProperty("$approval_state")]
            public string approval_state { get; set; }
            public object Colonia_de_Facturaci_n { get; set; }
            public List<InformaciNDeEquipo> Informaci_n_de_equipos { get; set; }
            public string Apellido_Materno { get; set; }

            [JsonProperty("$has_more")]
            public HasMore has_more { get; set; }
        }

        public class Equipo
        {
            public string name { get; set; }
            public string id { get; set; }
        }

        public class HasMore
        {
            public bool Tabla_de_amortizaci_n { get; set; }
            public bool Informaci_n_de_equipos { get; set; }
        }

        public class InformaciNDeEquipo
        {
            [JsonProperty("$field_states")]
            public object field_states { get; set; }
            public DateTime? Created_Time { get; set; }
            public ParentId Parent_Id { get; set; }
            public double? Valor_del_equipo { get; set; }
            public object Ubicaci_n_del_equipo { get; set; }
            public object Renta_mensual { get; set; }
            public Equipo Equipo { get; set; }
            public string No_Serie { get; set; }

            [JsonProperty("$in_merge")]
            public bool in_merge { get; set; }
            public object Consumo_mensual { get; set; }
            public string Marca { get; set; }
            public string Propuesta { get; set; }
            public object Adicional { get; set; }
            public string id { get; set; }
            public string SKU { get; set; }
            public object No_Serie_de_adicionales { get; set; }

            [JsonProperty("$zia_visions")]
            public object zia_visions { get; set; }
        }

        public class Layout
        {
            public string name { get; set; }
            public string id { get; set; }
        }

        public class ModifiedBy
        {
            public string name { get; set; }
            public string id { get; set; }
            public string email { get; set; }
        }

        public class NombreDeEquipo
        {
            public string name { get; set; }
            public string id { get; set; }
        }

        public class Owner
        {
            public string name { get; set; }
            public string id { get; set; }
            public string email { get; set; }
        }

        public class ParentId
        {
            public string name { get; set; }
            public string id { get; set; }
        }

        public class ReviewProcess
        {
            public bool approve { get; set; }
            public bool reject { get; set; }
            public bool resubmit { get; set; }
        }

        public class Root
        {
            public List<Datum> data { get; set; }
        }

        public class TablaDeAmortizaciN
        {
            [JsonProperty("$field_states")]
            public object field_states { get; set; }
            public DateTime? Created_Time { get; set; }
            public ParentId Parent_Id { get; set; }
            public object Comentarios { get; set; }
            public object Capital { get; set; }
            public string Fecha_de_pago { get; set; }

            [JsonProperty("$in_merge")]
            public bool in_merge { get; set; }
            public object Saldo { get; set; }
            public object Mes { get; set; }
            public string id { get; set; }
            public object Pago { get; set; }
            public bool Pagado { get; set; }

            [JsonProperty("$zia_visions")]
            public object zia_visions { get; set; }
            public object Inter_s { get; set; }
        }


    }



}
