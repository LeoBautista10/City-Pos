using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Services.HubSpot.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.HubSpot
{
    public interface IHubSpotServices
    {
        Task SendSalesToHubSpot();
        Task SendItems();
    }
   public class HubSpotServices : IHubSpotServices
    {
        #region Properties
        public static string FilesLocation;
        public static bool OnlyFIlesCreate_hubSPot;

        private readonly IEntityBaseRepository<Model.ExternalConnection> _ExternalConnectionRepository;
        private readonly IEntityBaseRepository<Model.DataToSync> _DataToSyncRepository;
        private readonly IEntityBaseRepository<Model.Article> _ItemRepository;
        
        #endregion

        #region Constructor
        public HubSpotServices(
            IEntityBaseRepository<Model.ExternalConnection> ExternalConnectionRepository,
            IEntityBaseRepository<Model.DataToSync> DataToSyncRepository,
            IEntityBaseRepository<Model.Article> ItemRepository
            )
        {
            _ExternalConnectionRepository = ExternalConnectionRepository;
            _DataToSyncRepository = DataToSyncRepository;
            _ItemRepository = ItemRepository;

           
                

        }

        public async Task SendItems()
        {
            var dataToProcess = _DataToSyncRepository.FindBy(a => a.ModelToSync == Model.System.enums.ModelsToSync.Article &&
                                                                  a.Syncronized != true
                                                                  ).Select(a => new DataToSyncVM()
                                                                  {
                                                                      DataToSync_Id = a.Id,
                                                                      OperationId = a.OperatioId
                                                                  }).ToList();
            
            var OperationId = dataToProcess.Select(a => a.OperationId);

           var ApiConfig= _ExternalConnectionRepository.FindBy(a => a.Code == "HubSpot")
                                         .FirstOrDefault();
                


            var Items = _ItemRepository.FindBy(a => OperationId.Contains(a.Id))
                            .Select(a => new
                            {
                                codigo = a.Code,
                                Nombre = a.Name,
                                Marca = a.Brand ?? "NA",
                                Clase = a.Class.Code == null ? "NA" : string.Format("{0} | {1}", a.Class.Code, a.Class.Name),
                                Grupo = a.SubGroup.Group.Code == null ? "NA" : string.Format("{0} | {1}", a.SubGroup.Group.Code, a.SubGroup.Group.Name),
                                Subgrupo = a.SubGroup.Code == null ? "NA" : string.Format("{0} | {1}", a.SubGroup.Code, a.SubGroup.Name)
                            }).ToList();

            //string JsonItems = JsonConvert.SerializeObject(Items, Formatting.Indented);
            //File.WriteAllText(System.IO.Path.Combine(FilesLocation, string.Format("{0:MM_dd_yyyy_H_mm}_Articulo_json.txt", DateTime.Now)), JsonItems);

            string apikey = ApiConfig.PrivateKey;
foreach(var item in Items)
            {

                using (var httclient = new HttpClient())
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
                     (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                    { return true; };


                    Console.WriteLine("Procesando " + item.Nombre);
                    string articlJson = JsonConvert.SerializeObject(item);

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
            }


        }
        #endregion


        public Task SendSalesToHubSpot()
        {
          var dataToProcess=  _DataToSyncRepository.FindBy(a => a.Syncronized != true);


        }
    }
}
